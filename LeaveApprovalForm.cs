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

        private void LoadRequests()
        {
            try
            {
                // Updated to use LeaveRequestDatabaseHelper
                dgvRequests.DataSource = LeaveRequestDatabaseHelper.GetAllRequests();

                if (dgvRequests.Columns["id"] != null)
                    dgvRequests.Columns["id"].Visible = false;

                if (dgvRequests.Columns["employee_id"] != null)
                {
                    dgvRequests.Columns["employee_id"].HeaderText = "Employee ID";
                    dgvRequests.Columns["employee_id"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dgvRequests.CellFormatting -= DgvRequests_CellFormatting;
                    dgvRequests.CellFormatting += DgvRequests_CellFormatting;
                }

                selectedRequestId = null;
                btnApprove.Enabled = false;
                btnReject.Enabled = false;
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("Load failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvRequests_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == dgvRequests.Columns["employee_id"].Index && e.Value is int)
            {
                e.Value = "EMP-" + Convert.ToInt32(e.Value).ToString("D3");
                e.FormattingApplied = true;
            }
        }

        private void dgvRequests_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvRequests.Rows[e.RowIndex];
            if (row.Cells["id"].Value == null) return;

            selectedRequestId = Convert.ToInt32(row.Cells["id"].Value);
            string status = row.Cells["status"].Value?.ToString() ?? "";
            bool pending = status == "Pending";
            bool isOwnRequest = Convert.ToInt32(row.Cells["employee_id"].Value) == Session.EmployeeId;

            btnApprove.Enabled = pending && !isOwnRequest;
            btnReject.Enabled = pending && !isOwnRequest;
        }

        private void dgvRequests_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvRequests.Rows[e.RowIndex];
            if (row.Cells["id"].Value == null) return;

            string empId = row.Cells["employee_id"].Value?.ToString() ?? "";
            if (empId != "" && int.TryParse(empId, out int id))
                empId = "EMP-" + id.ToString("D3");

            string employeeName = row.Cells["employee_name"].Value?.ToString() ?? "-";
            string leaveType = row.Cells["leave_type"].Value?.ToString() ?? "-";
            string startDate = row.Cells["start_date"].Value is DateTime start ? start.ToString("yyyy-MM-dd") : row.Cells["start_date"].Value?.ToString() ?? "-";
            string endDate = row.Cells["end_date"].Value is DateTime end ? end.ToString("yyyy-MM-dd") : row.Cells["end_date"].Value?.ToString() ?? "-";
            string status = row.Cells["status"].Value?.ToString() ?? "-";
            string reason = row.Cells["reason"].Value?.ToString() ?? "(no reason given)";

            using (var detailForm = new LeaveRequestDetailForm())
            {
                detailForm.LoadData(empId, employeeName, leaveType, startDate, endDate, status, reason);
                detailForm.ShowDialog(this);
            }
        }

        private void btnApprove_Click(object sender, EventArgs e) => Review("Approved");
        private void btnReject_Click(object sender, EventArgs e) => Review("Rejected");
        private void btnRefresh_Click(object sender, EventArgs e) => LoadRequests();

        private void btnMyLeave_Click(object sender, EventArgs e)
        {
            if (Session.EmployeeId <= 0)
            {
                MessageBox.Show(
                    "This administrator account is not linked to an employee record and cannot submit leave requests.",
                    "Employee record required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using (var form = new LeaveRequestForm())
                form.ShowDialog(this);

            LoadRequests();
        }

        private void Review(string newStatus)
        {
            if (selectedRequestId == null)
            {
                MessageBox.Show("Click a request first.", "No request selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Mark this request as " + newStatus + "?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                // Updated to use LeaveRequestDatabaseHelper
                int rows = LeaveRequestDatabaseHelper.ReviewRequest(selectedRequestId.Value, Session.EmployeeId, newStatus);

                if (rows == 0)
                    MessageBox.Show("That request was already reviewed.", "Not updated", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Request " + newStatus + ".", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadRequests();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Review unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("Review failed: " + (ex.InnerException?.Message ?? ex.Message), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}