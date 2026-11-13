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
            LoadEmployeeCombo();
            LoadPaychecks();
        }


        // Load employees into the combo box with formatted display
        private void LoadEmployeeCombo()
        {
            try
            {
                DataTable dt = DatabaseAccessHelper.GetEmployees();

                // Add a custom column to hold the formatted display text
                dt.Columns.Add("DisplayName", typeof(string));

                // Loop through the rows to format the ID and Name
                foreach (DataRow row in dt.Rows)
                {
                    int id = Convert.ToInt32(row["id"]);
                    string name = row["name"].ToString();

                    // Format as EMP-001 - Juan Dela Cruz
                    row["DisplayName"] = $"EMP-{id:D3} - {name}";
                }

                cmbEmployee.DataSource = dt;
                cmbEmployee.DisplayMember = "DisplayName"; // Show the new formatted string
                cmbEmployee.ValueMember = "id";            // Keep the ID as the actual value
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("Could not load employees: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        



        private void LoadPaychecks()
        {
            try
            {
                dgvPaychecks.DataSource = PayrollHelper.GetAllPaychecks();

                // Hide the internal Paycheck ID
                if (dgvPaychecks.Columns["id"] != null)
                    dgvPaychecks.Columns["id"].Visible = false;

                // Format the Employee ID column
                if (dgvPaychecks.Columns["employee_id"] != null)
                {
                    dgvPaychecks.Columns["employee_id"].HeaderText = "Employee ID";
                    dgvPaychecks.Columns["employee_id"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    // Attach formatting event (safe to add multiple times)
                    dgvPaychecks.CellFormatting -= DgvPaychecks_CellFormatting;
                    dgvPaychecks.CellFormatting += DgvPaychecks_CellFormatting;
                }

                selectedPaycheckId = null;
                btnMarkPaid.Enabled = false;
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("Could not load paychecks: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        // Helper method for formatting the ID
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
            if (cmbEmployee.SelectedValue == null)
            {
                MessageBox.Show("Select an employee.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string period = txtPeriod.Text.Trim();
            if (string.IsNullOrWhiteSpace(period))
            {
                MessageBox.Show("Pay period is required (e.g. 'October 2026').",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal allowance = 0m;
            if (!string.IsNullOrWhiteSpace(txtAllowance.Text) &&
                !decimal.TryParse(txtAllowance.Text.Trim(), out allowance))
            {
                MessageBox.Show("Allowance must be a number.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (allowance < 0)
            {
                MessageBox.Show("Allowance cannot be negative.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal otHours = 0m;
            if (!string.IsNullOrWhiteSpace(txtOTHours.Text) &&
                !decimal.TryParse(txtOTHours.Text.Trim(), out otHours))
            {
                MessageBox.Show("OT hours must be a number.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (otHours < 0)
            {
                MessageBox.Show("OT hours cannot be negative.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int employeeId = Convert.ToInt32(cmbEmployee.SelectedValue);
            decimal basicSalary = GetEmployeeSalary(employeeId);

            if (basicSalary <= 0)
            {
                MessageBox.Show("This employee has no salary set. Update their salary first.",
                    "Cannot issue", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                PayrollHelper.CreatePaycheck(
                    employeeId, period, basicSalary, allowance, otHours, Session.EmployeeId);

                MessageBox.Show("Paycheck issued.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtPeriod.Clear();
                txtAllowance.Clear();
                txtOTHours.Clear();
                LoadPaychecks();
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("Issue failed: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private decimal GetEmployeeSalary(int employeeId)
        {
            DataTable dt = DatabaseAccessHelper.GetEmployees();
            foreach (DataRow row in dt.Rows)
            {
                if (Convert.ToInt32(row["id"]) == employeeId)
                    return Convert.ToDecimal(row["salary"]);
            }
            return 0m;
        }



        private void dgvPaychecks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvPaychecks.Rows[e.RowIndex];
            if (row.Cells["id"].Value == null) return;

            selectedPaycheckId = Convert.ToInt32(row.Cells["id"].Value);
            string status = row.Cells["status"].Value?.ToString() ?? "";
            btnMarkPaid.Enabled = status == "Pending";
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
                    MessageBox.Show("Paycheck already paid.", "Not updated",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Marked as Paid.", "Done",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadPaychecks();
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("Update failed: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPaychecks();
        }
    }
}
