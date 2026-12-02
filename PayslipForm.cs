using System;
using System.Data;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class PayslipForm : Form
    {
        public PayslipForm()
        {
            InitializeComponent();
        }

        private void PayslipForm_Load(object sender, EventArgs e)
        {
            LoadMyPayslips();
            dgvPayslips.CellDoubleClick += DgvPayslips_CellDoubleClick;
        }

        private void LoadMyPayslips()
        {
            try
            {
                dgvPayslips.DataSource = PayrollHelper.GetPaychecksByEmployee(Session.EmployeeId);

                // Hide the extra columns from the UI so the grid stays clean
                if (dgvPayslips.Columns["basic_salary"] != null) dgvPayslips.Columns["basic_salary"].Visible = false;
                if (dgvPayslips.Columns["allowance"] != null) dgvPayslips.Columns["allowance"].Visible = false;
                if (dgvPayslips.Columns["overtime_pay"] != null) dgvPayslips.Columns["overtime_pay"].Visible = false;
                if (dgvPayslips.Columns["sss"] != null) dgvPayslips.Columns["sss"].Visible = false;
                if (dgvPayslips.Columns["philhealth"] != null) dgvPayslips.Columns["philhealth"].Visible = false;
                if (dgvPayslips.Columns["pagibig"] != null) dgvPayslips.Columns["pagibig"].Visible = false;
                if (dgvPayslips.Columns["tax"] != null) dgvPayslips.Columns["tax"].Visible = false;
                if (dgvPayslips.Columns["manual_deductions"] != null) dgvPayslips.Columns["manual_deductions"].Visible = false;
                if (dgvPayslips.Columns["attendance_days"] != null) dgvPayslips.Columns["attendance_days"].Visible = false;
                if (dgvPayslips.Columns["missed_workdays"] != null) dgvPayslips.Columns["missed_workdays"].Visible = false;
                if (dgvPayslips.Columns["scheduled_workdays"] != null) dgvPayslips.Columns["scheduled_workdays"].Visible = false;
                if (dgvPayslips.Columns["complete_attendance_days"] != null) dgvPayslips.Columns["complete_attendance_days"].Visible = false;
                if (dgvPayslips.Columns["approved_leave_days"] != null) dgvPayslips.Columns["approved_leave_days"].Visible = false;
                if (dgvPayslips.Columns["absence_days"] != null) dgvPayslips.Columns["absence_days"].Visible = false;
                if (dgvPayslips.Columns["incomplete_punches"] != null) dgvPayslips.Columns["incomplete_punches"].Visible = false;
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("Could not load payslips: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvPayslips_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow gridRow = dgvPayslips.Rows[e.RowIndex];
            DataRowView rowView = gridRow.DataBoundItem as DataRowView;

            if (rowView == null) return;

            try
            {
                using (var detailForm = new PayslipDetailForm())
                {
                    detailForm.LoadData(rowView.Row);
                    detailForm.ShowDialog(this);
                }
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("Could not load payslip details: " + ex.Message,
                    "Payslip error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}