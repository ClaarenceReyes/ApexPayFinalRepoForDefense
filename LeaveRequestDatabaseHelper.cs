    using System;
    using System.Data;
    using Npgsql;
    using NpgsqlTypes;

    namespace ApexPay
    {
        internal static class LeaveRequestHelper
        {
       
            // Employee creates a new request — always starts as Pending
            public static int CreateRequest(int employeeId, string leaveType,DateTime startDate, DateTime endDate,string reason)
            {
                string sql =
                    "INSERT INTO leave_request " +
                    "(employee_id, leave_type, start_date, end_date, reason, status) " +
                    "VALUES (@empId, @type, @start, @end, @reason, 'Pending');";

                // Use a try-catch block to handle exceptions and ensure proper resource management
                try
                {
                    using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add(new NpgsqlParameter("empId", NpgsqlDbType.Integer) { Value = employeeId });
                        cmd.Parameters.Add(new NpgsqlParameter("type", NpgsqlDbType.Text) { Value = leaveType });
                        cmd.Parameters.Add(new NpgsqlParameter("start", NpgsqlDbType.Date) { Value = startDate.Date });
                        cmd.Parameters.Add(new NpgsqlParameter("end", NpgsqlDbType.Date) { Value = endDate.Date });
                        cmd.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Text) { Value = reason });
                        conn.Open();
                        return cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    throw new DataAccessException("Could not create leave request.", ex);
                }
            }



            // Employee sees only their own requests
            public static DataTable GetRequestsByEmployee(int employeeId)
            {
                var dt = new DataTable();
            string sql =
                     "SELECT r.id, r.employee_id, " +
                     "CONCAT(e.first_name, ' ', COALESCE(e.middle_initial || '. ', ''), e.last_name) AS employee_name, " +
                     "r.leave_type, r.start_date, r.end_date, r.reason, r.status " +
                     "FROM leave_request r " +
                     "JOIN employee e ON e.id = r.employee_id " +
                     "ORDER BY r.created_at DESC;";

            // Use a try-catch block to handle exceptions and ensure proper resource management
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





            // Admin sees ALL requests with employee names
            public static DataTable GetAllRequests()
            {
                var dt = new DataTable();
                string sql =
                    "SELECT r.id, e.name AS employee_name, r.leave_type, " +
                    "       r.start_date, r.end_date, r.reason, r.status " +
                    "FROM leave_request r " +
                    "JOIN employee e ON e.id = r.employee_id " +
                    "ORDER BY r.created_at DESC;";

                // Use a try-catch block to handle exceptions and ensure proper resource management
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
                // Validate the new status to ensure it is either "Approved" or "Rejected"
                if (newStatus != "Approved" && newStatus != "Rejected")
                    throw new ArgumentException("Status must be Approved or Rejected.");

                string sql =
                    "UPDATE leave_request " +
                    "SET status = @status, reviewed_by = @adminId, reviewed_at = NOW() " +
                    "WHERE id = @id AND status = 'Pending';";

                // Use a try-catch block to handle exceptions and ensure proper resource management
                try
                {
                    using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add(new NpgsqlParameter("status", NpgsqlDbType.Text) { Value = newStatus });
                        cmd.Parameters.Add(new NpgsqlParameter("adminId", NpgsqlDbType.Integer) { Value = adminId });
                        cmd.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = requestId });
                        conn.Open();
                        return cmd.ExecuteNonQuery();
                    }
                }
            
                catch (Exception ex)
                {
                    throw new DataAccessException("Could not review leave request.", ex);
                }
            }
        }
    }
