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
            if (Session.Role != "Employee")
            {
                MessageBox.Show("Access denied.");
                Close();
                return;
            }
            LoadMyOvertime();
        }

        private void LoadMyOvertime()
        {
            try
            {
                dgvMyOvertime.DataSource = OvertimeDatabaseHelper.GetOvertimeByEmployee(Session.EmployeeId);
                if (dgvMyOvertime.Columns["id"] != null) dgvMyOvertime.Columns["id"].Visible = false;
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnFileOT_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtHours.Text, out decimal hours) || hours <= 0)
            {
                MessageBox.Show("Enter valid hours."); return;
            }
            if (string.IsNullOrWhiteSpace(txtReason.Text))
            {
                MessageBox.Show("Enter a reason."); return;
            }

            try
            {
                OvertimeDatabaseHelper.AddOvertime(Session.EmployeeId, dtpDate.Value, hours, txtReason.Text.Trim());
                MessageBox.Show("Overtime request submitted for approval.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtHours.Clear();
                txtReason.Clear();
                LoadMyOvertime();
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}