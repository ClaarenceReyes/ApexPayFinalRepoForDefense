using System;
using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace ApexPay
{
    internal static class PayrollAuditDatabaseHelper
    {
        public static DataTable GetEvents(int paycheckId)
        {
            AuthorizationHelper.RequireAdmin();
            if (paycheckId <= 0)
                throw new ArgumentOutOfRangeException(nameof(paycheckId));

            var events = new DataTable();
            const string sql =
                "SELECT occurred_at, actor_display_name, actor_account, action, reason, old_status, new_status, details " +
                "FROM payroll_audit_event WHERE paycheck_id = @paycheckId ORDER BY occurred_at, id;";
            try
            {
                using (var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var command = new NpgsqlCommand(sql, connection))
                using (var adapter = new NpgsqlDataAdapter(command))
                {
                    command.Parameters.Add(new NpgsqlParameter("paycheckId", NpgsqlDbType.Integer) { Value = paycheckId });
                    adapter.Fill(events);
                }
                return events;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not load payroll audit history.", ex);
            }
        }

        internal static void RecordEvent(
            NpgsqlConnection connection,
            NpgsqlTransaction transaction,
            int paycheckId,
            string action,
            string reason,
            string? oldStatus,
            string? newStatus,
            string details = "{}")
        {
            const string sql =
                "INSERT INTO payroll_audit_event " +
                "(paycheck_id, actor_employee_id, actor_account, actor_display_name, action, reason, old_status, new_status, details) " +
                "VALUES (@paycheckId, @employeeId, @account, @displayName, @action, @reason, @oldStatus, @newStatus, @details::jsonb);";
            using (var command = new NpgsqlCommand(sql, connection, transaction))
            {
                command.Parameters.Add(new NpgsqlParameter("paycheckId", NpgsqlDbType.Integer) { Value = paycheckId });
                command.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer)
                {
                    Value = Session.EmployeeId > 0 ? Session.EmployeeId : DBNull.Value
                });
                command.Parameters.Add(new NpgsqlParameter("account", NpgsqlDbType.Text) { Value = Session.AccountName });
                command.Parameters.Add(new NpgsqlParameter("displayName", NpgsqlDbType.Text) { Value = Session.DisplayName });
                command.Parameters.Add(new NpgsqlParameter("action", NpgsqlDbType.Text) { Value = action });
                command.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Text) { Value = reason });
                command.Parameters.Add(new NpgsqlParameter("oldStatus", NpgsqlDbType.Text) { Value = oldStatus == null ? DBNull.Value : oldStatus });
                command.Parameters.Add(new NpgsqlParameter("newStatus", NpgsqlDbType.Text) { Value = newStatus == null ? DBNull.Value : newStatus });
                command.Parameters.Add(new NpgsqlParameter("details", NpgsqlDbType.Text) { Value = details });
                command.ExecuteNonQuery();
            }
        }
    }
}
