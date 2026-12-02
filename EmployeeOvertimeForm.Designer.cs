namespace ApexPay
{
    partial class EmployeeOvertimeForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lblHours = new Label();
            txtHours = new TextBox();
            lblReason = new Label();
            txtReason = new TextBox();
            btnFileOT = new Button();
            dgvMyOvertime = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvMyOvertime).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(163, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "My Overtime";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.Gray;
            lblSubtitle.Location = new Point(24, 55);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(236, 19);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "File your overtime hours for approval";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(24, 100);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(31, 15);
            lblDate.TabIndex = 2;
            lblDate.Text = "Date";
            // 
            // dtpDate
            // 
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(24, 120);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(150, 23);
            dtpDate.TabIndex = 3;
            // 
            // lblHours
            // 
            lblHours.AutoSize = true;
            lblHours.Location = new Point(200, 100);
            lblHours.Name = "lblHours";
            lblHours.Size = new Size(39, 15);
            lblHours.TabIndex = 4;
            lblHours.Text = "Hours";
            // 
            // txtHours
            // 
            txtHours.Location = new Point(200, 120);
            txtHours.Name = "txtHours";
            txtHours.PlaceholderText = "e.g. 2.5";
            txtHours.Size = new Size(100, 23);
            txtHours.TabIndex = 5;
            // 
            // lblReason
            // 
            lblReason.AutoSize = true;
            lblReason.Location = new Point(330, 100);
            lblReason.Name = "lblReason";
            lblReason.Size = new Size(79, 15);
            lblReason.TabIndex = 6;
            lblReason.Text = "Reason / Task";
            // 
            // txtReason
            // 
            txtReason.Location = new Point(330, 120);
            txtReason.Name = "txtReason";
            txtReason.Size = new Size(250, 23);
            txtReason.TabIndex = 7;
            // 
            // btnFileOT
            // 
            btnFileOT.BackColor = Color.Chartreuse;
            btnFileOT.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnFileOT.Location = new Point(600, 115);
            btnFileOT.Name = "btnFileOT";
            btnFileOT.Size = new Size(150, 32);
            btnFileOT.TabIndex = 8;
            btnFileOT.Text = "File Overtime";
            btnFileOT.UseVisualStyleBackColor = false;
            btnFileOT.Click += btnFileOT_Click;
            // 
            // dgvMyOvertime
            // 
            dgvMyOvertime.AllowUserToAddRows = false;
            dgvMyOvertime.AllowUserToDeleteRows = false;
            dgvMyOvertime.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMyOvertime.BackgroundColor = Color.White;
            dgvMyOvertime.BorderStyle = BorderStyle.None;
            dgvMyOvertime.Location = new Point(24, 170);
            dgvMyOvertime.Name = "dgvMyOvertime";
            dgvMyOvertime.ReadOnly = true;
            dgvMyOvertime.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMyOvertime.Size = new Size(1000, 450);
            dgvMyOvertime.TabIndex = 9;
            // 
            // EmployeeOvertimeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1100, 650);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(lblDate);
            Controls.Add(dtpDate);
            Controls.Add(lblHours);
            Controls.Add(txtHours);
            Controls.Add(lblReason);
            Controls.Add(txtReason);
            Controls.Add(btnFileOT);
            Controls.Add(dgvMyOvertime);
            Name = "EmployeeOvertimeForm";
            Text = "My Overtime";
            Load += EmployeeOvertimeForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMyOvertime).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblHours;
        private System.Windows.Forms.TextBox txtHours;
        private System.Windows.Forms.Label lblReason;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.Button btnFileOT;
        private System.Windows.Forms.DataGridView dgvMyOvertime;
    }
}