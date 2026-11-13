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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblEmployeeLabel = new System.Windows.Forms.Label();
            this.lblEmployeeValue = new System.Windows.Forms.Label();
            this.lblTypeLabel = new System.Windows.Forms.Label();
            this.lblTypeValue = new System.Windows.Forms.Label();
            this.lblStartLabel = new System.Windows.Forms.Label();
            this.lblEndLabel = new System.Windows.Forms.Label();
            this.lblStatusLabel = new System.Windows.Forms.Label();
            this.lblStatusValue = new System.Windows.Forms.Label();
            this.lblReasonLabel = new System.Windows.Forms.Label();
            this.txtReasonValue = new System.Windows.Forms.TextBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();

            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Size = new System.Drawing.Size(200, 30);
            this.lblTitle.Text = "Leave Request Details";

            // Employee
            this.lblEmployeeLabel.AutoSize = true;
            this.lblEmployeeLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmployeeLabel.Location = new System.Drawing.Point(20, 70);
            this.lblEmployeeLabel.Text = "Employee:";

            this.lblEmployeeValue.AutoSize = true;
            this.lblEmployeeValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEmployeeValue.Location = new System.Drawing.Point(150, 70);
            this.lblEmployeeValue.Text = "-";

            // Type
            this.lblTypeLabel.AutoSize = true;
            this.lblTypeLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTypeLabel.Location = new System.Drawing.Point(20, 100);
            this.lblTypeLabel.Text = "Leave Type:";

            this.lblTypeValue.AutoSize = true;
            this.lblTypeValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTypeValue.Location = new System.Drawing.Point(150, 100);
            this.lblTypeValue.Text = "-";

            // Start Date (Now a DateTimePicker)
            this.lblStartLabel.AutoSize = true;
            this.lblStartLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStartLabel.Location = new System.Drawing.Point(20, 130);
            this.lblStartLabel.Text = "Start Date:";

            this.dtpStart.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStart.CustomFormat = "yyyy-MM-dd";
            this.dtpStart.Location = new System.Drawing.Point(150, 130);
            this.dtpStart.Size = new System.Drawing.Size(150, 25);
            this.dtpStart.Enabled = false; // Read-only appearance
            this.dtpStart.TabStop = false;

            // End Date (Now a DateTimePicker)
            this.lblEndLabel.AutoSize = true;
            this.lblEndLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEndLabel.Location = new System.Drawing.Point(20, 160);
            this.lblEndLabel.Text = "End Date:";

            this.dtpEnd.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEnd.CustomFormat = "yyyy-MM-dd";
            this.dtpEnd.Location = new System.Drawing.Point(150, 160);
            this.dtpEnd.Size = new System.Drawing.Size(150, 25);
            this.dtpEnd.Enabled = false; // Read-only appearance
            this.dtpEnd.TabStop = false;

            // Status
            this.lblStatusLabel.AutoSize = true;
            this.lblStatusLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatusLabel.Location = new System.Drawing.Point(20, 190);
            this.lblStatusLabel.Text = "Status:";

            this.lblStatusValue.AutoSize = true;
            this.lblStatusValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatusValue.Location = new System.Drawing.Point(150, 190);
            this.lblStatusValue.Text = "-";

            // Reason
            this.lblReasonLabel.AutoSize = true;
            this.lblReasonLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblReasonLabel.Location = new System.Drawing.Point(20, 225);
            this.lblReasonLabel.Text = "Reason:";

            this.txtReasonValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtReasonValue.Location = new System.Drawing.Point(20, 250);
            this.txtReasonValue.Multiline = true;
            this.txtReasonValue.ReadOnly = true;
            this.txtReasonValue.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReasonValue.Size = new System.Drawing.Size(540, 150);
            this.txtReasonValue.BackColor = System.Drawing.Color.White;
            this.txtReasonValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // btnClose
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnClose.Location = new System.Drawing.Point(20, 420);
            this.btnClose.Size = new System.Drawing.Size(150, 40);
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 480);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Leave Request Details";
            this.BackColor = System.Drawing.Color.White;

            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblEmployeeLabel);
            this.Controls.Add(this.lblEmployeeValue);
            this.Controls.Add(this.lblTypeLabel);
            this.Controls.Add(this.lblTypeValue);
            this.Controls.Add(this.lblStartLabel);
            this.Controls.Add(this.dtpStart);
            this.Controls.Add(this.lblEndLabel);
            this.Controls.Add(this.dtpEnd);
            this.Controls.Add(this.lblStatusLabel);
            this.Controls.Add(this.lblStatusValue);
            this.Controls.Add(this.lblReasonLabel);
            this.Controls.Add(this.txtReasonValue);
            this.Controls.Add(this.btnClose);

            this.ResumeLayout(false);
            this.PerformLayout();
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