using System.Drawing;
using System.Windows.Forms;

namespace ApexPay
{
    internal sealed partial class PayrollReasonPromptForm
    {
        private readonly Label promptLabel = new();
        private readonly TextBox reasonTextBox = new();
        private readonly Button continueButton = new();
        private readonly Button cancelButton = new();

        private void InitializeComponent()
        {
            Text = "Enter a reason";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(480, 190);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = false;
            MaximizeBox = false;

            promptLabel.AutoSize = false;
            promptLabel.Location = new Point(12, 12);
            promptLabel.Size = new Size(440, 35);

            reasonTextBox.Location = new Point(12, 52);
            reasonTextBox.Size = new Size(440, 42);
            reasonTextBox.Multiline = true;
            reasonTextBox.MaxLength = 1000;

            continueButton.Text = "Continue";
            continueButton.Location = new Point(276, 105);
            continueButton.Size = new Size(84, 30);
            continueButton.DialogResult = DialogResult.OK;

            cancelButton.Text = "Cancel";
            cancelButton.Location = new Point(368, 105);
            cancelButton.Size = new Size(84, 30);
            cancelButton.DialogResult = DialogResult.Cancel;

            Controls.Add(promptLabel);
            Controls.Add(reasonTextBox);
            Controls.Add(continueButton);
            Controls.Add(cancelButton);
            AcceptButton = continueButton;
            CancelButton = cancelButton;
        }
    }
}
