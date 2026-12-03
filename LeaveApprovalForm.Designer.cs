namespace ApexPay
{
    partial class LeaveApprovalForm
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
            dgvRequests = new DataGridView();
            btnApprove = new Button();
            btnReject = new Button();
            btnRefresh = new Button();
            btnMyLeave = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(24, 21);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(170, 26);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Leave Requests";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.Navy;
            lblSubtitle.Location = new Point(20, 57);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(223, 19);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Approve or reject pending requests";
            // 
            // dgvRequests
            // 
            dgvRequests.AllowUserToAddRows = false;
            dgvRequests.AllowUserToDeleteRows = false;
            dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRequests.BackgroundColor = SystemColors.Info;
            dgvRequests.BorderStyle = BorderStyle.None;
            dgvRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRequests.Location = new Point(24, 90);
            dgvRequests.Name = "dgvRequests";
            dgvRequests.ReadOnly = true;
            dgvRequests.RowHeadersWidth = 51;
            dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRequests.Size = new Size(1350, 540);
            dgvRequests.TabIndex = 2;
            dgvRequests.CellClick += dgvRequests_CellClick;
            dgvRequests.CellDoubleClick += dgvRequests_CellDoubleClick;
            // 
            // btnApprove
            // 
            btnApprove.BackColor = Color.Navy;
            btnApprove.Enabled = false;
            btnApprove.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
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
            btnReject.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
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
            btnRefresh.BackColor = Color.Navy;
            btnRefresh.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.Location = new Point(1200, 650);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(175, 45);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "Refresh List";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnMyLeave
            // 
            btnMyLeave.Location = new Point(385, 650);
            btnMyLeave.Name = "btnMyLeave";
            btnMyLeave.Size = new Size(175, 45);
            btnMyLeave.TabIndex = 6;
            btnMyLeave.Text = "My Leave";
            btnMyLeave.UseVisualStyleBackColor = true;
            btnMyLeave.Click += btnMyLeave_Click;
            // 
            // LeaveApprovalForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1400, 720);
            Controls.Add(btnMyLeave);
            Controls.Add(btnRefresh);
            Controls.Add(btnReject);
            Controls.Add(btnApprove);
            Controls.Add(dgvRequests);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Name = "LeaveApprovalForm";
            Text = "Leave Approval";
            Load += LeaveApprovalForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.DataGridView dgvRequests;
        private System.Windows.Forms.Button btnApprove;
        private System.Windows.Forms.Button btnReject;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnMyLeave;
    }
}