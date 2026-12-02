using System.Drawing;
using System.Windows.Forms;

namespace ApexPay
{
    public sealed partial class AccountSettingsForm
    {
        private readonly TextBox currentPasswordTextBox = new();
        private readonly TextBox accountNameTextBox = new();
        private readonly TextBox newPasswordTextBox = new();
        private readonly TextBox confirmPasswordTextBox = new();
        private readonly Button saveButton = new();
        private readonly Button cancelButton = new();

        private void InitializeComponent()
        {
            Text = "Account Settings";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(460, 390);
            BackColor = SystemColors.Info;

            var title = new Label
            {
                Text = "Manage Your Account",
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(24, 20)
            };
            Controls.Add(title);

            var instructions = new Label
            {
                Text = "Enter your current password to save account changes.\nLeave the new password fields blank to keep your current password.",
                AutoSize = false,
                Size = new Size(410, 42),
                Location = new Point(26, 64)
            };
            Controls.Add(instructions);

            AddField("Current password", currentPasswordTextBox, 120, true);
            AddField("Account name", accountNameTextBox, 175, false);
            AddField("New password (at least 8 characters)", newPasswordTextBox, 230, true);
            AddField("Confirm new password", confirmPasswordTextBox, 285, true);

            saveButton.Text = "Save Changes";
            saveButton.Location = new Point(185, 335);
            saveButton.Size = new Size(125, 36);
            Controls.Add(saveButton);

            cancelButton.Text = "Cancel";
            cancelButton.Location = new Point(320, 335);
            cancelButton.Size = new Size(100, 36);
            cancelButton.DialogResult = DialogResult.Cancel;
            Controls.Add(cancelButton);

            AcceptButton = saveButton;
            CancelButton = cancelButton;
        }

        private void AddField(string labelText, TextBox textBox, int top, bool password)
        {
            var label = new Label
            {
                Text = labelText,
                AutoSize = true,
                Location = new Point(28, top + 5)
            };
            textBox.Location = new Point(245, top);
            textBox.Size = new Size(185, 23);
            textBox.UseSystemPasswordChar = password;
            Controls.Add(label);
            Controls.Add(textBox);
        }
    }
}
