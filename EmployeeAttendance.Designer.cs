namespace ApexPay
{
    partial class EmployeeAttendance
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
            dataGridView1 = new DataGridView();
            update = new Button();
            delete = new Button();
            lblTitle = new Label();
            requestCorrection = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.Info;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(24, 170);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1482, 500);
            dataGridView1.TabIndex = 2;
            // 
            // update
            // 
            update.BackColor = Color.FromArgb(40, 167, 69);
            update.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            update.ForeColor = Color.White;
            update.Location = new Point(24, 700);
            update.Name = "update";
            update.Size = new Size(180, 50);
            update.TabIndex = 3;
            update.Text = "TIME IN";
            update.UseVisualStyleBackColor = false;
            // 
            // delete
            // 
            delete.BackColor = Color.Red;
            delete.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            delete.ForeColor = Color.White;
            delete.Location = new Point(220, 700);
            delete.Name = "delete";
            delete.Size = new Size(180, 50);
            delete.TabIndex = 4;
            delete.Text = "TIME OUT";
            delete.UseVisualStyleBackColor = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 100);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(237, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "My Attendance Log";
            // 
            // requestCorrection
            // 
            requestCorrection.Location = new Point(420, 700);
            requestCorrection.Name = "requestCorrection";
            requestCorrection.Size = new Size(220, 50);
            requestCorrection.Text = "Request Punch Correction";
            // 
            // EmployeeAttendance
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1529, 905);
            Controls.Add(requestCorrection);
            Controls.Add(delete);
            Controls.Add(update);
            Controls.Add(dataGridView1);
            Controls.Add(lblTitle);
            Name = "EmployeeAttendance";
            Text = "Attendance";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private DataGridView dataGridView1;
        private Button update;
        private Button delete;
        private Label lblTitle;
        private Button requestCorrection;
    }
}