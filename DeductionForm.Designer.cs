namespace ApexPay
{
    partial class DeductionForm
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
            lblEmployeeLabel = new Label();
            lblEmployeeValue = new Label();
            lblSSSLabel = new Label();
            txtSSS = new TextBox();
            lblSSSPercent = new Label();
            lblPhilHealthLabel = new Label();
            txtPhilHealth = new TextBox();
            lblPhilHealthPercent = new Label();
            lblPagIbigLabel = new Label();
            txtPagIbig = new TextBox();
            lblPagIbigPercent = new Label();
            lblOtherLabel = new Label();
            txtManualDeductionPercent = new TextBox();
            lblManualPercent = new Label();
            lblManualRateHint = new Label();
            btnApply = new Button();
            btnClose = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(213, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Payroll Deductions";
            // 
            // lblEmployeeLabel
            // 
            lblEmployeeLabel.AutoSize = true;
            lblEmployeeLabel.Location = new Point(20, 70);
            lblEmployeeLabel.Name = "lblEmployeeLabel";
            lblEmployeeLabel.Size = new Size(62, 15);
            lblEmployeeLabel.TabIndex = 1;
            lblEmployeeLabel.Text = "Employee:";
            // 
            // lblEmployeeValue
            // 
            lblEmployeeValue.AutoSize = true;
            lblEmployeeValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEmployeeValue.Location = new Point(100, 70);
            lblEmployeeValue.Name = "lblEmployeeValue";
            lblEmployeeValue.Size = new Size(15, 19);
            lblEmployeeValue.TabIndex = 2;
            lblEmployeeValue.Text = "-";
            // 
            // lblSSSLabel
            // 
            lblSSSLabel.AutoSize = true;
            lblSSSLabel.Location = new Point(20, 110);
            lblSSSLabel.Name = "lblSSSLabel";
            lblSSSLabel.Size = new Size(54, 15);
            lblSSSLabel.TabIndex = 3;
            lblSSSLabel.Text = "SSS contribution:";
            // 
            // txtSSS
            // 
            txtSSS.Location = new Point(150, 110);
            txtSSS.Name = "txtSSS";
            txtSSS.ReadOnly = true;
            txtSSS.Size = new Size(100, 23);
            txtSSS.TabIndex = 4;
            txtSSS.TabStop = false;
            // 
            // lblSSSPercent
            // 
            lblSSSPercent.AutoSize = true;
            lblSSSPercent.Visible = false;
            lblSSSPercent.Location = new Point(260, 113);
            lblSSSPercent.Name = "lblSSSPercent";
            lblSSSPercent.Size = new Size(17, 15);
            lblSSSPercent.TabIndex = 5;
            lblSSSPercent.Text = "%";
            // 
            // lblPhilHealthLabel
            // 
            lblPhilHealthLabel.AutoSize = true;
            lblPhilHealthLabel.Location = new Point(20, 150);
            lblPhilHealthLabel.Name = "lblPhilHealthLabel";
            lblPhilHealthLabel.Size = new Size(91, 15);
            lblPhilHealthLabel.TabIndex = 6;
            lblPhilHealthLabel.Text = "PhilHealth contribution:";
            // 
            // txtPhilHealth
            // 
            txtPhilHealth.Location = new Point(150, 150);
            txtPhilHealth.Name = "txtPhilHealth";
            txtPhilHealth.ReadOnly = true;
            txtPhilHealth.Size = new Size(100, 23);
            txtPhilHealth.TabIndex = 7;
            txtPhilHealth.TabStop = false;
            // 
            // lblPhilHealthPercent
            // 
            lblPhilHealthPercent.AutoSize = true;
            lblPhilHealthPercent.Visible = false;
            lblPhilHealthPercent.Location = new Point(260, 153);
            lblPhilHealthPercent.Name = "lblPhilHealthPercent";
            lblPhilHealthPercent.Size = new Size(17, 15);
            lblPhilHealthPercent.TabIndex = 8;
            lblPhilHealthPercent.Text = "%";
            // 
            // lblPagIbigLabel
            // 
            lblPagIbigLabel.AutoSize = true;
            lblPagIbigLabel.Location = new Point(20, 190);
            lblPagIbigLabel.Name = "lblPagIbigLabel";
            lblPagIbigLabel.Size = new Size(82, 15);
            lblPagIbigLabel.TabIndex = 9;
            lblPagIbigLabel.Text = "Pag-IBIG contribution:";
            // 
            // txtPagIbig
            // 
            txtPagIbig.Location = new Point(150, 190);
            txtPagIbig.Name = "txtPagIbig";
            txtPagIbig.ReadOnly = true;
            txtPagIbig.Size = new Size(100, 23);
            txtPagIbig.TabIndex = 10;
            txtPagIbig.TabStop = false;
            // 
            // lblPagIbigPercent
            // 
            lblPagIbigPercent.AutoSize = true;
            lblPagIbigPercent.Visible = false;
            lblPagIbigPercent.Location = new Point(260, 193);
            lblPagIbigPercent.Name = "lblPagIbigPercent";
            lblPagIbigPercent.Size = new Size(17, 15);
            lblPagIbigPercent.TabIndex = 11;
            lblPagIbigPercent.Text = "%";
            // 
            // lblOtherLabel
            // 
            lblOtherLabel.AutoSize = true;
            lblOtherLabel.Location = new Point(20, 230);
            lblOtherLabel.Name = "lblOtherLabel";
            lblOtherLabel.Size = new Size(103, 15);
            lblOtherLabel.TabIndex = 12;
            lblOtherLabel.Text = "Manual rate:";
            // 
            // txtManualDeductionPercent
            // 
            txtManualDeductionPercent.Location = new Point(150, 230);
            txtManualDeductionPercent.Name = "txtManualDeductionPercent";
            txtManualDeductionPercent.PlaceholderText = "0.00";
            txtManualDeductionPercent.Size = new Size(100, 23);
            txtManualDeductionPercent.TabIndex = 13;
            // 
            // lblManualPercent
            // 
            lblManualPercent.AutoSize = true;
            lblManualPercent.Location = new Point(260, 233);
            lblManualPercent.Name = "lblManualPercent";
            lblManualPercent.Size = new Size(17, 15);
            lblManualPercent.TabIndex = 16;
            lblManualPercent.Text = "%";
            // 
            // lblManualRateHint
            // 
            lblManualRateHint.AutoSize = true;
            lblManualRateHint.ForeColor = Color.DimGray;
            lblManualRateHint.Location = new Point(20, 258);
            lblManualRateHint.Name = "lblManualRateHint";
            lblManualRateHint.Size = new Size(145, 15);
            lblManualRateHint.TabIndex = 17;
            lblManualRateHint.Text = "Percentage of basic salary";
            // 
            // btnApply
            // 
            btnApply.BackColor = Color.Chartreuse;
            btnApply.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnApply.Location = new Point(20, 295);
            btnApply.Name = "btnApply";
            btnApply.Size = new Size(150, 40);
            btnApply.TabIndex = 14;
            btnApply.Text = "Apply Deductions";
            btnApply.UseVisualStyleBackColor = false;
            btnApply.Click += btnApply_Click;
            // 
            // btnClose
            // 
            btnClose.Font = new Font("Segoe UI", 10F);
            btnClose.Location = new Point(180, 295);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(100, 40);
            btnClose.TabIndex = 15;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // DeductionForm
            // 
            BackColor = SystemColors.Info;
            ClientSize = new Size(320, 355);
            Controls.Add(lblTitle);
            Controls.Add(lblEmployeeLabel);
            Controls.Add(lblEmployeeValue);
            Controls.Add(lblSSSLabel);
            Controls.Add(txtSSS);
            Controls.Add(lblSSSPercent);
            Controls.Add(lblPhilHealthLabel);
            Controls.Add(txtPhilHealth);
            Controls.Add(lblPhilHealthPercent);
            Controls.Add(lblPagIbigLabel);
            Controls.Add(txtPagIbig);
            Controls.Add(lblPagIbigPercent);
            Controls.Add(lblOtherLabel);
            Controls.Add(txtManualDeductionPercent);
            Controls.Add(lblManualPercent);
            Controls.Add(lblManualRateHint);
            Controls.Add(btnApply);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DeductionForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Deductions";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblEmployeeLabel;
        private System.Windows.Forms.Label lblEmployeeValue;
        private System.Windows.Forms.Label lblSSSLabel;
        public System.Windows.Forms.TextBox txtSSS;
        private System.Windows.Forms.Label lblSSSPercent;
        private System.Windows.Forms.Label lblPhilHealthLabel;
        public System.Windows.Forms.TextBox txtPhilHealth;
        private System.Windows.Forms.Label lblPhilHealthPercent;
        private System.Windows.Forms.Label lblPagIbigLabel;
        public System.Windows.Forms.TextBox txtPagIbig;
        private System.Windows.Forms.Label lblPagIbigPercent;
        private System.Windows.Forms.Label lblOtherLabel;
        public System.Windows.Forms.TextBox txtManualDeductionPercent;
        private System.Windows.Forms.Label lblManualPercent;
        private System.Windows.Forms.Label lblManualRateHint;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnClose;
    }
}