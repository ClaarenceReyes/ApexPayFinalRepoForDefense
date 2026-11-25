namespace ApexPay
{
    partial class PayrollForm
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
            lblEmployee = new Label();
            cmbEmployee = new ComboBox();
            lblPeriod = new Label();
            dtpPeriod = new DateTimePicker();
            lblAllowance = new Label();
            txtAllowance = new TextBox();
            lblOTHours = new Label();
            txtOTHours = new TextBox();
            btnIssue = new Button();
            dgvPaychecks = new DataGridView();
            btnMarkPaid = new Button();
            btnRefresh = new Button();
            deductionBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPaychecks).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(251, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Payroll Management";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.Gray;
            lblSubtitle.Location = new Point(24, 55);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(305, 19);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Issue paychecks with automatic tax computation";
            // 
            // lblEmployee
            // 
            lblEmployee.AutoSize = true;
            lblEmployee.Location = new Point(24, 95);
            lblEmployee.Name = "lblEmployee";
            lblEmployee.Size = new Size(59, 15);
            lblEmployee.TabIndex = 2;
            lblEmployee.Text = "Employee";
            // 
            // cmbEmployee
            // 
            cmbEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEmployee.Location = new Point(24, 115);
            cmbEmployee.Name = "cmbEmployee";
            cmbEmployee.Size = new Size(250, 23);
            cmbEmployee.TabIndex = 3;
            // 
            // lblPeriod
            // 
            lblPeriod.AutoSize = true;
            lblPeriod.Location = new Point(290, 95);
            lblPeriod.Name = "lblPeriod";
            lblPeriod.Size = new Size(63, 15);
            lblPeriod.TabIndex = 4;
            lblPeriod.Text = "Pay Period";
            // 
            // dtpPeriod
            // 
            dtpPeriod.CustomFormat = "MMMM yyyy";
            dtpPeriod.Format = DateTimePickerFormat.Custom;
            dtpPeriod.Location = new Point(290, 115);
            dtpPeriod.Name = "dtpPeriod";
            dtpPeriod.ShowUpDown = true;
            dtpPeriod.Size = new Size(150, 23);
            dtpPeriod.TabIndex = 5;
            // 
            // lblAllowance
            // 
            lblAllowance.AutoSize = true;
            lblAllowance.Location = new Point(450, 95);
            lblAllowance.Name = "lblAllowance";
            lblAllowance.Size = new Size(62, 15);
            lblAllowance.TabIndex = 6;
            lblAllowance.Text = "Allowance";
            // 
            // txtAllowance
            // 
            txtAllowance.Location = new Point(450, 115);
            txtAllowance.Name = "txtAllowance";
            txtAllowance.PlaceholderText = "0.00";
            txtAllowance.Size = new Size(100, 23);
            txtAllowance.TabIndex = 7;
            // 
            // lblOTHours
            // 
            lblOTHours.AutoSize = true;
            lblOTHours.Location = new Point(560, 95);
            lblOTHours.Name = "lblOTHours";
            lblOTHours.Size = new Size(57, 15);
            lblOTHours.TabIndex = 8;
            lblOTHours.Text = "OT Hours";
            // 
            // txtOTHours
            // 
            txtOTHours.Location = new Point(560, 115);
            txtOTHours.Name = "txtOTHours";
            txtOTHours.PlaceholderText = "0";
            txtOTHours.Size = new Size(80, 23);
            txtOTHours.TabIndex = 9;
            // 
            // btnIssue
            // 
            btnIssue.BackColor = Color.Chartreuse;
            btnIssue.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnIssue.Location = new Point(660, 110);
            btnIssue.Name = "btnIssue";
            btnIssue.Size = new Size(150, 32);
            btnIssue.TabIndex = 10;
            btnIssue.Text = "Issue Paycheck";
            btnIssue.UseVisualStyleBackColor = false;
            btnIssue.Click += btnIssue_Click;
            // 
            // dgvPaychecks
            // 
            dgvPaychecks.AllowUserToAddRows = false;
            dgvPaychecks.AllowUserToDeleteRows = false;
            dgvPaychecks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPaychecks.BackgroundColor = SystemColors.Info;
            dgvPaychecks.BorderStyle = BorderStyle.None;
            dgvPaychecks.Location = new Point(24, 165);
            dgvPaychecks.Name = "dgvPaychecks";
            dgvPaychecks.ReadOnly = true;
            dgvPaychecks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPaychecks.Size = new Size(1350, 480);
            dgvPaychecks.TabIndex = 11;
            dgvPaychecks.CellClick += dgvPaychecks_CellClick;
            // 
            // btnMarkPaid
            // 
            btnMarkPaid.BackColor = Color.FromArgb(40, 167, 69);
            btnMarkPaid.Enabled = false;
            btnMarkPaid.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMarkPaid.ForeColor = Color.White;
            btnMarkPaid.Location = new Point(24, 655);
            btnMarkPaid.Name = "btnMarkPaid";
            btnMarkPaid.Size = new Size(180, 45);
            btnMarkPaid.TabIndex = 12;
            btnMarkPaid.Text = "Mark as Paid";
            btnMarkPaid.UseVisualStyleBackColor = false;
            btnMarkPaid.Click += btnMarkPaid_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(1199, 655);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(175, 45);
            btnRefresh.TabIndex = 13;
            btnRefresh.Text = "Refresh";
            btnRefresh.Click += btnRefresh_Click;
            // 
            // deductionBtn
            // 
            deductionBtn.BackColor = Color.Navy;
            deductionBtn.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            deductionBtn.ForeColor = Color.White;
            deductionBtn.Location = new Point(290, 655);
            deductionBtn.Name = "deductionBtn";
            deductionBtn.Size = new Size(180, 45);
            deductionBtn.TabIndex = 16;
            deductionBtn.Text = "Set Deductions";
            deductionBtn.UseVisualStyleBackColor = false;
            deductionBtn.Click += deductionBtn_Click;
            // 
            // PayrollForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1400, 720);
            Controls.Add(deductionBtn);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(lblEmployee);
            Controls.Add(cmbEmployee);
            Controls.Add(lblPeriod);
            Controls.Add(dtpPeriod);
            Controls.Add(lblAllowance);
            Controls.Add(txtAllowance);
            Controls.Add(lblOTHours);
            Controls.Add(txtOTHours);
            Controls.Add(btnIssue);
            Controls.Add(dgvPaychecks);
            Controls.Add(btnMarkPaid);
            Controls.Add(btnRefresh);
            Name = "PayrollForm";
            Text = "Payroll";
            Load += PayrollForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPaychecks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblEmployee;
        private System.Windows.Forms.ComboBox cmbEmployee;
        private System.Windows.Forms.Label lblPeriod;
        private System.Windows.Forms.DateTimePicker dtpPeriod;
        private System.Windows.Forms.Label lblAllowance;
        private System.Windows.Forms.TextBox txtAllowance;
        private System.Windows.Forms.Label lblOTHours;
        private System.Windows.Forms.TextBox txtOTHours;
        private System.Windows.Forms.Button btnIssue;
        private System.Windows.Forms.DataGridView dgvPaychecks;
        private System.Windows.Forms.Button btnMarkPaid;
        private System.Windows.Forms.Button btnRefresh;
        private Button deductionBtn;
    }
}