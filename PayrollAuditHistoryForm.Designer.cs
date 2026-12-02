using System.Drawing;
using System.Windows.Forms;

namespace ApexPay
{
    internal sealed partial class PayrollAuditHistoryForm
    {
        private readonly DataGridView auditGrid = new()
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            RowHeadersVisible = false
        };

        private void InitializeComponent()
        {
            Text = "Payroll Audit History";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(900, 500);
            Controls.Add(auditGrid);
        }
    }
}
