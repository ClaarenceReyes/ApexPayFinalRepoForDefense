using System;
using System.Data;
using Npgsql;
using NpgsqlTypes;


namespace ApexPay
{
    internal static class DatabaseAccessHelper
    {
        private const string ConnectionString =
            "Host=localhost;Port=5432;Username=postgres;Password=Akinowagaming#2006;Database=ApexPay";

        private const string TableName = "employee";

        //method to display all the employees to a dataGrid
        public static DataTable GetEmployees()
        {
            var dt = new DataTable();
            string sql =
                "SELECT id, name, age, gender, birthday, maritalstatus, " +
                "accountname, position, email FROM " + TableName + " ORDER BY id;";

            try
            {
                using (var conn = new NpgsqlConnection(ConnectionString))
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
                "INSERT INTO " + TableName +
                " (name, age, gender, birthday, maritalstatus, accountname, password, position, email) " +
                "VALUES (@name, @age, @gender, @birthday, @maritalstatus, @accountname, @password, @position, @email);";

            try
            {
                using (var conn = new NpgsqlConnection(ConnectionString))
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
            bool changePassword = !string.IsNullOrWhiteSpace(newPlainPassword);

            string sql;
            if (changePassword)
            {
                sql = "UPDATE " + TableName + " SET " +
                      "name=@name, age=@age, gender=@gender, birthday=@birthday, " +
                      "maritalstatus=@maritalstatus, accountname=@accountname, " +
                      "password=@password, position=@position, email=@email " +
                      "WHERE id=@id;";
            }
            else
            {
                sql = "UPDATE " + TableName + " SET " +
                      "name=@name, age=@age, gender=@gender, birthday=@birthday, " +
                      "maritalstatus=@maritalstatus, accountname=@accountname, " +
                      "position=@position, email=@email " +
                      "WHERE id=@id;";
            }

            try
            {
                using (var conn = new NpgsqlConnection(ConnectionString))
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    AddEmployeeParams(cmd, record);

                    if (changePassword)
                    {
                        string hash = BCrypt.Net.BCrypt.HashPassword(newPlainPassword, workFactor: 12);
                        cmd.Parameters.Add(new NpgsqlParameter("password", NpgsqlDbType.Text) { Value = hash });
                    }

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

        //method to delete an employee form the database
        public static int DeleteEmployee(int id)
        {
            string sql = "DELETE FROM " + TableName + " WHERE id=@id;";

            try
            {
                using (var conn = new NpgsqlConnection(ConnectionString))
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
                using (var conn = new NpgsqlConnection(ConnectionString))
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
                using (var conn = new NpgsqlConnection(ConnectionString))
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


        private static void AddEmployeeParams(NpgsqlCommand cmd, EmployeeRecord record)
        {
            cmd.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = record.Name });
            cmd.Parameters.Add(new NpgsqlParameter("age", NpgsqlDbType.Integer) { Value = record.Age });
            cmd.Parameters.Add(new NpgsqlParameter("gender", NpgsqlDbType.Text) { Value = record.Gender });
            cmd.Parameters.Add(new NpgsqlParameter("birthday", NpgsqlDbType.Date) { Value = record.Birthday.Date });
            cmd.Parameters.Add(new NpgsqlParameter("maritalstatus", NpgsqlDbType.Text) { Value = record.MaritalStatus });
            cmd.Parameters.Add(new NpgsqlParameter("accountname", NpgsqlDbType.Text) { Value = record.AccountName });
            cmd.Parameters.Add(new NpgsqlParameter("position", NpgsqlDbType.Text) { Value = record.Position });
            cmd.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = record.Email });
        }
    }
}
