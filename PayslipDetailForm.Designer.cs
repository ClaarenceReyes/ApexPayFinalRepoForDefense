namespace ApexPay
{
    partial class PayslipDetailForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblPeriod = new Label();
            lblEmployee = new Label();

            lblEarningsHeader = new Label();
            lblBasic = new Label();
            lblAllowance = new Label();
            lblOT = new Label();
            lblGross = new Label();

            lblDeductionsHeader = new Label();
            lblSSS = new Label();
            lblPhilHealth = new Label();
            lblPagIbig = new Label();
            lblTax = new Label();
            lblManual = new Label();
            lblTotalDed = new Label();

            lblNetPay = new Label();
            btnClose = new Button();

            SuspendLayout();

            // Header
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(20, 20);
            lblTitle.Text = "ApexPay Payslip";

            lblPeriod.AutoSize = true;
            lblPeriod.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblPeriod.Location = new System.Drawing.Point(20, 60);
            lblPeriod.Text = "Pay Period: ";

            lblEmployee.AutoSize = true;
            lblEmployee.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblEmployee.Location = new System.Drawing.Point(20, 85);
            lblEmployee.Text = "Employee: ";

            // Earnings
            lblEarningsHeader.AutoSize = true;
            lblEarningsHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblEarningsHeader.Location = new System.Drawing.Point(20, 130);
            lblEarningsHeader.Text = "EARNINGS";

            lblBasic.AutoSize = true;
            lblBasic.Location = new System.Drawing.Point(20, 160);
            lblBasic.Text = "Basic Salary:";

            lblAllowance.AutoSize = true;
            lblAllowance.Location = new System.Drawing.Point(20, 185);
            lblAllowance.Text = "Allowance:";

            lblOT.AutoSize = true;
            lblOT.Location = new System.Drawing.Point(20, 210);
            lblOT.Text = "Overtime Pay:";

            lblGross.AutoSize = true;
            lblGross.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblGross.Location = new System.Drawing.Point(20, 240);
            lblGross.Text = "Gross Salary:";

            // Deductions
            lblDeductionsHeader.AutoSize = true;
            lblDeductionsHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblDeductionsHeader.Location = new System.Drawing.Point(280, 130);
            lblDeductionsHeader.Text = "DEDUCTIONS";

            lblSSS.AutoSize = true;
            lblSSS.Location = new System.Drawing.Point(280, 160);
            lblSSS.Text = "SSS:";

            lblPhilHealth.AutoSize = true;
            lblPhilHealth.Location = new System.Drawing.Point(280, 185);
            lblPhilHealth.Text = "PhilHealth:";

            lblPagIbig.AutoSize = true;
            lblPagIbig.Location = new System.Drawing.Point(280, 210);
            lblPagIbig.Text = "Pag-IBIG:";

            lblTax.AutoSize = true;
            lblTax.Location = new System.Drawing.Point(280, 235);
            lblTax.Text = "Withholding Tax:";

            lblManual.AutoSize = true;
            lblManual.Location = new System.Drawing.Point(280, 260);
            lblManual.Text = "Other Deductions:";

            lblTotalDed.AutoSize = true;
            lblTotalDed.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblTotalDed.Location = new System.Drawing.Point(280, 290);
            lblTotalDed.Text = "Total Deductions:";

            // Net Pay
            lblNetPay.AutoSize = true;
            lblNetPay.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblNetPay.ForeColor = System.Drawing.Color.Green;
            lblNetPay.Location = new System.Drawing.Point(20, 350);
            lblNetPay.Text = "NET PAY: ";

            // Close
            btnClose.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnClose.Location = new System.Drawing.Point(20, 400);
            btnClose.Size = new System.Drawing.Size(150, 40);
            btnClose.Text = "Close";
            btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // Form
            this.ClientSize = new System.Drawing.Size(520, 460);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Payslip Receipt";
            this.BackColor = System.Drawing.Color.White;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblPeriod);
            this.Controls.Add(lblEmployee);
            this.Controls.Add(lblEarningsHeader);
            this.Controls.Add(lblBasic);
            this.Controls.Add(lblAllowance);
            this.Controls.Add(lblOT);
            this.Controls.Add(lblGross);
            this.Controls.Add(lblDeductionsHeader);
            this.Controls.Add(lblSSS);
            this.Controls.Add(lblPhilHealth);
            this.Controls.Add(lblPagIbig);
            this.Controls.Add(lblTax);
            this.Controls.Add(lblManual);
            this.Controls.Add(lblTotalDed);
            this.Controls.Add(lblNetPay);
            this.Controls.Add(btnClose);
        }

        private Label lblTitle;
        private Label lblPeriod;
        private Label lblEmployee;
        private Label lblEarningsHeader;
        private Label lblBasic;
        private Label lblAllowance;
        private Label lblOT;
        private Label lblGross;
        private Label lblDeductionsHeader;
        private Label lblSSS;
        private Label lblPhilHealth;
        private Label lblPagIbig;
        private Label lblTax;
        private Label lblManual;
        private Label lblTotalDed;
        private Label lblNetPay;
        private Button btnClose;
    }
}