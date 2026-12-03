using System;
using System.Data;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class AttendanceConfigurationForm : Form
    {
        public AttendanceConfigurationForm()
        {
            InitializeComponent();
            Load += AttendanceConfigurationForm_Load;
            cmbEmployee.SelectedIndexChanged += cmbEmployee_SelectedIndexChanged;
            btnSaveSchedule.Click += btnSaveSchedule_Click;
            btnAddHoliday.Click += btnAddHoliday_Click;
            btnDeleteHoliday.Click += btnDeleteHoliday_Click;
            btnManageExceptions.Click += btnManageExceptions_Click;
            dgvHolidays.CellClick += dgvHolidays_CellClick;
            btnClose.Click += (_, _) => Close();
        }

        private void AttendanceConfigurationForm_Load(object? sender, EventArgs e)
        {
            try
            {
                cmbEmployee.DataSource = DatabaseAccessHelper.GetEmployees();
                cmbEmployee.DisplayMember = "name";
                cmbEmployee.ValueMember = "id";
                LoadHolidays();
                LoadSelectedEmployeeSchedule();
            }
            catch (DataAccessException ex)
            {
                ShowDatabaseError("Could not load attendance settings", ex);
                Close();
            }
        }

        private void cmbEmployee_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadSelectedEmployeeSchedule();
        }

        private void LoadSelectedEmployeeSchedule()
        {
            if (cmbEmployee.SelectedItem is not DataRowView employee ||
                !int.TryParse(Convert.ToString(employee["id"]), out int employeeId))
                return;

            try
            {
                EmployeeWeeklySchedule schedule = AttendanceConfigurationDatabaseHelper.GetWeeklySchedule(employeeId);
                for (int i = 0; i < schedule.Days.Length; i++)
                {
                    clbWeekdays.SetItemChecked(i, false);
                    clbWeekdays.SetItemChecked(i, schedule.Days[i]);
                }
                dtpShiftStart.Value = DateTime.Today.Add(schedule.ShiftStart ?? TimeSpan.FromHours(9));
                dtpShiftEnd.Value = DateTime.Today.Add(schedule.ShiftEnd ?? TimeSpan.FromHours(17));
            }
            catch (DataAccessException ex)
            {
                ShowDatabaseError("Could not load employee schedule", ex);
            }
        }

        private void btnManageExceptions_Click(object? sender, EventArgs e)
        {
            if (cmbEmployee.SelectedItem is not DataRowView employee ||
                !int.TryParse(Convert.ToString(employee["id"]), out int employeeId))
            {
                MessageBox.Show("Select an employee.", "Employee required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var form = new AttendanceScheduleExceptionsForm(employeeId, Convert.ToString(employee["name"]) ?? "Employee"))
                form.ShowDialog(this);
        }

        private void btnSaveSchedule_Click(object? sender, EventArgs e)
        {
            if (cmbEmployee.SelectedItem is not DataRowView employee ||
                !int.TryParse(Convert.ToString(employee["id"]), out int employeeId))
            {
                MessageBox.Show("Select an employee.", "Schedule required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var schedule = new bool[7];
            for (int i = 0; i < schedule.Length; i++)
                schedule[i] = clbWeekdays.GetItemChecked(i);

            try
            {
                AttendanceConfigurationDatabaseHelper.SaveWeeklySchedule(
                    employeeId, schedule, dtpShiftStart.Value.TimeOfDay, dtpShiftEnd.Value.TimeOfDay);
                MessageBox.Show("The employee work schedule was saved.", "Schedule saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Invalid schedule",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (DataAccessException ex)
            {
                ShowDatabaseError("Could not save employee schedule", ex);
            }
        }

        private void btnAddHoliday_Click(object? sender, EventArgs e)
        {
            try
            {
                AttendanceConfigurationDatabaseHelper.AddHoliday(dtpHolidayDate.Value.Date, txtHolidayName.Text);
                txtHolidayName.Clear();
                LoadHolidays();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Holiday name required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (DataAccessException ex)
            {
                ShowDatabaseError("Could not save holiday", ex);
            }
        }

        private void LoadHolidays()
        {
            dgvHolidays.DataSource = AttendanceConfigurationDatabaseHelper.GetHolidays();
            dgvHolidays.Columns["holiday_date"].HeaderText = "Date";
            dgvHolidays.Columns["holiday_date"].DefaultCellStyle.Format = "MMM d, yyyy";
            dgvHolidays.Columns["holiday_name"].HeaderText = "Holiday";
        }

        private void dgvHolidays_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            DataGridViewRow row = dgvHolidays.Rows[e.RowIndex];
            dtpHolidayDate.Value = ReadDatabaseDate(row.Cells["holiday_date"].Value);
            txtHolidayName.Text = Convert.ToString(row.Cells["holiday_name"].Value) ?? "";
        }

        private void btnDeleteHoliday_Click(object? sender, EventArgs e)
        {
            if (dgvHolidays.CurrentRow == null || dgvHolidays.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Select a holiday to delete.", "No holiday selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime date = ReadDatabaseDate(dgvHolidays.CurrentRow.Cells["holiday_date"].Value).Date;
            if (MessageBox.Show("Delete the holiday on " + date.ToString("d") + "?", "Confirm deletion",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                AttendanceConfigurationDatabaseHelper.DeleteHoliday(date);
                LoadHolidays();
            }
            catch (DataAccessException ex)
            {
                ShowDatabaseError("Could not delete holiday", ex);
            }
        }

        private static DateTime ReadDatabaseDate(object value)
        {
            return value is DateOnly dateOnly
                ? dateOnly.ToDateTime(TimeOnly.MinValue)
                : Convert.ToDateTime(value);
        }

        private static void ShowDatabaseError(string title, DataAccessException exception)
        {
            MessageBox.Show(exception.InnerException?.Message ?? exception.Message,
                title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
