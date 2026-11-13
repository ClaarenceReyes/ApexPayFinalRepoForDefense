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
            txtOtherAmount = new TextBox();

            btnApply = new Button();
            btnClose = new Button();

            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(20, 20);
            lblTitle.Text = "Manual Deductions";

            // Employee Info
            lblEmployeeLabel.AutoSize = true;
            lblEmployeeLabel.Location = new System.Drawing.Point(20, 70);
            lblEmployeeLabel.Text = "Employee:";

            lblEmployeeValue.AutoSize = true;
            lblEmployeeValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblEmployeeValue.Location = new System.Drawing.Point(100, 70);
            lblEmployeeValue.Text = "-";

            // SSS
            lblSSSLabel.AutoSize = true;
            lblSSSLabel.Location = new System.Drawing.Point(20, 110);
            lblSSSLabel.Text = "SSS Rate:";

            txtSSS.Location = new System.Drawing.Point(150, 110);
            txtSSS.Size = new System.Drawing.Size(100, 23);

            lblSSSPercent.AutoSize = true;
            lblSSSPercent.Location = new System.Drawing.Point(260, 113);
            lblSSSPercent.Text = "%";

            // PhilHealth
            lblPhilHealthLabel.AutoSize = true;
            lblPhilHealthLabel.Location = new System.Drawing.Point(20, 150);
            lblPhilHealthLabel.Text = "PhilHealth Rate:";

            txtPhilHealth.Location = new System.Drawing.Point(150, 150);
            txtPhilHealth.Size = new System.Drawing.Size(100, 23);

            lblPhilHealthPercent.AutoSize = true;
            lblPhilHealthPercent.Location = new System.Drawing.Point(260, 153);
            lblPhilHealthPercent.Text = "%";

            // Pag-IBIG
            lblPagIbigLabel.AutoSize = true;
            lblPagIbigLabel.Location = new System.Drawing.Point(20, 190);
            lblPagIbigLabel.Text = "Pag-IBIG Rate:";

            txtPagIbig.Location = new System.Drawing.Point(150, 190);
            txtPagIbig.Size = new System.Drawing.Size(100, 23);

            lblPagIbigPercent.AutoSize = true;
            lblPagIbigPercent.Location = new System.Drawing.Point(260, 193);
            lblPagIbigPercent.Text = "%";

            // Other Amount
            lblOtherLabel.AutoSize = true;
            lblOtherLabel.Location = new System.Drawing.Point(20, 230);
            lblOtherLabel.Text = "Other Deductions:";

            txtOtherAmount.Location = new System.Drawing.Point(150, 230);
            txtOtherAmount.PlaceholderText = "0.00";
            txtOtherAmount.Size = new System.Drawing.Size(100, 23);

            // btnApply
            btnApply.BackColor = System.Drawing.Color.Chartreuse;
            btnApply.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnApply.Location = new System.Drawing.Point(20, 280);
            btnApply.Size = new System.Drawing.Size(150, 40);
            btnApply.Text = "Apply Deductions";
            btnApply.UseVisualStyleBackColor = false;
            btnApply.Click += new System.EventHandler(this.btnApply_Click);

            // btnClose
            btnClose.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnClose.Location = new System.Drawing.Point(180, 280);
            btnClose.Size = new System.Drawing.Size(100, 40);
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // Form
            this.ClientSize = new System.Drawing.Size(320, 350);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Deductions";
            this.BackColor = System.Drawing.Color.White;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblEmployeeLabel);
            this.Controls.Add(lblEmployeeValue);
            this.Controls.Add(lblSSSLabel);
            this.Controls.Add(txtSSS);
            this.Controls.Add(lblSSSPercent);
            this.Controls.Add(lblPhilHealthLabel);
            this.Controls.Add(txtPhilHealth);
            this.Controls.Add(lblPhilHealthPercent);
            this.Controls.Add(lblPagIbigLabel);
            this.Controls.Add(txtPagIbig);
            this.Controls.Add(lblPagIbigPercent);
            this.Controls.Add(lblOtherLabel);
            this.Controls.Add(txtOtherAmount);
            this.Controls.Add(btnApply);
            this.Controls.Add(btnClose);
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
        public System.Windows.Forms.TextBox txtOtherAmount;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnClose;
    }
}