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
        // Caller fills in the data before showing the dialog
        public void LoadData(string employeeId, string employeeName, string leaveType,
                             string startDate, string endDate,
                             string status, string reason)
        {
            // Show "EMP-001 - Juan Dela Cruz"
            lblEmployeeValue.Text = employeeId + " - " + employeeName;

            lblTypeValue.Text = leaveType;

            // Set the DateTimePickers
            // We use DateTime.TryParse because the dates are being passed as strings (e.g., "2026-12-10")
            if (DateTime.TryParse(startDate, out DateTime start))
                dtpStart.Value = start;

            if (DateTime.TryParse(endDate, out DateTime end))
                dtpEnd.Value = end;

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