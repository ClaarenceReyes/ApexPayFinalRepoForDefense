namespace ApexPay
{
    partial class AdminAttendance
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
            dataGridView1 = new DataGridView();
            update = new Button();
            delete = new Button();
            employeeSelector = new ComboBox();
            correctionRequestsButton = new Button();
            requestCorrectionButton = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.Info;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1365, 600);
            dataGridView1.TabIndex = 1;
            // 
            // update
            // 
            update.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            update.BackColor = Color.FromArgb(40, 167, 69);
            update.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            update.ForeColor = Color.White;
            update.Location = new Point(12, 650);
            update.Name = "update";
            update.Size = new Size(180, 50);
            update.TabIndex = 23;
            update.Text = "TIME IN";
            update.UseVisualStyleBackColor = false;
            // 
            // delete
            // 
            delete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            delete.BackColor = Color.Red;
            delete.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            delete.ForeColor = Color.White;
            delete.Location = new Point(210, 650);
            delete.Name = "delete";
            delete.Size = new Size(180, 50);
            delete.TabIndex = 24;
            delete.Text = "TIME OUT";
            delete.UseVisualStyleBackColor = false;
            // 
            // employeeSelector
            // 
            employeeSelector.DropDownStyle = ComboBoxStyle.DropDownList;
            employeeSelector.Enabled = false;
            employeeSelector.Location = new Point(12, 620);
            employeeSelector.Name = "employeeSelector";
            employeeSelector.Size = new Size(250, 25);
            // 
            // correctionRequestsButton
            // 
            correctionRequestsButton.Enabled = false;
            correctionRequestsButton.Location = new Point(280, 617);
            correctionRequestsButton.Name = "correctionRequestsButton";
            correctionRequestsButton.Size = new Size(220, 32);
            correctionRequestsButton.Text = "Punch Correction Requests";
            // 
            // requestCorrectionButton
            // 
            requestCorrectionButton.Enabled = false;
            requestCorrectionButton.Location = new Point(520, 617);
            requestCorrectionButton.Name = "requestCorrectionButton";
            requestCorrectionButton.Size = new Size(220, 32);
            requestCorrectionButton.Text = "Request Punch Correction";
            // 
            // AdminAttendance
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1389, 720);
            Controls.Add(requestCorrectionButton);
            Controls.Add(correctionRequestsButton);
            Controls.Add(employeeSelector);
            Controls.Add(delete);
            Controls.Add(update);
            Controls.Add(dataGridView1);
            Name = "AdminAttendance";
            Text = "AdminAttendance";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Button update;
        private Button delete;
        private ComboBox employeeSelector;
        private Button correctionRequestsButton;
        private Button requestCorrectionButton;
    }
}