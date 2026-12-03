using System;
using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace ApexPay
{
    internal static class OvertimeDatabaseHelper
    {
        // EMPLOYEE FILES OT
        public static int AddOvertime(int employeeId, DateTime otDate, decimal hours, string reason)
        {
            AuthorizationHelper.RequireOwnEmployeeRecord(employeeId);

            if (otDate.Date > DateTime.Today)
                throw new ArgumentOutOfRangeException(nameof(otDate), "Overtime date cannot be in the future.");
            if (hours <= 0 || hours > 24)
                throw new ArgumentOutOfRangeException(nameof(hours), "Overtime hours must be greater than zero and no more than 24.");
            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("A reason is required for an overtime request.", nameof(reason));

            const string dailyHoursSql =
                "SELECT COALESCE(SUM(hours), 0) FROM overtime " +
                "WHERE employee_id = @empId AND ot_date = @date " +
                "AND status IN ('Pending', 'Approved', 'Processed');";
            const string insertSql =
                "INSERT INTO overtime (employee_id, ot_date, hours, reason, status) " +
                "VALUES (@empId, @date, @hours, @reason, 'Pending');";

            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        using (var lockEmployee = new NpgsqlCommand(
                            "SELECT id FROM employee WHERE id = @empId FOR UPDATE;", conn, transaction))
                        {
                            lockEmployee.Parameters.Add(new NpgsqlParameter("empId", NpgsqlDbType.Integer) { Value = employeeId });
                            if (lockEmployee.ExecuteScalar() == null)
                                throw new InvalidOperationException("The employee record does not exist.");
                        }

                        decimal existingHours;
                        using (var hoursCommand = new NpgsqlCommand(dailyHoursSql, conn, transaction))
                        {
                            hoursCommand.Parameters.Add(new NpgsqlParameter("empId", NpgsqlDbType.Integer) { Value = employeeId });
                            hoursCommand.Parameters.Add(new NpgsqlParameter("date", NpgsqlDbType.Date) { Value = otDate.Date });
                            existingHours = Convert.ToDecimal(hoursCommand.ExecuteScalar());
                        }

                        if (existingHours + hours > 24m)
                            throw new ArgumentOutOfRangeException(nameof(hours), "Total overtime requests for this date cannot exceed 24 hours.");

                        int inserted;
                        using (var command = new NpgsqlCommand(insertSql, conn, transaction))
                        {
                            command.Parameters.Add(new NpgsqlParameter("empId", NpgsqlDbType.Integer) { Value = employeeId });
                            command.Parameters.Add(new NpgsqlParameter("date", NpgsqlDbType.Date) { Value = otDate.Date });
                            command.Parameters.Add(new NpgsqlParameter("hours", NpgsqlDbType.Numeric) { Value = hours });
                            command.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Text) { Value = reason.Trim() });
                            inserted = command.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return inserted;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not file overtime request.", ex);
            }
        }

        // ADMIN APPROVES/REJECTS OT 
        public static int ReviewOvertime(int otId, string newStatus)
        {
            AuthorizationHelper.RequireAdmin();

            if (newStatus != "Approved" && newStatus != "Rejected")
                throw new ArgumentException(
                    "Status must be Approved or Rejected.",
                    nameof(newStatus));

            const string sql = "UPDATE overtime SET status = @status WHERE id = @id AND status = 'Pending';";

            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        int requestEmployeeId;
                        using (var request = new NpgsqlCommand(
                            "SELECT employee_id FROM overtime WHERE id = @id AND status = 'Pending' FOR UPDATE;",
                            conn, transaction))
                        {
                            request.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = otId });
                            object? employeeValue = request.ExecuteScalar();
                            if (employeeValue == null)
                                return 0;
                            requestEmployeeId = Convert.ToInt32(employeeValue);
                        }

                        if (Session.EmployeeId > 0 && requestEmployeeId == Session.EmployeeId)
                            throw new InvalidOperationException("An administrator cannot review their own overtime request.");

                        using (var command = new NpgsqlCommand(sql, conn, transaction))
                        {
                            command.Parameters.Add(new NpgsqlParameter("status", NpgsqlDbType.Text) { Value = newStatus });
                            command.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = otId });
                            int updated = command.ExecuteNonQuery();
                            transaction.Commit();
                            return updated;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not review overtime request.", ex);
            }
        }

        // ADMIN SEES ALL OTs 
        public static DataTable GetAllOvertime()
        {
            AuthorizationHelper.RequireAdmin();

            var dt = new DataTable();
            string sql = "SELECT o.id, o.employee_id, " +
                         "CONCAT(e.first_name, ' ', COALESCE(e.middle_initial || '. ', ''), e.last_name) AS employee_name, " +
                         "o.ot_date, o.hours, o.reason, o.status, o.payroll_paycheck_id " +
                         "FROM overtime o JOIN employee e ON e.id = o.employee_id " +
                         "ORDER BY o.ot_date DESC;";

            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var adapter = new NpgsqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
                return dt;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not load overtime records.", ex);
            }
        }

        //  EMPLOYEE SEES THEIR OWN OTs 
        public static DataTable GetOvertimeByEmployee(int employeeId)
        {
            AuthorizationHelper.RequireOwnEmployeeRecord(employeeId);

            var dt = new DataTable();
            string sql = "SELECT id, ot_date, hours, reason, status, payroll_paycheck_id FROM overtime " +
                         "WHERE employee_id = @empId ORDER BY ot_date DESC;";
            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var adapter = new NpgsqlDataAdapter(cmd))
                {
                    cmd.Parameters.Add(new NpgsqlParameter("empId", NpgsqlDbType.Integer) { Value = employeeId });
                    adapter.Fill(dt);
                }
                return dt;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not load your overtime records.", ex);
            }
        }

    }
}