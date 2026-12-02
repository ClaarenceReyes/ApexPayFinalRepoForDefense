using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace ApexPay
{
    internal sealed partial class AttendancePunchCorrectionReviewForm : Form
    {
        public AttendancePunchCorrectionReviewForm()
        {
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
                AuthorizationHelper.RequireAdmin();

            InitializeComponent();
            closeButton.Click += (_, _) => Close();
            rejectButton.Click += (_, _) => Review("Rejected");
            approveButton.Click += (_, _) => Review("Approved");
            refreshButton.Click += (_, _) => Reload();
            Load += (_, _) => Reload();
        }

        private void Reload()
        {
            try
            {
                requestsGrid.DataSource = AttendancePunchCorrectionDatabaseHelper.GetPendingRequests();
                if (requestsGrid.Columns.Contains("id")) requestsGrid.Columns["id"].Visible = false;
                if (requestsGrid.Columns.Contains("attendance_id")) requestsGrid.Columns["attendance_id"].Visible = false;
                if (requestsGrid.Columns.Contains("employee_id")) requestsGrid.Columns["employee_id"].Visible = false;
                foreach (string column in new[] { "original_time_in", "original_time_out", "requested_time_in", "requested_time_out", "submitted_at" })
                    if (requestsGrid.Columns.Contains(column))
                        requestsGrid.Columns[column].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message,
                    "Could not load punch corrections", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Review(string status)
        {
            if (requestsGrid.CurrentRow == null || requestsGrid.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Select a pending correction request.", "No request selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            long requestId = Convert.ToInt64(requestsGrid.CurrentRow.Cells["id"].Value);
            try
            {
                int updated = AttendancePunchCorrectionDatabaseHelper.ReviewRequest(requestId, status, reviewNote.Text);
                MessageBox.Show(updated == 0 ? "This request is no longer pending." : "Correction request " + status.ToLowerInvariant() + ".",
                    "Punch correction", MessageBoxButtons.OK,
                    updated == 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
                reviewNote.Clear();
                Reload();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Invalid review", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message,
                    "Could not review punch correction", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
