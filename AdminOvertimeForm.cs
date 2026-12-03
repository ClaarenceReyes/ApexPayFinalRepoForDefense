using System;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class AdminOvertimeForm : Form
    {
        private int? selectedOtId = null;

        public AdminOvertimeForm()
        {
            InitializeComponent();
        }

        private void AdminOvertimeForm_Load(object sender, EventArgs e)
        {
            if (Session.Role != "Admin")
            {
                MessageBox.Show("Access denied.");
                Close();
                return;
            }
            LoadAllOvertime();
        }

        private void LoadAllOvertime()
        {
            try
            {
                dgvOvertime.DataSource = OvertimeDatabaseHelper.GetAllOvertime();

                if (dgvOvertime.Columns["id"] != null) dgvOvertime.Columns["id"].Visible = false;
                if (dgvOvertime.Columns["employee_id"] != null) dgvOvertime.Columns["employee_id"].Visible = false;
                if (dgvOvertime.Columns["payroll_paycheck_id"] != null)
                    dgvOvertime.Columns["payroll_paycheck_id"].HeaderText = "Processed Paycheck ID";

                // Format the date nicely
                if (dgvOvertime.Columns["ot_date"] != null)
                    dgvOvertime.Columns["ot_date"].DefaultCellStyle.Format = "MMM dd, yyyy";

                selectedOtId = null;
                btnApprove.Enabled = false;
                btnReject.Enabled = false;
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvOvertime_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvOvertime.Rows[e.RowIndex];
            if (row.Cells["id"].Value == null) return;

            selectedOtId = Convert.ToInt32(row.Cells["id"].Value);
            string status = row.Cells["status"].Value?.ToString() ?? "";

            btnApprove.Enabled = (status == "Pending");
            btnReject.Enabled = (status == "Pending");
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            Review("Approved");
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            Review("Rejected");
        }

        private void Review(string newStatus)
        {
            if (selectedOtId == null) return;

            try
            {
                int rows = OvertimeDatabaseHelper.ReviewOvertime(selectedOtId.Value, newStatus);
                if (rows > 0)
                    MessageBox.Show("Overtime " + newStatus);

                LoadAllOvertime();
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show(
                    ex.InnerException?.Message ?? ex.Message,
                    "Overtime review failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnMyOvertime_Click(object sender, EventArgs e)
        {
            if (Session.EmployeeId <= 0)
            {
                MessageBox.Show(
                    "This administrator account is not linked to an employee record and cannot submit overtime requests.",
                    "Employee record required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using (var form = new EmployeeOvertimeForm())
                form.ShowDialog(this);

            LoadAllOvertime();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAllOvertime();
        }
    }
    }

