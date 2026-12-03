namespace ApexPay
{
    partial class LeaveRequestForm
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
            inputPanel = new Panel();
            btnClear = new Button();
            btnSubmit = new Button();
            txtReason = new TextBox();
            lblReason = new Label();
            dtpEnd = new DateTimePicker();
            lblEnd = new Label();
            dtpStart = new DateTimePicker();
            lblStart = new Label();
            cmbType = new ComboBox();
            lblType = new Label();
            lblTitle = new Label();
            listPanel = new Panel();
            dgvRequests = new DataGridView();
            lblListTitle = new Label();
            inputPanel.SuspendLayout();
            listPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
            SuspendLayout();
            // 
            // inputPanel
            // 
            inputPanel.BackColor = SystemColors.Info;
            inputPanel.Controls.Add(btnClear);
            inputPanel.Controls.Add(btnSubmit);
            inputPanel.Controls.Add(txtReason);
            inputPanel.Controls.Add(lblReason);
            inputPanel.Controls.Add(dtpEnd);
            inputPanel.Controls.Add(lblEnd);
            inputPanel.Controls.Add(dtpStart);
            inputPanel.Controls.Add(lblStart);
            inputPanel.Controls.Add(cmbType);
            inputPanel.Controls.Add(lblType);
            inputPanel.Controls.Add(lblTitle);
            inputPanel.Location = new Point(20, 90);
            inputPanel.Name = "inputPanel";
            inputPanel.Size = new Size(420, 759);
            inputPanel.TabIndex = 0;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(200, 430);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(170, 45);
            btnClear.TabIndex = 10;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.Chartreuse;
            btnSubmit.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSubmit.Location = new Point(20, 430);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(170, 45);
            btnSubmit.TabIndex = 9;
            btnSubmit.Text = "Submit Request";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // txtReason
            // 
            txtReason.Location = new Point(20, 285);
            txtReason.Multiline = true;
            txtReason.Name = "txtReason";
            txtReason.Size = new Size(350, 120);
            txtReason.TabIndex = 8;
            // 
            // lblReason
            // 
            lblReason.AutoSize = true;
            lblReason.Location = new Point(20, 265);
            lblReason.Name = "lblReason";
            lblReason.Size = new Size(45, 15);
            lblReason.TabIndex = 7;
            lblReason.Text = "Reason";
            // 
            // dtpEnd
            // 
            dtpEnd.CustomFormat = "yyyy-MM-dd";
            dtpEnd.Font = new Font("Segoe UI", 10F);
            dtpEnd.Format = DateTimePickerFormat.Custom;
            dtpEnd.Location = new Point(20, 220);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(350, 25);
            dtpEnd.TabIndex = 6;
            // 
            // lblEnd
            // 
            lblEnd.AutoSize = true;
            lblEnd.Location = new Point(20, 200);
            lblEnd.Name = "lblEnd";
            lblEnd.Size = new Size(54, 15);
            lblEnd.TabIndex = 5;
            lblEnd.Text = "End Date";
            // 
            // dtpStart
            // 
            dtpStart.CustomFormat = "yyyy-MM-dd";
            dtpStart.Font = new Font("Segoe UI", 10F);
            dtpStart.Format = DateTimePickerFormat.Custom;
            dtpStart.Location = new Point(20, 155);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(350, 25);
            dtpStart.TabIndex = 4;
            dtpStart.ValueChanged += dtpStart_ValueChanged;
            // 
            // lblStart
            // 
            lblStart.AutoSize = true;
            lblStart.Location = new Point(20, 135);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(58, 15);
            lblStart.TabIndex = 3;
            lblStart.Text = "Start Date";
            // 
            // cmbType
            // 
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Location = new Point(20, 90);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(350, 23);
            cmbType.TabIndex = 2;
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Location = new Point(20, 70);
            lblType.Name = "lblType";
            lblType.Size = new Size(65, 15);
            lblType.TabIndex = 1;
            lblType.Text = "Leave Type";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(214, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "New Leave Request";
            // 
            // listPanel
            // 
            listPanel.BackColor = SystemColors.Info;
            listPanel.Controls.Add(dgvRequests);
            listPanel.Controls.Add(lblListTitle);
            listPanel.Location = new Point(446, 90);
            listPanel.Name = "listPanel";
            listPanel.Size = new Size(1096, 759);
            listPanel.TabIndex = 1;
            // 
            // dgvRequests
            // 
            dgvRequests.AllowUserToAddRows = false;
            dgvRequests.AllowUserToDeleteRows = false;
            dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRequests.BackgroundColor = SystemColors.Info;
            dgvRequests.BorderStyle = BorderStyle.None;
            dgvRequests.Location = new Point(20, 70);
            dgvRequests.Name = "dgvRequests";
            dgvRequests.ReadOnly = true;
            dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRequests.Size = new Size(1059, 673);
            dgvRequests.TabIndex = 1;
            // 
            // lblListTitle
            // 
            lblListTitle.AutoSize = true;
            lblListTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblListTitle.Location = new Point(20, 20);
            lblListTitle.Name = "lblListTitle";
            lblListTitle.Size = new Size(179, 25);
            lblListTitle.TabIndex = 0;
            lblListTitle.Text = "My Leave Requests";
            // 
            // LeaveRequestForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1634, 855);
            Controls.Add(listPanel);
            Controls.Add(inputPanel);
            Name = "LeaveRequestForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Request Leave";
            Load += LeaveRequestForm_Load;
            inputPanel.ResumeLayout(false);
            inputPanel.PerformLayout();
            listPanel.ResumeLayout(false);
            listPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel inputPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.Label lblReason;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Panel listPanel;
        private System.Windows.Forms.Label lblListTitle;
        private System.Windows.Forms.DataGridView dgvRequests;
    }
}