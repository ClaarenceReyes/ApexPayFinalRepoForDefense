using System;
using System.Data;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class PayrollForm : Form
    {
        private int? selectedPaycheckId = null;



        public PayrollForm()
        {
            InitializeComponent();
        }

        private void PayrollForm_Load(object sender, EventArgs e)
        {
            LoadPaychecks();
        }



        private void LoadPaychecks()
        {
            try
            {
                dgvPaychecks.DataSource = PayrollHelper.GetAllPaychecks();

                if (dgvPaychecks.Columns["id"] != null)
                    dgvPaychecks.Columns["id"].Visible = false;
                foreach (string column in new[] { "prepared_by", "reviewed_by", "has_active_correction" })
                    if (dgvPaychecks.Columns[column] != null)
                        dgvPaychecks.Columns[column].Visible = false;
                if (dgvPaychecks.Columns["correction_of_id"] != null)
                    dgvPaychecks.Columns["correction_of_id"].HeaderText = "Correction of Check ID";
                if (dgvPaychecks.Columns["correction_reason"] != null)
                    dgvPaychecks.Columns["correction_reason"].HeaderText = "Correction Reason";
                if (dgvPaychecks.Columns["void_reason"] != null)
                    dgvPaychecks.Columns["void_reason"].HeaderText = "Void Reason";

                if (dgvPaychecks.Columns["employee_id"] != null)
                {
                    dgvPaychecks.Columns["employee_id"].HeaderText = "Employee ID";
                    dgvPaychecks.Columns["employee_id"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dgvPaychecks.CellFormatting -= DgvPaychecks_CellFormatting;
                    dgvPaychecks.CellFormatting += DgvPaychecks_CellFormatting;
                }

                selectedPaycheckId = null;
                btnReview.Enabled = false;
                btnMarkPaid.Enabled = false;
                btnVoid.Enabled = false;
                btnAudit.Enabled = false;
                btnCorrection.Enabled = false;
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("Could not load paychecks: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void DgvPaychecks_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == dgvPaychecks.Columns["employee_id"].Index && e.Value != null)
            {
                e.Value = "EMP-" + Convert.ToInt32(e.Value).ToString("D3");
                e.FormattingApplied = true;
            }
        }


        private void btnIssue_Click(object sender, EventArgs e)
        {
            using (var entryForm = new ManualPayrollEntryForm())
            {
                if (entryForm.ShowDialog(this) == DialogResult.OK)
                    LoadPaychecks();
            }
        }


        private void dgvPaychecks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvPaychecks.Rows[e.RowIndex];
            if (row.Cells["id"].Value == null) return;

            selectedPaycheckId = Convert.ToInt32(row.Cells["id"].Value);
            string status = row.Cells["status"].Value?.ToString() ?? "";
            bool pending = status == "Pending";
            bool reviewed = row.Cells["reviewed_by"].Value != DBNull.Value;
            btnReview.Enabled = pending && !reviewed;
            btnMarkPaid.Enabled = pending && reviewed;
            btnVoid.Enabled = pending;
            btnAudit.Enabled = true;
            bool hasActiveCorrection = Convert.ToBoolean(row.Cells["has_active_correction"].Value);
            btnCorrection.Enabled = (status == "Paid" || status == "Voided") && !hasActiveCorrection;
        }




        private void btnReview_Click(object sender, EventArgs e)
        {
            if (selectedPaycheckId == null) return;
            try
            {
                int rows = PayrollHelper.ReviewPaycheck(selectedPaycheckId.Value);
                MessageBox.Show(rows == 0 ? "This paycheck is no longer awaiting review." : "Paycheck review recorded.",
                    "Payroll review", MessageBoxButtons.OK, rows == 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
                LoadPaychecks();
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("Could not review paycheck: " + (ex.InnerException?.Message ?? ex.Message),
                    "Payroll error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMarkPaid_Click(object sender, EventArgs e)
        {
            if (selectedPaycheckId == null) return;

            if (MessageBox.Show("Mark this paycheck as Paid?",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                int rows = PayrollHelper.MarkAsPaid(selectedPaycheckId.Value);
                if (rows == 0)
                    MessageBox.Show("Paycheck already paid.", "Not updated", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Marked as Paid.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadPaychecks();
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("Update failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void btnVoid_Click(object sender, EventArgs e)
        {
            if (selectedPaycheckId == null) return;
            string reason = PromptForReason("Void pending paycheck", "Enter why this pending paycheck must be voided:");
            if (string.IsNullOrWhiteSpace(reason))
            {
                MessageBox.Show("A reason is required to void a paycheck.", "Reason required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                int rows = PayrollHelper.VoidPendingPaycheck(selectedPaycheckId.Value, reason);
                MessageBox.Show(rows == 0 ? "Only pending paychecks can be voided." : "Pending paycheck voided and recorded in the audit history.",
                    "Payroll correction", MessageBoxButtons.OK, rows == 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
                LoadPaychecks();
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("Could not void paycheck: " + (ex.InnerException?.Message ?? ex.Message),
                    "Payroll error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCorrection_Click(object sender, EventArgs e)
        {
            if (selectedPaycheckId == null) return;
            string reason = PromptForReason("Create linked correction", "Enter the reason for this linked adjustment or replacement:");
            if (string.IsNullOrWhiteSpace(reason))
            {
                MessageBox.Show("A reason is required for a linked correction.", "Reason required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                DataRow source = PayrollHelper.GetCorrectionSource(selectedPaycheckId.Value);
                if (Convert.ToString(source["status"]) != "Paid" && Convert.ToString(source["status"]) != "Voided")
                {
                    MessageBox.Show("Only paid or voided original paychecks can be corrected.", "Correction unavailable",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                using (var entryForm = new ManualPayrollEntryForm(selectedPaycheckId.Value, reason))
                {
                    if (entryForm.ShowDialog(this) == DialogResult.OK)
                        LoadPaychecks();
                }
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("Could not start paycheck correction: " + (ex.InnerException?.Message ?? ex.Message),
                    "Payroll error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAudit_Click(object sender, EventArgs e)
        {
            if (selectedPaycheckId == null) return;
            try
            {
                DataTable history = PayrollAuditDatabaseHelper.GetEvents(selectedPaycheckId.Value);
                using (var historyForm = new PayrollAuditHistoryForm(selectedPaycheckId.Value, history))
                    historyForm.ShowDialog(this);
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("Could not load payroll audit history: " + ex.Message,
                    "Payroll error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string PromptForReason(string title, string prompt)
        {
            using (var dialog = new PayrollReasonPromptForm(title, prompt))
                return dialog.ShowDialog() == DialogResult.OK ? dialog.Reason : "";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPaychecks();
        }



    }
}