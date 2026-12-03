using System;
using System.Data;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class EmployeeOvertimeForm : Form
    {
        public EmployeeOvertimeForm()
        {
            InitializeComponent();
        }

        private void EmployeeOvertimeForm_Load(object sender, EventArgs e)
        {
            if (Session.Role != "Employee" && Session.Role != "Admin")
            {
                MessageBox.Show("Access denied.");
                Close();
                return;
            }

            if (Session.EmployeeId <= 0)
            {
                MessageBox.Show(
                    "This administrator account is not linked to an employee record and cannot submit overtime requests.",
                    "Employee record required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                Close();
                return;
            }

            if (dtpDate.Value.Date > DateTime.Today)
                dtpDate.Value = DateTime.Today;

            dtpDate.MaxDate = DateTime.Today;
            LoadMyOvertime();
        }

        private void LoadMyOvertime()
        {
            try
            {
                dgvMyOvertime.DataSource = OvertimeDatabaseHelper.GetOvertimeByEmployee(Session.EmployeeId);
                if (dgvMyOvertime.Columns["id"] != null) dgvMyOvertime.Columns["id"].Visible = false;
                if (dgvMyOvertime.Columns["payroll_paycheck_id"] != null)
                    dgvMyOvertime.Columns["payroll_paycheck_id"].HeaderText = "Processed Paycheck ID";
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnFileOT_Click(object sender, EventArgs e)
        {
            if (dtpDate.Value.Date > DateTime.Today)
            {
                MessageBox.Show(
                    "Overtime date cannot be in the future.",
                    "Invalid date",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtHours.Text.Trim(), out decimal hours) || hours <= 0)
            {
                MessageBox.Show(
                    "Enter valid overtime hours greater than zero.",
                    "Invalid hours",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string reason = txtReason.Text.Trim();
            if (string.IsNullOrWhiteSpace(reason))
            {
                MessageBox.Show(
                    "Enter a reason for the overtime.",
                    "Missing reason",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                OvertimeDatabaseHelper.AddOvertime(
                    Session.EmployeeId,
                    dtpDate.Value.Date,
                    hours,
                    reason);

                MessageBox.Show(
                    "Overtime request submitted for approval.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtHours.Clear();
                txtReason.Clear();
                LoadMyOvertime();
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show(
                    ex.InnerException?.Message ?? ex.Message,
                    "Overtime submission failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}