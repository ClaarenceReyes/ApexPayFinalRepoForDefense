using System;
using System.Data;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class PayslipDetailForm : Form
    {
        public PayslipDetailForm()
        {
            InitializeComponent();
        }

        public void LoadData(DataRow row)
        {
            // Header Info
            lblPeriod.Text = "Pay Period: " + row["pay_period"].ToString();
            lblEmployee.Text = "Employee: " + row["employee_name"].ToString();

            // Helper to format money
            string FormatMoney(object value) => Convert.ToDecimal(value).ToString("₱#,##0.00");

            // Earnings
            lblBasic.Text = "Basic Salary: " + FormatMoney(row["basic_salary"]);
            lblAllowance.Text = "Allowance: " + FormatMoney(row["allowance"]);
            lblOT.Text = "Overtime Pay: " + FormatMoney(row["overtime_pay"]);
            lblGross.Text = "Gross Salary: " + FormatMoney(row["gross_salary"]);

            // Deductions
            lblSSS.Text = "SSS: " + FormatMoney(row["sss"]);
            lblPhilHealth.Text = "PhilHealth: " + FormatMoney(row["philhealth"]);
            lblPagIbig.Text = "Pag-IBIG: " + FormatMoney(row["pagibig"]);
            lblTax.Text = "Withholding Tax: " + FormatMoney(row["tax"]);
            lblManual.Text = "Other Deductions: " + FormatMoney(row["manual_deductions"]);
            lblTotalDed.Text = "Total Deductions: " + FormatMoney(row["total_deductions"]);

            // Net Pay
            lblNetPay.Text = "NET PAY: " + FormatMoney(row["net_pay"]);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}