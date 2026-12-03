namespace ApexPay
{
    partial class AdminOvertimeForm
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
            dgvOvertime = new DataGridView();
            btnApprove = new Button();
            btnReject = new Button();
            btnRefresh = new Button();
            btnMyOvertime = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvOvertime).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(232, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Overtime Approval";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.Gray;
            lblSubtitle.Location = new Point(24, 55);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(309, 19);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Review and approve employee overtime requests";
            // 
            // dgvOvertime
            // 
            dgvOvertime.AllowUserToAddRows = false;
            dgvOvertime.AllowUserToDeleteRows = false;
            dgvOvertime.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOvertime.BackgroundColor = Color.White;
            dgvOvertime.BorderStyle = BorderStyle.None;
            dgvOvertime.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOvertime.Location = new Point(24, 90);
            dgvOvertime.Name = "dgvOvertime";
            dgvOvertime.ReadOnly = true;
            dgvOvertime.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOvertime.Size = new Size(1350, 540);
            dgvOvertime.TabIndex = 2;
            dgvOvertime.CellClick += dgvOvertime_CellClick;
            // 
            // btnApprove
            // 
            btnApprove.BackColor = Color.FromArgb(40, 167, 69);
            btnApprove.Enabled = false;
            btnApprove.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnApprove.ForeColor = Color.White;
            btnApprove.Location = new Point(24, 650);
            btnApprove.Name = "btnApprove";
            btnApprove.Size = new Size(160, 45);
            btnApprove.TabIndex = 3;
            btnApprove.Text = "Approve";
            btnApprove.UseVisualStyleBackColor = false;
            btnApprove.Click += btnApprove_Click;
            // 
            // btnReject
            // 
            btnReject.BackColor = Color.Red;
            btnReject.Enabled = false;
            btnReject.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnReject.ForeColor = Color.White;
            btnReject.Location = new Point(200, 650);
            btnReject.Name = "btnReject";
            btnReject.Size = new Size(160, 45);
            btnReject.TabIndex = 4;
            btnReject.Text = "Reject";
            btnReject.UseVisualStyleBackColor = false;
            btnReject.Click += btnReject_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Font = new Font("Segoe UI", 10F);
            btnRefresh.Location = new Point(1199, 650);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(175, 45);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "Refresh List";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnMyOvertime
            // 
            btnMyOvertime.Font = new Font("Segoe UI", 10F);
            btnMyOvertime.Location = new Point(385, 650);
            btnMyOvertime.Name = "btnMyOvertime";
            btnMyOvertime.Size = new Size(175, 45);
            btnMyOvertime.TabIndex = 6;
            btnMyOvertime.Text = "My Overtime";
            btnMyOvertime.UseVisualStyleBackColor = true;
            btnMyOvertime.Click += btnMyOvertime_Click;
            // 
            // AdminOvertimeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1400, 720);
            Controls.Add(btnMyOvertime);
            Controls.Add(btnRefresh);
            Controls.Add(btnReject);
            Controls.Add(btnApprove);
            Controls.Add(dgvOvertime);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Name = "AdminOvertimeForm";
            Text = "Overtime Approval";
            Load += AdminOvertimeForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOvertime).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.DataGridView dgvOvertime;
        private System.Windows.Forms.Button btnApprove;
        private System.Windows.Forms.Button btnReject;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnMyOvertime;
    }
}