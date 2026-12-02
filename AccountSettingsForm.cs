using System;
using System.Windows.Forms;

namespace ApexPay
{
    public sealed partial class AccountSettingsForm : Form
    {
        public AccountSettingsForm()
        {
            InitializeComponent();
            saveButton.Click += SaveButton_Click;
            cancelButton.Click += (_, _) => Close();
            Load += AccountSettingsForm_Load;
        }

        private void AccountSettingsForm_Load(object? sender, EventArgs e)
        {
            try
            {
                accountNameTextBox.Text = DatabaseAccessHelper.GetOwnAccountName();
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("Could not load account settings: " + ex.Message,
                    "Account error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private void SaveButton_Click(object? sender, EventArgs e)
        {
            string currentPassword = currentPasswordTextBox.Text;
            string accountName = accountNameTextBox.Text.Trim();
            string newPassword = newPasswordTextBox.Text;
            string confirmPassword = confirmPasswordTextBox.Text;

            if (string.IsNullOrWhiteSpace(currentPassword))
            {
                ShowValidation("Enter your current password to confirm these changes.");
                currentPasswordTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(accountName))
            {
                ShowValidation("Account name cannot be blank.");
                accountNameTextBox.Focus();
                return;
            }

            if (!string.IsNullOrEmpty(newPassword) && newPassword.Length < 8)
            {
                ShowValidation("The new password must be at least 8 characters long.");
                newPasswordTextBox.Focus();
                return;
            }

            if (!string.Equals(newPassword, confirmPassword, StringComparison.Ordinal))
            {
                ShowValidation("The new password and confirmation do not match.");
                confirmPasswordTextBox.Focus();
                return;
            }

            try
            {
                int rowsUpdated = DatabaseAccessHelper.UpdateOwnAccountCredentials(
                    currentPassword,
                    accountName,
                    newPassword);

                if (rowsUpdated == 0)
                {
                    MessageBox.Show("The account could not be updated. Please try again.",
                        "Account not updated", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Your account settings have been updated.",
                    "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("The current password is incorrect. No changes were saved.",
                    "Incorrect password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                currentPasswordTextBox.Clear();
                currentPasswordTextBox.Focus();
            }
            catch (ArgumentException ex)
            {
                ShowValidation(ex.Message);
            }
            catch (DataAccessException ex)
            {
                if (ex.IsUniqueViolation)
                {
                    MessageBox.Show("That account name is already in use. Choose another one.",
                        "Account name unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    accountNameTextBox.Focus();
                    accountNameTextBox.SelectAll();
                    return;
                }

                MessageBox.Show("Could not update account settings: " + ex.Message,
                    "Account error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowValidation(string message)
        {
            MessageBox.Show(message, "Check your entries",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
