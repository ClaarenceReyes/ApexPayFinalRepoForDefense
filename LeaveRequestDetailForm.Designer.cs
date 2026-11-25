namespace ApexPay
{
    partial class LeaveRequestDetailForm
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
            lblEmployeeLabel = new Label();
            lblEmployeeValue = new Label();
            lblTypeLabel = new Label();
            lblTypeValue = new Label();
            lblStartLabel = new Label();
            lblEndLabel = new Label();
            lblStatusLabel = new Label();
            lblStatusValue = new Label();
            lblReasonLabel = new Label();
            txtReasonValue = new TextBox();
            btnClose = new Button();
            dtpStart = new DateTimePicker();
            dtpEnd = new DateTimePicker();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(238, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Leave Request Details";
            // 
            // lblEmployeeLabel
            // 
            lblEmployeeLabel.AutoSize = true;
            lblEmployeeLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmployeeLabel.Location = new Point(20, 70);
            lblEmployeeLabel.Name = "lblEmployeeLabel";
            lblEmployeeLabel.Size = new Size(64, 15);
            lblEmployeeLabel.TabIndex = 1;
            lblEmployeeLabel.Text = "Employee:";
            // 
            // lblEmployeeValue
            // 
            lblEmployeeValue.AutoSize = true;
            lblEmployeeValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEmployeeValue.Location = new Point(150, 70);
            lblEmployeeValue.Name = "lblEmployeeValue";
            lblEmployeeValue.Size = new Size(15, 19);
            lblEmployeeValue.TabIndex = 2;
            lblEmployeeValue.Text = "-";
            // 
            // lblTypeLabel
            // 
            lblTypeLabel.AutoSize = true;
            lblTypeLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTypeLabel.Location = new Point(20, 100);
            lblTypeLabel.Name = "lblTypeLabel";
            lblTypeLabel.Size = new Size(72, 15);
            lblTypeLabel.TabIndex = 3;
            lblTypeLabel.Text = "Leave Type:";
            // 
            // lblTypeValue
            // 
            lblTypeValue.AutoSize = true;
            lblTypeValue.Font = new Font("Segoe UI", 10F);
            lblTypeValue.Location = new Point(150, 100);
            lblTypeValue.Name = "lblTypeValue";
            lblTypeValue.Size = new Size(15, 19);
            lblTypeValue.TabIndex = 4;
            lblTypeValue.Text = "-";
            // 
            // lblStartLabel
            // 
            lblStartLabel.AutoSize = true;
            lblStartLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStartLabel.Location = new Point(20, 130);
            lblStartLabel.Name = "lblStartLabel";
            lblStartLabel.Size = new Size(68, 15);
            lblStartLabel.TabIndex = 5;
            lblStartLabel.Text = "Start Date:";
            // 
            // lblEndLabel
            // 
            lblEndLabel.AutoSize = true;
            lblEndLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEndLabel.Location = new Point(20, 160);
            lblEndLabel.Name = "lblEndLabel";
            lblEndLabel.Size = new Size(60, 15);
            lblEndLabel.TabIndex = 7;
            lblEndLabel.Text = "End Date:";
            // 
            // lblStatusLabel
            // 
            lblStatusLabel.AutoSize = true;
            lblStatusLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatusLabel.Location = new Point(20, 190);
            lblStatusLabel.Name = "lblStatusLabel";
            lblStatusLabel.Size = new Size(45, 15);
            lblStatusLabel.TabIndex = 9;
            lblStatusLabel.Text = "Status:";
            // 
            // lblStatusValue
            // 
            lblStatusValue.AutoSize = true;
            lblStatusValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStatusValue.Location = new Point(150, 190);
            lblStatusValue.Name = "lblStatusValue";
            lblStatusValue.Size = new Size(15, 19);
            lblStatusValue.TabIndex = 10;
            lblStatusValue.Text = "-";
            // 
            // lblReasonLabel
            // 
            lblReasonLabel.AutoSize = true;
            lblReasonLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblReasonLabel.Location = new Point(20, 225);
            lblReasonLabel.Name = "lblReasonLabel";
            lblReasonLabel.Size = new Size(50, 15);
            lblReasonLabel.TabIndex = 11;
            lblReasonLabel.Text = "Reason:";
            // 
            // txtReasonValue
            // 
            txtReasonValue.BackColor = Color.White;
            txtReasonValue.BorderStyle = BorderStyle.FixedSingle;
            txtReasonValue.Font = new Font("Segoe UI", 10F);
            txtReasonValue.Location = new Point(20, 250);
            txtReasonValue.Multiline = true;
            txtReasonValue.Name = "txtReasonValue";
            txtReasonValue.ReadOnly = true;
            txtReasonValue.ScrollBars = ScrollBars.Vertical;
            txtReasonValue.Size = new Size(540, 150);
            txtReasonValue.TabIndex = 12;
            // 
            // btnClose
            // 
            btnClose.Font = new Font("Segoe UI", 10F);
            btnClose.Location = new Point(20, 420);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(150, 40);
            btnClose.TabIndex = 13;
            btnClose.Text = "Close";
            btnClose.Click += btnClose_Click;
            // 
            // dtpStart
            // 
            dtpStart.CustomFormat = "yyyy-MM-dd";
            dtpStart.Enabled = false;
            dtpStart.Font = new Font("Segoe UI", 10F);
            dtpStart.Format = DateTimePickerFormat.Custom;
            dtpStart.Location = new Point(150, 130);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(150, 25);
            dtpStart.TabIndex = 6;
            dtpStart.TabStop = false;
            // 
            // dtpEnd
            // 
            dtpEnd.CustomFormat = "yyyy-MM-dd";
            dtpEnd.Enabled = false;
            dtpEnd.Font = new Font("Segoe UI", 10F);
            dtpEnd.Format = DateTimePickerFormat.Custom;
            dtpEnd.Location = new Point(150, 160);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(150, 25);
            dtpEnd.TabIndex = 8;
            dtpEnd.TabStop = false;
            // 
            // LeaveRequestDetailForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(600, 480);
            Controls.Add(lblTitle);
            Controls.Add(lblEmployeeLabel);
            Controls.Add(lblEmployeeValue);
            Controls.Add(lblTypeLabel);
            Controls.Add(lblTypeValue);
            Controls.Add(lblStartLabel);
            Controls.Add(dtpStart);
            Controls.Add(lblEndLabel);
            Controls.Add(dtpEnd);
            Controls.Add(lblStatusLabel);
            Controls.Add(lblStatusValue);
            Controls.Add(lblReasonLabel);
            Controls.Add(txtReasonValue);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LeaveRequestDetailForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Leave Request Details";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblEmployeeLabel;
        private System.Windows.Forms.Label lblEmployeeValue;
        private System.Windows.Forms.Label lblTypeLabel;
        private System.Windows.Forms.Label lblTypeValue;
        private System.Windows.Forms.Label lblStartLabel;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Label lblEndLabel;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.Label lblStatusLabel;
        private System.Windows.Forms.Label lblStatusValue;
        private System.Windows.Forms.Label lblReasonLabel;
        private System.Windows.Forms.TextBox txtReasonValue;
        private System.Windows.Forms.Button btnClose;
    }
}