using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class ManualPayrollEntryForm : Form
    {
        private bool updatingDeductionAmount;
        private bool updatingEarningRates;
        private bool attendancePreviewLoaded;
        private string attendanceFingerprint = "";
        private int lateMinutesInPeriod;
        private readonly TextBox txtLateDeductionRate = new();
        private int paycheckId;
        private readonly int? correctionOfId;
        private readonly string correctionReason;

        public ManualPayrollEntryForm() : this(null, "")
        {
        }

        public ManualPayrollEntryForm(int? correctionOfId, string correctionReason)
        {
            this.correctionOfId = correctionOfId;
            this.correctionReason = correctionReason;
            InitializeComponent();
            AddHeaderField("LATE RATE (₱/MIN)", txtLateDeductionRate, 2, 2);
            txtLateDeductionRate.PlaceholderText = "e.g. 1.00";
            txtLateDeductionRate.TextChanged += (_, _) => UpdateLateDeductionAmount();
            txtLateDeductionRate.Validated += (_, _) => UpdateLateDeductionAmount();
            WindowState = FormWindowState.Maximized;
            ConfigureGrid(dgvApprovedOvertime);
            ConfigureGrid(dgvPeriodAttendance);
            dgvApprovedOvertime.AllowUserToAddRows = false;
            dgvApprovedOvertime.AllowUserToDeleteRows = false;
            dgvPeriodAttendance.AllowUserToAddRows = false;
            dgvPeriodAttendance.AllowUserToDeleteRows = false;
            dgvPeriodAttendance.ReadOnly = true;
            ConfigureEarningsGrid();
            ConfigureDeductionsGrid();
            SetDefaultPeriod();

            Load += ManualPayrollEntryForm_Load;
            cmbEmployee.SelectedIndexChanged += cmbEmployee_SelectedIndexChanged;
            dtpPeriodStart.ValueChanged += (_, _) => PeriodSelectionChanged();
            dtpPeriodEnd.ValueChanged += (_, _) => PeriodSelectionChanged();
            dgvApprovedOvertime.CurrentCellDirtyStateChanged += DgvApprovedOvertime_CurrentCellDirtyStateChanged;
            dgvEarnings.CellValueChanged += dgvEarnings_CellValueChanged;
            dgvEarnings.CellEndEdit += dgvEarnings_CellEndEdit;
            dgvEarnings.RowsAdded += (_, _) => RecalculateTotals();
            dgvEarnings.RowsRemoved += (_, _) => RecalculateTotals();
            dgvDeductions.CellValueChanged += dgvDeductions_CellValueChanged;
            dgvDeductions.CellEndEdit += dgvDeductions_CellEndEdit;
            dgvDeductions.RowsAdded += (_, _) => RecalculateTotals();
            dgvDeductions.RowsRemoved += (_, _) => RecalculateTotals();
            txtDaysWorked.Validating += txtDaysWorked_Validating;
            btnAttendanceSettings.Click += btnAttendanceSettings_Click;
            btnSave.Click += btnSave_Click;
            btnCancel.Click += (_, _) => Close();
        }

        private void ConfigureEarningsGrid()
        {
            dgvEarnings.Columns[0].Name = "Description";
            dgvEarnings.Columns[1].Name = "Amount";
            dgvEarnings.Columns[2].Name = "MonthlyRate";
            dgvEarnings.Columns[3].Name = "DailyRate";

            dgvEarnings.Rows.Add("Basic Taxable Salary", "", "", "");
            dgvEarnings.Rows.Add("De Minimis / Non-Taxable", "", "", "");
            dgvEarnings.Rows.Add("OT Regular Day", "", "", "");
            dgvEarnings.Rows.Add("OT Rest Day", "", "", "");
            dgvEarnings.Rows.Add("OT Holiday", "", "", "");
            dgvEarnings.Rows.Add("Leave Pay", "", "", "");
            dgvEarnings.Rows.Add("Payroll Adjustment", "", "", "");
            dgvEarnings.Dock = DockStyle.Top;
            dgvEarnings.Height = dgvEarnings.ColumnHeadersHeight +
                dgvEarnings.Rows.Count * dgvEarnings.RowTemplate.Height + 2;
        }

        private void ConfigureDeductionsGrid()
        {
            dgvDeductions.Columns[0].Name = "Description";
            dgvDeductions.Columns[1].Name = "Percentage";
            dgvDeductions.Columns[2].Name = "Amount";

            dgvDeductions.Rows.Add("Withholding Tax", "", "");
            dgvDeductions.Rows.Add("Pag-IBIG", "", "");
            dgvDeductions.Rows.Add("SSS", "", "");
            dgvDeductions.Rows.Add("PhilHealth", "", "");
            dgvDeductions.Rows.Add("Late Deduction", "", "");
            DataGridViewRow lateDeductionRow = dgvDeductions.Rows[dgvDeductions.Rows.Count - 1];
            lateDeductionRow.Cells["Percentage"].ReadOnly = true;
            lateDeductionRow.Cells["Amount"].ReadOnly = true;
            dgvDeductions.Dock = DockStyle.Top;
            dgvDeductions.Height = dgvDeductions.ColumnHeadersHeight +
                dgvDeductions.Rows.Count * dgvDeductions.RowTemplate.Height + 2;
        }

        private void SetDefaultPeriod()
        {
            DateTime today = DateTime.Today;
            int startDay = today.Day <= 15 ? 1 : 16;
            int endDay = today.Day <= 15 ? 15 : DateTime.DaysInMonth(today.Year, today.Month);
            dtpPeriodStart.Value = new DateTime(today.Year, today.Month, startDay);
            dtpPeriodEnd.Value = new DateTime(today.Year, today.Month, endDay);
            UpdatePeriodText();
        }

        private void ManualPayrollEntryForm_Load(object? sender, EventArgs e)
        {
            try
            {
                DataTable employees = DatabaseAccessHelper.GetEmployees();
                cmbEmployee.DataSource = employees;
                cmbEmployee.DisplayMember = "name";
                cmbEmployee.ValueMember = "id";
                cmbEmployee.SelectedIndex = -1;
                if (correctionOfId.HasValue)
                {
                    DataRow source = PayrollHelper.GetCorrectionSource(correctionOfId.Value);
                    dtpPeriodStart.Value = Convert.ToDateTime(source["period_start"]);
                    dtpPeriodEnd.Value = Convert.ToDateTime(source["period_end"]);
                    txtPeriod.Text = Convert.ToString(source["pay_period"]) ?? "";
                    cmbEmployee.SelectedValue = Convert.ToInt32(source["employee_id"]);
                    cmbEmployee.Enabled = false;
                    dtpPeriodStart.Enabled = false;
                    dtpPeriodEnd.Enabled = false;
                    txtPeriod.ReadOnly = true;
                    bool isPaidAdjustment = string.Equals(Convert.ToString(source["status"]), "Paid", StringComparison.Ordinal);
                    string correctionMode = isPaidAdjustment
                        ? "Enter only the additional adjustment amounts; the original paid paycheck remains unchanged."
                        : "Enter the full replacement paycheck; the voided paycheck remains unchanged.";
                    MessageBox.Show("This new paycheck is linked to original paycheck #" + correctionOfId.Value + ". " +
                        correctionMode + Environment.NewLine + "Reason: " + correctionReason,
                        isPaidAdjustment ? "Payroll adjustment" : "Payroll replacement",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                RecalculateTotals();
                LoadApprovedOvertime();
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("Could not load employees: " + ex.Message,
                    "Payroll error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private void cmbEmployee_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbEmployee.SelectedItem is not DataRowView employee)
            {
                txtDesignation.Clear();
                txtEmployeeId.Clear();
                dgvApprovedOvertime.DataSource = null;
                dgvPeriodAttendance.DataSource = null;
                txtDaysWorked.Clear();
                lateMinutesInPeriod = 0;
                UpdateLateDeductionAmount();
                attendancePreviewLoaded = false;
                chkAttendanceReviewed.Checked = false;
                chkAttendanceReviewed.Enabled = false;
                lblAttendanceSummary.Text = "ATTENDANCE — select employee and period to review";
                return;
            }

            txtDesignation.Text = Convert.ToString(employee["position"]) ?? "";
            txtEmployeeId.Text = "EMP-" + Convert.ToInt32(employee["id"]).ToString("D3");
            LoadApprovedOvertime();
            LoadPeriodAttendance();
        }

        private void PeriodSelectionChanged()
        {
            UpdatePeriodText();
            LoadApprovedOvertime();
            LoadPeriodAttendance();
        }

        private void UpdatePeriodText()
        {
            txtPeriod.Text = dtpPeriodStart.Value.Date.ToString("MMMM d", CultureInfo.CurrentCulture) + "-" +
                dtpPeriodEnd.Value.Date.ToString("d, yyyy", CultureInfo.CurrentCulture);
        }

        private void LoadApprovedOvertime()
        {
            if (cmbEmployee.SelectedItem is not DataRowView employee ||
                !int.TryParse(Convert.ToString(employee["id"]), out int employeeId) ||
                dtpPeriodStart.Value.Date > dtpPeriodEnd.Value.Date)
            {
                dgvApprovedOvertime.DataSource = null;
                return;
            }

            try
            {
                DataTable approved = PayrollHelper.GetApprovedOvertimeForPeriod(
                    employeeId, dtpPeriodStart.Value.Date, dtpPeriodEnd.Value.Date);
                approved.Columns.Add("include", typeof(bool));
                approved.Columns["include"].SetOrdinal(0);
                foreach (DataRow row in approved.Rows)
                    row["include"] = true;

                dgvApprovedOvertime.DataSource = approved;
                dgvApprovedOvertime.Columns["include"].HeaderText = "Include";
                dgvApprovedOvertime.Columns["include"].FillWeight = 12;
                dgvApprovedOvertime.Columns["id"].Visible = false;
                dgvApprovedOvertime.Columns["ot_date"].HeaderText = "Date";
                dgvApprovedOvertime.Columns["ot_date"].DefaultCellStyle.Format = "MMM d, yyyy";
                dgvApprovedOvertime.Columns["hours"].HeaderText = "Hours";
                dgvApprovedOvertime.Columns["reason"].HeaderText = "Reason";
                dgvApprovedOvertime.Columns["reason"].FillWeight = 55;
            }
            catch (DataAccessException ex)
            {
                dgvApprovedOvertime.DataSource = null;
                MessageBox.Show("Could not load approved overtime: " +
                    (ex.InnerException?.Message ?? ex.Message), "Overtime error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPeriodAttendance()
        {
            attendancePreviewLoaded = false;
            attendanceFingerprint = "";
            chkAttendanceReviewed.Checked = false;
            chkAttendanceReviewed.Enabled = false;

            if (cmbEmployee.SelectedItem is not DataRowView employee ||
                !int.TryParse(Convert.ToString(employee["id"]), out int employeeId) ||
                dtpPeriodStart.Value.Date > dtpPeriodEnd.Value.Date)
            {
                dgvPeriodAttendance.DataSource = null;
                txtDaysWorked.Clear();
                lateMinutesInPeriod = 0;
                UpdateLateDeductionAmount();
                lblAttendanceSummary.Text = "ATTENDANCE — select employee and valid period";
                return;
            }

            try
            {
                AttendanceReconciliation summary = AttendanceReconciliationHelper.LoadForPeriod(
                    employeeId, dtpPeriodStart.Value.Date, dtpPeriodEnd.Value.Date);
                dgvPeriodAttendance.DataSource = summary.Days;
                dgvPeriodAttendance.Columns["work_date"].HeaderText = "Date";
                dgvPeriodAttendance.Columns["work_date"].DefaultCellStyle.Format = "MMM d, yyyy";
                dgvPeriodAttendance.Columns["is_scheduled"].HeaderText = "Scheduled";
                dgvPeriodAttendance.Columns["scheduled_start"].HeaderText = "Shift Start";
                dgvPeriodAttendance.Columns["scheduled_start"].DefaultCellStyle.Format = "hh\\:mm";
                dgvPeriodAttendance.Columns["scheduled_end"].HeaderText = "Shift End";
                dgvPeriodAttendance.Columns["scheduled_end"].DefaultCellStyle.Format = "hh\\:mm";
                dgvPeriodAttendance.Columns["late_minutes"].HeaderText = "Late Minutes";
                dgvPeriodAttendance.Columns["holiday_name"].HeaderText = "Holiday";
                dgvPeriodAttendance.Columns["time_in"].HeaderText = "Clock In";
                dgvPeriodAttendance.Columns["time_in"].DefaultCellStyle.Format = "h:mm tt";
                dgvPeriodAttendance.Columns["time_out"].HeaderText = "Clock Out";
                dgvPeriodAttendance.Columns["time_out"].DefaultCellStyle.Format = "h:mm tt";
                dgvPeriodAttendance.Columns["approved_leave_type"].HeaderText = "Approved Leave";
                dgvPeriodAttendance.Columns["attendance_status"].HeaderText = "Reconciled Status";

                lateMinutesInPeriod = summary.LateMinutes;
                UpdateLateDeductionAmount();
                if (!summary.HasConfiguredSchedule)
                {
                    txtDaysWorked.Clear();
                    lblAttendanceSummary.Text = "SCHEDULE NOT CONFIGURED — use Schedule / Holidays before payroll.";
                    return;
                }

                txtDaysWorked.Text = summary.ScheduledAttendanceDays.ToString(CultureInfo.CurrentCulture);
                lblAttendanceSummary.Text = "Scheduled: " + summary.ScheduledWorkdays +
                    " | Complete punches: " + summary.CompleteAttendanceDays +
                    " | Leave: " + summary.ApprovedLeaveDays +
                    " | Late arrivals: " + summary.LateAttendanceDays +
                    " (" + summary.LateMinutes + " min) | Missing shift times: " + summary.ScheduledDaysWithoutShiftTimes +
                    " | Absences: " + summary.AbsenceDays +
                    " | Incomplete: " + summary.IncompletePunches +
                    " | Holidays: " + summary.HolidayDays +
                    " | Pending punch corrections: " + summary.PendingPunchCorrections + Environment.NewLine +
                    (summary.PendingPunchCorrections > 0
                        ? "Resolve pending punch corrections before issuing payroll."
                        : summary.ScheduledDaysWithoutShiftTimes > 0
                            ? "Configure shift start and end times before relying on late-arrival flags. Enter a manual peso-per-minute rate to calculate the late deduction."
                            : "Enter a manual peso-per-minute rate to calculate the late deduction. Days Worked remains editable.");
                if (summary.PendingPunchCorrections > 0)
                    return;
                attendancePreviewLoaded = true;
                attendanceFingerprint = summary.Fingerprint;
                chkAttendanceReviewed.Enabled = true;
            }
            catch (DataAccessException ex)
            {
                dgvPeriodAttendance.DataSource = null;
                txtDaysWorked.Clear();
                lblAttendanceSummary.Text = "ATTENDANCE — could not load reconciliation";
                lateMinutesInPeriod = 0;
                UpdateLateDeductionAmount();
                MessageBox.Show("Could not load attendance reconciliation: " +
                    (ex.InnerException?.Message ?? ex.Message), "Attendance error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentException ex)
            {
                dgvPeriodAttendance.DataSource = null;
                txtDaysWorked.Clear();
                lateMinutesInPeriod = 0;
                UpdateLateDeductionAmount();
                lblAttendanceSummary.Text = "ATTENDANCE — invalid payroll period";
                MessageBox.Show(ex.Message, "Invalid payroll period",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAttendanceSettings_Click(object? sender, EventArgs e)
        {
            using (var settings = new AttendanceConfigurationForm())
                settings.ShowDialog(this);
            LoadPeriodAttendance();
        }

        private void DgvApprovedOvertime_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
        {
            if (dgvApprovedOvertime.IsCurrentCellDirty)
                dgvApprovedOvertime.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private List<int> GetSelectedApprovedOvertimeIds()
        {
            dgvApprovedOvertime.EndEdit();
            var ids = new List<int>();
            foreach (DataGridViewRow row in dgvApprovedOvertime.Rows)
            {
                if (row.IsNewRow || row.Cells["include"].Value is not true)
                    continue;
                ids.Add(Convert.ToInt32(row.Cells["id"].Value));
            }
            return ids;
        }

        private void dgvEarnings_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (updatingEarningRates || e.RowIndex < 0 || e.RowIndex >= dgvEarnings.Rows.Count)
                return;

            DataGridViewRow row = dgvEarnings.Rows[e.RowIndex];
            if (row.IsNewRow)
                return;

            if (e.ColumnIndex == dgvEarnings.Columns["Amount"].Index)
            {
                UpdateEarningRates(row);
            }
            else if (e.ColumnIndex == dgvEarnings.Columns["MonthlyRate"].Index ||
                     e.ColumnIndex == dgvEarnings.Columns["DailyRate"].Index)
            {
                var state = row.Tag as EarningEditState ?? new EarningEditState();
                if (e.ColumnIndex == dgvEarnings.Columns["MonthlyRate"].Index)
                    state.MonthlyRateManuallyEdited = true;
                else
                    state.DailyRateManuallyEdited = true;
                row.Tag = state;
            }

            RecalculateTotals();
        }

        private void dgvEarnings_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                RecalculateTotals();
        }

        private void UpdateEarningRates(DataGridViewRow row)
        {
            if (!TryReadOptionalDecimal(row.Cells["Amount"].Value, out decimal semiMonthlyAmount, out bool amountProvided) ||
                !amountProvided)
                return;

            var state = row.Tag as EarningEditState ?? new EarningEditState();
            row.Tag = state;

            decimal monthlyRate = semiMonthlyAmount * 2m;
            decimal dailyRate = monthlyRate / 26m;

            updatingEarningRates = true;
            try
            {
                if (!state.MonthlyRateManuallyEdited)
                    row.Cells["MonthlyRate"].Value = monthlyRate.ToString("0.00", CultureInfo.CurrentCulture);
                if (!state.DailyRateManuallyEdited)
                    row.Cells["DailyRate"].Value = dailyRate.ToString("0.00", CultureInfo.CurrentCulture);
            }
            finally
            {
                updatingEarningRates = false;
            }
        }

        private void dgvDeductions_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (updatingDeductionAmount || e.RowIndex < 0 || e.RowIndex >= dgvDeductions.Rows.Count)
                return;

            DataGridViewRow row = dgvDeductions.Rows[e.RowIndex];
            if (row.IsNewRow)
                return;

            if (e.ColumnIndex == dgvDeductions.Columns["Percentage"].Index)
                CalculatePercentageAmount(row);
            else if (e.ColumnIndex == dgvDeductions.Columns["Amount"].Index)
                row.Tag = true;

            RecalculateTotals();
        }

        private void dgvDeductions_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                RecalculateTotals();
        }

        private void UpdateLateDeductionAmount()
        {
            DataGridViewRow? row = dgvDeductions.Rows
                .Cast<DataGridViewRow>()
                .FirstOrDefault(candidate => !candidate.IsNewRow &&
                    string.Equals(Convert.ToString(candidate.Cells["Description"].Value),
                        "Late Deduction", StringComparison.OrdinalIgnoreCase));
            if (row == null || !TryReadOptionalDecimal(txtLateDeductionRate.Text, out decimal rate, out bool hasRate))
                return;

            decimal amount = decimal.Round((hasRate ? rate : 0m) * lateMinutesInPeriod,
                2, MidpointRounding.AwayFromZero);
            updatingDeductionAmount = true;
            try
            {
                row.Cells["Amount"].Value = amount.ToString("0.00", CultureInfo.CurrentCulture);
            }
            finally
            {
                updatingDeductionAmount = false;
            }
            RecalculateTotals();
        }

        private void CalculatePercentageAmount(DataGridViewRow row)
        {
            if (row.Tag is true)
                return;

            if (!TryReadOptionalDecimal(row.Cells["Percentage"].Value, out decimal percentage, out bool hasPercentage))
                return;

            if (!hasPercentage)
            {
                updatingDeductionAmount = true;
                try
                {
                    row.Cells["Amount"].Value = null;
                }
                finally
                {
                    updatingDeductionAmount = false;
                }
                return;
            }

            percentage = decimal.Round(percentage, 4, MidpointRounding.AwayFromZero);
            decimal gross = CalculateGrossPay();
            decimal amount = decimal.Round(gross * percentage / 100m, 2, MidpointRounding.AwayFromZero);

            updatingDeductionAmount = true;
            try
            {
                row.Cells["Amount"].Value = amount.ToString("0.00", CultureInfo.CurrentCulture);
            }
            finally
            {
                updatingDeductionAmount = false;
            }
        }

        private void RecalculateTotals()
        {
            decimal gross = CalculateGrossPay();
            decimal totalDeductions = 0m;

            foreach (DataGridViewRow row in dgvDeductions.Rows)
            {
                if (row.IsNewRow)
                    continue;

                if (TryReadOptionalDecimal(row.Cells["Percentage"].Value, out decimal percentage, out bool hasPercentage) && hasPercentage && row.Tag is not true)
                {
                    percentage = decimal.Round(percentage, 4, MidpointRounding.AwayFromZero);
                    decimal amount = decimal.Round(gross * percentage / 100m, 2, MidpointRounding.AwayFromZero);
                    updatingDeductionAmount = true;
                    try
                    {
                        row.Cells["Amount"].Value = amount.ToString("0.00", CultureInfo.CurrentCulture);
                    }
                    finally
                    {
                        updatingDeductionAmount = false;
                    }
                }

                if (TryReadOptionalDecimal(row.Cells["Amount"].Value, out decimal deductionAmount, out bool hasAmount) && hasAmount)
                    totalDeductions += decimal.Round(deductionAmount, 2, MidpointRounding.AwayFromZero);
            }

            decimal netPay = gross - totalDeductions;
            lblGrossTotal.Text = "Gross Pay: ₱" + gross.ToString("N2", CultureInfo.CurrentCulture);
            lblDeductionTotal.Text = "Total Deductions: ₱" + totalDeductions.ToString("N2", CultureInfo.CurrentCulture);
            lblNetPay.Text = "NET PAY: ₱" + netPay.ToString("N2", CultureInfo.CurrentCulture);
            lblNetPay.ForeColor = netPay < 0 ? System.Drawing.Color.Firebrick : System.Drawing.Color.DarkGreen;
        }

        private decimal CalculateGrossPay()
        {
            decimal gross = 0m;
            foreach (DataGridViewRow row in dgvEarnings.Rows)
            {
                if (row.IsNewRow)
                    continue;

                if (TryReadOptionalDecimal(row.Cells["Amount"].Value, out decimal amount, out bool hasAmount) && hasAmount)
                    gross += decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
            }

            return decimal.Round(gross, 2, MidpointRounding.AwayFromZero);
        }

        private void txtDaysWorked_Validating(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDaysWorked.Text))
                return;

            if (!int.TryParse(txtDaysWorked.Text, NumberStyles.Integer, CultureInfo.CurrentCulture, out int days) ||
                days < 0 || days > 31)
            {
                MessageBox.Show("Days worked must be a whole number from 0 to 31.",
                    "Invalid attendance", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            dgvEarnings.EndEdit();
            dgvDeductions.EndEdit();

            if (cmbEmployee.SelectedItem is not DataRowView selectedEmployee ||
                !string.Equals(cmbEmployee.Text, Convert.ToString(selectedEmployee["name"]), StringComparison.CurrentCultureIgnoreCase) ||
                !int.TryParse(Convert.ToString(selectedEmployee["id"]), out int employeeId))
            {
                ShowValidation("Select an employee from the employee list.");
                cmbEmployee.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPeriod.Text))
            {
                ShowValidation("Enter a pay period.");
                txtPeriod.Focus();
                return;
            }

            if (dtpPeriodStart.Value.Date > dtpPeriodEnd.Value.Date)
            {
                ShowValidation("The pay period start date must be on or before the end date.");
                dtpPeriodStart.Focus();
                return;
            }

            if (!attendancePreviewLoaded || !chkAttendanceReviewed.Checked)
            {
                ShowValidation("Load and review the attendance reconciliation, then confirm the review before issuing payroll.");
                chkAttendanceReviewed.Focus();
                return;
            }

            if (!int.TryParse(txtDaysWorked.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out int daysWorked) ||
                daysWorked < 0 || daysWorked > 31)
            {
                ShowValidation("Enter a whole number of days from 0 to 31.");
                txtDaysWorked.Focus();
                return;
            }

            if (!TryReadOptionalDecimal(txtLateDeductionRate.Text, out decimal lateDeductionRate, out bool hasLateDeductionRate) ||
                lateDeductionRate < 0)
            {
                ShowValidation("Enter a valid non-negative peso amount for the late deduction rate per minute.");
                txtLateDeductionRate.Focus();
                return;
            }
            lateDeductionRate = decimal.Round(hasLateDeductionRate ? lateDeductionRate : 0m,
                2, MidpointRounding.AwayFromZero);

            List<ManualPayrollLineItem> lines;
            try
            {
                lines = ReadLineItems();
            }
            catch (FormatException ex)
            {
                ShowValidation(ex.Message);
                return;
            }

            if (!lines.Exists(line => line.IsEarning && line.Amount > 0))
            {
                ShowValidation("Enter at least one earning amount.");
                dgvEarnings.Focus();
                return;
            }

            List<int> approvedOvertimeIds = GetSelectedApprovedOvertimeIds();
            if (approvedOvertimeIds.Count > 0)
            {
                ManualPayrollLineItem? overtimeLine = lines.Find(line => line.IsEarning &&
                    line.Description.Equals("OT Regular Day", StringComparison.OrdinalIgnoreCase));
                if (overtimeLine == null || overtimeLine.Amount <= 0)
                {
                    ShowValidation("Enter the approved overtime payout in the OT Regular Day amount before processing the selected requests.");
                    dgvEarnings.Focus();
                    return;
                }
            }

            decimal gross = CalculateGrossPay();
            decimal deductions = 0m;
            foreach (ManualPayrollLineItem line in lines)
            {
                if (!line.IsEarning)
                    deductions += line.Amount;
            }

            decimal netPay = gross - deductions;
            if (netPay < 0)
            {
                ShowValidation("Total deductions cannot be greater than gross pay.");
                return;
            }

            try
            {
                paycheckId = PayrollHelper.CreateManualPaycheck(
                    employeeId,
                    txtPeriod.Text.Trim(),
                    lines,
                    daysWorked,
                    Session.EmployeeId,
                    dtpPeriodStart.Value.Date,
                    dtpPeriodEnd.Value.Date,
                    approvedOvertimeIds,
                    attendanceFingerprint,
                    lateDeductionRate,
                    correctionOfId,
                    correctionReason);

                MessageBox.Show("The paycheck was prepared and is waiting for independent administrator review.",
                    "Payroll prepared", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (DataAccessException ex)
            {
                if (ex.IsUniqueViolation)
                {
                    MessageBox.Show(correctionOfId.HasValue
                            ? "An active correction already exists for the selected paycheck. Void that pending correction before creating another."
                            : "A paycheck already exists for this employee and pay period.",
                        "Duplicate paycheck", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Could not save paycheck: " +
                    (ex.InnerException?.Message ?? ex.Message),
                    "Payroll error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<ManualPayrollLineItem> ReadLineItems()
        {
            var result = new List<ManualPayrollLineItem>();
            ReadGridLines(dgvEarnings, true, result);
            ReadGridLines(dgvDeductions, false, result);
            return result;
        }

        private static void ReadGridLines(DataGridView grid, bool isEarning, List<ManualPayrollLineItem> result)
        {
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string description = Convert.ToString(row.Cells["Description"].Value)?.Trim() ?? "";
                bool amountValid = TryReadOptionalDecimal(row.Cells["Amount"].Value, out decimal amount, out bool hasAmount);
                bool monthlyValid = !isEarning || TryReadOptionalDecimal(row.Cells["MonthlyRate"].Value, out _, out _);
                bool dailyValid = !isEarning || TryReadOptionalDecimal(row.Cells["DailyRate"].Value, out _, out _);
                bool percentValid = isEarning || TryReadOptionalDecimal(row.Cells["Percentage"].Value, out _, out _);

                if (!amountValid || !monthlyValid || !dailyValid || !percentValid)
                    throw new FormatException("Enter valid numeric values for the '" + description + "' line.");

                if (string.IsNullOrWhiteSpace(description) && !hasAmount)
                    continue;
                if (string.IsNullOrWhiteSpace(description))
                    throw new FormatException("Every line with an amount needs a description.");
                if (amount < 0)
                    throw new FormatException("Amounts cannot be negative.");

                decimal? monthlyRate = null;
                decimal? dailyRate = null;
                decimal? percentage = null;

                if (isEarning)
                {
                    if (TryReadOptionalDecimal(row.Cells["MonthlyRate"].Value, out decimal monthly, out bool hasMonthly) && hasMonthly)
                    {
                        if (monthly < 0)
                            throw new FormatException("Rates cannot be negative.");
                        monthlyRate = monthly;
                    }
                    if (TryReadOptionalDecimal(row.Cells["DailyRate"].Value, out decimal daily, out bool hasDaily) && hasDaily)
                    {
                        if (daily < 0)
                            throw new FormatException("Rates cannot be negative.");
                        dailyRate = daily;
                    }
                }
                else if (TryReadOptionalDecimal(row.Cells["Percentage"].Value, out decimal percent, out bool hasPercent) && hasPercent)
                {
                    if (percent < 0 || percent > 100)
                        throw new FormatException("Deduction percentages must be between 0 and 100.");
                    percentage = percent;
                }

                result.Add(new ManualPayrollLineItem
                {
                    IsEarning = isEarning,
                    Description = description,
                    MonthlyRate = monthlyRate.HasValue
                        ? decimal.Round(monthlyRate.Value, 2, MidpointRounding.AwayFromZero)
                        : null,
                    DailyRate = dailyRate.HasValue
                        ? decimal.Round(dailyRate.Value, 2, MidpointRounding.AwayFromZero)
                        : null,
                    Amount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero),
                    Percentage = percentage.HasValue
                        ? decimal.Round(percentage.Value, 4, MidpointRounding.AwayFromZero)
                        : null,
                    IsAmountManual = !isEarning && row.Tag is true
                });
            }
        }

        private static bool TryReadOptionalDecimal(object? value, out decimal result, out bool hasValue)
        {
            string text = Convert.ToString(value)?.Trim() ?? "";
            if (string.IsNullOrEmpty(text))
            {
                result = 0m;
                hasValue = false;
                return true;
            }

            hasValue = decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out result);
            return hasValue;
        }

        private void ShowValidation(string message)
        {
            MessageBox.Show(message, "Check payroll entries",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private sealed class EarningEditState
        {
            public bool MonthlyRateManuallyEdited { get; set; }
            public bool DailyRateManuallyEdited { get; set; }
        }

        public int PaycheckId => paycheckId;
    }
}
