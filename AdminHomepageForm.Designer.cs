namespace ApexPay
{
    partial class AdminHomepageForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblWelcome = new Label();
            lblSubtitle = new Label();
            lblDate = new Label();
            lblTime = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            card1 = new Panel();
            lblTotalEmployees = new Label();
            lblCard1Title = new Label();
            card2 = new Panel();
            lblPendingLeaves = new Label();
            lblCard2Title = new Label();
            card3 = new Panel();
            lblPayslipsIssued = new Label();
            lblCard3Title = new Label();
            card4 = new Panel();
            lblTotalPayroll = new Label();
            lblCard4Title = new Label();
            tableLayoutPanel1.SuspendLayout();
            card1.SuspendLayout();
            card2.SuspendLayout();
            card3.SuspendLayout();
            card4.SuspendLayout();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(0, 100, 150);
            lblWelcome.Location = new Point(40, 30);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(366, 45);
            lblWelcome.TabIndex = 3;
            lblWelcome.Text = "Welcome back, Admin!";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 12F);
            lblSubtitle.ForeColor = Color.Gray;
            lblSubtitle.Location = new Point(45, 75);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(293, 21);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Here is the current status of your system.";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 10F);
            lblDate.ForeColor = Color.Gray;
            lblDate.Location = new Point(45, 105);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(38, 19);
            lblDate.TabIndex = 1;
            lblDate.Text = "Date";
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Segoe UI", 10F);
            lblTime.ForeColor = Color.Gray;
            lblTime.Location = new Point(190, 105);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(38, 19);
            lblTime.TabIndex = 0;
            lblTime.Text = "Time";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tableLayoutPanel1.Controls.Add(card1, 0, 0);
            tableLayoutPanel1.Controls.Add(card2, 1, 0);
            tableLayoutPanel1.Controls.Add(card3, 2, 0);
            tableLayoutPanel1.Location = new Point(40, 150);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1300, 140);
            tableLayoutPanel1.TabIndex = 4;
            // 
            // card1
            // 
            card1.BackColor = Color.FromArgb(0, 178, 214);
            card1.Controls.Add(lblTotalEmployees);
            card1.Controls.Add(lblCard1Title);
            card1.Dock = DockStyle.Fill;
            card1.Location = new Point(0, 0);
            card1.Margin = new Padding(0, 0, 10, 0);
            card1.Name = "card1";
            card1.Size = new Size(423, 140);
            card1.TabIndex = 0;
            // 
            // lblTotalEmployees
            // 
            lblTotalEmployees.AutoSize = true;
            lblTotalEmployees.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            lblTotalEmployees.ForeColor = Color.White;
            lblTotalEmployees.Location = new Point(20, 55);
            lblTotalEmployees.Name = "lblTotalEmployees";
            lblTotalEmployees.Size = new Size(56, 65);
            lblTotalEmployees.TabIndex = 0;
            lblTotalEmployees.Text = "0";
            // 
            // lblCard1Title
            // 
            lblCard1Title.AutoSize = true;
            lblCard1Title.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCard1Title.ForeColor = Color.White;
            lblCard1Title.Location = new Point(20, 20);
            lblCard1Title.Name = "lblCard1Title";
            lblCard1Title.Size = new Size(135, 21);
            lblCard1Title.TabIndex = 1;
            lblCard1Title.Text = "Total Employees";
            // 
            // card2
            // 
            card2.BackColor = Color.FromArgb(255, 152, 0);
            card2.Controls.Add(lblPendingLeaves);
            card2.Controls.Add(lblCard2Title);
            card2.Dock = DockStyle.Fill;
            card2.Location = new Point(443, 0);
            card2.Margin = new Padding(10, 0, 10, 0);
            card2.Name = "card2";
            card2.Size = new Size(413, 140);
            card2.TabIndex = 1;
            // 
            // lblPendingLeaves
            // 
            lblPendingLeaves.AutoSize = true;
            lblPendingLeaves.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            lblPendingLeaves.ForeColor = Color.White;
            lblPendingLeaves.Location = new Point(20, 55);
            lblPendingLeaves.Name = "lblPendingLeaves";
            lblPendingLeaves.Size = new Size(56, 65);
            lblPendingLeaves.TabIndex = 0;
            lblPendingLeaves.Text = "0";
            // 
            // lblCard2Title
            // 
            lblCard2Title.AutoSize = true;
            lblCard2Title.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCard2Title.ForeColor = Color.White;
            lblCard2Title.Location = new Point(20, 20);
            lblCard2Title.Name = "lblCard2Title";
            lblCard2Title.Size = new Size(129, 21);
            lblCard2Title.TabIndex = 1;
            lblCard2Title.Text = "Pending Leaves";
            // 
            // card3
            // 
            card3.BackColor = Color.FromArgb(40, 167, 69);
            card3.Controls.Add(lblPayslipsIssued);
            card3.Controls.Add(lblCard3Title);
            card3.Dock = DockStyle.Fill;
            card3.Location = new Point(876, 0);
            card3.Margin = new Padding(10, 0, 0, 0);
            card3.Name = "card3";
            card3.Size = new Size(424, 140);
            card3.TabIndex = 2;
            // 
            // lblPayslipsIssued
            // 
            lblPayslipsIssued.AutoSize = true;
            lblPayslipsIssued.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            lblPayslipsIssued.ForeColor = Color.White;
            lblPayslipsIssued.Location = new Point(20, 55);
            lblPayslipsIssued.Name = "lblPayslipsIssued";
            lblPayslipsIssued.Size = new Size(56, 65);
            lblPayslipsIssued.TabIndex = 0;
            lblPayslipsIssued.Text = "0";
            // 
            // lblCard3Title
            // 
            lblCard3Title.AutoSize = true;
            lblCard3Title.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCard3Title.ForeColor = Color.White;
            lblCard3Title.Location = new Point(20, 20);
            lblCard3Title.Name = "lblCard3Title";
            lblCard3Title.Size = new Size(124, 21);
            lblCard3Title.TabIndex = 1;
            lblCard3Title.Text = "Payslips Issued";
            // 
            // card4
            // 
            card4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            card4.BackColor = Color.FromArgb(111, 66, 193);
            card4.Controls.Add(lblTotalPayroll);
            card4.Controls.Add(lblCard4Title);
            card4.Location = new Point(40, 310);
            card4.Name = "card4";
            card4.Size = new Size(1300, 140);
            card4.TabIndex = 5;
            // 
            // lblTotalPayroll
            // 
            lblTotalPayroll.AutoSize = true;
            lblTotalPayroll.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            lblTotalPayroll.ForeColor = Color.White;
            lblTotalPayroll.Location = new Point(20, 55);
            lblTotalPayroll.Name = "lblTotalPayroll";
            lblTotalPayroll.Size = new Size(156, 65);
            lblTotalPayroll.TabIndex = 0;
            lblTotalPayroll.Text = "₱0.00";
            // 
            // lblCard4Title
            // 
            lblCard4Title.AutoSize = true;
            lblCard4Title.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCard4Title.ForeColor = Color.White;
            lblCard4Title.Location = new Point(20, 20);
            lblCard4Title.Name = "lblCard4Title";
            lblCard4Title.Size = new Size(222, 21);
            lblCard4Title.TabIndex = 1;
            lblCard4Title.Text = "Total Payroll Cost (All Time)";
            // 
            // AdminHomepageForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1400, 800);
            Controls.Add(lblTime);
            Controls.Add(lblDate);
            Controls.Add(lblSubtitle);
            Controls.Add(lblWelcome);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(card4);
            Name = "AdminHomepageForm";
            Text = "Admin Dashboard";
            Load += AdminHomepageForm_Load;
            tableLayoutPanel1.ResumeLayout(false);
            card1.ResumeLayout(false);
            card1.PerformLayout();
            card2.ResumeLayout(false);
            card2.PerformLayout();
            card3.ResumeLayout(false);
            card3.PerformLayout();
            card4.ResumeLayout(false);
            card4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblTime;

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;

        private System.Windows.Forms.Panel card1;
        private System.Windows.Forms.Label lblTotalEmployees;
        private System.Windows.Forms.Label lblCard1Title;

        private System.Windows.Forms.Panel card2;
        private System.Windows.Forms.Label lblPendingLeaves;
        private System.Windows.Forms.Label lblCard2Title;

        private System.Windows.Forms.Panel card3;
        private System.Windows.Forms.Label lblPayslipsIssued;
        private System.Windows.Forms.Label lblCard3Title;

        private System.Windows.Forms.Panel card4;
        private System.Windows.Forms.Label lblTotalPayroll;
        private System.Windows.Forms.Label lblCard4Title;
    }
}