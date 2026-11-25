using System;
using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace ApexPay
{
    internal static class AttendanceDatabaseHelper
    {
        // --- READ (For Admin) ---
        public static DataTable GetAllAttendance(int employeeId)
        {
            var dt = new DataTable();

            string sql = "SELECT id, employee_id, attendance_date, time_in, time_out, status " +
                         "FROM attendance " +
                         "WHERE employee_id = @empId " +
                         "ORDER BY attendance_date DESC, time_in DESC;";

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
                throw new DataAccessException("Could not load attendance records.", ex);
            }
        }

        // --- READ (For Employee) ---
        public static DataTable GetAttendanceByEmployee(int employeeId)
        {
            return GetAllAttendance(employeeId); // Reuses the same logic
        }

        // --- CHECK STATUS ---
        public static bool IsClockedIn(int employeeId)
        {
            string sql = "SELECT COUNT(*) FROM attendance " +
                         "WHERE employee_id = @empId AND attendance_date = CURRENT_DATE AND time_out IS NULL;";

            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.Add(new NpgsqlParameter("empId", NpgsqlDbType.Integer) { Value = employeeId });
                    conn.Open();
                    long count = Convert.ToInt64(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not check clock-in status.", ex);
            }
        }

        // --- CLOCK IN ---
        public static int ClockIn(int employeeId, DateTime currentTime)
        {
            string sql = "INSERT INTO attendance (employee_id, attendance_date, time_in, status) " +
                         "VALUES (@empId, CURRENT_DATE, @timeIn, 'Present');";

            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.Add(new NpgsqlParameter("empId", NpgsqlDbType.Integer) { Value = employeeId });
                    cmd.Parameters.Add(new NpgsqlParameter("timeIn", NpgsqlDbType.Timestamp) { Value = currentTime });

                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                // If the unique constraint is triggered, it means they already clocked in today
                return 0;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not record clock-in.", ex);
            }
        }

        // --- CLOCK OUT ---
        public static int ClockOut(int employeeId, DateTime currentTime)
        {
            string sql = "UPDATE attendance " +
                         "SET time_out = @timeOut " +
                         "WHERE employee_id = @empId " +
                         "AND attendance_date = CURRENT_DATE " +
                         "AND time_out IS NULL;";

            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.Add(new NpgsqlParameter("timeOut", NpgsqlDbType.Timestamp) { Value = currentTime });
                    cmd.Parameters.Add(new NpgsqlParameter("empId", NpgsqlDbType.Integer) { Value = employeeId });

                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not record clock-out.", ex);
            }
        }
    }
}