using System;
using System.Data;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class OvertimeForm : Form
    {
        public OvertimeForm()
        {
            InitializeComponent();
        }

        private void OvertimeForm_Load(object sender, EventArgs e)
        {
            if (Session.Role != "Admin")
            {
                MessageBox.Show("Access denied. Admins only.", "Access denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            LoadEmployeeCombo();
            LoadOvertimeRecords();
        }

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

        private void LoadOvertimeRecords()
        {
            try
            {
                dgvOvertime.DataSource = OvertimeDatabaseHelper.GetAllOvertime();

                if (dgvOvertime.Columns["id"] != null)
                    dgvOvertime.Columns["id"].Visible = false;

                if (dgvOvertime.Columns["employee_id"] != null)
                    dgvOvertime.Columns["employee_id"].Visible = false;

                // Format the status column to look clean
                if (dgvOvertime.Columns["status"] != null)
                {
                    dgvOvertime.Columns["status"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbEmployee.SelectedValue == null)
            {
                MessageBox.Show("Select an employee.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtHours.Text.Trim(), out decimal hours) || hours <= 0)
            {
                MessageBox.Show("Enter valid OT hours (e.g. 1.5).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string reason = txtReason.Text.Trim();
            if (string.IsNullOrWhiteSpace(reason))
            {
                MessageBox.Show("Enter a reason or task for the overtime.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int empId = Convert.ToInt32(cmbEmployee.SelectedValue);
                OvertimeDatabaseHelper.AddOvertime(empId, dtpDate.Value, hours, reason);

                MessageBox.Show("Overtime logged successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtHours.Clear();
                txtReason.Clear();
                LoadOvertimeRecords();
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOvertimeRecords();
        }
    }
}