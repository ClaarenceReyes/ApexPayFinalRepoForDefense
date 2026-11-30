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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();

            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblHours = new System.Windows.Forms.Label();
            this.txtHours = new System.Windows.Forms.TextBox();
            this.lblReason = new System.Windows.Forms.Label();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.btnFileOT = new System.Windows.Forms.Button();

            this.dgvMyOvertime = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.dgvMyOvertime)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Text = "My Overtime";

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitle.Location = new System.Drawing.Point(24, 55);
            this.lblSubtitle.Text = "File your overtime hours for approval";

            // lblDate
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(24, 100);
            this.lblDate.Text = "Date";

            // dtpDate
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(24, 120);
            this.dtpDate.Size = new System.Drawing.Size(150, 23);

            // lblHours
            this.lblHours.AutoSize = true;
            this.lblHours.Location = new System.Drawing.Point(200, 100);
            this.lblHours.Text = "Hours";

            // txtHours
            this.txtHours.Location = new System.Drawing.Point(200, 120);
            this.txtHours.PlaceholderText = "e.g. 2.5";
            this.txtHours.Size = new System.Drawing.Size(100, 23);

            // lblReason
            this.lblReason.AutoSize = true;
            this.lblReason.Location = new System.Drawing.Point(330, 100);
            this.lblReason.Text = "Reason / Task";

            // txtReason
            this.txtReason.Location = new System.Drawing.Point(330, 120);
            this.txtReason.Size = new System.Drawing.Size(250, 23);

            // btnFileOT
            this.btnFileOT.BackColor = System.Drawing.Color.Chartreuse;
            this.btnFileOT.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFileOT.Location = new System.Drawing.Point(600, 115);
            this.btnFileOT.Size = new System.Drawing.Size(150, 32);
            this.btnFileOT.Text = "File Overtime";
            this.btnFileOT.UseVisualStyleBackColor = false;
            this.btnFileOT.Click += new System.EventHandler(this.btnFileOT_Click);

            // dgvMyOvertime
            this.dgvMyOvertime.AllowUserToAddRows = false;
            this.dgvMyOvertime.AllowUserToDeleteRows = false;
            this.dgvMyOvertime.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMyOvertime.BackgroundColor = System.Drawing.Color.White;
            this.dgvMyOvertime.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMyOvertime.Location = new System.Drawing.Point(24, 170);
            this.dgvMyOvertime.ReadOnly = true;
            this.dgvMyOvertime.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMyOvertime.Size = new System.Drawing.Size(1000, 450);

            // EmployeeOvertimeForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 650);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.lblHours);
            this.Controls.Add(this.txtHours);
            this.Controls.Add(this.lblReason);
            this.Controls.Add(this.txtReason);
            this.Controls.Add(this.btnFileOT);
            this.Controls.Add(this.dgvMyOvertime);
            this.Name = "EmployeeOvertimeForm";
            this.Text = "My Overtime";
            this.Load += new System.EventHandler(this.EmployeeOvertimeForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyOvertime)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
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