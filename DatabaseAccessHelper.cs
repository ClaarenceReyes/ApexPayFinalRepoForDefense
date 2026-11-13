using System;
using System.Data;
using Npgsql;
using NpgsqlTypes;


namespace ApexPay
{
    internal static class DatabaseAccessHelper
    {
        

        private const string TableName = "employee";




        //method to display all the employees to a dataGrid
        public static DataTable GetEmployees()
        {
            var dt = new DataTable();
            // Combining the names for the DataGridView display
            string sql =
                "SELECT id, " +
                "CONCAT(first_name, ' ', COALESCE(middle_initial || '. ', ''), last_name) AS name, " +
                "first_name, middle_initial, last_name, " +
                "age, gender, birthday, maritalstatus, accountname, position, email, salary " +
                "FROM " + TableName + " ORDER BY id;";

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
                throw new DataAccessException("Could not load employees.", ex);
            }
        }




        //method to add an employee to the database
        public static int InsertEmployee(EmployeeRecord record, string plainPassword)
        {
            if (string.IsNullOrWhiteSpace(plainPassword))
                throw new ArgumentException("Password is required.", nameof(plainPassword));

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(plainPassword, workFactor: 12);

            string sql =
                     "INSERT INTO " + 
                     TableName +
                     " (first_name, " +
                     "middle_initial, " +
                     "last_name, " +
                     "age, " +
                     "gender, " +
                     "birthday, " +
                     "maritalstatus, " +
                     "accountname, " +
                     "password, " +
                     "position, " +
                     "email, " +
                     "salary) " +
                     "VALUES " +
                     "(@firstName, " +
                     "@middleInitial, " +
                     "@lastName, " +
                     "@age, " +
                     "@gender, " +
                     "@birthday," +
                     " @maritalstatus, " +
                     "@accountname, " +
                     "@password, " +
                     "@position, " +
                     "@email, " +
                     "@salary);";

            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    AddEmployeeParams(cmd, record);
                    cmd.Parameters.Add(new NpgsqlParameter("password", NpgsqlDbType.Text) { Value = passwordHash });
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not insert employee.", ex);
            }
        }




        //method to update an employee information
        public static int UpdateEmployee(EmployeeRecord record, string newPlainPassword)
        {
            // Determine if the password should be changed based on whether a new password is provided
            bool changePassword = !string.IsNullOrWhiteSpace(newPlainPassword);

            // Build the SQL query based on whether the password is being changed
            string sql;
            if (changePassword)
            {
                sql = "UPDATE " + TableName + " SET " +
                      "first_name=@firstName, middle_initial=@middleInitial, last_name=@lastName, " +
                      "age=@age, gender=@gender, birthday=@birthday, maritalstatus=@maritalstatus, " +
                      "accountname=@accountname, password=@password, position=@position, email=@email, salary=@salary " +
                      "WHERE id=@id;";
            }
            // If the password is not being changed, exclude it from the update statement
            else
            {
                sql = "UPDATE " + TableName + " SET " +
                      "first_name=@firstName, middle_initial=@middleInitial, last_name=@lastName, " +
                      "age=@age, gender=@gender, birthday=@birthday, maritalstatus=@maritalstatus, " +
                      "accountname=@accountname, position=@position, email=@email, salary=@salary " +
                      "WHERE id=@id;";
            }

            // Execute the update command
            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    AddEmployeeParams(cmd, record);

                    // If the password is being changed, hash the new password and add it as a parameter
                    if (changePassword)
                    {
                        string hash = BCrypt.Net.BCrypt.HashPassword(newPlainPassword, workFactor: 12);
                        cmd.Parameters.Add(new NpgsqlParameter("password", NpgsqlDbType.Text) { Value = hash });
                    }

                    // Add the employee ID parameter for the WHERE clause
                    cmd.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = record.Id });

                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not update employee.", ex);
            }
        }

        //method to delete an employee from the database
        public static int DeleteEmployee(int id)
        {
            string sql = "DELETE FROM " + TableName + " WHERE id=@id;";

            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = id });
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not delete employee.", ex);
            }
        }

        //method to promote an employee account to an admin account 
        public static bool IsAdmin(int employeeId)
        {
            string sql = "SELECT is_admin FROM " + TableName + " WHERE id=@id;";

            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = employeeId });
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return result is bool b && b;
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not check admin status.", ex);
            }
        }

        //method to update the user's account type
        public static int SetAdminStatus(int employeeId, bool isAdmin)
        {
            string sql = "UPDATE " + TableName + " SET is_admin=@flag WHERE id=@id;";

            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.Add(new NpgsqlParameter("flag", NpgsqlDbType.Boolean) { Value = isAdmin });
                    cmd.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = employeeId });
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not change admin status.", ex);
            }
        }

        //method to add employee parameters to a command
        private static void AddEmployeeParams(NpgsqlCommand cmd, EmployeeRecord record)
        {
            cmd.Parameters.Add(new NpgsqlParameter("firstName", NpgsqlDbType.Text) { Value = record.FirstName });
            cmd.Parameters.Add(new NpgsqlParameter("middleInitial", NpgsqlDbType.Text) { Value = record.MiddleInitial });
            cmd.Parameters.Add(new NpgsqlParameter("lastName", NpgsqlDbType.Text) { Value = record.LastName });
            cmd.Parameters.Add(new NpgsqlParameter("age", NpgsqlDbType.Integer) { Value = record.Age });
            cmd.Parameters.Add(new NpgsqlParameter("gender", NpgsqlDbType.Text) { Value = record.Gender });
            cmd.Parameters.Add(new NpgsqlParameter("birthday", NpgsqlDbType.Date) { Value = record.Birthday.Date });
            cmd.Parameters.Add(new NpgsqlParameter("maritalstatus", NpgsqlDbType.Text) { Value = record.MaritalStatus });
            cmd.Parameters.Add(new NpgsqlParameter("accountname", NpgsqlDbType.Text) { Value = record.AccountName });
            cmd.Parameters.Add(new NpgsqlParameter("position", NpgsqlDbType.Text) { Value = record.Position });
            cmd.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = record.Email });
            cmd.Parameters.Add(new NpgsqlParameter("salary", NpgsqlDbType.Numeric) { Value = record.Salary });
        }
    }
}
