using System;
using System.Data;
using System.Windows.Forms;

namespace ApexPay
{
    internal sealed partial class AttendanceScheduleExceptionsForm : Form
    {
        private readonly int employeeId;

        public AttendanceScheduleExceptionsForm(int employeeId, string employeeName)
        {
            AuthorizationHelper.RequireAdmin();
            if (employeeId <= 0)
                throw new ArgumentOutOfRangeException(nameof(employeeId));
            this.employeeId = employeeId;
            InitializeComponent();
            Text = "Schedule Overrides and Holidays — " + employeeName;
            overridesGrid.CellClick += (_, args) => SelectOverride(args.RowIndex);
            holidaysGrid.CellClick += (_, args) => SelectHoliday(args.RowIndex);
            isWorkday.CheckedChanged += (_, _) => UpdateShiftEnabled();
            specifyShift.CheckedChanged += (_, _) => UpdateShiftEnabled();
            saveOverrideButton.Click += (_, _) => SaveOverride();
            deleteOverrideButton.Click += (_, _) => DeleteOverride();
            saveHolidayButton.Click += (_, _) => SaveHoliday();
            deleteHolidayButton.Click += (_, _) => DeleteHoliday();
            UpdateShiftEnabled();
            Load += (_, _) => Reload();
        }

        private void UpdateShiftEnabled()
        {
            if (!isWorkday.Checked)
                specifyShift.Checked = false;
            bool enabled = isWorkday.Checked && specifyShift.Checked;
            specifyShift.Enabled = isWorkday.Checked;
            shiftStart.Enabled = enabled;
            shiftEnd.Enabled = enabled;
        }

        private void Reload()
        {
            try
            {
                overridesGrid.DataSource = AttendanceConfigurationDatabaseHelper.GetScheduleOverrides(employeeId);
                overridesGrid.Columns["work_date"].HeaderText = "Date";
                overridesGrid.Columns["work_date"].DefaultCellStyle.Format = "MMM d, yyyy";
                overridesGrid.Columns["is_workday"].HeaderText = "Scheduled";
                overridesGrid.Columns["shift_start"].HeaderText = "Shift Start";
                overridesGrid.Columns["shift_end"].HeaderText = "Shift End";
                holidaysGrid.DataSource = AttendanceConfigurationDatabaseHelper.GetEmployeeHolidays(employeeId);
                holidaysGrid.Columns["holiday_date"].HeaderText = "Date";
                holidaysGrid.Columns["holiday_date"].DefaultCellStyle.Format = "MMM d, yyyy";
                holidaysGrid.Columns["holiday_name"].HeaderText = "Holiday";
            }
            catch (DataAccessException ex)
            {
                ShowDatabaseError("Could not load employee attendance exceptions.", ex);
            }
        }

        private void SelectOverride(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= overridesGrid.Rows.Count)
                return;
            DataGridViewRow row = overridesGrid.Rows[rowIndex];
            overrideDate.Value = ReadDatabaseDate(row.Cells["work_date"].Value);
            isWorkday.Checked = Convert.ToBoolean(row.Cells["is_workday"].Value);
            bool hasShift = row.Cells["shift_start"].Value != DBNull.Value;
            specifyShift.Checked = hasShift;
            if (hasShift)
            {
                shiftStart.Value = DateTime.Today.Add(ReadDatabaseTime(row.Cells["shift_start"].Value));
                shiftEnd.Value = DateTime.Today.Add(ReadDatabaseTime(row.Cells["shift_end"].Value));
            }
        }

        private void SaveOverride()
        {
            try
            {
                TimeSpan? start = isWorkday.Checked && specifyShift.Checked ? shiftStart.Value.TimeOfDay : null;
                TimeSpan? end = isWorkday.Checked && specifyShift.Checked ? shiftEnd.Value.TimeOfDay : null;
                AttendanceConfigurationDatabaseHelper.SaveScheduleOverride(
                    employeeId, overrideDate.Value.Date, isWorkday.Checked, start, end);
                Reload();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Invalid schedule override", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (DataAccessException ex)
            {
                ShowDatabaseError("Could not save schedule override.", ex);
            }
        }

        private void DeleteOverride()
        {
            if (overridesGrid.CurrentRow == null || overridesGrid.CurrentRow.IsNewRow)
                return;
            if (MessageBox.Show("Delete the selected date-specific schedule override?", "Confirm deletion",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            try
            {
                AttendanceConfigurationDatabaseHelper.DeleteScheduleOverride(
                    employeeId, ReadDatabaseDate(overridesGrid.CurrentRow.Cells["work_date"].Value));
                Reload();
            }
            catch (DataAccessException ex)
            {
                ShowDatabaseError("Could not delete schedule override.", ex);
            }
        }

        private void SelectHoliday(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= holidaysGrid.Rows.Count)
                return;
            DataGridViewRow row = holidaysGrid.Rows[rowIndex];
            holidayDate.Value = ReadDatabaseDate(row.Cells["holiday_date"].Value);
            holidayName.Text = Convert.ToString(row.Cells["holiday_name"].Value) ?? "";
        }

        private void SaveHoliday()
        {
            try
            {
                AttendanceConfigurationDatabaseHelper.SaveEmployeeHoliday(employeeId, holidayDate.Value, holidayName.Text);
                Reload();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Invalid employee holiday", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (DataAccessException ex)
            {
                ShowDatabaseError("Could not save employee holiday.", ex);
            }
        }

        private void DeleteHoliday()
        {
            if (holidaysGrid.CurrentRow == null || holidaysGrid.CurrentRow.IsNewRow)
                return;
            if (MessageBox.Show("Delete the selected employee holiday?", "Confirm deletion",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            try
            {
                AttendanceConfigurationDatabaseHelper.DeleteEmployeeHoliday(
                    employeeId, ReadDatabaseDate(holidaysGrid.CurrentRow.Cells["holiday_date"].Value));
                Reload();
            }
            catch (DataAccessException ex)
            {
                ShowDatabaseError("Could not delete employee holiday.", ex);
            }
        }

        private static DateTime ReadDatabaseDate(object value)
        {
            return value is DateOnly dateOnly
                ? dateOnly.ToDateTime(TimeOnly.MinValue)
                : Convert.ToDateTime(value);
        }

        private static TimeSpan ReadDatabaseTime(object value)
        {
            return value is TimeOnly timeOnly ? timeOnly.ToTimeSpan() : (TimeSpan)value;
        }

        private static void ShowDatabaseError(string message, DataAccessException exception)
        {
            MessageBox.Show(exception.InnerException?.Message ?? exception.Message,
                "Attendance settings error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
