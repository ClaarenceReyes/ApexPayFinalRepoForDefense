using System;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class DeductionForm : Form
    {
        public decimal ManualDeductionPercent { get; private set; }

        public DeductionForm()
        {
            InitializeComponent();
        }

        public void LoadData(string employeeName, decimal monthlyBasicSalary, string manualDeductionPercent)
        {
            lblEmployeeValue.Text = employeeName;
            txtSSS.Text = PayrollHelper.ComputeSSS(monthlyBasicSalary).ToString("N2");
            txtPhilHealth.Text = PayrollHelper.ComputePhilHealth(monthlyBasicSalary).ToString("N2");
            txtPagIbig.Text = PayrollHelper.ComputePagIBIG(monthlyBasicSalary).ToString("N2");
            txtManualDeductionPercent.Text = manualDeductionPercent;
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtManualDeductionPercent.Text.Trim(), out decimal percentage))
            {
                MessageBox.Show(
                    "Enter a valid percentage for the manual deduction.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (percentage < 0 || percentage > 100)
            {
                MessageBox.Show(
                    "The manual deduction rate must be between 0% and 100%.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            ManualDeductionPercent = percentage;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}