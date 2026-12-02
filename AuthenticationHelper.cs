using System;
using System.Collections.Generic;
using System.Text;
using Npgsql;

namespace ApexPay
{
   
    internal static class AuthenticationHelper
    {
        
        private static readonly bool HARDCODED_ADMIN = true;


        



        //Method when logging in using an admin account
        public static bool TryAdminLogin(string username, string password, out string error)
        {
            error = "";

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                error = "Please enter both username and password.";
                return false;
            }

            // this is the hardcoded admin account for testing purposes.
            if (HARDCODED_ADMIN)
            {
                if (username == "admin" && password == "admin123")
                {
                    Session.Role = "Admin";
                    Session.EmployeeId = 0;
                    Session.DisplayName = "Admin";
                    Session.AccountName = username;
                    return true;
                }
                error = "Invalid admin username or password.";
                return false;
            }

            string sql = "SELECT id, username, password FROM admin WHERE username = @u LIMIT 1;";

            try
            {
                // connect to the database and check the admin credentials
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("u", username);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            error = "Invalid admin username or password.";
                            return false;
                        }

                        string storedHash = reader.GetString(2);
                        if (!BCrypt.Net.BCrypt.Verify(password, storedHash))
                        {
                            error = "Invalid admin username or password.";
                            return false;
                        }

                        Session.Role = "Admin";
                        Session.EmployeeId = 0;
                        Session.DisplayName = username;
                        Session.AccountName = username;
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                error = "Admin login failed: " + ex.Message;
                return false;
            }
        }










        //logging in when using an employee account
        public static bool TryEmployeeLogin(string username, string password, out string error)
        {
            error = "";

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                error = "Please enter both username and password.";
                return false;
            }

            string sql =  "SELECT id, CONCAT(first_name, ' ', COALESCE(middle_initial || '. ', ''), last_name) AS name, " +
                          "password, is_admin FROM employee WHERE accountname = @u LIMIT 1;";

            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("u", username);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            error = "Invalid username or password.";
                            return false;
                        }

                        int id = reader.GetInt32(0);
                        string name = reader.GetString(1);
                        string storedHash = reader.GetString(2);
                        bool isAdmin = reader.GetBoolean(3);

                        if (!BCrypt.Net.BCrypt.Verify(password, storedHash))
                        {
                            error = "Invalid username or password.";
                            return false;
                        }

                        Session.Role = isAdmin ? "Admin" : "Employee";
                        Session.EmployeeId = id;
                        Session.DisplayName = name;
                        Session.AccountName = username;
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                error = "Employee login failed: " + ex.Message;
                return false;
            }

        }


    }
}
