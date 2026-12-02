namespace ApexPay
{
    partial class AttendanceConfigurationForm
    {
        private System.ComponentModel.IContainer components = null;
        private ComboBox cmbEmployee = null!;
        private CheckedListBox clbWeekdays = null!;
        private DateTimePicker dtpHolidayDate = null!;
        private TextBox txtHolidayName = null!;
        private DataGridView dgvHolidays = null!;
        private Button btnSaveSchedule = null!;
        private Button btnManageExceptions = null!;
        private Button btnAddHoliday = null!;
        private Button btnDeleteHoliday = null!;
        private Button btnClose = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            cmbEmployee = new ComboBox();
            clbWeekdays = new CheckedListBox();
            dtpHolidayDate = new DateTimePicker();
            txtHolidayName = new TextBox();
            dgvHolidays = new DataGridView();
            btnSaveSchedule = new Button();
            btnManageExceptions = new Button();
            btnAddHoliday = new Button();
            btnDeleteHoliday = new Button();
            btnClose = new Button();
            root = new TableLayoutPanel();
            scheduleGroup = new GroupBox();
            scheduleLayout = new TableLayoutPanel();
            lblEmployee = new Label();
            lblWorkdays = new Label();
            scheduleButtons = new FlowLayoutPanel();
            holidayGroup = new GroupBox();
            holidayLayout = new TableLayoutPanel();
            footer = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)dgvHolidays).BeginInit();
            root.SuspendLayout();
            scheduleGroup.SuspendLayout();
            scheduleLayout.SuspendLayout();
            scheduleButtons.SuspendLayout();
            holidayGroup.SuspendLayout();
            holidayLayout.SuspendLayout();
            footer.SuspendLayout();
            SuspendLayout();
            // 
            // cmbEmployee
            // 
            cmbEmployee.Dock = DockStyle.Fill;
            cmbEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEmployee.Location = new Point(153, 3);
            cmbEmployee.Name = "cmbEmployee";
            cmbEmployee.Size = new Size(494, 23);
            cmbEmployee.TabIndex = 2;
            // 
            // clbWeekdays
            // 
            clbWeekdays.CheckOnClick = true;
            clbWeekdays.Dock = DockStyle.Fill;
            clbWeekdays.Items.AddRange(new object[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" });
            clbWeekdays.Location = new Point(153, 39);
            clbWeekdays.Name = "clbWeekdays";
            clbWeekdays.Size = new Size(494, 119);
            clbWeekdays.TabIndex = 3;
            // 
            // dtpHolidayDate
            // 
            dtpHolidayDate.Dock = DockStyle.Fill;
            dtpHolidayDate.Format = DateTimePickerFormat.Short;
            dtpHolidayDate.Location = new Point(3, 3);
            dtpHolidayDate.Name = "dtpHolidayDate";
            dtpHolidayDate.Size = new Size(134, 23);
            dtpHolidayDate.TabIndex = 0;
            // 
            // txtHolidayName
            // 
            txtHolidayName.Dock = DockStyle.Fill;
            txtHolidayName.Location = new Point(143, 3);
            txtHolidayName.Name = "txtHolidayName";
            txtHolidayName.PlaceholderText = "Holiday name";
            txtHolidayName.Size = new Size(244, 23);
            txtHolidayName.TabIndex = 1;
            // 
            // dgvHolidays
            // 
            dgvHolidays.AllowUserToAddRows = false;
            dgvHolidays.AllowUserToDeleteRows = false;
            dgvHolidays.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHolidays.BackgroundColor = Color.White;
            holidayLayout.SetColumnSpan(dgvHolidays, 4);
            dgvHolidays.Dock = DockStyle.Fill;
            dgvHolidays.Location = new Point(3, 41);
            dgvHolidays.Name = "dgvHolidays";
            dgvHolidays.ReadOnly = true;
            dgvHolidays.RowHeadersVisible = false;
            dgvHolidays.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHolidays.Size = new Size(644, 277);
            dgvHolidays.TabIndex = 4;
            // 
            // btnSaveSchedule
            // 
            btnSaveSchedule.Location = new Point(3, 3);
            btnSaveSchedule.Name = "btnSaveSchedule";
            btnSaveSchedule.Size = new Size(140, 32);
            btnSaveSchedule.TabIndex = 0;
            btnSaveSchedule.Text = "Save Schedule";
            // 
            // btnManageExceptions
            // 
            btnManageExceptions.Location = new Point(149, 3);
            btnManageExceptions.Name = "btnManageExceptions";
            btnManageExceptions.Size = new Size(230, 32);
            btnManageExceptions.TabIndex = 1;
            btnManageExceptions.Text = "Date Overrides / Employee Holidays";
            // 
            // btnAddHoliday
            // 
            btnAddHoliday.Dock = DockStyle.Fill;
            btnAddHoliday.Location = new Point(393, 3);
            btnAddHoliday.Name = "btnAddHoliday";
            btnAddHoliday.Size = new Size(124, 32);
            btnAddHoliday.TabIndex = 2;
            btnAddHoliday.Text = "Add / Update";
            // 
            // btnDeleteHoliday
            // 
            btnDeleteHoliday.Dock = DockStyle.Fill;
            btnDeleteHoliday.Location = new Point(523, 3);
            btnDeleteHoliday.Name = "btnDeleteHoliday";
            btnDeleteHoliday.Size = new Size(124, 32);
            btnDeleteHoliday.TabIndex = 3;
            btnDeleteHoliday.Text = "Delete selected";
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(567, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(100, 34);
            btnClose.TabIndex = 0;
            btnClose.Text = "Close";
            // 
            // root
            // 
            root.ColumnCount = 1;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.Controls.Add(scheduleGroup, 0, 0);
            root.Controls.Add(holidayGroup, 0, 1);
            root.Controls.Add(footer, 0, 2);
            root.Dock = DockStyle.Fill;
            root.Location = new Point(0, 0);
            root.Name = "root";
            root.Padding = new Padding(12);
            root.RowCount = 3;
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 245F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            root.Size = new Size(700, 680);
            root.TabIndex = 0;
            // 
            // scheduleGroup
            // 
            scheduleGroup.Controls.Add(scheduleLayout);
            scheduleGroup.Dock = DockStyle.Fill;
            scheduleGroup.Location = new Point(15, 15);
            scheduleGroup.Name = "scheduleGroup";
            scheduleGroup.Padding = new Padding(10);
            scheduleGroup.Size = new Size(670, 239);
            scheduleGroup.TabIndex = 0;
            scheduleGroup.TabStop = false;
            scheduleGroup.Text = "Weekly employee schedule";
            // 
            // scheduleLayout
            // 
            scheduleLayout.ColumnCount = 2;
            scheduleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            scheduleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            scheduleLayout.Controls.Add(lblEmployee, 0, 0);
            scheduleLayout.Controls.Add(cmbEmployee, 1, 0);
            scheduleLayout.Controls.Add(lblWorkdays, 0, 1);
            scheduleLayout.Controls.Add(clbWeekdays, 1, 1);
            scheduleLayout.Controls.Add(scheduleButtons, 1, 2);
            scheduleLayout.Dock = DockStyle.Fill;
            scheduleLayout.Location = new Point(10, 26);
            scheduleLayout.Name = "scheduleLayout";
            scheduleLayout.RowCount = 3;
            scheduleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            scheduleLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            scheduleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            scheduleLayout.Size = new Size(650, 203);
            scheduleLayout.TabIndex = 0;
            // 
            // lblEmployee
            // 
            lblEmployee.Anchor = AnchorStyles.Left;
            lblEmployee.AutoSize = true;
            lblEmployee.Location = new Point(3, 10);
            lblEmployee.Name = "lblEmployee";
            lblEmployee.Size = new Size(59, 15);
            lblEmployee.TabIndex = 0;
            lblEmployee.Text = "Employee";
            // 
            // lblWorkdays
            // 
            lblWorkdays.Anchor = AnchorStyles.Left;
            lblWorkdays.AutoSize = true;
            lblWorkdays.Location = new Point(3, 91);
            lblWorkdays.Name = "lblWorkdays";
            lblWorkdays.Size = new Size(116, 15);
            lblWorkdays.TabIndex = 3;
            lblWorkdays.Text = "Scheduled weekdays";
            // 
            // scheduleButtons
            // 
            scheduleButtons.Controls.Add(btnSaveSchedule);
            scheduleButtons.Controls.Add(btnManageExceptions);
            scheduleButtons.Dock = DockStyle.Fill;
            scheduleButtons.Location = new Point(153, 164);
            scheduleButtons.Name = "scheduleButtons";
            scheduleButtons.Size = new Size(494, 36);
            scheduleButtons.TabIndex = 4;
            scheduleButtons.WrapContents = false;
            // 
            // holidayGroup
            // 
            holidayGroup.Controls.Add(holidayLayout);
            holidayGroup.Dock = DockStyle.Fill;
            holidayGroup.Location = new Point(15, 260);
            holidayGroup.Name = "holidayGroup";
            holidayGroup.Padding = new Padding(10);
            holidayGroup.Size = new Size(670, 357);
            holidayGroup.TabIndex = 1;
            holidayGroup.TabStop = false;
            holidayGroup.Text = "Company holidays";
            // 
            // holidayLayout
            // 
            holidayLayout.ColumnCount = 4;
            holidayLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            holidayLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            holidayLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            holidayLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            holidayLayout.Controls.Add(dtpHolidayDate, 0, 0);
            holidayLayout.Controls.Add(txtHolidayName, 1, 0);
            holidayLayout.Controls.Add(btnAddHoliday, 2, 0);
            holidayLayout.Controls.Add(btnDeleteHoliday, 3, 0);
            holidayLayout.Controls.Add(dgvHolidays, 0, 1);
            holidayLayout.Dock = DockStyle.Fill;
            holidayLayout.Location = new Point(10, 26);
            holidayLayout.Name = "holidayLayout";
            holidayLayout.RowCount = 2;
            holidayLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            holidayLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            holidayLayout.Size = new Size(650, 321);
            holidayLayout.TabIndex = 0;
            // 
            // footer
            // 
            footer.Controls.Add(btnClose);
            footer.Dock = DockStyle.Fill;
            footer.FlowDirection = FlowDirection.RightToLeft;
            footer.Location = new Point(15, 623);
            footer.Name = "footer";
            footer.Size = new Size(670, 42);
            footer.TabIndex = 2;
            // 
            // AttendanceConfigurationForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(700, 680);
            Controls.Add(root);
            MinimumSize = new Size(600, 560);
            Name = "AttendanceConfigurationForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Attendance Schedule and Holiday Settings";
            ((System.ComponentModel.ISupportInitialize)dgvHolidays).EndInit();
            root.ResumeLayout(false);
            scheduleGroup.ResumeLayout(false);
            scheduleLayout.ResumeLayout(false);
            scheduleLayout.PerformLayout();
            scheduleButtons.ResumeLayout(false);
            holidayGroup.ResumeLayout(false);
            holidayLayout.ResumeLayout(false);
            holidayLayout.PerformLayout();
            footer.ResumeLayout(false);
            ResumeLayout(false);
        }

        private TableLayoutPanel holidayLayout;
        private TableLayoutPanel root;
        private GroupBox scheduleGroup;
        private TableLayoutPanel scheduleLayout;
        private FlowLayoutPanel scheduleButtons;
        private GroupBox holidayGroup;
        private FlowLayoutPanel footer;
        private Label lblEmployee;
        private Label lblWorkdays;
    }
}
