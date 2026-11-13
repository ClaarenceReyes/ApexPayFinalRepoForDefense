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

        // Pass the selected employee's details to the form
        public void LoadData(string employeeName, string sss, string philhealth, string pagibig, string other)
        {
            lblEmployeeValue.Text = employeeName;
            txtSSS.Text = sss;
            txtPhilHealth.Text = philhealth;
            txtPagIbig.Text = pagibig;
            txtOtherAmount.Text = other;
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            // Validate that all inputs are valid numbers
            if (!decimal.TryParse(txtSSS.Text, out _) ||
                !decimal.TryParse(txtPhilHealth.Text, out _) ||
                !decimal.TryParse(txtPagIbig.Text, out _) ||
                !decimal.TryParse(txtOtherAmount.Text, out _))
            {
                MessageBox.Show("Please enter valid numbers for all fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tells the PayrollForm that the user clicked Apply
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // Tells the PayrollForm that the user cancelled
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
