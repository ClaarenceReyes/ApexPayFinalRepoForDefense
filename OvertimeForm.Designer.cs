namespace ApexPay
{
    partial class OvertimeForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblEmployee = new Label();
            cmbEmployee = new ComboBox();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lblHours = new Label();
            txtHours = new TextBox();
            lblReason = new Label();
            txtReason = new TextBox();
            btnAdd = new Button();
            dgvOvertime = new DataGridView();
            btnRefresh = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvOvertime).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(278, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Overtime Management";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.Gray;
            lblSubtitle.Location = new Point(24, 55);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(253, 19);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Log and track employee overtime hours";
            // 
            // lblEmployee
            // 
            lblEmployee.AutoSize = true;
            lblEmployee.Location = new Point(24, 100);
            lblEmployee.Name = "lblEmployee";
            lblEmployee.Size = new Size(59, 15);
            lblEmployee.TabIndex = 2;
            lblEmployee.Text = "Employee";
            // 
            // cmbEmployee
            // 
            cmbEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEmployee.Location = new Point(24, 120);
            cmbEmployee.Name = "cmbEmployee";
            cmbEmployee.Size = new Size(250, 23);
            cmbEmployee.TabIndex = 3;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(300, 100);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(49, 15);
            lblDate.TabIndex = 4;
            lblDate.Text = "OT Date";
            // 
            // dtpDate
            // 
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(300, 120);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(150, 23);
            dtpDate.TabIndex = 5;
            // 
            // lblHours
            // 
            lblHours.AutoSize = true;
            lblHours.Location = new Point(470, 100);
            lblHours.Name = "lblHours";
            lblHours.Size = new Size(39, 15);
            lblHours.TabIndex = 6;
            lblHours.Text = "Hours";
            // 
            // txtHours
            // 
            txtHours.Location = new Point(470, 120);
            txtHours.Name = "txtHours";
            txtHours.PlaceholderText = "e.g. 2.5";
            txtHours.Size = new Size(100, 23);
            txtHours.TabIndex = 7;
            // 
            // lblReason
            // 
            lblReason.AutoSize = true;
            lblReason.Location = new Point(600, 100);
            lblReason.Name = "lblReason";
            lblReason.Size = new Size(79, 15);
            lblReason.TabIndex = 8;
            lblReason.Text = "Reason / Task";
            // 
            // txtReason
            // 
            txtReason.Location = new Point(600, 120);
            txtReason.Name = "txtReason";
            txtReason.Size = new Size(250, 23);
            txtReason.TabIndex = 9;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Chartreuse;
            btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdd.Location = new Point(880, 115);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(150, 32);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Log Overtime";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // dgvOvertime
            // 
            dgvOvertime.AllowUserToAddRows = false;
            dgvOvertime.AllowUserToDeleteRows = false;
            dgvOvertime.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOvertime.BackgroundColor = Color.White;
            dgvOvertime.BorderStyle = BorderStyle.None;
            dgvOvertime.Location = new Point(24, 170);
            dgvOvertime.Name = "dgvOvertime";
            dgvOvertime.ReadOnly = true;
            dgvOvertime.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOvertime.Size = new Size(1150, 450);
            dgvOvertime.TabIndex = 11;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(24, 640);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(150, 40);
            btnRefresh.TabIndex = 12;
            btnRefresh.Text = "Refresh List";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Chartreuse;
            button1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button1.Location = new Point(880, 640);
            button1.Name = "button1";
            button1.Size = new Size(150, 32);
            button1.TabIndex = 13;
            button1.Text = "Approve";
            button1.UseVisualStyleBackColor = false;
            // 
            // OvertimeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1200, 700);
            Controls.Add(button1);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(lblEmployee);
            Controls.Add(cmbEmployee);
            Controls.Add(lblDate);
            Controls.Add(dtpDate);
            Controls.Add(lblHours);
            Controls.Add(txtHours);
            Controls.Add(lblReason);
            Controls.Add(txtReason);
            Controls.Add(btnAdd);
            Controls.Add(dgvOvertime);
            Controls.Add(btnRefresh);
            Name = "OvertimeForm";
            Text = "Overtime Management";
            Load += OvertimeForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOvertime).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblEmployee;
        private System.Windows.Forms.ComboBox cmbEmployee;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblHours;
        private System.Windows.Forms.TextBox txtHours;
        private System.Windows.Forms.Label lblReason;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DataGridView dgvOvertime;
        private System.Windows.Forms.Button btnRefresh;
        private Button button1;
    }
}