namespace ApexPay
{
    partial class PayslipForm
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
            lblSubtitle = new Label();
            dgvPayslips = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvPayslips).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 100);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(148, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "My Payslips";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.Gray;
            lblSubtitle.Location = new Point(24, 135);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(253, 19);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "View your salary history and deductions";
            // 
            // dgvPayslips
            // 
            dgvPayslips.AllowUserToAddRows = false;
            dgvPayslips.AllowUserToDeleteRows = false;
            dgvPayslips.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPayslips.BackgroundColor = SystemColors.Info;
            dgvPayslips.BorderStyle = BorderStyle.None;
            dgvPayslips.Location = new Point(24, 170);
            dgvPayslips.Name = "dgvPayslips";
            dgvPayslips.ReadOnly = true;
            dgvPayslips.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPayslips.Size = new Size(1482, 673);
            dgvPayslips.TabIndex = 2;
            // 
            // PayslipForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1529, 905);
            Controls.Add(dgvPayslips);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Name = "PayslipForm";
            Text = "Payslips";
            Load += PayslipForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPayslips).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.DataGridView dgvPayslips;
    }
}