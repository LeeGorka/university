using System;
using System.IO;
using System.Windows.Forms;
using FileExprorer2.Core.Models;
using FileExprorer2.Core.NativeMethods;
using FileExprorer2.Models;
using FileExprorer2.Services;

namespace FileExprorer2
{
    public partial class FileExplorerUI : Form
    {
        private string clipboardPath = null;
        private bool isCopyOperation = true;

        private DiskService _diskService = new DiskService();
        private DirectoryService _dirService = new DirectoryService();
        private FolderService _folderService = new FolderService();

        public FileExplorerUI()
        {
            InitializeComponent();
        }

        private void FileExplorerUI_Load(object sender, EventArgs e)
        {
            treeFiles.Nodes.Clear();

            var disks = _diskService.GetDrives();
            foreach (var disk in disks)
            {
                TreeNode driveNode = new TreeNode(disk.Letter);
                driveNode.Tag = disk.Letter;
                driveNode.Nodes.Add(new TreeNode("???"));
                treeFiles.Nodes.Add(driveNode);
            }

            lblStatus.Text = "ready";
        }

        private void treeFiles_BeforeExpand(object sender, TreeViewCancelEventArgs e)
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
                var items = _dirService.GetContents(path);

                foreach (var item in items)
                {
                    if (!item.IsFolder) continue;

                    TreeNode folderNode = new TreeNode(item.Name);
                    folderNode.Tag = item.Path;
                    folderNode.Nodes.Add(new TreeNode("???"));
                    root.Nodes.Add(folderNode);
                }
            }
            catch (Exception ex)
            {
                root.Nodes.Add(new TreeNode($"error: {ex.Message}"));
            }
        }

        private void treeFiles_AfterSelect(object sender, TreeViewEventArgs e)
        {
            TreeNode node = e.Node;
            string path = node.Tag.ToString();

            pathBox.Text = path;
            FilesListView(path);
            UpdateDiskInfo(path);

        private void FilesListView(string path)
        {
            listFiles.Items.Clear();

            try
            {
                var items = _dirService.GetContents(path);

                foreach (var item in items)
                {
                    ListViewItem lvItem = new ListViewItem(item.Name);
                    lvItem.Tag = item.Path;

                    if (item.IsFolder)
                    {
                        lvItem.SubItems.Add("-");
                        lvItem.SubItems.Add("folder");
                    }
                    else
                    {
                        lvItem.SubItems.Add(FormatSize(item.Size));
                        lvItem.SubItems.Add(Path.GetExtension(item.Name));
                    }

                    listFiles.Items.Add(lvItem);
                }
            }
            catch (Exception ex)
            {
                listFiles.Items.Add(new ListViewItem($"error: {ex.Message}"));
            }
        }

        private void UpdateDiskInfo(string path)
        {
            try
            {
                string root = Path.GetPathRoot(path);
                bool ok = Kernel32.GetDiskFreeSpaceEx(root, out ulong free, out ulong total, out ulong _);

                if (ok)
                    lblDiskInfo.Text = $"free: {FormatSize((long)free)} / {FormatSize((long)total)}";
            }
            catch { }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (treeFiles.SelectedNode != null)
                UpdateDiskInfo(treeFiles.SelectedNode.Tag.ToString());
        }

        private string FormatSize(long size)
        {
            string[] unitName = { "b", "kb", "mb", "gb" };
            double bufSize = size;
            int unIndex = 0;

            while (bufSize >= 1024 && unIndex < unitName.Length - 1)
            {
                bufSize /= 1024;
                unIndex++;
            }
            return $"{bufSize.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)} {unitName[unIndex]}";
        }

        private string GetCurrentPath()
        {
            if (treeFiles.SelectedNode != null)
                return treeFiles.SelectedNode.Tag.ToString();
            return null;
        }

        private void menuCopy_Click(object sender, EventArgs e)
        {
            if (listFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("select file or folder");
                return;
            }

            clipboardPath = listFiles.SelectedItems[0].Tag.ToString();
            isCopyOperation = true;

            lblStatus.Text = $"buffer: {Path.GetFileName(clipboardPath)} (copy)";
        }

        private void menuMove_Click(object sender, EventArgs e)
        {
            if (listFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("select file or folder");
                return;
            }

            clipboardPath = listFiles.SelectedItems[0].Tag.ToString();
            isCopyOperation = false;

            lblStatus.Text = $"buffer: {Path.GetFileName(clipboardPath)} (move)";
        }

        private void menuPaste_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(clipboardPath))
            {
                MessageBox.Show("buffer empty. copy or move first.");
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
            bool isFolder = Directory.Exists(clipboardPath);

            try
            {
                if (isCopyOperation)
                {
                    if (isFolder)
                        _folderService.CopyFolder(clipboardPath, destPath);
                    else
                        Kernel32.CopyFile(clipboardPath, destPath, false);

                    MessageBox.Show("copy done!");
                }
                else
                {
                    if (isFolder)
                        _folderService.MoveFolder(clipboardPath, destPath);
                    else
                        Kernel32.MoveFileEx(clipboardPath, destPath, MoveFileFlags.REPLACE_EXISTING);

                    clipboardPath = null;
                    MessageBox.Show("move done!");
                }

                FilesListView(GetCurrentPath());
                RefreshTreeNode(GetCurrentPath());
                UpdateDiskInfo(GetCurrentPath());
                lblStatus.Text = "ready";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"error: {ex.Message}");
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
            string newName = InputDialog.Show("rename", "new name:", oldName);

            if (string.IsNullOrEmpty(newName) || newName == oldName)
                return;

            try
            {
                bool isFolder = Directory.Exists(selectedPath);

                if (isFolder)
                {
                    _folderService.RenameFolder(selectedPath, newName);
                }
                else
                {
                    string parentDir = Path.GetDirectoryName(selectedPath);
                    string newPath = Path.Combine(parentDir, newName);
                    Kernel32.MoveFileEx(selectedPath, newPath, MoveFileFlags.REPLACE_EXISTING);
                }

                FilesListView(GetCurrentPath());
                lblStatus.Text = $"renamed: {oldName} -> {newName}";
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
                bool isFolder = Directory.Exists(selectedPath);

                if (isFolder)
                    _folderService.DeleteFolder(selectedPath);
                else
                    Kernel32.DeleteFile(selectedPath);

                FilesListView(GetCurrentPath());
                RefreshTreeNode(GetCurrentPath());
                UpdateDiskInfo(GetCurrentPath());
                lblStatus.Text = $"deleted: {name}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"error: {ex.Message}");
            }
        }
        private void RefreshTreeNode(string path)
        {
            TreeNode selected = treeFiles.SelectedNode;
            if (selected == null) return;

            selected.Nodes.Clear();
            selected.Nodes.Add(new TreeNode("???"));
            selected.Expand();
        }
    }
}