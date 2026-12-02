using System.Data;
using System.Windows.Forms;

namespace ApexPay
{
    internal sealed partial class PayrollAuditHistoryForm : Form
    {
        public PayrollAuditHistoryForm(int paycheckId, DataTable history)
        {
            InitializeComponent();
            Text = "Payroll Audit History — Check #" + paycheckId;
            auditGrid.DataSource = history;
        }
    }
}
