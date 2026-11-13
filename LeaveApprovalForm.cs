using System;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class LeaveApprovalForm : Form
    {
        private int? selectedRequestId = null;

        public LeaveApprovalForm()
        {
            InitializeComponent();
        }

        private void LeaveApprovalForm_Load(object sender, EventArgs e)
        {
            LoadRequests();
        }

        // Load all leave requests into the DataGridView
        private void LoadRequests()
        {
            try
            {
                dgvRequests.DataSource = LeaveRequestHelper.GetAllRequests();

                // Hide the internal Leave Request ID
                if (dgvRequests.Columns["id"] != null)
                    dgvRequests.Columns["id"].Visible = false;

                // Format the Employee ID column
                if (dgvRequests.Columns["employee_id"] != null)
                {
                    dgvRequests.Columns["employee_id"].HeaderText = "Employee ID";
                    dgvRequests.Columns["employee_id"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    // Attach formatting event (safe to add multiple times, it just overwrites)
                    dgvRequests.CellFormatting -= DgvRequests_CellFormatting; // Prevent duplicate subscriptions
                    dgvRequests.CellFormatting += DgvRequests_CellFormatting;
                }

                // Reset selection state
                selectedRequestId = null;
                btnApprove.Enabled = false;
                btnReject.Enabled = false;
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("Load failed: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Helper method for formatting the ID
        private void DgvRequests_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == dgvRequests.Columns["employee_id"].Index && e.Value != null)
            {
                e.Value = "EMP-" + Convert.ToInt32(e.Value).ToString("D3");
                e.FormattingApplied = true;
            }
        }

        // Handle cell click to select a request and enable buttons accordingly
        private void dgvRequests_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvRequests.Rows[e.RowIndex];
            if (row.Cells["id"].Value == null) return;

            selectedRequestId = Convert.ToInt32(row.Cells["id"].Value);

            // Only enable buttons for Pending requests
            string status = row.Cells["status"].Value?.ToString() ?? "";
            bool pending = status == "Pending";

            btnApprove.Enabled = pending;
            btnReject.Enabled = pending;
        }

        // Handle double-click to show the details of the selected request
        private void dgvRequests_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvRequests.Rows[e.RowIndex];
            if (row.Cells["id"].Value == null) return;

            string employeeName = row.Cells["employee_name"].Value?.ToString() ?? "-";
            string leaveType = row.Cells["leave_type"].Value?.ToString() ?? "-";
            string startDate = row.Cells["start_date"].Value is DateTime start
                ? start.ToString("yyyy-MM-dd")
                : row.Cells["start_date"].Value?.ToString() ?? "-";
            string endDate = row.Cells["end_date"].Value is DateTime end
                ? end.ToString("yyyy-MM-dd")
                : row.Cells["end_date"].Value?.ToString() ?? "-";
            string status = row.Cells["status"].Value?.ToString() ?? "-";
            string reason = row.Cells["reason"].Value?.ToString() ?? "(no reason given)";

            using (var detailForm = new LeaveRequestDetailForm())
            {
                detailForm.LoadData(employeeName, leaveType, startDate, endDate, status, reason);
                detailForm.ShowDialog(this);
            }
        }

        // Handle Approve button click
        private void btnApprove_Click(object sender, EventArgs e)
        {
            Review("Approved");
        }

        // Handle Reject button click
        private void btnReject_Click(object sender, EventArgs e)
        {
            Review("Rejected");
        }

        // Handle Refresh button click
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadRequests();
        }

        
        //Method to review a request (approve or reject)
        private void Review(string newStatus)
        {
            if (selectedRequestId == null)
            {
                MessageBox.Show("Click a request first.",
                    "No request selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(
                    "Mark this request as " + newStatus + "?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            // Attempt to update the request status in the database
            try
            {
                int rows = LeaveRequestHelper.ReviewRequest(
                    selectedRequestId.Value, Session.EmployeeId, newStatus);

                if (rows == 0)
                    MessageBox.Show("That request was already reviewed.",
                        "Not updated", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Request " + newStatus + ".",
                        "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadRequests();
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("Review failed: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}