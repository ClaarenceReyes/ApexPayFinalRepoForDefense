namespace ApexPay
{
    partial class ManualPayrollEntryForm
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel rootLayout = null!;
        private TableLayoutPanel headerLayout = null!;
        private TableLayoutPanel mainLayout = null!;
        private TableLayoutPanel recordsLayout = null!;
        private TableLayoutPanel footerLayout = null!;
        private TableLayoutPanel earningsSection = null!;
        private TableLayoutPanel deductionsSection = null!;
        private TableLayoutPanel overtimeSection = null!;
        private TableLayoutPanel attendanceSection = null!;
        private TableLayoutPanel attendanceHeading = null!;
        private FlowLayoutPanel buttonPanel = null!;
        private TableLayoutPanel periodField = null!;
        private TableLayoutPanel employeeField = null!;
        private TableLayoutPanel designationField = null!;
        private TableLayoutPanel employeeIdField = null!;
        private TableLayoutPanel daysWorkedField = null!;
        private TableLayoutPanel periodStartField = null!;
        private TableLayoutPanel periodEndField = null!;
        private Label lblPeriod = null!;
        private Label lblEmployee = null!;
        private Label lblDesignation = null!;
        private Label lblEmployeeId = null!;
        private Label lblDaysWorked = null!;
        private Label lblPeriodStart = null!;
        private Label lblPeriodEnd = null!;
        private Label lblEarningsHeading = null!;
        private Label lblDeductionsHeading = null!;
        private Label lblOvertimeHeading = null!;
        private DataGridView dgvPeriodAttendance = null!;
        private Label lblAttendanceSummary = null!;
        private CheckBox chkAttendanceReviewed = null!;
        private Button btnAttendanceSettings = null!;
        private TextBox txtPeriod = null!;
        private DateTimePicker dtpPeriodStart = null!;
        private DateTimePicker dtpPeriodEnd = null!;
        private ComboBox cmbEmployee = null!;
        private TextBox txtDesignation = null!;
        private TextBox txtEmployeeId = null!;
        private TextBox txtDaysWorked = null!;
        private DataGridView dgvEarnings = null!;
        private DataGridView dgvDeductions = null!;
        private DataGridView dgvApprovedOvertime = null!;
        private Label lblGrossTotal = null!;
        private Label lblDeductionTotal = null!;
        private Label lblNetPay = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            rootLayout = new TableLayoutPanel();
            headerLayout = new TableLayoutPanel();
            periodField = new TableLayoutPanel();
            lblPeriod = new Label();
            txtPeriod = new TextBox();
            employeeField = new TableLayoutPanel();
            lblEmployee = new Label();
            cmbEmployee = new ComboBox();
            designationField = new TableLayoutPanel();
            lblDesignation = new Label();
            txtDesignation = new TextBox();
            employeeIdField = new TableLayoutPanel();
            lblEmployeeId = new Label();
            txtEmployeeId = new TextBox();
            daysWorkedField = new TableLayoutPanel();
            lblDaysWorked = new Label();
            txtDaysWorked = new TextBox();
            periodStartField = new TableLayoutPanel();
            lblPeriodStart = new Label();
            dtpPeriodStart = new DateTimePicker();
            periodEndField = new TableLayoutPanel();
            lblPeriodEnd = new Label();
            dtpPeriodEnd = new DateTimePicker();
            recordsLayout = new TableLayoutPanel();
            overtimeSection = new TableLayoutPanel();
            lblOvertimeHeading = new Label();
            dgvApprovedOvertime = new DataGridView();
            attendanceSection = new TableLayoutPanel();
            attendanceHeading = new TableLayoutPanel();
            lblAttendanceSummary = new Label();
            btnAttendanceSettings = new Button();
            chkAttendanceReviewed = new CheckBox();
            dgvPeriodAttendance = new DataGridView();
            mainLayout = new TableLayoutPanel();
            earningsSection = new TableLayoutPanel();
            lblEarningsHeading = new Label();
            dgvEarnings = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            deductionsSection = new TableLayoutPanel();
            lblDeductionsHeading = new Label();
            dgvDeductions = new DataGridView();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            footerLayout = new TableLayoutPanel();
            lblGrossTotal = new Label();
            lblDeductionTotal = new Label();
            lblNetPay = new Label();
            buttonPanel = new FlowLayoutPanel();
            btnCancel = new Button();
            btnSave = new Button();
            rootLayout.SuspendLayout();
            headerLayout.SuspendLayout();
            periodField.SuspendLayout();
            employeeField.SuspendLayout();
            designationField.SuspendLayout();
            employeeIdField.SuspendLayout();
            daysWorkedField.SuspendLayout();
            periodStartField.SuspendLayout();
            periodEndField.SuspendLayout();
            recordsLayout.SuspendLayout();
            overtimeSection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvApprovedOvertime).BeginInit();
            attendanceSection.SuspendLayout();
            attendanceHeading.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPeriodAttendance).BeginInit();
            mainLayout.SuspendLayout();
            earningsSection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEarnings).BeginInit();
            deductionsSection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDeductions).BeginInit();
            footerLayout.SuspendLayout();
            buttonPanel.SuspendLayout();
            SuspendLayout();
            // 
            // rootLayout
            // 
            rootLayout.BackColor = Color.FromArgb(244, 247, 251);
            rootLayout.ColumnCount = 1;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(headerLayout, 0, 0);
            rootLayout.Controls.Add(recordsLayout, 0, 1);
            rootLayout.Controls.Add(mainLayout, 0, 2);
            rootLayout.Controls.Add(footerLayout, 0, 3);
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Location = new Point(0, 0);
            rootLayout.Name = "rootLayout";
            rootLayout.Padding = new Padding(16);
            rootLayout.RowCount = 4;
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 175F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 280F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 155F));
            rootLayout.Size = new Size(1180, 850);
            rootLayout.TabIndex = 0;
            // 
            // headerLayout
            // 
            headerLayout.BackColor = Color.White;
            headerLayout.ColumnCount = 4;
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            headerLayout.Controls.Add(periodField, 0, 0);
            headerLayout.Controls.Add(employeeField, 1, 0);
            headerLayout.Controls.Add(designationField, 0, 1);
            headerLayout.Controls.Add(employeeIdField, 1, 1);
            headerLayout.Controls.Add(daysWorkedField, 2, 1);
            headerLayout.Controls.Add(periodStartField, 0, 2);
            headerLayout.Controls.Add(periodEndField, 1, 2);
            headerLayout.Dock = DockStyle.Fill;
            headerLayout.Location = new Point(19, 19);
            headerLayout.Name = "headerLayout";
            headerLayout.Padding = new Padding(8, 4, 8, 4);
            headerLayout.RowCount = 3;
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            headerLayout.Size = new Size(1142, 169);
            headerLayout.TabIndex = 0;
            // 
            // periodField
            // 
            periodField.ColumnCount = 1;
            periodField.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            periodField.Controls.Add(lblPeriod, 0, 0);
            periodField.Controls.Add(txtPeriod, 0, 1);
            periodField.Dock = DockStyle.Fill;
            periodField.Location = new Point(11, 7);
            periodField.Name = "periodField";
            periodField.Padding = new Padding(3);
            periodField.RowCount = 2;
            periodField.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            periodField.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            periodField.Size = new Size(466, 46);
            periodField.TabIndex = 0;
            // 
            // lblPeriod
            // 
            lblPeriod.AutoSize = true;
            lblPeriod.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblPeriod.ForeColor = Color.FromArgb(100, 116, 139);
            lblPeriod.Location = new Point(6, 3);
            lblPeriod.Name = "lblPeriod";
            lblPeriod.Size = new Size(69, 13);
            lblPeriod.TabIndex = 0;
            lblPeriod.Text = "PAY PERIOD";
            // 
            // txtPeriod
            // 
            txtPeriod.Dock = DockStyle.Fill;
            txtPeriod.Location = new Point(6, 24);
            txtPeriod.Name = "txtPeriod";
            txtPeriod.Size = new Size(454, 23);
            txtPeriod.TabIndex = 0;
            // 
            // employeeField
            // 
            employeeField.ColumnCount = 1;
            employeeField.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            employeeField.Controls.Add(lblEmployee, 0, 0);
            employeeField.Controls.Add(cmbEmployee, 0, 1);
            employeeField.Dock = DockStyle.Fill;
            employeeField.Location = new Point(483, 7);
            employeeField.Name = "employeeField";
            employeeField.Padding = new Padding(3);
            employeeField.RowCount = 2;
            employeeField.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            employeeField.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            employeeField.Size = new Size(309, 46);
            employeeField.TabIndex = 1;
            // 
            // lblEmployee
            // 
            lblEmployee.AutoSize = true;
            lblEmployee.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblEmployee.ForeColor = Color.FromArgb(100, 116, 139);
            lblEmployee.Location = new Point(6, 3);
            lblEmployee.Name = "lblEmployee";
            lblEmployee.Size = new Size(64, 13);
            lblEmployee.TabIndex = 0;
            lblEmployee.Text = "EMPLOYEE";
            // 
            // cmbEmployee
            // 
            cmbEmployee.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbEmployee.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbEmployee.Dock = DockStyle.Fill;
            cmbEmployee.Location = new Point(6, 24);
            cmbEmployee.Name = "cmbEmployee";
            cmbEmployee.Size = new Size(297, 23);
            cmbEmployee.TabIndex = 1;
            // 
            // designationField
            // 
            designationField.ColumnCount = 1;
            designationField.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            designationField.Controls.Add(lblDesignation, 0, 0);
            designationField.Controls.Add(txtDesignation, 0, 1);
            designationField.Dock = DockStyle.Fill;
            designationField.Location = new Point(11, 59);
            designationField.Name = "designationField";
            designationField.Padding = new Padding(3);
            designationField.RowCount = 2;
            designationField.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            designationField.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            designationField.Size = new Size(466, 46);
            designationField.TabIndex = 2;
            // 
            // lblDesignation
            // 
            lblDesignation.AutoSize = true;
            lblDesignation.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblDesignation.ForeColor = Color.FromArgb(100, 116, 139);
            lblDesignation.Location = new Point(6, 3);
            lblDesignation.Name = "lblDesignation";
            lblDesignation.Size = new Size(80, 13);
            lblDesignation.TabIndex = 0;
            lblDesignation.Text = "DESIGNATION";
            // 
            // txtDesignation
            // 
            txtDesignation.Dock = DockStyle.Fill;
            txtDesignation.Location = new Point(6, 24);
            txtDesignation.Name = "txtDesignation";
            txtDesignation.ReadOnly = true;
            txtDesignation.Size = new Size(454, 23);
            txtDesignation.TabIndex = 2;
            // 
            // employeeIdField
            // 
            employeeIdField.ColumnCount = 1;
            employeeIdField.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            employeeIdField.Controls.Add(lblEmployeeId, 0, 0);
            employeeIdField.Controls.Add(txtEmployeeId, 0, 1);
            employeeIdField.Dock = DockStyle.Fill;
            employeeIdField.Location = new Point(483, 59);
            employeeIdField.Name = "employeeIdField";
            employeeIdField.Padding = new Padding(3);
            employeeIdField.RowCount = 2;
            employeeIdField.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            employeeIdField.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            employeeIdField.Size = new Size(309, 46);
            employeeIdField.TabIndex = 3;
            // 
            // lblEmployeeId
            // 
            lblEmployeeId.AutoSize = true;
            lblEmployeeId.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblEmployeeId.ForeColor = Color.FromArgb(100, 116, 139);
            lblEmployeeId.Location = new Point(6, 3);
            lblEmployeeId.Name = "lblEmployeeId";
            lblEmployeeId.Size = new Size(46, 13);
            lblEmployeeId.TabIndex = 0;
            lblEmployeeId.Text = "I.D. NO.";
            // 
            // txtEmployeeId
            // 
            txtEmployeeId.Dock = DockStyle.Fill;
            txtEmployeeId.Location = new Point(6, 24);
            txtEmployeeId.Name = "txtEmployeeId";
            txtEmployeeId.ReadOnly = true;
            txtEmployeeId.Size = new Size(297, 23);
            txtEmployeeId.TabIndex = 3;
            // 
            // daysWorkedField
            // 
            daysWorkedField.ColumnCount = 1;
            daysWorkedField.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            daysWorkedField.Controls.Add(lblDaysWorked, 0, 0);
            daysWorkedField.Controls.Add(txtDaysWorked, 0, 1);
            daysWorkedField.Dock = DockStyle.Fill;
            daysWorkedField.Location = new Point(798, 59);
            daysWorkedField.Name = "daysWorkedField";
            daysWorkedField.Padding = new Padding(3);
            daysWorkedField.RowCount = 2;
            daysWorkedField.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            daysWorkedField.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            daysWorkedField.Size = new Size(162, 46);
            daysWorkedField.TabIndex = 4;
            // 
            // lblDaysWorked
            // 
            lblDaysWorked.AutoSize = true;
            lblDaysWorked.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblDaysWorked.ForeColor = Color.FromArgb(100, 116, 139);
            lblDaysWorked.Location = new Point(6, 3);
            lblDaysWorked.Name = "lblDaysWorked";
            lblDaysWorked.Size = new Size(85, 13);
            lblDaysWorked.TabIndex = 0;
            lblDaysWorked.Text = "DAYS WORKED";
            // 
            // txtDaysWorked
            // 
            txtDaysWorked.Dock = DockStyle.Fill;
            txtDaysWorked.Location = new Point(6, 24);
            txtDaysWorked.Name = "txtDaysWorked";
            txtDaysWorked.PlaceholderText = "0";
            txtDaysWorked.Size = new Size(150, 23);
            txtDaysWorked.TabIndex = 4;
            // 
            // periodStartField
            // 
            periodStartField.ColumnCount = 1;
            periodStartField.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            periodStartField.Controls.Add(lblPeriodStart, 0, 0);
            periodStartField.Controls.Add(dtpPeriodStart, 0, 1);
            periodStartField.Dock = DockStyle.Fill;
            periodStartField.Location = new Point(11, 111);
            periodStartField.Name = "periodStartField";
            periodStartField.Padding = new Padding(3);
            periodStartField.RowCount = 2;
            periodStartField.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            periodStartField.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            periodStartField.Size = new Size(466, 51);
            periodStartField.TabIndex = 5;
            // 
            // lblPeriodStart
            // 
            lblPeriodStart.AutoSize = true;
            lblPeriodStart.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblPeriodStart.ForeColor = Color.FromArgb(100, 116, 139);
            lblPeriodStart.Location = new Point(6, 3);
            lblPeriodStart.Name = "lblPeriodStart";
            lblPeriodStart.Size = new Size(81, 13);
            lblPeriodStart.TabIndex = 0;
            lblPeriodStart.Text = "PERIOD START";
            // 
            // dtpPeriodStart
            // 
            dtpPeriodStart.Dock = DockStyle.Fill;
            dtpPeriodStart.Format = DateTimePickerFormat.Short;
            dtpPeriodStart.Location = new Point(6, 24);
            dtpPeriodStart.Name = "dtpPeriodStart";
            dtpPeriodStart.Size = new Size(454, 23);
            dtpPeriodStart.TabIndex = 5;
            // 
            // periodEndField
            // 
            periodEndField.ColumnCount = 1;
            periodEndField.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            periodEndField.Controls.Add(lblPeriodEnd, 0, 0);
            periodEndField.Controls.Add(dtpPeriodEnd, 0, 1);
            periodEndField.Dock = DockStyle.Fill;
            periodEndField.Location = new Point(483, 111);
            periodEndField.Name = "periodEndField";
            periodEndField.Padding = new Padding(3);
            periodEndField.RowCount = 2;
            periodEndField.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            periodEndField.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            periodEndField.Size = new Size(309, 51);
            periodEndField.TabIndex = 6;
            // 
            // lblPeriodEnd
            // 
            lblPeriodEnd.AutoSize = true;
            lblPeriodEnd.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblPeriodEnd.ForeColor = Color.FromArgb(100, 116, 139);
            lblPeriodEnd.Location = new Point(6, 3);
            lblPeriodEnd.Name = "lblPeriodEnd";
            lblPeriodEnd.Size = new Size(72, 13);
            lblPeriodEnd.TabIndex = 0;
            lblPeriodEnd.Text = "PERIOD END";
            // 
            // dtpPeriodEnd
            // 
            dtpPeriodEnd.Dock = DockStyle.Fill;
            dtpPeriodEnd.Format = DateTimePickerFormat.Short;
            dtpPeriodEnd.Location = new Point(6, 24);
            dtpPeriodEnd.Name = "dtpPeriodEnd";
            dtpPeriodEnd.Size = new Size(297, 23);
            dtpPeriodEnd.TabIndex = 6;
            // 
            // recordsLayout
            // 
            recordsLayout.ColumnCount = 2;
            recordsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            recordsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            recordsLayout.Controls.Add(overtimeSection, 0, 0);
            recordsLayout.Controls.Add(attendanceSection, 1, 0);
            recordsLayout.Dock = DockStyle.Fill;
            recordsLayout.Location = new Point(19, 194);
            recordsLayout.Name = "recordsLayout";
            recordsLayout.Padding = new Padding(4);
            recordsLayout.RowCount = 1;
            recordsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            recordsLayout.Size = new Size(1142, 202);
            recordsLayout.TabIndex = 1;
            // 
            // overtimeSection
            // 
            overtimeSection.BackColor = Color.White;
            overtimeSection.ColumnCount = 1;
            overtimeSection.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            overtimeSection.Controls.Add(lblOvertimeHeading, 0, 0);
            overtimeSection.Controls.Add(dgvApprovedOvertime, 0, 1);
            overtimeSection.Dock = DockStyle.Fill;
            overtimeSection.Location = new Point(7, 7);
            overtimeSection.Name = "overtimeSection";
            overtimeSection.Padding = new Padding(10);
            overtimeSection.RowCount = 2;
            overtimeSection.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            overtimeSection.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            overtimeSection.Size = new Size(561, 188);
            overtimeSection.TabIndex = 0;
            // 
            // lblOvertimeHeading
            // 
            lblOvertimeHeading.Dock = DockStyle.Fill;
            lblOvertimeHeading.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblOvertimeHeading.ForeColor = Color.Navy;
            lblOvertimeHeading.Location = new Point(13, 10);
            lblOvertimeHeading.Name = "lblOvertimeHeading";
            lblOvertimeHeading.Size = new Size(535, 36);
            lblOvertimeHeading.TabIndex = 0;
            lblOvertimeHeading.Text = "APPROVED OVERTIME — select requests; enter payout in OT Regular Day";
            lblOvertimeHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvApprovedOvertime
            // 
            dgvApprovedOvertime.Dock = DockStyle.Fill;
            dgvApprovedOvertime.Location = new Point(13, 49);
            dgvApprovedOvertime.Name = "dgvApprovedOvertime";
            dgvApprovedOvertime.Size = new Size(535, 126);
            dgvApprovedOvertime.TabIndex = 1;
            // 
            // attendanceSection
            // 
            attendanceSection.ColumnCount = 1;
            attendanceSection.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            attendanceSection.Controls.Add(attendanceHeading, 0, 0);
            attendanceSection.Controls.Add(chkAttendanceReviewed, 0, 1);
            attendanceSection.Controls.Add(dgvPeriodAttendance, 0, 2);
            attendanceSection.Dock = DockStyle.Fill;
            attendanceSection.Location = new Point(574, 7);
            attendanceSection.Name = "attendanceSection";
            attendanceSection.Padding = new Padding(4);
            attendanceSection.RowCount = 3;
            attendanceSection.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            attendanceSection.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            attendanceSection.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            attendanceSection.Size = new Size(561, 188);
            attendanceSection.TabIndex = 1;
            // 
            // attendanceHeading
            // 
            attendanceHeading.ColumnCount = 2;
            attendanceHeading.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            attendanceHeading.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            attendanceHeading.Controls.Add(lblAttendanceSummary, 0, 0);
            attendanceHeading.Controls.Add(btnAttendanceSettings, 1, 0);
            attendanceHeading.Dock = DockStyle.Fill;
            attendanceHeading.Location = new Point(7, 7);
            attendanceHeading.Name = "attendanceHeading";
            attendanceHeading.RowCount = 1;
            attendanceHeading.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            attendanceHeading.Size = new Size(547, 30);
            attendanceHeading.TabIndex = 0;
            // 
            // lblAttendanceSummary
            // 
            lblAttendanceSummary.Dock = DockStyle.Fill;
            lblAttendanceSummary.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAttendanceSummary.ForeColor = Color.FromArgb(30, 58, 95);
            lblAttendanceSummary.Location = new Point(3, 0);
            lblAttendanceSummary.Name = "lblAttendanceSummary";
            lblAttendanceSummary.Size = new Size(431, 30);
            lblAttendanceSummary.TabIndex = 0;
            lblAttendanceSummary.Text = "ATTENDANCE — select employee and period to review punches";
            lblAttendanceSummary.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnAttendanceSettings
            // 
            btnAttendanceSettings.Dock = DockStyle.Fill;
            btnAttendanceSettings.FlatStyle = FlatStyle.Flat;
            btnAttendanceSettings.Font = new Font("Segoe UI", 8F);
            btnAttendanceSettings.Location = new Point(440, 3);
            btnAttendanceSettings.Name = "btnAttendanceSettings";
            btnAttendanceSettings.Size = new Size(104, 24);
            btnAttendanceSettings.TabIndex = 1;
            btnAttendanceSettings.Text = "Schedule / Holidays";
            // 
            // chkAttendanceReviewed
            // 
            chkAttendanceReviewed.Dock = DockStyle.Fill;
            chkAttendanceReviewed.Enabled = false;
            chkAttendanceReviewed.Location = new Point(7, 43);
            chkAttendanceReviewed.Name = "chkAttendanceReviewed";
            chkAttendanceReviewed.Size = new Size(547, 22);
            chkAttendanceReviewed.TabIndex = 1;
            chkAttendanceReviewed.Text = "I reviewed this attendance summary for payroll.";
            // 
            // dgvPeriodAttendance
            // 
            dgvPeriodAttendance.AllowUserToAddRows = false;
            dgvPeriodAttendance.AllowUserToDeleteRows = false;
            dgvPeriodAttendance.Dock = DockStyle.Fill;
            dgvPeriodAttendance.Location = new Point(7, 71);
            dgvPeriodAttendance.Name = "dgvPeriodAttendance";
            dgvPeriodAttendance.ReadOnly = true;
            dgvPeriodAttendance.Size = new Size(547, 110);
            dgvPeriodAttendance.TabIndex = 2;
            // 
            // mainLayout
            // 
            mainLayout.BackColor = Color.FromArgb(244, 247, 251);
            mainLayout.ColumnCount = 2;
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            mainLayout.Controls.Add(earningsSection, 0, 0);
            mainLayout.Controls.Add(deductionsSection, 1, 0);
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.Location = new Point(19, 402);
            mainLayout.Name = "mainLayout";
            mainLayout.RowCount = 1;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.Size = new Size(1142, 274);
            mainLayout.TabIndex = 1;
            // 
            // earningsSection
            // 
            earningsSection.BackColor = Color.White;
            earningsSection.ColumnCount = 1;
            earningsSection.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            earningsSection.Controls.Add(lblEarningsHeading, 0, 0);
            earningsSection.Controls.Add(dgvEarnings, 0, 1);
            earningsSection.Dock = DockStyle.Fill;
            earningsSection.Location = new Point(3, 3);
            earningsSection.Name = "earningsSection";
            earningsSection.Padding = new Padding(10);
            earningsSection.RowCount = 2;
            earningsSection.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            earningsSection.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            earningsSection.Size = new Size(565, 268);
            earningsSection.TabIndex = 0;
            // 
            // lblEarningsHeading
            // 
            lblEarningsHeading.Dock = DockStyle.Fill;
            lblEarningsHeading.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEarningsHeading.ForeColor = Color.FromArgb(30, 58, 95);
            lblEarningsHeading.Location = new Point(13, 10);
            lblEarningsHeading.Name = "lblEarningsHeading";
            lblEarningsHeading.Size = new Size(539, 28);
            lblEarningsHeading.TabIndex = 0;
            lblEarningsHeading.Text = "EARNINGS";
            lblEarningsHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvEarnings
            // 
            dgvEarnings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEarnings.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(30, 58, 95);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvEarnings.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvEarnings.ColumnHeadersHeight = 36;
            dgvEarnings.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4 });
            dgvEarnings.Dock = DockStyle.Fill;
            dgvEarnings.EnableHeadersVisualStyles = false;
            dgvEarnings.GridColor = Color.FromArgb(226, 232, 240);
            dgvEarnings.Location = new Point(13, 41);
            dgvEarnings.Name = "dgvEarnings";
            dgvEarnings.RowHeadersVisible = false;
            dgvEarnings.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvEarnings.Size = new Size(539, 214);
            dgvEarnings.TabIndex = 1;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Description";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Amount";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Monthly Rate";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Daily Rate";
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // deductionsSection
            // 
            deductionsSection.BackColor = Color.White;
            deductionsSection.ColumnCount = 1;
            deductionsSection.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            deductionsSection.Controls.Add(lblDeductionsHeading, 0, 0);
            deductionsSection.Controls.Add(dgvDeductions, 0, 1);
            deductionsSection.Dock = DockStyle.Fill;
            deductionsSection.Location = new Point(574, 3);
            deductionsSection.Name = "deductionsSection";
            deductionsSection.Padding = new Padding(10);
            deductionsSection.RowCount = 2;
            deductionsSection.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            deductionsSection.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            deductionsSection.Size = new Size(565, 268);
            deductionsSection.TabIndex = 1;
            // 
            // lblDeductionsHeading
            // 
            lblDeductionsHeading.Dock = DockStyle.Fill;
            lblDeductionsHeading.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDeductionsHeading.ForeColor = Color.FromArgb(30, 58, 95);
            lblDeductionsHeading.Location = new Point(13, 10);
            lblDeductionsHeading.Name = "lblDeductionsHeading";
            lblDeductionsHeading.Size = new Size(539, 28);
            lblDeductionsHeading.TabIndex = 0;
            lblDeductionsHeading.Text = "DEDUCTIONS";
            lblDeductionsHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvDeductions
            // 
            dgvDeductions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDeductions.BackgroundColor = Color.White;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(30, 58, 95);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvDeductions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvDeductions.ColumnHeadersHeight = 36;
            dgvDeductions.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7 });
            dgvDeductions.Dock = DockStyle.Fill;
            dgvDeductions.EnableHeadersVisualStyles = false;
            dgvDeductions.GridColor = Color.FromArgb(226, 232, 240);
            dgvDeductions.Location = new Point(13, 41);
            dgvDeductions.Name = "dgvDeductions";
            dgvDeductions.RowHeadersVisible = false;
            dgvDeductions.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvDeductions.Size = new Size(539, 214);
            dgvDeductions.TabIndex = 1;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "Description";
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.HeaderText = "Percentage (%)";
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.HeaderText = "Amount";
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            // 
            // footerLayout
            // 
            footerLayout.ColumnCount = 2;
            footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            footerLayout.Controls.Add(lblGrossTotal, 0, 0);
            footerLayout.Controls.Add(lblDeductionTotal, 0, 1);
            footerLayout.Controls.Add(lblNetPay, 0, 2);
            footerLayout.Controls.Add(buttonPanel, 1, 2);
            footerLayout.Dock = DockStyle.Fill;
            footerLayout.Location = new Point(19, 682);
            footerLayout.Name = "footerLayout";
            footerLayout.Padding = new Padding(4);
            footerLayout.RowCount = 3;
            footerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
            footerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
            footerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
            footerLayout.Size = new Size(1142, 149);
            footerLayout.TabIndex = 2;
            // 
            // lblGrossTotal
            // 
            lblGrossTotal.AutoSize = true;
            lblGrossTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGrossTotal.ForeColor = Color.FromArgb(55, 65, 81);
            lblGrossTotal.Location = new Point(7, 4);
            lblGrossTotal.Name = "lblGrossTotal";
            lblGrossTotal.Size = new Size(120, 19);
            lblGrossTotal.TabIndex = 0;
            lblGrossTotal.Text = "Gross Pay: ₱0.00";
            // 
            // lblDeductionTotal
            // 
            lblDeductionTotal.AutoSize = true;
            lblDeductionTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDeductionTotal.ForeColor = Color.FromArgb(55, 65, 81);
            lblDeductionTotal.Location = new Point(7, 50);
            lblDeductionTotal.Name = "lblDeductionTotal";
            lblDeductionTotal.Size = new Size(165, 19);
            lblDeductionTotal.TabIndex = 1;
            lblDeductionTotal.Text = "Total Deductions: ₱0.00";
            // 
            // lblNetPay
            // 
            lblNetPay.AutoSize = true;
            lblNetPay.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblNetPay.ForeColor = Color.FromArgb(21, 128, 61);
            lblNetPay.Location = new Point(7, 96);
            lblNetPay.Name = "lblNetPay";
            lblNetPay.Size = new Size(171, 30);
            lblNetPay.TabIndex = 2;
            lblNetPay.Text = "NET PAY: ₱0.00";
            // 
            // buttonPanel
            // 
            buttonPanel.Controls.Add(btnCancel);
            buttonPanel.Controls.Add(btnSave);
            buttonPanel.Dock = DockStyle.Fill;
            buttonPanel.FlowDirection = FlowDirection.RightToLeft;
            buttonPanel.Location = new Point(800, 99);
            buttonPanel.Name = "buttonPanel";
            buttonPanel.Size = new Size(335, 43);
            buttonPanel.TabIndex = 3;
            buttonPanel.WrapContents = false;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.BackColor = Color.White;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F);
            btnCancel.Location = new Point(227, 3);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(105, 42);
            btnCancel.TabIndex = 0;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.BackColor = Color.FromArgb(37, 99, 235);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(56, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(165, 42);
            btnSave.TabIndex = 1;
            btnSave.Text = "Issue Paycheck";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // ManualPayrollEntryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 251);
            ClientSize = new Size(1180, 850);
            Controls.Add(rootLayout);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(900, 700);
            Name = "ManualPayrollEntryForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Manual Semi-Monthly Payroll Entry";
            rootLayout.ResumeLayout(false);
            headerLayout.ResumeLayout(false);
            periodField.ResumeLayout(false);
            periodField.PerformLayout();
            employeeField.ResumeLayout(false);
            employeeField.PerformLayout();
            designationField.ResumeLayout(false);
            designationField.PerformLayout();
            employeeIdField.ResumeLayout(false);
            employeeIdField.PerformLayout();
            daysWorkedField.ResumeLayout(false);
            daysWorkedField.PerformLayout();
            periodStartField.ResumeLayout(false);
            periodStartField.PerformLayout();
            periodEndField.ResumeLayout(false);
            periodEndField.PerformLayout();
            recordsLayout.ResumeLayout(false);
            overtimeSection.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvApprovedOvertime).EndInit();
            attendanceSection.ResumeLayout(false);
            attendanceHeading.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPeriodAttendance).EndInit();
            mainLayout.ResumeLayout(false);
            earningsSection.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEarnings).EndInit();
            deductionsSection.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDeductions).EndInit();
            footerLayout.ResumeLayout(false);
            footerLayout.PerformLayout();
            buttonPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Control CreatePeriodRecordsSection()
        {
            var recordsLayout = new TableLayoutPanel
            {
                ColumnCount = 2,
                RowCount = 1,
                Dock = DockStyle.Fill,
                Padding = new Padding(4)
            };
            recordsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            recordsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            recordsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            ConfigureGrid(dgvApprovedOvertime);
            dgvApprovedOvertime.AllowUserToAddRows = false;
            dgvApprovedOvertime.AllowUserToDeleteRows = false;
            dgvApprovedOvertime.Name = "dgvApprovedOvertime";

            recordsLayout.Controls.Add(CreateRecordSection(
                "APPROVED OVERTIME — select requests; enter payout in OT Regular Day", dgvApprovedOvertime), 0, 0);
            lblAttendanceSummary = new Label
            {
                Text = "ATTENDANCE — select employee and period to review punches",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 95),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            recordsLayout.Controls.Add(CreateAttendanceSection(), 1, 0);
            return recordsLayout;
        }

        private Panel CreateAttendanceSection()
        {
            var section = new TableLayoutPanel
            {
                ColumnCount = 1,
                RowCount = 3,
                Dock = DockStyle.Fill,
                Padding = new Padding(4)
            };
            section.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            section.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            section.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            section.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var heading = new TableLayoutPanel
            {
                ColumnCount = 2,
                RowCount = 1,
                Dock = DockStyle.Fill
            };
            heading.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            heading.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            lblAttendanceSummary.Dock = DockStyle.Fill;
            lblAttendanceSummary.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAttendanceSummary.ForeColor = Color.FromArgb(30, 58, 95);
            btnAttendanceSettings.Text = "Schedule / Holidays";
            btnAttendanceSettings.Dock = DockStyle.Fill;
            btnAttendanceSettings.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnAttendanceSettings.FlatStyle = FlatStyle.Flat;
            btnAttendanceSettings.Font = new Font("Segoe UI", 8F);
            btnAttendanceSettings.UseVisualStyleBackColor = false;
            heading.Controls.Add(lblAttendanceSummary, 0, 0);
            heading.Controls.Add(btnAttendanceSettings, 1, 0);

            chkAttendanceReviewed.Text = "I reviewed this attendance summary for payroll.";
            chkAttendanceReviewed.Dock = DockStyle.Fill;
            chkAttendanceReviewed.Enabled = false;
            ConfigureGrid(dgvPeriodAttendance);
            dgvPeriodAttendance.AllowUserToAddRows = false;
            dgvPeriodAttendance.AllowUserToDeleteRows = false;
            dgvPeriodAttendance.ReadOnly = true;
            dgvPeriodAttendance.Name = "dgvPeriodAttendance";

            section.Controls.Add(heading, 0, 0);
            section.Controls.Add(chkAttendanceReviewed, 0, 1);
            section.Controls.Add(dgvPeriodAttendance, 0, 2);
            return section;
        }

        private Panel CreateRecordSection(string title, DataGridView grid)
        {
            return CreateRecordSection(new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.Navy,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, grid);
        }

        private Panel CreateRecordSection(Label heading, DataGridView grid)
        {
            var section = new TableLayoutPanel
            {
                BackColor = Color.White,
                ColumnCount = 1,
                RowCount = 2,
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };
            section.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            section.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            section.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            section.Controls.Add(heading, 0, 0);
            section.Controls.Add(grid, 0, 1);
            return section;
        }

        private Panel CreateSection(string title, DataGridView grid)
        {
            var section = new TableLayoutPanel
            {
                BackColor = Color.White,
                ColumnCount = 1,
                RowCount = 2,
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                Name = title == "EARNINGS" ? "earningsSection" : "deductionsSection"
            };
            section.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            section.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            section.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var heading = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 95),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            ConfigureGrid(grid);
            section.Controls.Add(heading, 0, 0);
            section.Controls.Add(grid, 0, 1);
            return section;
        }

        private void ConfigureGrid(DataGridView grid)
        {
            grid.AllowUserToAddRows = true;
            grid.AllowUserToDeleteRows = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 58, 95);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            grid.ColumnHeadersHeight = 36;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
            grid.DefaultCellStyle.Padding = new Padding(6, 3, 6, 3);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 58, 95);
            grid.Dock = DockStyle.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = Color.FromArgb(226, 232, 240);
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 30;
            grid.SelectionMode = DataGridViewSelectionMode.CellSelect;
            grid.RowsDefaultCellStyle.BackColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        private Panel CreateFooter()
        {
            var footer = new TableLayoutPanel
            {
                ColumnCount = 2,
                RowCount = 3,
                Dock = DockStyle.Fill,
                Padding = new Padding(4)
            };
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            footer.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
            footer.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
            footer.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
            footer.Controls.Add(lblGrossTotal, 0, 0);
            footer.Controls.Add(lblDeductionTotal, 0, 1);
            footer.Controls.Add(lblNetPay, 0, 2);

            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false
            };
            buttonPanel.Controls.Add(btnCancel);
            buttonPanel.Controls.Add(btnSave);
            footer.Controls.Add(buttonPanel, 1, 2);
            return footer;
        }

        private void AddHeaderField(string labelText, Control control, int column, int row)
        {
            var panel = new TableLayoutPanel
            {
                ColumnCount = 1,
                RowCount = 2,
                Dock = DockStyle.Fill,
                Padding = new Padding(3)
            };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            control.Font = new Font("Segoe UI", 10F);
            panel.Controls.Add(new Label
            {
                Text = labelText,
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 116, 139)
            }, 0, 0);
            panel.Controls.Add(control, 0, 1);
            headerLayout.Controls.Add(panel, column, row);
        }

        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
    }
}
