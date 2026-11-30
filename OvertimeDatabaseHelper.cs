using System;
using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace ApexPay
{
    internal static class OvertimeDatabaseHelper
    {
        // --- EMPLOYEE FILES OT ---
        public static int AddOvertime(int employeeId, DateTime otDate, decimal hours, string reason)
        {
            string sql = "INSERT INTO overtime (employee_id, ot_date, hours, reason, status) " +
                         "VALUES (@empId, @date, @hours, @reason, 'Pending');";

            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.Add(new NpgsqlParameter("empId", NpgsqlDbType.Integer) { Value = employeeId });
                    cmd.Parameters.Add(new NpgsqlParameter("date", NpgsqlDbType.Date) { Value = otDate.Date });
                    cmd.Parameters.Add(new NpgsqlParameter("hours", NpgsqlDbType.Numeric) { Value = hours });
                    cmd.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Text) { Value = reason });
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not file overtime request.", ex);
            }
        }

        // --- ADMIN APPROVES/REJECTS OT ---
        public static int ReviewOvertime(int otId, string newStatus)
        {
            string sql = "UPDATE overtime SET status = @status WHERE id = @id AND status = 'Pending';";

            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.Add(new NpgsqlParameter("status", NpgsqlDbType.Text) { Value = newStatus });
                    cmd.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = otId });
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not review overtime request.", ex);
            }
        }

        // --- ADMIN SEES ALL OTs ---
        public static DataTable GetAllOvertime()
        {
            var dt = new DataTable();
            string sql = "SELECT o.id, o.employee_id, " +
                         "CONCAT(e.first_name, ' ', COALESCE(e.middle_initial || '. ', ''), e.last_name) AS employee_name, " +
                         "o.ot_date, o.hours, o.reason, o.status " +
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

        // --- EMPLOYEE SEES THEIR OWN OTs ---
        public static DataTable GetOvertimeByEmployee(int employeeId)
        {
            var dt = new DataTable();
            string sql = "SELECT id, ot_date, hours, reason, status FROM overtime " +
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

        // --- PAYROLL ONLY PULLS APPROVED OT ---
        public static decimal GetPendingOvertimeHours(int employeeId)
        {
            // We only pull 'Approved' hours for payroll
            string sql = "SELECT COALESCE(SUM(hours), 0) FROM overtime " +
                         "WHERE employee_id = @empId AND status = 'Approved';";

            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.Add(new NpgsqlParameter("empId", NpgsqlDbType.Integer) { Value = employeeId });
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return Convert.ToDecimal(result);
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not load overtime hours.", ex);
            }
        }

        // --- PAYROLL MARKS OT AS PAID ---
        public static int MarkOvertimeAsProcessed(int employeeId)
        {
            string sql = "UPDATE overtime SET status = 'Processed' " +
                         "WHERE employee_id = @empId AND status = 'Approved';";

            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.Add(new NpgsqlParameter("empId", NpgsqlDbType.Integer) { Value = employeeId });
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not update overtime status.", ex);
            }
        }
    }
}