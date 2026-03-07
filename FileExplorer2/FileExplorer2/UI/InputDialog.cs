// InputDialog.cs
using System.Drawing;
using System.Windows.Forms;

namespace FileExprorer2
{
    internal static class InputDialog
    {
        public static string Show(string title, string prompt, string defaultValue)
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
                return txtInput.Text.Trim();

            return null;
        }
    }
}