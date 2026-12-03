using System;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class LeaveRequestForm : Form
    {
        public LeaveRequestForm()
        {
            InitializeComponent();
        }

        private void LeaveRequestForm_Load(object sender, EventArgs e)
        {
            if ((Session.Role != "Employee" && Session.Role != "Admin") || Session.EmployeeId <= 0)
            {
                MessageBox.Show(
                    "A linked employee account is required to submit leave requests.",
                    "Employee record required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                Close();
                return;
            }

            cmbType.Items.Clear();
            cmbType.Items.AddRange(new object[] { "Vacation", "Sick", "Emergency", "Unpaid", "Maternity", "Paternity" });
            cmbType.SelectedIndex = 0;

            dtpStart.Value = DateTime.Today;
            dtpEnd.Value = DateTime.Today;

            LoadMyRequests();
        }

        // Updated comment to match the actual behavior: End date snaps to Start date
        private void dtpStart_ValueChanged(object sender, EventArgs e)
        {
            dtpEnd.Value = dtpStart.Value;
        }

        private void LoadMyRequests()
        {
            try
            {
                // Updated to use LeaveRequestDatabaseHelper
                dgvRequests.DataSource = LeaveRequestDatabaseHelper.GetRequestsByEmployee(Session.EmployeeId);
                if (dgvRequests.Columns["id"] != null)
                    dgvRequests.Columns["id"].Visible = false;
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("Load failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string type = cmbType.SelectedItem == null ? "" : cmbType.SelectedItem.ToString();
            string reason = txtReason.Text.Trim();

            DateTime start = dtpStart.Value.Date;
            DateTime end = dtpEnd.Value.Date;

            if (string.IsNullOrWhiteSpace(type) || string.IsNullOrWhiteSpace(reason))
            {
                MessageBox.Show("Complete all fields please.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (end < start)
            {
                MessageBox.Show("End date cannot be before start date.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (start < DateTime.Today)
            {
                MessageBox.Show("Start date cannot be in the past.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Updated to use LeaveRequestDatabaseHelper
                LeaveRequestDatabaseHelper.CreateRequest(Session.EmployeeId, type, start, end, reason);
                MessageBox.Show("Leave request submitted.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadMyRequests();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("Save failed: " + (ex.InnerException?.Message ?? ex.Message), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearInputs();

        private void ClearInputs()
        {
            cmbType.SelectedIndex = 0;
            dtpStart.Value = DateTime.Today;
            dtpEnd.Value = DateTime.Today;
            txtReason.Clear();
            txtReason.Focus();
        }
    }
}