using System;
using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace ApexPay
{
    internal sealed class AttendanceReconciliation
    {
        public DataTable Days { get; }
        public int ScheduledWorkdays { get; set; }
        public int CompleteAttendanceDays { get; set; }
        public int ScheduledAttendanceDays { get; set; }
        public int ApprovedLeaveDays { get; set; }
        public int AbsenceDays { get; set; }
        public int IncompletePunches { get; set; }
        public int PendingPunchCorrections { get; set; }
        public int LateAttendanceDays { get; set; }
        public int LateMinutes { get; set; }
        public int ScheduledDaysWithoutShiftTimes { get; set; }
        public int HolidayDays { get; set; }
        public bool HasConfiguredSchedule { get; set; }
        public string Fingerprint { get; set; } = "";

        public AttendanceReconciliation(DataTable days)
        {
            Days = days;
        }
    }

    internal static class AttendanceReconciliationHelper
    {
        public static AttendanceReconciliation LoadForPeriod(int employeeId, DateTime periodStart, DateTime periodEnd)
        {
            AuthorizationHelper.RequireAdmin();
            ValidatePeriod(employeeId, periodStart, periodEnd);

            try
            {
                using (var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                {
                    connection.Open();
                    using (var command = CreatePeriodCommand(connection, null, employeeId, periodStart, periodEnd))
                    using (var adapter = new NpgsqlDataAdapter(command))
                    {
                        var days = new DataTable();
                        adapter.Fill(days);
                        return BuildSummary(days, HasConfiguredSchedule(connection, null, employeeId, periodStart, periodEnd));
                    }
                }
            }
            catch (Exception ex) when (ex is not DataAccessException)
            {
                throw new DataAccessException("Could not reconcile attendance for this pay period.", ex);
            }
        }

        internal static AttendanceReconciliation LoadForPayroll(
            NpgsqlConnection connection,
            NpgsqlTransaction transaction,
            int employeeId,
            DateTime periodStart,
            DateTime periodEnd)
        {
            ValidatePeriod(employeeId, periodStart, periodEnd);
            using (var command = CreatePeriodCommand(connection, transaction, employeeId, periodStart, periodEnd))
            using (var adapter = new NpgsqlDataAdapter(command))
            {
                var days = new DataTable();
                adapter.Fill(days);
                return BuildSummary(days, HasConfiguredSchedule(connection, transaction, employeeId, periodStart, periodEnd));
            }
        }

        internal static void SaveSnapshot(
            NpgsqlConnection connection,
            NpgsqlTransaction transaction,
            int paycheckId,
            AttendanceReconciliation summary)
        {
            const string sql =
                "INSERT INTO paycheck_attendance_detail " +
                "(paycheck_id, work_date, is_scheduled, shift_start, shift_end, holiday_name, time_in, time_out, approved_leave_type, attendance_status) " +
                "VALUES (@paycheckId, @workDate, @scheduled, @shiftStart, @shiftEnd, @holiday, @timeIn, @timeOut, @leaveType, @status);";

            foreach (DataRow day in summary.Days.Rows)
            {
                using (var command = new NpgsqlCommand(sql, connection, transaction))
                {
                    command.Parameters.Add(new NpgsqlParameter("paycheckId", NpgsqlDbType.Integer) { Value = paycheckId });
                    command.Parameters.Add(new NpgsqlParameter("workDate", NpgsqlDbType.Date) { Value = day["work_date"] });
                    command.Parameters.Add(new NpgsqlParameter("scheduled", NpgsqlDbType.Boolean) { Value = day["is_scheduled"] });
                    command.Parameters.Add(new NpgsqlParameter("shiftStart", NpgsqlDbType.Time) { Value = day["scheduled_start"] });
                    command.Parameters.Add(new NpgsqlParameter("shiftEnd", NpgsqlDbType.Time) { Value = day["scheduled_end"] });
                    command.Parameters.Add(new NpgsqlParameter("holiday", NpgsqlDbType.Text) { Value = day["holiday_name"] });
                    command.Parameters.Add(new NpgsqlParameter("timeIn", NpgsqlDbType.Timestamp) { Value = day["time_in"] });
                    command.Parameters.Add(new NpgsqlParameter("timeOut", NpgsqlDbType.Timestamp) { Value = day["time_out"] });
                    command.Parameters.Add(new NpgsqlParameter("leaveType", NpgsqlDbType.Text) { Value = day["approved_leave_type"] });
                    command.Parameters.Add(new NpgsqlParameter("status", NpgsqlDbType.Text) { Value = day["attendance_status"] });
                    command.ExecuteNonQuery();
                }
            }
        }

        private static NpgsqlCommand CreatePeriodCommand(
            NpgsqlConnection connection,
            NpgsqlTransaction? transaction,
            int employeeId,
            DateTime periodStart,
            DateTime periodEnd)
        {
            const string sql =
                "SELECT calendar.work_date::date AS work_date, " +
                "EXISTS (SELECT 1 FROM employee_work_schedule s " +
                "WHERE s.employee_id = @employeeId " +
                "AND s.iso_weekday = EXTRACT(ISODOW FROM calendar.work_date)::integer) AS follows_schedule, " +
                "schedule_override.is_workday AS override_is_workday, " +
                "COALESCE(employee_holiday.holiday_name, company_holiday.holiday_name) AS holiday_name, " +
                "CASE WHEN schedule_override.is_workday = FALSE THEN NULL " +
                "ELSE COALESCE(schedule_override.shift_start, weekly_schedule.shift_start) END AS shift_start, " +
                "CASE WHEN schedule_override.is_workday = FALSE THEN NULL " +
                "ELSE COALESCE(schedule_override.shift_end, weekly_schedule.shift_end) END AS shift_end, " +
                "COALESCE(pending_correction.pending_count, 0)::integer AS pending_punch_corrections, " +
                "attendance.time_in, attendance.time_out, approved_leave.approved_leave_type " +
                "FROM generate_series(@periodStart::date, @periodEnd::date, INTERVAL '1 day') AS calendar(work_date) " +
                "LEFT JOIN employee_work_schedule_override schedule_override " +
                "ON schedule_override.employee_id = @employeeId AND schedule_override.work_date = calendar.work_date::date " +
                "LEFT JOIN employee_work_schedule weekly_schedule " +
                "ON weekly_schedule.employee_id = @employeeId " +
                "AND weekly_schedule.iso_weekday = EXTRACT(ISODOW FROM calendar.work_date)::integer " +
                "LEFT JOIN company_holiday ON company_holiday.holiday_date = calendar.work_date::date " +
                "LEFT JOIN employee_holiday ON employee_holiday.employee_id = @employeeId " +
                "AND employee_holiday.holiday_date = calendar.work_date::date " +
                "LEFT JOIN attendance ON attendance.employee_id = @employeeId " +
                "AND attendance.attendance_date = calendar.work_date::date " +
                "LEFT JOIN LATERAL (SELECT COUNT(*) AS pending_count FROM attendance_punch_correction_request correction " +
                "WHERE correction.attendance_id = attendance.id AND correction.status = 'Pending') pending_correction ON TRUE " +
                "LEFT JOIN LATERAL ( " +
                "SELECT request.leave_type AS approved_leave_type FROM leave_request request " +
                "WHERE request.employee_id = @employeeId AND request.status = 'Approved' " +
                "AND request.start_date <= calendar.work_date::date " +
                "AND request.end_date >= calendar.work_date::date " +
                "ORDER BY request.id LIMIT 1 " +
                ") approved_leave ON TRUE " +
                "ORDER BY calendar.work_date;";

            var command = new NpgsqlCommand(sql, connection, transaction);
            command.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer) { Value = employeeId });
            command.Parameters.Add(new NpgsqlParameter("periodStart", NpgsqlDbType.Date) { Value = periodStart.Date });
            command.Parameters.Add(new NpgsqlParameter("periodEnd", NpgsqlDbType.Date) { Value = periodEnd.Date });
            return command;
        }

        private static bool HasConfiguredSchedule(
            NpgsqlConnection connection,
            NpgsqlTransaction? transaction,
            int employeeId,
            DateTime periodStart,
            DateTime periodEnd)
        {
            using (var command = new NpgsqlCommand(
                "SELECT EXISTS (SELECT 1 FROM employee_work_schedule WHERE employee_id = @employeeId) " +
                "OR EXISTS (SELECT 1 FROM employee_work_schedule_override WHERE employee_id = @employeeId " +
                "AND work_date >= @periodStart AND work_date <= @periodEnd);",
                connection, transaction))
            {
                command.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer) { Value = employeeId });
                command.Parameters.Add(new NpgsqlParameter("periodStart", NpgsqlDbType.Date) { Value = periodStart.Date });
                command.Parameters.Add(new NpgsqlParameter("periodEnd", NpgsqlDbType.Date) { Value = periodEnd.Date });
                return Convert.ToBoolean(command.ExecuteScalar());
            }
        }

        private static AttendanceReconciliation BuildSummary(DataTable source, bool hasConfiguredSchedule)
        {
            source.Columns.Add("is_scheduled", typeof(bool));
            source.Columns.Add("scheduled_start", typeof(TimeSpan));
            source.Columns.Add("scheduled_end", typeof(TimeSpan));
            source.Columns.Add("late_minutes", typeof(int));
            source.Columns.Add("attendance_status", typeof(string));
            var summary = new AttendanceReconciliation(source)
            {
                HasConfiguredSchedule = hasConfiguredSchedule
            };
            DateTime today = DateTime.Today;

            foreach (DataRow day in source.Rows)
            {
                bool followsSchedule = Convert.ToBoolean(day["follows_schedule"]);
                bool isScheduled = day["override_is_workday"] == DBNull.Value
                    ? followsSchedule
                    : Convert.ToBoolean(day["override_is_workday"]);
                bool isHoliday = day["holiday_name"] != DBNull.Value;
                bool isWorkday = isScheduled && !isHoliday;
                bool hasClockIn = day["time_in"] != DBNull.Value;
                bool hasClockOut = day["time_out"] != DBNull.Value;
                bool hasAnyPunch = hasClockIn || hasClockOut;
                bool validCompletePunch = hasClockIn && hasClockOut &&
                    Convert.ToDateTime(day["time_out"]) > Convert.ToDateTime(day["time_in"]);
                bool invalidPunchOrder = hasClockIn && hasClockOut && !validCompletePunch;
                bool hasApprovedLeave = day["approved_leave_type"] != DBNull.Value;
                DateTime workDate = ReadDatabaseDate(day["work_date"]);
                TimeSpan? scheduledStart = day["shift_start"] == DBNull.Value
                    ? null
                    : ReadDatabaseTime(day["shift_start"]);
                TimeSpan? scheduledEnd = day["shift_end"] == DBNull.Value
                    ? null
                    : ReadDatabaseTime(day["shift_end"]);
                bool isLate = isWorkday && !isHoliday && hasClockIn && scheduledStart.HasValue &&
                    Convert.ToDateTime(day["time_in"]).TimeOfDay > scheduledStart.Value;
                int lateMinutes = isLate
                    ? (int)Math.Ceiling((Convert.ToDateTime(day["time_in"]).TimeOfDay - scheduledStart!.Value).TotalMinutes)
                    : 0;
                string status;

                day["is_scheduled"] = isScheduled;
                day["scheduled_start"] = scheduledStart.HasValue ? scheduledStart.Value : DBNull.Value;
                day["scheduled_end"] = scheduledEnd.HasValue ? scheduledEnd.Value : DBNull.Value;
                day["late_minutes"] = lateMinutes;
                summary.LateMinutes += lateMinutes;
                if (isWorkday && (!scheduledStart.HasValue || !scheduledEnd.HasValue))
                    summary.ScheduledDaysWithoutShiftTimes++;
                if (isLate)
                    summary.LateAttendanceDays++;
                if (validCompletePunch)
                    summary.CompleteAttendanceDays++;
                else if (hasAnyPunch)
                    summary.IncompletePunches++;

                if (isHoliday)
                {
                    status = hasAnyPunch
                        ? (invalidPunchOrder ? "Invalid Punch Order (Holiday)" : validCompletePunch ? "Present (Holiday)" : "Incomplete Punch (Holiday)")
                        : "Holiday";
                    summary.HolidayDays++;
                }
                else if (isWorkday)
                {
                    summary.ScheduledWorkdays++;
                    if (validCompletePunch)
                    {
                        status = "Present";
                        summary.ScheduledAttendanceDays++;
                    }
                    else if (hasAnyPunch)
                    {
                        status = invalidPunchOrder ? "Invalid Punch Order" : "Incomplete Punch";
                    }
                    else if (hasApprovedLeave)
                    {
                        status = "Approved Leave";
                        summary.ApprovedLeaveDays++;
                    }
                    else if (workDate < today)
                    {
                        status = "Absence";
                        summary.AbsenceDays++;
                    }
                    else
                    {
                        status = "Upcoming";
                    }
                }
                else if (hasAnyPunch)
                {
                    status = invalidPunchOrder
                        ? "Invalid Punch Order (Non-working Day)"
                        : validCompletePunch ? "Present (Non-working Day)" : "Incomplete Punch (Non-working Day)";
                }
                else if (hasApprovedLeave)
                {
                    status = "Approved Leave (Non-working Day)";
                }
                else
                {
                    status = "Non-working Day";
                }

                if (isLate)
                    status += " (Late)";

                int pendingCorrections = Convert.ToInt32(day["pending_punch_corrections"]);
                summary.PendingPunchCorrections += pendingCorrections;
                if (pendingCorrections > 0)
                    status += " (Punch Correction Pending)";
                day["attendance_status"] = status;
            }

            summary.Fingerprint = CreateFingerprint(summary);
            source.Columns.Remove("follows_schedule");
            source.Columns.Remove("override_is_workday");
            source.Columns.Remove("shift_start");
            source.Columns.Remove("shift_end");
            source.Columns.Remove("pending_punch_corrections");
            source.Columns["work_date"].SetOrdinal(0);
            source.Columns["is_scheduled"].SetOrdinal(1);
            source.Columns["scheduled_start"].SetOrdinal(2);
            source.Columns["scheduled_end"].SetOrdinal(3);
            source.Columns["late_minutes"].SetOrdinal(4);
            source.Columns["holiday_name"].SetOrdinal(5);
            source.Columns["time_in"].SetOrdinal(6);
            source.Columns["time_out"].SetOrdinal(7);
            source.Columns["approved_leave_type"].SetOrdinal(8);
            source.Columns["attendance_status"].SetOrdinal(9);
            return summary;
        }

        private static string CreateFingerprint(AttendanceReconciliation summary)
        {
            var canonical = new StringBuilder();
            foreach (DataRow day in summary.Days.Rows)
            {
                AppendFingerprintValue(canonical, ReadDatabaseDate(day["work_date"]).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                AppendFingerprintValue(canonical, Convert.ToString(day["is_scheduled"], CultureInfo.InvariantCulture) ?? "");
                AppendFingerprintValue(canonical, Convert.ToString(day["holiday_name"]) ?? "");
                AppendFingerprintValue(canonical, FormatTime(day["scheduled_start"]));
                AppendFingerprintValue(canonical, FormatTime(day["scheduled_end"]));
                AppendFingerprintValue(canonical, Convert.ToString(day["late_minutes"], CultureInfo.InvariantCulture) ?? "0");
                AppendFingerprintValue(canonical, Convert.ToString(day["pending_punch_corrections"], CultureInfo.InvariantCulture) ?? "0");
                AppendFingerprintValue(canonical, FormatTimestamp(day["time_in"]));
                AppendFingerprintValue(canonical, FormatTimestamp(day["time_out"]));
                AppendFingerprintValue(canonical, Convert.ToString(day["approved_leave_type"]) ?? "");
                AppendFingerprintValue(canonical, Convert.ToString(day["attendance_status"]) ?? "");
            }
            AppendFingerprintValue(canonical, summary.ScheduledWorkdays.ToString(CultureInfo.InvariantCulture));
            AppendFingerprintValue(canonical, summary.CompleteAttendanceDays.ToString(CultureInfo.InvariantCulture));
            AppendFingerprintValue(canonical, summary.ScheduledAttendanceDays.ToString(CultureInfo.InvariantCulture));
            AppendFingerprintValue(canonical, summary.ApprovedLeaveDays.ToString(CultureInfo.InvariantCulture));
            AppendFingerprintValue(canonical, summary.AbsenceDays.ToString(CultureInfo.InvariantCulture));
            AppendFingerprintValue(canonical, summary.IncompletePunches.ToString(CultureInfo.InvariantCulture));
            AppendFingerprintValue(canonical, summary.PendingPunchCorrections.ToString(CultureInfo.InvariantCulture));
            AppendFingerprintValue(canonical, summary.LateAttendanceDays.ToString(CultureInfo.InvariantCulture));
            AppendFingerprintValue(canonical, summary.LateMinutes.ToString(CultureInfo.InvariantCulture));
            AppendFingerprintValue(canonical, summary.ScheduledDaysWithoutShiftTimes.ToString(CultureInfo.InvariantCulture));
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonical.ToString())));
        }

        private static DateTime ReadDatabaseDate(object value)
        {
            return value is DateOnly dateOnly
                ? dateOnly.ToDateTime(TimeOnly.MinValue)
                : Convert.ToDateTime(value, CultureInfo.InvariantCulture).Date;
        }

        private static string FormatTimestamp(object value)
        {
            return value == DBNull.Value
                ? ""
                : Convert.ToDateTime(value).ToString("yyyy-MM-dd HH:mm:ss.fffffff", CultureInfo.InvariantCulture);
        }

        private static string FormatTime(object value)
        {
            return value == DBNull.Value ? "" : Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
        }

        private static TimeSpan ReadDatabaseTime(object value)
        {
            return value is TimeOnly timeOnly ? timeOnly.ToTimeSpan() : (TimeSpan)value;
        }

        private static void AppendFingerprintValue(StringBuilder builder, string value)
        {
            builder.Append(value.Length.ToString(CultureInfo.InvariantCulture))
                .Append(':')
                .Append(value);
        }

        private static void ValidatePeriod(int employeeId, DateTime periodStart, DateTime periodEnd)
        {
            if (employeeId <= 0)
                throw new ArgumentOutOfRangeException(nameof(employeeId));
            if (periodStart.Date > periodEnd.Date)
                throw new ArgumentException("Pay period start must be on or before its end.");
            if ((periodEnd.Date - periodStart.Date).TotalDays > 92)
                throw new ArgumentException("An attendance reconciliation period cannot exceed 93 calendar days.");
        }
    }
}
