using System;
using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace ApexPay
{
    internal static class LeaveRequestDatabaseHelper
    {
        // Employee creates a new request — always starts as Pending
        public static int CreateRequest(int employeeId, string leaveType, DateTime startDate, DateTime endDate, string reason)
        {
            AuthorizationHelper.RequireOwnEmployeeRecord(employeeId);
            ValidateRequest(leaveType, startDate, endDate, reason);
            const string overlapSql =
                "SELECT EXISTS (SELECT 1 FROM leave_request " +
                "WHERE employee_id = @empId AND status IN ('Pending', 'Approved') " +
                "AND start_date <= @end AND end_date >= @start);";
            const string insertSql =
                "INSERT INTO leave_request " +
                "(employee_id, leave_type, start_date, end_date, reason, status) " +
                "VALUES (@empId, @type, @start, @end, @reason, 'Pending');";

            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction(IsolationLevel.Serializable))
                    {
                        LockEmployee(conn, transaction, employeeId);
                        using (var overlap = new NpgsqlCommand(overlapSql, conn, transaction))
                        {
                            AddRequestParameters(overlap, employeeId, leaveType, startDate, endDate, reason);
                            if (Convert.ToBoolean(overlap.ExecuteScalar()))
                                throw new ArgumentException("This request overlaps an existing pending or approved leave request.");
                        }

                        using (var insert = new NpgsqlCommand(insertSql, conn, transaction))
                        {
                            AddRequestParameters(insert, employeeId, leaveType, startDate, endDate, reason);
                            int inserted = insert.ExecuteNonQuery();
                            transaction.Commit();
                            return inserted;
                        }
                    }
                }
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not create leave request.", ex);
            }
        }

        private static void ValidateRequest(string leaveType, DateTime startDate, DateTime endDate, string reason)
        {
            string[] allowedTypes = { "Vacation", "Sick", "Emergency", "Unpaid", "Maternity", "Paternity" };
            if (string.IsNullOrWhiteSpace(leaveType) ||
                !Array.Exists(allowedTypes, type => string.Equals(type, leaveType.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException("Select a valid leave type.", nameof(leaveType));
            if (startDate.Date < DateTime.Today)
                throw new ArgumentOutOfRangeException(nameof(startDate), "Leave cannot start in the past.");
            if (endDate.Date < startDate.Date)
                throw new ArgumentException("Leave end date cannot be before its start date.", nameof(endDate));
            if ((endDate.Date - startDate.Date).TotalDays > 365)
                throw new ArgumentOutOfRangeException(nameof(endDate), "A leave request cannot exceed 366 calendar days.");
            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("A reason is required.", nameof(reason));
            if (reason.Trim().Length > 1000)
                throw new ArgumentException("The leave reason cannot exceed 1,000 characters.", nameof(reason));
        }

        private static void AddRequestParameters(
            NpgsqlCommand command, int employeeId, string leaveType,
            DateTime startDate, DateTime endDate, string reason)
        {
            command.Parameters.Add(new NpgsqlParameter("empId", NpgsqlDbType.Integer) { Value = employeeId });
            command.Parameters.Add(new NpgsqlParameter("type", NpgsqlDbType.Text) { Value = leaveType.Trim() });
            command.Parameters.Add(new NpgsqlParameter("start", NpgsqlDbType.Date) { Value = startDate.Date });
            command.Parameters.Add(new NpgsqlParameter("end", NpgsqlDbType.Date) { Value = endDate.Date });
            command.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Text) { Value = reason.Trim() });
        }

        private static void LockEmployee(NpgsqlConnection connection, NpgsqlTransaction transaction, int employeeId)
        {
            using (var command = new NpgsqlCommand("SELECT id FROM employee WHERE id = @id FOR UPDATE;", connection, transaction))
            {
                command.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = employeeId });
                if (command.ExecuteScalar() == null)
                    throw new InvalidOperationException("The employee record does not exist.");
            }
        }

        // Employee sees only their own requests
        public static DataTable GetRequestsByEmployee(int employeeId)
        {
            AuthorizationHelper.RequireOwnEmployeeRecord(employeeId);
            var dt = new DataTable();
            string sql =
                "SELECT id, leave_type, start_date, end_date, reason, status " +
                "FROM leave_request " +
                "WHERE employee_id = @empId " +
                "ORDER BY created_at DESC;";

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
                throw new DataAccessException("Could not load leave requests.", ex);
            }
        }

        // Admin sees ALL requests with employee names and IDs
        public static DataTable GetAllRequests()
        {
            AuthorizationHelper.RequireAdmin();
            var dt = new DataTable();
            string sql =
                "SELECT r.id, r.employee_id, " +
                "CONCAT(e.first_name, ' ', COALESCE(e.middle_initial || '. ', ''), e.last_name) AS employee_name, " +
                "r.leave_type, r.start_date, r.end_date, r.reason, r.status " +
                "FROM leave_request r " +
                "JOIN employee e ON e.id = r.employee_id " +
                "ORDER BY r.created_at DESC;";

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
                throw new DataAccessException("Could not load leave requests.", ex);
            }
        }

        // Admin approves or rejects a request
        public static int ReviewRequest(int requestId, int adminId, string newStatus)
        {
            AuthorizationHelper.RequireAdmin();
            if (adminId <= 0 || adminId != Session.EmployeeId)
                throw new ArgumentException("The reviewer must be the authenticated administrator linked to an employee record.", nameof(adminId));
            if (newStatus != "Approved" && newStatus != "Rejected")
                throw new ArgumentException("Status must be Approved or Rejected.");

            if (requestId <= 0)
                throw new ArgumentOutOfRangeException(nameof(requestId));
            const string requestSql =
                "SELECT employee_id, start_date, end_date FROM leave_request " +
                "WHERE id = @id AND status = 'Pending' FOR UPDATE;";
            const string overlapSql =
                "SELECT EXISTS (SELECT 1 FROM leave_request " +
                "WHERE employee_id = @employeeId AND id <> @id AND status = 'Approved' " +
                "AND start_date <= @end AND end_date >= @start);";
            const string updateSql =
                "UPDATE leave_request SET status = @status, reviewed_by = @adminId, reviewed_at = NOW() " +
                "WHERE id = @id AND status = 'Pending';";

            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction(IsolationLevel.Serializable))
                    {
                        int employeeId;
                        DateTime startDate;
                        DateTime endDate;
                        using (var request = new NpgsqlCommand(requestSql, conn, transaction))
                        {
                            request.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = requestId });
                            using (var reader = request.ExecuteReader())
                            {
                                if (!reader.Read())
                                    return 0;
                                employeeId = reader.GetInt32(0);
                                startDate = reader.GetFieldValue<DateOnly>(1).ToDateTime(TimeOnly.MinValue);
                                endDate = reader.GetFieldValue<DateOnly>(2).ToDateTime(TimeOnly.MinValue);
                            }
                        }

                        if (employeeId == adminId)
                            throw new InvalidOperationException("An administrator cannot approve or reject their own leave request.");

                        LockEmployee(conn, transaction, employeeId);
                        if (newStatus == "Approved")
                        {
                            using (var overlap = new NpgsqlCommand(overlapSql, conn, transaction))
                            {
                                overlap.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer) { Value = employeeId });
                                overlap.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = requestId });
                                overlap.Parameters.Add(new NpgsqlParameter("start", NpgsqlDbType.Date) { Value = startDate.Date });
                                overlap.Parameters.Add(new NpgsqlParameter("end", NpgsqlDbType.Date) { Value = endDate.Date });
                                if (Convert.ToBoolean(overlap.ExecuteScalar()))
                                    throw new InvalidOperationException("This request overlaps another approved leave request and cannot be approved.");
                            }
                        }

                        using (var update = new NpgsqlCommand(updateSql, conn, transaction))
                        {
                            update.Parameters.Add(new NpgsqlParameter("status", NpgsqlDbType.Text) { Value = newStatus });
                            update.Parameters.Add(new NpgsqlParameter("adminId", NpgsqlDbType.Integer) { Value = adminId });
                            update.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = requestId });
                            int updated = update.ExecuteNonQuery();
                            transaction.Commit();
                            return updated;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not review leave request.", ex);
            }
        }
    }
}