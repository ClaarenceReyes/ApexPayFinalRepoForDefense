using System;
using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace ApexPay
{
    internal static class AttendanceDatabaseHelper
    {
        // this method retrieves all attendance records for a admin employee, ordered by date and time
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

        // this method retrieves all attendance records for a regular employee, ordered by date and time
        public static DataTable GetAttendanceByEmployee(int employeeId)
        {
            return GetAllAttendance(employeeId); // Reuses the same logic
        }




        // This method checks if the employee is currently clocked in, meaning they have a record for today with a time_in but no time_out, and returns true if they are clocked in, false otherwise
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




        // clock in method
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

            //this catch block would occur if an employee tries to clock in more than once on the same day. In that case, we simply return 0 to indicate that no new record was created, as they are already clocked in for today.
            catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                return 0;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not record clock-in.", ex);
            }
        }




        // clock out method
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