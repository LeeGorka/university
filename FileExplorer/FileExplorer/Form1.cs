using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace FileExplorer
{
    public partial class Form1 : Form
    {
        private string clipboardPath = null;
        private bool isCopyOperation = true;
        private CancellationTokenSource cancelToken;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            foldersView.Nodes.Clear();

            string[] listDrivers = Environment.GetLogicalDrives();

            foreach (string driver in listDrivers)
            {
                TreeNode driveNode = new TreeNode(driver);
                driveNode.Tag = driver;
                driveNode.Nodes.Add(new TreeNode("???"));
                foldersView.Nodes.Add(driveNode);
            }

            statusStrip1.Text = "ready";
        }

        private void foldersView_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            TreeNode node = e.Node;

            if (node.Nodes[0].Text == "???")
            {
                node.Nodes.Clear();
                string path = node.Tag.ToString();
                SubFolders(node, path);
            }
        }

        private void SubFolders(TreeNode root, string path)
        {
            try
            {
                string[] folders = Directory.GetDirectories(path);

                foreach (string folder in folders)
                {
                    DirectoryInfo dirInfo;
                    try
                    {
                        dirInfo = new DirectoryInfo(folder);
                    }
                    catch
                    {
                        continue;
                    }

                    TreeNode folderNode = new TreeNode(dirInfo.Name);
                    folderNode.Tag = folder;
                    folderNode.Nodes.Add(new TreeNode("???"));
                    root.Nodes.Add(folderNode);
                }
            }
            catch (UnauthorizedAccessException)
            {
                root.Nodes.Add(new TreeNode("no access"));
            }
            catch (Exception ex)
            {
                root.Nodes.Add(new TreeNode("error"));
            }
        }

        private void foldersView_AfterSelect(object sender, TreeViewEventArgs e)
        {
            TreeNode node = e.Node;
            string path = node.Tag.ToString();

            pathBox.Text = path;
            FilesListView(path);
        }

        private void FilesListView(string path)
        {
            listFiles.Items.Clear();

            try
            {
                string[] folders = Directory.GetDirectories(path);
                foreach (string folder in folders)
                {
                    DirectoryInfo dirInfo = new DirectoryInfo(folder);

                    ListViewItem item = new ListViewItem(dirInfo.Name);
                    item.Tag = folder;
                    item.SubItems.Add("");
                    item.SubItems.Add("folder");
                    item.SubItems.Add(dirInfo.LastWriteTime.ToString());

                    listFiles.Items.Add(item);
                }

                string[] files = Directory.GetFiles(path);
                foreach (string file in files)
                {
                    FileInfo fileInfo = new FileInfo(file);
                    ListViewItem item = new ListViewItem(fileInfo.Name);

                    item.Tag = file;
                    item.SubItems.Add(FormatSize(fileInfo.Length));
                    item.SubItems.Add(fileInfo.Extension);
                    item.SubItems.Add(fileInfo.LastWriteTime.ToString());

                    listFiles.Items.Add(item);
                }
            }
            catch (UnauthorizedAccessException)
            {
                ListViewItem item = new ListViewItem("no folder access");
                listFiles.Items.Add(item);
            }
            catch (Exception ex)
            {
                ListViewItem item = new ListViewItem("error");
                listFiles.Items.Add(item);
            }
        }

        private string FormatSize(long size)
        {
            string[] unitName = { "b", "kb", "mb", "gb" };

            double bufSize = size;
            int unIndex = 0;

            while (bufSize >= 1024)
            {
                bufSize /= 1024;
                unIndex++;
            }
            return $"{bufSize:0.###} {unitName[unIndex]}";
        }

        private string GetCurrentPath()
        {
            if (foldersView.SelectedNode != null)
            {
                return foldersView.SelectedNode.Tag.ToString();
            }
            return null;
        }

        private async Task CopyFileAsync(string sourcePath, string destPath, CancellationToken token)
        {
            const int bufferSize = 1024 * 1024;
            byte[] buffer = new byte[bufferSize];

            using (FileStream sourceStream = new FileStream(
                sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize))
            {
                long totalBytes = sourceStream.Length;
                long copiedBytes = 0;

                using (FileStream destStream = new FileStream(
                    destPath, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize))
                {
                    int bytesRead;

                    while ((bytesRead = await sourceStream.ReadAsync(buffer, 0, buffer.Length, token)) > 0)
                    {
                        token.ThrowIfCancellationRequested();

                        await destStream.WriteAsync(buffer, 0, bytesRead, token);

                        copiedBytes += bytesRead;
                        int progress = (int)((copiedBytes * 100) / totalBytes);

                        this.Invoke((MethodInvoker)delegate
                        {
                            progressBar1.Value = progress;
                            statusStrip1.Text = $"copy: {FormatSize(copiedBytes)} / {FormatSize(totalBytes)}";
                        });
                    }
                }
            }

            File.SetAttributes(destPath, File.GetAttributes(sourcePath));
            File.SetCreationTime(destPath, File.GetCreationTime(sourcePath));
            File.SetLastWriteTime(destPath, File.GetLastWriteTime(sourcePath));
        }

        private async Task CopyDirectoryAsync(string sourceDir, string destDir, CancellationToken token)
        {
            if (!Directory.Exists(destDir))
            {
                Directory.CreateDirectory(destDir);
            }

            string[] files = Directory.GetFiles(sourceDir);
            foreach (string file in files)
            {
                token.ThrowIfCancellationRequested();

                string fileName = Path.GetFileName(file);
                string destFile = Path.Combine(destDir, fileName);

                this.Invoke((MethodInvoker)delegate
                {
                    statusStrip1.Text = $"copy: {fileName}";
                });

                await CopyFileAsync(file, destFile, token);
            }

            string[] subDirs = Directory.GetDirectories(sourceDir);
            foreach (string subDir in subDirs)
            {
                token.ThrowIfCancellationRequested();

                string dirName = Path.GetFileName(subDir);
                string destSubDir = Path.Combine(destDir, dirName);

                await CopyDirectoryAsync(subDir, destSubDir, token);
            }
        }

        private void menuCopy_Click(object sender, EventArgs e)
        {
            if (listFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("select file or folder");
                return;
            }

            string selectedPath = listFiles.SelectedItems[0].Tag.ToString();
            clipboardPath = selectedPath;
            isCopyOperation = true;

            string name = Path.GetFileName(selectedPath);
            statusStrip1.Text = $"buffer: {name} (copy)";
        }

        private void menuMove_Click(object sender, EventArgs e)
        {
            if (listFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("select file or folder");
                return;
            }

            string selectedPath = listFiles.SelectedItems[0].Tag.ToString();
            clipboardPath = selectedPath;
            isCopyOperation = false;

            string name = Path.GetFileName(selectedPath);
            statusStrip1.Text = $"buffer: {name} (move)";
        }

        private async void menuPaste_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(clipboardPath))
            {
                MessageBox.Show("buffer empty. copy file first.");
                return;
            }

            string destFolder = GetCurrentPath();
            if (string.IsNullOrEmpty(destFolder))
            {
                MessageBox.Show("select destination folder");
                return;
            }

            string name = Path.GetFileName(clipboardPath);
            string destPath = Path.Combine(destFolder, name);

            bool isDirectory = Directory.Exists(clipboardPath);
            bool destExists = isDirectory ? Directory.Exists(destPath) : File.Exists(destPath);

            if (destExists)
            {
                DialogResult result = MessageBox.Show(
                    $"'{name}' already exists. overwrite?",
                    "confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;
            }

            cancelToken = new CancellationTokenSource();

            try
            {
                progressBar1.Visible = true;
                progressBar1.Value = 0;

                if (isCopyOperation)
                {
                    statusStrip1.Text = $"copy: {name}...";

                    if (isDirectory)
                    {
                        await CopyDirectoryAsync(clipboardPath, destPath, cancelToken.Token);
                    }
                    else
                    {
                        await CopyFileAsync(clipboardPath, destPath, cancelToken.Token);
                    }

                    MessageBox.Show("copy done!");
                }
                else
                {
                    statusStrip1.Text = $"move: {name}...";

                    string sourceRoot = Path.GetPathRoot(clipboardPath);
                    string destRoot = Path.GetPathRoot(destFolder);

                    if (sourceRoot.Equals(destRoot, StringComparison.OrdinalIgnoreCase))
                    {
                        if (isDirectory)
                        {
                            if (Directory.Exists(destPath))
                                Directory.Delete(destPath, true);
                            Directory.Move(clipboardPath, destPath);
                        }
                        else
                        {
                            if (File.Exists(destPath))
                                File.Delete(destPath);
                            File.Move(clipboardPath, destPath);
                        }
                    }
                    else
                    {
                        if (isDirectory)
                        {
                            await CopyDirectoryAsync(clipboardPath, destPath, cancelToken.Token);
                            Directory.Delete(clipboardPath, true);
                        }
                        else
                        {
                            await CopyFileAsync(clipboardPath, destPath, cancelToken.Token);
                            File.Delete(clipboardPath);
                        }
                    }

                    clipboardPath = null;
                    MessageBox.Show("move done!");
                }

                FilesListView(GetCurrentPath());
            }
            catch (OperationCanceledException)
            {
                statusStrip1.Text = "canceled";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"error: {ex.Message}");
            }
            finally
            {
                progressBar1.Visible = false;
                statusStrip1.Text = "ready";
                cancelToken?.Dispose();
                cancelToken = null;
            }
        }

        private void menuRename_Click(object sender, EventArgs e)
        {
            if (listFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("select file or folder");
                return;
            }

            string selectedPath = listFiles.SelectedItems[0].Tag.ToString();
            string oldName = Path.GetFileName(selectedPath);

            string newName = ShowInputDialog("rename", "new name:", oldName);

            if (string.IsNullOrEmpty(newName) || newName == oldName)
                return;

            char[] invalidChars = Path.GetInvalidFileNameChars();
            if (newName.IndexOfAny(invalidChars) >= 0)
            {
                MessageBox.Show("invalid characters in name");
                return;
            }

            string parentFolder = Path.GetDirectoryName(selectedPath);
            string newPath = Path.Combine(parentFolder, newName);

            try
            {
                if (Directory.Exists(selectedPath))
                {
                    Directory.Move(selectedPath, newPath);
                }
                else
                {
                    File.Move(selectedPath, newPath);
                }

                FilesListView(GetCurrentPath());
                statusStrip1.Text = $"renamed: {oldName} -> {newName}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"error: {ex.Message}");
            }
        }

        private void menuDelete_Click(object sender, EventArgs e)
        {
            if (listFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("select file or folder");
                return;
            }

            string selectedPath = listFiles.SelectedItems[0].Tag.ToString();
            string name = Path.GetFileName(selectedPath);

            DialogResult result = MessageBox.Show(
                $"delete '{name}'?\n\ncannot undo!",
                "delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                if (Directory.Exists(selectedPath))
                {
                    Directory.Delete(selectedPath, true);
                }
                else
                {
                    File.Delete(selectedPath);
                }

                FilesListView(GetCurrentPath());
                statusStrip1.Text = $"deleted: {name}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"error: {ex.Message}");
            }
        }

        private string ShowInputDialog(string title, string prompt, string defaultValue)
        {
            Form inputForm = new Form();
            inputForm.Width = 400;
            inputForm.Height = 150;
            inputForm.Text = title;
            inputForm.StartPosition = FormStartPosition.CenterParent;
            inputForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            inputForm.MaximizeBox = false;
            inputForm.MinimizeBox = false;

            Label lblPrompt = new Label();
            lblPrompt.Text = prompt;
            lblPrompt.Location = new Point(10, 10);
            lblPrompt.Width = 360;
            inputForm.Controls.Add(lblPrompt);

            TextBox txtInput = new TextBox();
            txtInput.Text = defaultValue;
            txtInput.Location = new Point(10, 35);
            txtInput.Width = 360;
            txtInput.SelectAll();
            txtInput.Focus();
            inputForm.Controls.Add(txtInput);

            Button btnOK = new Button();
            btnOK.Text = "OK";
            btnOK.DialogResult = DialogResult.OK;
            btnOK.Location = new Point(190, 70);
            btnOK.Width = 80;
            inputForm.Controls.Add(btnOK);

            Button btnCancel = new Button();
            btnCancel.Text = "cancel";
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(280, 70);
            btnCancel.Width = 80;
            inputForm.Controls.Add(btnCancel);

            inputForm.AcceptButton = btnOK;
            inputForm.CancelButton = btnCancel;

            if (inputForm.ShowDialog() == DialogResult.OK)
            {
                return txtInput.Text.Trim();
            }
            return null;
        }
    }
}