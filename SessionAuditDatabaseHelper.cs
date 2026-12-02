using System;
using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace ApexPay;

internal static class SessionAuditDatabaseHelper
{
    public static void StartCurrentSession()
    {
        AuthorizationHelper.RequireAuthenticated();
        if (Session.CurrentSessionId.HasValue)
            throw new InvalidOperationException("A login session is already being tracked.");

        Guid sessionId = Guid.NewGuid();
        const string sessionSql =
            "INSERT INTO app_session " +
            "(session_id, employee_id, account_name, display_name, role) " +
            "VALUES (@sessionId, @employeeId, @accountName, @displayName, @role);";
        const string activitySql =
            "INSERT INTO app_session_activity (session_id, activity_type, details) " +
            "VALUES (@sessionId, 'Login', 'Successful login');";

        try
        {
            using var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();
            using (var command = new NpgsqlCommand(sessionSql, connection, transaction))
            {
                command.Parameters.Add(new NpgsqlParameter("sessionId", NpgsqlDbType.Uuid) { Value = sessionId });
                command.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer)
                {
                    Value = Session.EmployeeId > 0 ? Session.EmployeeId : DBNull.Value
                });
                command.Parameters.Add(new NpgsqlParameter("accountName", NpgsqlDbType.Text) { Value = Session.AccountName });
                command.Parameters.Add(new NpgsqlParameter("displayName", NpgsqlDbType.Text) { Value = Session.DisplayName });
                command.Parameters.Add(new NpgsqlParameter("role", NpgsqlDbType.Text) { Value = Session.Role });
                command.ExecuteNonQuery();
            }

            using (var command = new NpgsqlCommand(activitySql, connection, transaction))
            {
                command.Parameters.Add(new NpgsqlParameter("sessionId", NpgsqlDbType.Uuid) { Value = sessionId });
                command.ExecuteNonQuery();
            }

            transaction.Commit();
            Session.CurrentSessionId = sessionId;
        }
        catch (Exception ex)
        {
            throw new DataAccessException("Could not record the login session.", ex);
        }
    }

    public static void RecordActivity(string activityType, string details)
    {
        Guid sessionId = RequireCurrentSession();
        if (string.IsNullOrWhiteSpace(activityType))
            throw new ArgumentException("Activity type is required.", nameof(activityType));

        const string updateSql =
            "UPDATE app_session SET last_activity_at = NOW() " +
            "WHERE session_id = @sessionId AND ended_at IS NULL;";
        const string activitySql =
            "INSERT INTO app_session_activity (session_id, activity_type, details) " +
            "VALUES (@sessionId, @activityType, @details);";

        try
        {
            using var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();
            using (var command = new NpgsqlCommand(updateSql, connection, transaction))
            {
                command.Parameters.Add(new NpgsqlParameter("sessionId", NpgsqlDbType.Uuid) { Value = sessionId });
                if (command.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("The tracked login session is no longer active.");
            }

            using (var command = new NpgsqlCommand(activitySql, connection, transaction))
            {
                command.Parameters.Add(new NpgsqlParameter("sessionId", NpgsqlDbType.Uuid) { Value = sessionId });
                command.Parameters.Add(new NpgsqlParameter("activityType", NpgsqlDbType.Text) { Value = activityType.Trim() });
                command.Parameters.Add(new NpgsqlParameter("details", NpgsqlDbType.Text) { Value = details?.Trim() ?? "" });
                command.ExecuteNonQuery();
            }

            transaction.Commit();
        }
        catch (DataAccessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new DataAccessException("Could not record session activity.", ex);
        }
    }

    public static void TouchCurrentSession()
    {
        Guid sessionId = RequireCurrentSession();
        const string sql =
            "UPDATE app_session SET last_activity_at = NOW() " +
            "WHERE session_id = @sessionId AND ended_at IS NULL;";

        try
        {
            using var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString);
            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.Add(new NpgsqlParameter("sessionId", NpgsqlDbType.Uuid) { Value = sessionId });
            connection.Open();
            if (command.ExecuteNonQuery() != 1)
                throw new InvalidOperationException("The tracked login session is no longer active.");
        }
        catch (Exception ex)
        {
            throw new DataAccessException("Could not refresh the login session activity time.", ex);
        }
    }

    public static void EndCurrentSession(string reason)
    {
        if (!Session.CurrentSessionId.HasValue)
            return;

        Guid sessionId = Session.CurrentSessionId.Value;
        const string updateSql =
            "UPDATE app_session SET ended_at = NOW(), last_activity_at = NOW(), end_reason = @reason " +
            "WHERE session_id = @sessionId AND ended_at IS NULL;";
        const string activitySql =
            "INSERT INTO app_session_activity (session_id, activity_type, details) " +
            "VALUES (@sessionId, 'Logout', @reason);";

        try
        {
            using var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();
            using (var command = new NpgsqlCommand(updateSql, connection, transaction))
            {
                command.Parameters.Add(new NpgsqlParameter("sessionId", NpgsqlDbType.Uuid) { Value = sessionId });
                command.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Text) { Value = reason });
                if (command.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("The tracked login session could not be ended.");
            }

            using (var command = new NpgsqlCommand(activitySql, connection, transaction))
            {
                command.Parameters.Add(new NpgsqlParameter("sessionId", NpgsqlDbType.Uuid) { Value = sessionId });
                command.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Text) { Value = reason });
                command.ExecuteNonQuery();
            }

            transaction.Commit();
        }
        catch (Exception ex)
        {
            throw new DataAccessException("Could not close the login session in the audit log.", ex);
        }
    }

    public static DataTable GetSessions()
    {
        AuthorizationHelper.RequireAdmin();
        var table = new DataTable();
        const string sql =
            "SELECT session_id, account_name, display_name, role, started_at, ended_at, " +
            "CASE WHEN ended_at IS NOT NULL THEN 'Ended' " +
            "WHEN last_activity_at < NOW() - INTERVAL '15 minutes' THEN 'Timed out' " +
            "ELSE 'Active' END AS status, " +
            "CASE WHEN ended_at IS NULL THEN last_activity_at ELSE ended_at END AS last_activity_at, " +
            "ROUND((EXTRACT(EPOCH FROM (COALESCE(ended_at, last_activity_at) - started_at)) / 60.0)::numeric, 1) AS duration_minutes " +
            "FROM app_session ORDER BY started_at DESC;";

        try
        {
            using var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString);
            using var command = new NpgsqlCommand(sql, connection);
            using var adapter = new NpgsqlDataAdapter(command);
            adapter.Fill(table);
            return table;
        }
        catch (Exception ex)
        {
            throw new DataAccessException("Could not load login sessions.", ex);
        }
    }

    public static DataTable GetActivity(Guid sessionId)
    {
        AuthorizationHelper.RequireAdmin();
        var table = new DataTable();
        const string sql =
            "SELECT activity_type, details, occurred_at " +
            "FROM app_session_activity WHERE session_id = @sessionId " +
            "ORDER BY occurred_at DESC;";

        try
        {
            using var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString);
            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.Add(new NpgsqlParameter("sessionId", NpgsqlDbType.Uuid) { Value = sessionId });
            using var adapter = new NpgsqlDataAdapter(command);
            adapter.Fill(table);
            return table;
        }
        catch (Exception ex)
        {
            throw new DataAccessException("Could not load session activity.", ex);
        }
    }

    private static Guid RequireCurrentSession()
    {
        AuthorizationHelper.RequireAuthenticated();
        return Session.CurrentSessionId ??
            throw new InvalidOperationException("The current login session is not being tracked.");
    }
}
