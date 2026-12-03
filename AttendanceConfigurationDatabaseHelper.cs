using System;
using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace ApexPay
{
    internal sealed class EmployeeWeeklySchedule
    {
        public bool[] Days { get; } = new bool[7];
        public TimeSpan? ShiftStart { get; set; }
        public TimeSpan? ShiftEnd { get; set; }
    }

    internal static class AttendanceConfigurationDatabaseHelper
    {
        public static EmployeeWeeklySchedule GetWeeklySchedule(int employeeId)
        {
            AuthorizationHelper.RequireAdmin();
            if (employeeId <= 0)
                throw new ArgumentOutOfRangeException(nameof(employeeId));

            var schedule = new EmployeeWeeklySchedule();
            const string sql = "SELECT iso_weekday, shift_start, shift_end FROM employee_work_schedule WHERE employee_id = @employeeId;";
            try
            {
                using (var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer) { Value = employeeId });
                    connection.Open();
                    bool hasReadShiftTimes = false;
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            schedule.Days[reader.GetInt16(0) - 1] = true;
                            TimeSpan? shiftStart = reader.IsDBNull(1) ? null : ReadDatabaseTime(reader.GetValue(1));
                            TimeSpan? shiftEnd = reader.IsDBNull(2) ? null : ReadDatabaseTime(reader.GetValue(2));
                            if (shiftStart.HasValue != shiftEnd.HasValue ||
                                (hasReadShiftTimes &&
                                 (schedule.ShiftStart != shiftStart || schedule.ShiftEnd != shiftEnd)))
                            {
                                throw new InvalidOperationException("The employee's weekly schedule has inconsistent shift times.");
                            }
                            schedule.ShiftStart = shiftStart;
                            schedule.ShiftEnd = shiftEnd;
                            hasReadShiftTimes = true;
                        }
                    }
                }
                return schedule;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not load employee work schedule.", ex);
            }
        }

        public static void SaveWeeklySchedule(int employeeId, bool[] selectedDays, TimeSpan shiftStart, TimeSpan shiftEnd)
        {
            AuthorizationHelper.RequireAdmin();
            if (employeeId <= 0)
                throw new ArgumentOutOfRangeException(nameof(employeeId));
            if (selectedDays == null || selectedDays.Length != 7)
                throw new ArgumentException("Select a weekly schedule with seven day values.", nameof(selectedDays));
            if (Array.TrueForAll(selectedDays, selected => !selected))
                throw new ArgumentException("Select at least one scheduled weekday.", nameof(selectedDays));
            if (shiftStart < TimeSpan.Zero || shiftStart >= TimeSpan.FromDays(1) ||
                shiftEnd < TimeSpan.Zero || shiftEnd >= TimeSpan.FromDays(1) || shiftStart == shiftEnd)
                throw new ArgumentException("Enter valid, different shift start and end times.");

            try
            {
                using (var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        using (var delete = new NpgsqlCommand(
                            "DELETE FROM employee_work_schedule WHERE employee_id = @employeeId;", connection, transaction))
                        {
                            delete.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer) { Value = employeeId });
                            delete.ExecuteNonQuery();
                        }

                        const string insertSql =
                            "INSERT INTO employee_work_schedule (employee_id, iso_weekday, shift_start, shift_end) " +
                            "VALUES (@employeeId, @weekday, @shiftStart, @shiftEnd);";
                        for (int i = 0; i < selectedDays.Length; i++)
                        {
                            if (!selectedDays[i])
                                continue;

                            using (var insert = new NpgsqlCommand(insertSql, connection, transaction))
                            {
                                insert.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer) { Value = employeeId });
                                insert.Parameters.Add(new NpgsqlParameter("weekday", NpgsqlDbType.Smallint) { Value = (short)(i + 1) });
                                insert.Parameters.Add(new NpgsqlParameter("shiftStart", NpgsqlDbType.Time) { Value = shiftStart });
                                insert.Parameters.Add(new NpgsqlParameter("shiftEnd", NpgsqlDbType.Time) { Value = shiftEnd });
                                insert.ExecuteNonQuery();
                            }
                        }
                        transaction.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not save employee work schedule.", ex);
            }
        }

        private static TimeSpan ReadDatabaseTime(object value)
        {
            return value is TimeOnly timeOnly ? timeOnly.ToTimeSpan() : (TimeSpan)value;
        }

        public static DataTable GetHolidays()
        {
            AuthorizationHelper.RequireAdmin();
            var holidays = new DataTable();
            const string sql = "SELECT holiday_date, holiday_name FROM company_holiday ORDER BY holiday_date;";
            try
            {
                using (var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var command = new NpgsqlCommand(sql, connection))
                using (var adapter = new NpgsqlDataAdapter(command))
                    adapter.Fill(holidays);
                return holidays;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not load holidays.", ex);
            }
        }

        public static void AddHoliday(DateTime holidayDate, string holidayName)
        {
            AuthorizationHelper.RequireAdmin();
            if (string.IsNullOrWhiteSpace(holidayName))
                throw new ArgumentException("Enter a holiday name.", nameof(holidayName));

            const string sql =
                "INSERT INTO company_holiday (holiday_date, holiday_name) VALUES (@date, @name) " +
                "ON CONFLICT (holiday_date) DO UPDATE SET holiday_name = EXCLUDED.holiday_name;";
            try
            {
                using (var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.Add(new NpgsqlParameter("date", NpgsqlDbType.Date) { Value = holidayDate.Date });
                    command.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = holidayName.Trim() });
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not save holiday.", ex);
            }
        }

        public static void DeleteHoliday(DateTime holidayDate)
        {
            AuthorizationHelper.RequireAdmin();
            try
            {
                using (var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var command = new NpgsqlCommand(
                    "DELETE FROM company_holiday WHERE holiday_date = @date;", connection))
                {
                    command.Parameters.Add(new NpgsqlParameter("date", NpgsqlDbType.Date) { Value = holidayDate.Date });
                    connection.Open();
                    if (command.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("The selected holiday no longer exists.");
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not delete holiday.", ex);
            }
        }

        public static DataTable GetScheduleOverrides(int employeeId)
        {
            AuthorizationHelper.RequireAdmin();
            var overrides = new DataTable();
            const string sql =
                "SELECT work_date, is_workday, shift_start, shift_end " +
                "FROM employee_work_schedule_override WHERE employee_id = @employeeId ORDER BY work_date;";
            try
            {
                using (var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var command = new NpgsqlCommand(sql, connection))
                using (var adapter = new NpgsqlDataAdapter(command))
                {
                    command.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer) { Value = employeeId });
                    adapter.Fill(overrides);
                }
                return overrides;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not load employee schedule overrides.", ex);
            }
        }

        public static void SaveScheduleOverride(
            int employeeId, DateTime workDate, bool isWorkday, TimeSpan? shiftStart, TimeSpan? shiftEnd)
        {
            AuthorizationHelper.RequireAdmin();
            if (employeeId <= 0)
                throw new ArgumentOutOfRangeException(nameof(employeeId));
            if (!isWorkday && (shiftStart.HasValue || shiftEnd.HasValue))
                throw new ArgumentException("A non-workday override cannot have shift times.");
            if (shiftStart.HasValue != shiftEnd.HasValue ||
                (shiftStart.HasValue && shiftStart.Value == shiftEnd!.Value))
                throw new ArgumentException("Provide both shift times, and make the start and end different.");

            const string sql =
                "INSERT INTO employee_work_schedule_override (employee_id, work_date, is_workday, shift_start, shift_end) " +
                "VALUES (@employeeId, @date, @isWorkday, @shiftStart, @shiftEnd) " +
                "ON CONFLICT (employee_id, work_date) DO UPDATE SET is_workday = EXCLUDED.is_workday, " +
                "shift_start = EXCLUDED.shift_start, shift_end = EXCLUDED.shift_end;";
            try
            {
                using (var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer) { Value = employeeId });
                    command.Parameters.Add(new NpgsqlParameter("date", NpgsqlDbType.Date) { Value = workDate.Date });
                    command.Parameters.Add(new NpgsqlParameter("isWorkday", NpgsqlDbType.Boolean) { Value = isWorkday });
                    command.Parameters.Add(new NpgsqlParameter("shiftStart", NpgsqlDbType.Time)
                    {
                        Value = shiftStart.HasValue ? shiftStart.Value : DBNull.Value
                    });
                    command.Parameters.Add(new NpgsqlParameter("shiftEnd", NpgsqlDbType.Time)
                    {
                        Value = shiftEnd.HasValue ? shiftEnd.Value : DBNull.Value
                    });
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not save employee schedule override.", ex);
            }
        }

        public static void DeleteScheduleOverride(int employeeId, DateTime workDate)
        {
            AuthorizationHelper.RequireAdmin();
            try
            {
                using (var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var command = new NpgsqlCommand(
                    "DELETE FROM employee_work_schedule_override WHERE employee_id = @employeeId AND work_date = @date;", connection))
                {
                    command.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer) { Value = employeeId });
                    command.Parameters.Add(new NpgsqlParameter("date", NpgsqlDbType.Date) { Value = workDate.Date });
                    connection.Open();
                    if (command.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("The selected schedule override no longer exists.");
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not delete employee schedule override.", ex);
            }
        }

        public static DataTable GetEmployeeHolidays(int employeeId)
        {
            AuthorizationHelper.RequireAdmin();
            var holidays = new DataTable();
            const string sql =
                "SELECT holiday_date, holiday_name FROM employee_holiday WHERE employee_id = @employeeId ORDER BY holiday_date;";
            try
            {
                using (var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var command = new NpgsqlCommand(sql, connection))
                using (var adapter = new NpgsqlDataAdapter(command))
                {
                    command.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer) { Value = employeeId });
                    adapter.Fill(holidays);
                }
                return holidays;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not load employee holidays.", ex);
            }
        }

        public static void SaveEmployeeHoliday(int employeeId, DateTime holidayDate, string holidayName)
        {
            AuthorizationHelper.RequireAdmin();
            if (employeeId <= 0)
                throw new ArgumentOutOfRangeException(nameof(employeeId));
            if (string.IsNullOrWhiteSpace(holidayName) || holidayName.Trim().Length > 200)
                throw new ArgumentException("Enter an employee holiday name of 1 to 200 characters.", nameof(holidayName));
            const string sql =
                "INSERT INTO employee_holiday (employee_id, holiday_date, holiday_name) VALUES (@employeeId, @date, @name) " +
                "ON CONFLICT (employee_id, holiday_date) DO UPDATE SET holiday_name = EXCLUDED.holiday_name;";
            try
            {
                using (var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer) { Value = employeeId });
                    command.Parameters.Add(new NpgsqlParameter("date", NpgsqlDbType.Date) { Value = holidayDate.Date });
                    command.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = holidayName.Trim() });
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not save employee holiday.", ex);
            }
        }

        public static void DeleteEmployeeHoliday(int employeeId, DateTime holidayDate)
        {
            AuthorizationHelper.RequireAdmin();
            try
            {
                using (var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var command = new NpgsqlCommand(
                    "DELETE FROM employee_holiday WHERE employee_id = @employeeId AND holiday_date = @date;", connection))
                {
                    command.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer) { Value = employeeId });
                    command.Parameters.Add(new NpgsqlParameter("date", NpgsqlDbType.Date) { Value = holidayDate.Date });
                    connection.Open();
                    if (command.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("The selected employee holiday no longer exists.");
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not delete employee holiday.", ex);
            }
        }
    }
}
