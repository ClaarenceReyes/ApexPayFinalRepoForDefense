using System;
using System.Data;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class PayrollForm : Form
    {
        private int? selectedPaycheckId = null;

        // Tracking variables for the popup deductions
        private decimal sssPercent = 5.00m;
        private decimal philHealthPercent = 2.50m;
        private decimal pagibigPercent = 2.00m;
        private decimal manualDeductionAmount = 0m;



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
                dt.Columns.Add("DisplayName", typeof(string));

                foreach (DataRow row in dt.Rows)
                {
                    int id = Convert.ToInt32(row["id"]);
                    string name = row["name"].ToString();
                    row["DisplayName"] = $"EMP-{id:D3} - {name}";
                }

                cmbEmployee.DataSource = dt;
                cmbEmployee.DisplayMember = "DisplayName";
                cmbEmployee.ValueMember = "id";
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("Could not load employees: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void LoadPaychecks()
        {
            try
            {
                dgvPaychecks.DataSource = PayrollHelper.GetAllPaychecks();

                if (dgvPaychecks.Columns["id"] != null)
                    dgvPaychecks.Columns["id"].Visible = false;

                if (dgvPaychecks.Columns["employee_id"] != null)
                {
                    dgvPaychecks.Columns["employee_id"].HeaderText = "Employee ID";
                    dgvPaychecks.Columns["employee_id"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dgvPaychecks.CellFormatting -= DgvPaychecks_CellFormatting;
                    dgvPaychecks.CellFormatting += DgvPaychecks_CellFormatting;
                }

                selectedPaycheckId = null;
                btnMarkPaid.Enabled = false;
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
            if (cmbEmployee.SelectedValue == null)
            {
                MessageBox.Show("Select an employee.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string period = dtpPeriod.Value.ToString("MMMM yyyy");

            decimal allowance = 0m;
            if (!string.IsNullOrWhiteSpace(txtAllowance.Text) && !decimal.TryParse(txtAllowance.Text.Trim(), out allowance))
            {
                MessageBox.Show("Allowance must be a number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (allowance < 0)
            {
                MessageBox.Show("Allowance cannot be negative.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int employeeId = Convert.ToInt32(cmbEmployee.SelectedValue);
            decimal basicSalary = GetEmployeeSalary(employeeId);

            if (basicSalary <= 0)
            {
                MessageBox.Show("This employee has no salary set. Update their salary first.", "Cannot issue", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Automatically fetch pending OT hours
            decimal otHours = OvertimeDatabaseHelper.GetPendingOvertimeHours(employeeId);

            if (otHours > 0)
            {
                DialogResult result = MessageBox.Show(
                    $"This employee has {otHours} pending OT hours. Include it in this paycheck?",
                    "Overtime Found", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    otHours = 0; // Admin chose not to include it yet
                }
            }

            try
            {
                // Passes the percentages and manual deduction amount from the popup
                PayrollHelper.CreatePaycheck(
                    employeeId, period, basicSalary, allowance, otHours, manualDeductionAmount,
                    sssPercent, philHealthPercent, pagibigPercent,
                    Session.EmployeeId);

                if (otHours > 0)
                {
                    OvertimeDatabaseHelper.MarkOvertimeAsProcessed(employeeId);
                }

                MessageBox.Show("Paycheck issued.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dtpPeriod.Value = DateTime.Today;
                txtAllowance.Clear();

                // Reset the manual deduction back to 0 for the next employee
                manualDeductionAmount = 0m;
                LoadPaychecks();
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("Issue failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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




        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPaychecks();
        }



        private void deductionBtn_Click(object sender, EventArgs e)
        {
            if (cmbEmployee.SelectedItem == null)
            {
                MessageBox.Show("Select an employee first to set their deductions.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView selectedRow = (DataRowView)cmbEmployee.SelectedItem;
            string empName = selectedRow["DisplayName"].ToString();

            using (var detailForm = new DeductionForm())
            {
                detailForm.LoadData(empName, sssPercent.ToString("0.00"), philHealthPercent.ToString("0.00"), pagibigPercent.ToString("0.00"), manualDeductionAmount.ToString("0.00"));

                if (detailForm.ShowDialog() == DialogResult.OK)
                {
                    sssPercent = decimal.Parse(detailForm.txtSSS.Text);
                    philHealthPercent = decimal.Parse(detailForm.txtPhilHealth.Text);
                    pagibigPercent = decimal.Parse(detailForm.txtPagIbig.Text);

                    manualDeductionAmount = decimal.Parse(detailForm.txtOtherAmount.Text);

                    MessageBox.Show("Deduction percentages and amounts updated for this run.", "Applied", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}