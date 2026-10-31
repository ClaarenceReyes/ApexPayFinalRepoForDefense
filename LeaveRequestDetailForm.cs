using System;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class LeaveRequestDetailForm : Form
    {
        public LeaveRequestDetailForm()
        {
            InitializeComponent();
        }

        // Caller fills in the data before showing the dialog
        public void LoadData(string employeeName, string leaveType,
                             string startDate, string endDate,
                             string status, string reason)
        {
            lblEmployeeValue.Text = employeeName;
            lblTypeValue.Text = leaveType;
            lblStartValue.Text = startDate;
            lblEndValue.Text = endDate;
            lblStatusValue.Text = status;
            txtReasonValue.Text = reason;

            // Color-code the status label
            if (status == "Approved")
                lblStatusValue.ForeColor = System.Drawing.Color.Green;
            else if (status == "Rejected")
                lblStatusValue.ForeColor = System.Drawing.Color.Red;
            else
                lblStatusValue.ForeColor = System.Drawing.Color.Orange;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}