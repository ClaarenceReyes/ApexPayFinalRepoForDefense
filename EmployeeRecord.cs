using System;
using System.Collections.Generic;
using System.Text;
using Npgsql;

namespace ApexPay
{
    internal class EmployeeRecord
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public string Gender { get; set; } = "";
        public DateTime Birthday { get; set; }
        public string MaritalStatus { get; set; } = "";
        public string AccountName { get; set; } = "";
        public string Position { get; set; } = "";
        public string Email { get; set; } = "";
        public decimal Salary { get; set; }
    }

    internal sealed class DataAccessException : Exception
    {
        public DataAccessException(string message, Exception inner) : base(message, inner) { }

        public bool IsUniqueViolation =>
            InnerException is PostgresException pg &&
            pg.SqlState == PostgresErrorCodes.UniqueViolation;

        public bool IsConnectionError =>
            InnerException is NpgsqlException && InnerException is not PostgresException;
    }
}
