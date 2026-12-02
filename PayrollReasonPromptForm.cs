using System.Windows.Forms;

namespace ApexPay
{
    internal sealed partial class PayrollReasonPromptForm : Form
    {
        public PayrollReasonPromptForm(string title, string prompt)
        {
            InitializeComponent();
            Text = title;
            promptLabel.Text = prompt;
        }

        public string Reason => reasonTextBox.Text.Trim();
    }
}
