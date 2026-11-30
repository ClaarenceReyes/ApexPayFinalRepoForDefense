using System;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class DeductionForm : Form
    {
        public DeductionForm()
        {
            InitializeComponent();
        }

        public void LoadData(
            string employeeName,
            string sss,
            string philhealth,
            string pagibig,
            string other)
        {
            lblEmployeeValue.Text = employeeName;
            txtSSS.Text = sss;
            txtPhilHealth.Text = philhealth;
            txtPagIbig.Text = pagibig;
            txtOtherAmount.Text = other;
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtSSS.Text.Trim(), out decimal sss) ||
                !decimal.TryParse(txtPhilHealth.Text.Trim(), out decimal philHealth) ||
                !decimal.TryParse(txtPagIbig.Text.Trim(), out decimal pagIbig) ||
                !decimal.TryParse(txtOtherAmount.Text.Trim(), out decimal otherAmount))
            {
                MessageBox.Show(
                    "Please enter valid numbers for all fields.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (sss < 0 || philHealth < 0 || pagIbig < 0 || otherAmount < 0)
            {
                MessageBox.Show(
                    "Rates and other deductions cannot be negative.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (sss > 100 || philHealth > 100 || pagIbig > 100 ||
                sss + philHealth + pagIbig > 100)
            {
                MessageBox.Show(
                    "Each rate must be at most 100%, and the combined rates cannot exceed 100%.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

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