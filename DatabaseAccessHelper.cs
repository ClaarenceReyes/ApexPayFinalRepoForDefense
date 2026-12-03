using System;
using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace ApexPay
{
    internal static class DatabaseAccessHelper
    {
        private const string TableName = "employee";



        //method for getting all the employee record from the database
        public static DataTable GetEmployees()
        {
            AuthorizationHelper.RequireAdmin();
            var dt = new DataTable();
            string sql =
                "SELECT id, CONCAT(first_name, ' ', COALESCE(middle_initial || '. ', ''), last_name) AS name, " +
                "first_name, middle_initial, last_name, age, gender, birthday, maritalstatus, " +
                "accountname, position, email, salary FROM " + TableName + " ORDER BY id;";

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

        public static string GetOwnAccountName()
        {
            AuthorizationHelper.RequireEmployeeOwner(Session.EmployeeId);

            const string sql = "SELECT accountname FROM employee WHERE id = @id;";

            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer)
                    {
                        Value = Session.EmployeeId
                    });
                    conn.Open();
                    object? result = cmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                        throw new InvalidOperationException("The employee account was not found.");

                    return Convert.ToString(result) ?? "";
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not load account settings.", ex);
            }
        }

        public static int UpdateOwnAccountCredentials(
            string currentPassword,
            string newAccountName,
            string newPassword)
        {
            AuthorizationHelper.RequireEmployeeOwner(Session.EmployeeId);

            if (string.IsNullOrWhiteSpace(currentPassword))
                throw new ArgumentException("Current password is required.", nameof(currentPassword));
            if (string.IsNullOrWhiteSpace(newAccountName))
                throw new ArgumentException("Account name cannot be blank.", nameof(newAccountName));
            if (!string.IsNullOrEmpty(newPassword) && newPassword.Length < 8)
                throw new ArgumentException("The new password must be at least 8 characters long.", nameof(newPassword));

            bool changePassword = !string.IsNullOrEmpty(newPassword);
            string? newPasswordHash = changePassword
                ? BCrypt.Net.BCrypt.HashPassword(newPassword, workFactor: 12)
                : null;

            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                {
                    conn.Open();

                    using (var transaction = conn.BeginTransaction())
                    {
                        const string readSql =
                            "SELECT accountname, password FROM employee WHERE id = @id FOR UPDATE;";
                        string existingAccountName;
                        string existingPasswordHash;

                        using (var readCmd = new NpgsqlCommand(readSql, conn, transaction))
                        {
                            readCmd.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer)
                            {
                                Value = Session.EmployeeId
                            });

                            using (var reader = readCmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new InvalidOperationException("The employee account was not found.");

                                existingAccountName = reader.GetString(0);
                                existingPasswordHash = reader.GetString(1);
                            }
                        }

                        if (!BCrypt.Net.BCrypt.Verify(currentPassword, existingPasswordHash))
                            throw new UnauthorizedAccessException("The current password is incorrect.");

                        if (string.Equals(existingAccountName, newAccountName, StringComparison.Ordinal) &&
                            !changePassword)
                        {
                            throw new ArgumentException("Make at least one account change before saving.");
                        }

                        string updateSql = changePassword
                            ? "UPDATE employee SET accountname = @accountname, password = @password WHERE id = @id;"
                            : "UPDATE employee SET accountname = @accountname WHERE id = @id;";

                        using (var updateCmd = new NpgsqlCommand(updateSql, conn, transaction))
                        {
                            updateCmd.Parameters.Add(new NpgsqlParameter("accountname", NpgsqlDbType.Text)
                            {
                                Value = newAccountName
                            });
                            updateCmd.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer)
                            {
                                Value = Session.EmployeeId
                            });

                            if (changePassword)
                            {
                                updateCmd.Parameters.Add(new NpgsqlParameter("password", NpgsqlDbType.Text)
                                {
                                    Value = newPasswordHash!
                                });
                            }

                            int rowsUpdated = updateCmd.ExecuteNonQuery();
                            transaction.Commit();
                            return rowsUpdated;
                        }
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                throw;
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not update account settings.", ex);
            }
        }


        // method for inserting an employee record into the database with password hashing
        public static int InsertEmployee(EmployeeRecord record, string plainPassword)
        {
                AuthorizationHelper.RequireAdmin();
            if (string.IsNullOrWhiteSpace(plainPassword))
                throw new ArgumentException("Password is required.", nameof(plainPassword));

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(plainPassword, workFactor: 12);

            string sql =
                "INSERT INTO " + TableName +
                " (first_name, middle_initial, last_name, age, gender, birthday, maritalstatus, accountname, password, position, email, salary) " +
                "VALUES (@firstName, @middleInitial, @lastName, @age, @gender, @birthday, @maritalstatus, @accountname, @password, @position, @email, @salary);";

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





        //method for updating an employee record in the database with optional password hashing
        public static int UpdateEmployee(EmployeeRecord record, string newPlainPassword)
        {

            AuthorizationHelper.RequireAdmin();
            // Determine if the password should be changed based on whether a new password is provided
            bool changePassword = !string.IsNullOrWhiteSpace(newPlainPassword);

            // Build the SQL statement dynamically based on whether the password is being changed
            string passwordAssignment = changePassword
                ? ", password = @password"
                : "";

            string sql =
                "UPDATE " + TableName + " SET " +
                "first_name = @firstName, middle_initial = @middleInitial, last_name = @lastName, " +
                "age = @age, gender = @gender, birthday = @birthday, maritalstatus = @maritalstatus, " +
                "accountname = @accountname, position = @position, email = @email, salary = @salary" +
                passwordAssignment +
                " WHERE id = @id;";

            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    AddEmployeeParams(cmd, record);

                    if (changePassword)
                    {
                        string passwordHash =
                            BCrypt.Net.BCrypt.HashPassword(newPlainPassword, workFactor: 12);

                        cmd.Parameters.Add(
                            new NpgsqlParameter("password", NpgsqlDbType.Text)
                            {
                                Value = passwordHash
                            });
                    }

                    cmd.Parameters.Add(
                        new NpgsqlParameter("id", NpgsqlDbType.Integer)
                        {
                            Value = record.Id
                        });

                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not update employee.", ex);
            }
        }






        public static int DeleteEmployee(int id)
        {
            AuthorizationHelper.RequireAdmin();
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id));

            const string archiveSql =
                "INSERT INTO employee_archive " +
                "(id, age, gender, birthday, maritalstatus, accountname, password, position, email, " +
                "is_admin, salary, first_name, middle_initial, last_name, dropped_by) " +
                "SELECT id, age, gender, birthday, maritalstatus, accountname, password, position, email, " +
                "is_admin, salary, first_name, middle_initial, last_name, @droppedBy " +
                "FROM employee WHERE id = @id;";
            const string deleteSql = "DELETE FROM " + TableName + " WHERE id = @id;";

            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        using (var archive = new NpgsqlCommand(archiveSql, conn, transaction))
                        {
                            archive.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = id });
                            archive.Parameters.Add(new NpgsqlParameter("droppedBy", NpgsqlDbType.Integer)
                            {
                                Value = Session.EmployeeId > 0 ? Session.EmployeeId : DBNull.Value
                            });
                            if (archive.ExecuteNonQuery() == 0)
                            {
                                transaction.Rollback();
                                return 0;
                            }
                        }

                        using (var delete = new NpgsqlCommand(deleteSql, conn, transaction))
                        {
                            delete.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = id });
                            int deleted = delete.ExecuteNonQuery();
                            if (deleted != 1)
                                throw new InvalidOperationException("The employee could not be dropped after being archived.");

                            transaction.Commit();
                            return deleted;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not archive and drop employee.", ex);
            }
        }



        public static bool IsAdmin(int employeeId)
        {
            AuthorizationHelper.RequireAdmin();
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



        public static int SetAdminStatus(int employeeId, bool isAdmin)
        {
            AuthorizationHelper.RequireAdmin();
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





        
        private static void AddEmployeeParams(NpgsqlCommand cmd, EmployeeRecord record)
        {
            cmd.Parameters.Add(new NpgsqlParameter("firstName", NpgsqlDbType.Text) 

            { Value = record.FirstName });

            cmd.Parameters.Add(new NpgsqlParameter("middleInitial", NpgsqlDbType.Text) 

            { Value = record.MiddleInitial });

            cmd.Parameters.Add(new NpgsqlParameter("lastName", NpgsqlDbType.Text) 

            { Value = record.LastName });

            cmd.Parameters.Add(new NpgsqlParameter("age", NpgsqlDbType.Integer) 

            { Value = record.Age });

            cmd.Parameters.Add(new NpgsqlParameter("gender", NpgsqlDbType.Text) 

            { Value = record.Gender });

            cmd.Parameters.Add(new NpgsqlParameter("birthday", NpgsqlDbType.Date) 

            { Value = record.Birthday.Date });

            cmd.Parameters.Add(new NpgsqlParameter("maritalstatus", NpgsqlDbType.Text) 

            { Value = record.MaritalStatus });

            cmd.Parameters.Add(new NpgsqlParameter("accountname", NpgsqlDbType.Text) 

            { Value = record.AccountName });

            cmd.Parameters.Add(new NpgsqlParameter("position", NpgsqlDbType.Text) 

            { Value = record.Position });

            cmd.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) 

            { Value = record.Email });

            cmd.Parameters.Add(new NpgsqlParameter("salary", NpgsqlDbType.Numeric) 

            { Value = record.Salary });
        }
    }
}