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
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(199, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ApexPay Payslip";
            // 
            // lblPeriod
            // 
            lblPeriod.AutoSize = true;
            lblPeriod.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPeriod.Location = new Point(20, 60);
            lblPeriod.Name = "lblPeriod";
            lblPeriod.Size = new Size(91, 19);
            lblPeriod.TabIndex = 1;
            lblPeriod.Text = "Pay Period: ";
            // 
            // lblEmployee
            // 
            lblEmployee.AutoSize = true;
            lblEmployee.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEmployee.Location = new Point(20, 85);
            lblEmployee.Name = "lblEmployee";
            lblEmployee.Size = new Size(83, 19);
            lblEmployee.TabIndex = 2;
            lblEmployee.Text = "Employee: ";
            // 
            // lblEarningsHeader
            // 
            lblEarningsHeader.AutoSize = true;
            lblEarningsHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEarningsHeader.Location = new Point(20, 130);
            lblEarningsHeader.Name = "lblEarningsHeader";
            lblEarningsHeader.Size = new Size(91, 21);
            lblEarningsHeader.TabIndex = 3;
            lblEarningsHeader.Text = "EARNINGS";
            // 
            // lblBasic
            // 
            lblBasic.AutoSize = true;
            lblBasic.Location = new Point(20, 160);
            lblBasic.Name = "lblBasic";
            lblBasic.Size = new Size(71, 15);
            lblBasic.TabIndex = 4;
            lblBasic.Text = "Basic Salary:";
            // 
            // lblAllowance
            // 
            lblAllowance.AutoSize = true;
            lblAllowance.Location = new Point(20, 185);
            lblAllowance.Name = "lblAllowance";
            lblAllowance.Size = new Size(65, 15);
            lblAllowance.TabIndex = 5;
            lblAllowance.Text = "Allowance:";
            // 
            // lblOT
            // 
            lblOT.AutoSize = true;
            lblOT.Location = new Point(20, 210);
            lblOT.Name = "lblOT";
            lblOT.Size = new Size(81, 15);
            lblOT.TabIndex = 6;
            lblOT.Text = "Overtime Pay:";
            // 
            // lblGross
            // 
            lblGross.AutoSize = true;
            lblGross.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGross.Location = new Point(20, 240);
            lblGross.Name = "lblGross";
            lblGross.Size = new Size(97, 19);
            lblGross.TabIndex = 7;
            lblGross.Text = "Gross Salary:";
            // 
            // lblDeductionsHeader
            // 
            lblDeductionsHeader.AutoSize = true;
            lblDeductionsHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDeductionsHeader.Location = new Point(280, 130);
            lblDeductionsHeader.Name = "lblDeductionsHeader";
            lblDeductionsHeader.Size = new Size(113, 21);
            lblDeductionsHeader.TabIndex = 8;
            lblDeductionsHeader.Text = "DEDUCTIONS";
            // 
            // lblSSS
            // 
            lblSSS.AutoSize = true;
            lblSSS.Location = new Point(280, 160);
            lblSSS.Name = "lblSSS";
            lblSSS.Size = new Size(28, 15);
            lblSSS.TabIndex = 9;
            lblSSS.Text = "SSS:";
            // 
            // lblPhilHealth
            // 
            lblPhilHealth.AutoSize = true;
            lblPhilHealth.Location = new Point(280, 185);
            lblPhilHealth.Name = "lblPhilHealth";
            lblPhilHealth.Size = new Size(65, 15);
            lblPhilHealth.TabIndex = 10;
            lblPhilHealth.Text = "PhilHealth:";
            // 
            // lblPagIbig
            // 
            lblPagIbig.AutoSize = true;
            lblPagIbig.Location = new Point(280, 210);
            lblPagIbig.Name = "lblPagIbig";
            lblPagIbig.Size = new Size(56, 15);
            lblPagIbig.TabIndex = 11;
            lblPagIbig.Text = "Pag-IBIG:";
            // 
            // lblTax
            // 
            lblTax.AutoSize = true;
            lblTax.Location = new Point(280, 235);
            lblTax.Name = "lblTax";
            lblTax.Size = new Size(96, 15);
            lblTax.TabIndex = 12;
            lblTax.Text = "Withholding Tax:";
            // 
            // lblManual
            // 
            lblManual.AutoSize = true;
            lblManual.Location = new Point(280, 260);
            lblManual.Name = "lblManual";
            lblManual.Size = new Size(103, 15);
            lblManual.TabIndex = 13;
            lblManual.Text = "Other Deductions:";
            // 
            // lblTotalDed
            // 
            lblTotalDed.AutoSize = true;
            lblTotalDed.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalDed.Location = new Point(280, 290);
            lblTotalDed.Name = "lblTotalDed";
            lblTotalDed.Size = new Size(124, 19);
            lblTotalDed.TabIndex = 14;
            lblTotalDed.Text = "Total Deductions:";
            // 
            // lblNetPay
            // 
            lblNetPay.AutoSize = true;
            lblNetPay.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblNetPay.ForeColor = Color.Green;
            lblNetPay.Location = new Point(20, 350);
            lblNetPay.Name = "lblNetPay";
            lblNetPay.Size = new Size(112, 30);
            lblNetPay.TabIndex = 15;
            lblNetPay.Text = "NET PAY: ";
            // 
            // btnClose
            // 
            btnClose.Font = new Font("Segoe UI", 10F);
            btnClose.Location = new Point(20, 400);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(150, 40);
            btnClose.TabIndex = 16;
            btnClose.Text = "Close";
            btnClose.Click += btnClose_Click;
            // 
            // PayslipDetailForm
            // 
            BackColor = SystemColors.Info;
            ClientSize = new Size(520, 460);
            Controls.Add(lblTitle);
            Controls.Add(lblPeriod);
            Controls.Add(lblEmployee);
            Controls.Add(lblEarningsHeader);
            Controls.Add(lblBasic);
            Controls.Add(lblAllowance);
            Controls.Add(lblOT);
            Controls.Add(lblGross);
            Controls.Add(lblDeductionsHeader);
            Controls.Add(lblSSS);
            Controls.Add(lblPhilHealth);
            Controls.Add(lblPagIbig);
            Controls.Add(lblTax);
            Controls.Add(lblManual);
            Controls.Add(lblTotalDed);
            Controls.Add(lblNetPay);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PayslipDetailForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Payslip Receipt";
            ResumeLayout(false);
            PerformLayout();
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