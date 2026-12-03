using System;
using System.Data;
using Npgsql;

namespace ApexPay
{
    internal static class EmployeeArchiveDatabaseHelper
    {
        public static DataTable GetDroppedEmployees()
        {
            AuthorizationHelper.RequireAdmin();
            var employees = new DataTable();
            const string sql =
                "SELECT id, CONCAT(first_name, ' ', COALESCE(middle_initial || '. ', ''), last_name) AS name, " +
                "first_name, middle_initial, last_name, age, gender, birthday, maritalstatus, " +
                "accountname, position, email, salary, dropped_at, dropped_by " +
                "FROM employee_archive ORDER BY dropped_at DESC, id;";

            try
            {
                using (var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var command = new NpgsqlCommand(sql, connection))
                using (var adapter = new NpgsqlDataAdapter(command))
                {
                    adapter.Fill(employees);
                }

                return employees;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not load dropped employees.", ex);
            }
        }
    }
}
