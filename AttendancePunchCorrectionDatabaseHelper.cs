using System;
using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace ApexPay
{
    internal static class AttendancePunchCorrectionDatabaseHelper
    {
        public static long SubmitRequest(int employeeId, long attendanceId, DateTime? requestedTimeIn, DateTime? requestedTimeOut, string reason)
        {
            AuthorizationHelper.RequireOwnEmployeeRecord(employeeId);
            if (attendanceId <= 0)
                throw new ArgumentOutOfRangeException(nameof(attendanceId));
            if (!requestedTimeIn.HasValue && !requestedTimeOut.HasValue)
                throw new ArgumentException("Request a correction to at least one punch.");
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length > 1000)
                throw new ArgumentException("Enter a reason of 1 to 1,000 characters.", nameof(reason));
            if ((requestedTimeIn.HasValue && requestedTimeIn.Value > DateTime.Now) ||
                (requestedTimeOut.HasValue && requestedTimeOut.Value > DateTime.Now))
                throw new ArgumentException("Corrected punch times cannot be in the future.");

            try
            {
                using (var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                    {
                        using (var employeeLock = new NpgsqlCommand(
                            "SELECT id FROM employee WHERE id = @employeeId FOR UPDATE;", connection, transaction))
                        {
                            employeeLock.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer) { Value = employeeId });
                            if (employeeLock.ExecuteScalar() == null)
                                throw new InvalidOperationException("The employee record does not exist.");
                        }

                        DateTime? originalTimeIn;
                        DateTime? originalTimeOut;
                        using (var attendance = new NpgsqlCommand(
                            "SELECT time_in, time_out FROM attendance WHERE id = @id AND employee_id = @employeeId FOR UPDATE;",
                            connection, transaction))
                        {
                            attendance.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Bigint) { Value = attendanceId });
                            attendance.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer) { Value = employeeId });
                            using (var reader = attendance.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new InvalidOperationException("The selected attendance record does not belong to this employee.");
                                originalTimeIn = reader.IsDBNull(0) ? null : reader.GetDateTime(0);
                                originalTimeOut = reader.IsDBNull(1) ? null : reader.GetDateTime(1);
                            }
                        }

                        DateTime? correctedTimeIn = requestedTimeIn ?? originalTimeIn;
                        DateTime? correctedTimeOut = requestedTimeOut ?? originalTimeOut;
                        if (!correctedTimeIn.HasValue)
                            throw new ArgumentException("Provide a corrected clock-in when the existing record has no clock-in.");
                        if (correctedTimeOut.HasValue && correctedTimeOut.Value <= correctedTimeIn.Value)
                            throw new ArgumentException("The corrected clock-out must be later than the corrected clock-in.");

                        const string sql =
                            "INSERT INTO attendance_punch_correction_request " +
                            "(attendance_id, employee_id, requested_time_in, requested_time_out, reason, original_time_in, original_time_out) " +
                            "VALUES (@attendanceId, @employeeId, @requestedIn, @requestedOut, @reason, @originalIn, @originalOut) " +
                            "RETURNING id;";
                        using (var command = new NpgsqlCommand(sql, connection, transaction))
                        {
                            command.Parameters.Add(new NpgsqlParameter("attendanceId", NpgsqlDbType.Bigint) { Value = attendanceId });
                            command.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer) { Value = employeeId });
                            command.Parameters.Add(new NpgsqlParameter("requestedIn", NpgsqlDbType.Timestamp)
                            {
                                Value = requestedTimeIn.HasValue ? requestedTimeIn.Value : DBNull.Value
                            });
                            command.Parameters.Add(new NpgsqlParameter("requestedOut", NpgsqlDbType.Timestamp)
                            {
                                Value = requestedTimeOut.HasValue ? requestedTimeOut.Value : DBNull.Value
                            });
                            command.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Text) { Value = reason.Trim() });
                            command.Parameters.Add(new NpgsqlParameter("originalIn", NpgsqlDbType.Timestamp)
                            {
                                Value = originalTimeIn.HasValue ? originalTimeIn.Value : DBNull.Value
                            });
                            command.Parameters.Add(new NpgsqlParameter("originalOut", NpgsqlDbType.Timestamp)
                            {
                                Value = originalTimeOut.HasValue ? originalTimeOut.Value : DBNull.Value
                            });
                            long requestId = Convert.ToInt64(command.ExecuteScalar());
                            transaction.Commit();
                            return requestId;
                        }
                    }
                }
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not submit attendance punch correction.", ex);
            }
        }

        public static DataTable GetPendingRequests()
        {
            AuthorizationHelper.RequireAdmin();
            var requests = new DataTable();
            const string sql =
                "SELECT request.id, request.attendance_id, request.employee_id, " +
                "CONCAT(employee.first_name, ' ', COALESCE(employee.middle_initial || '. ', ''), employee.last_name) AS employee_name, " +
                "request.original_time_in, request.original_time_out, request.requested_time_in, request.requested_time_out, " +
                "request.reason, request.submitted_at " +
                "FROM attendance_punch_correction_request request " +
                "JOIN employee ON employee.id = request.employee_id " +
                "WHERE request.status = 'Pending' ORDER BY request.submitted_at, request.id;";
            try
            {
                using (var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var command = new NpgsqlCommand(sql, connection))
                using (var adapter = new NpgsqlDataAdapter(command))
                {
                    adapter.Fill(requests);
                }
                return requests;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not load punch correction requests.", ex);
            }
        }

        public static int ReviewRequest(long requestId, string newStatus, string reviewNote)
        {
            AuthorizationHelper.RequireAdmin();
            if (requestId <= 0)
                throw new ArgumentOutOfRangeException(nameof(requestId));
            if (newStatus != "Approved" && newStatus != "Rejected")
                throw new ArgumentException("Status must be Approved or Rejected.", nameof(newStatus));
            if (reviewNote?.Trim().Length > 1000)
                throw new ArgumentException("The review note cannot exceed 1,000 characters.", nameof(reviewNote));
            if (newStatus == "Rejected" && string.IsNullOrWhiteSpace(reviewNote))
                throw new ArgumentException("Enter a review note explaining why the correction was rejected.", nameof(reviewNote));

            try
            {
                using (var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                    {
                        int employeeId;
                        long attendanceId;
                        DateTime? requestedIn;
                        DateTime? requestedOut;
                        string status;
                        using (var request = new NpgsqlCommand(
                            "SELECT employee_id, attendance_id, requested_time_in, requested_time_out, status " +
                            "FROM attendance_punch_correction_request WHERE id = @id FOR UPDATE;", connection, transaction))
                        {
                            request.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Bigint) { Value = requestId });
                            using (var reader = request.ExecuteReader())
                            {
                                if (!reader.Read())
                                    return 0;
                                employeeId = reader.GetInt32(0);
                                attendanceId = reader.GetInt64(1);
                                requestedIn = reader.IsDBNull(2) ? null : reader.GetDateTime(2);
                                requestedOut = reader.IsDBNull(3) ? null : reader.GetDateTime(3);
                                status = reader.GetString(4);
                            }
                        }
                        if (status != "Pending")
                            return 0;
                        if (Session.EmployeeId > 0 && Session.EmployeeId == employeeId)
                            throw new InvalidOperationException("An administrator cannot approve or reject their own punch correction request.");

                        using (var employeeLock = new NpgsqlCommand(
                            "SELECT id FROM employee WHERE id = @employeeId FOR UPDATE;", connection, transaction))
                        {
                            employeeLock.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer) { Value = employeeId });
                            employeeLock.ExecuteScalar();
                        }

                        DateTime? actualIn = null;
                        DateTime? actualOut = null;
                        using (var attendance = new NpgsqlCommand(
                            "SELECT time_in, time_out FROM attendance WHERE id = @id AND employee_id = @employeeId FOR UPDATE;",
                            connection, transaction))
                        {
                            attendance.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Bigint) { Value = attendanceId });
                            attendance.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer) { Value = employeeId });
                            using (var reader = attendance.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new InvalidOperationException("The attendance record for this correction no longer exists.");
                                actualIn = reader.IsDBNull(0) ? null : reader.GetDateTime(0);
                                actualOut = reader.IsDBNull(1) ? null : reader.GetDateTime(1);
                            }
                        }

                        DateTime? appliedIn = requestedIn ?? actualIn;
                        DateTime? appliedOut = requestedOut ?? actualOut;
                        if (newStatus == "Approved" && !appliedIn.HasValue)
                            throw new InvalidOperationException("Approval requires a valid clock-in time.");
                        if (newStatus == "Approved" && appliedOut.HasValue && appliedOut.Value <= appliedIn!.Value)
                            throw new InvalidOperationException("This correction would make clock-out earlier than or equal to clock-in. Reject it or correct the requested times.");

                        if (newStatus == "Approved")
                        {
                            using (var updateAttendance = new NpgsqlCommand(
                                "UPDATE attendance SET attendance_date = @timeIn::date, time_in = @timeIn, time_out = @timeOut " +
                                "WHERE id = @id AND employee_id = @employeeId;",
                                connection, transaction))
                            {
                                updateAttendance.Parameters.Add(new NpgsqlParameter("timeIn", NpgsqlDbType.Timestamp)
                                {
                                    Value = appliedIn!.Value
                                });
                                updateAttendance.Parameters.Add(new NpgsqlParameter("timeOut", NpgsqlDbType.Timestamp)
                                {
                                    Value = appliedOut.HasValue ? appliedOut.Value : DBNull.Value
                                });
                                updateAttendance.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Bigint) { Value = attendanceId });
                                updateAttendance.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer) { Value = employeeId });
                                if (updateAttendance.ExecuteNonQuery() != 1)
                                    throw new InvalidOperationException("The attendance record changed before this correction could be applied.");
                            }
                        }

                        const string updateRequestSql =
                            "UPDATE attendance_punch_correction_request SET status = @status, reviewed_by = @reviewer, " +
                            "reviewed_account = @account, reviewed_display_name = @displayName, reviewed_at = NOW(), " +
                            "review_note = @note, applied_time_in = @appliedIn, applied_time_out = @appliedOut " +
                            "WHERE id = @id AND status = 'Pending';";
                        using (var updateRequest = new NpgsqlCommand(updateRequestSql, connection, transaction))
                        {
                            updateRequest.Parameters.Add(new NpgsqlParameter("status", NpgsqlDbType.Text) { Value = newStatus });
                            updateRequest.Parameters.Add(new NpgsqlParameter("reviewer", NpgsqlDbType.Integer)
                            {
                                Value = Session.EmployeeId > 0 ? Session.EmployeeId : DBNull.Value
                            });
                            updateRequest.Parameters.Add(new NpgsqlParameter("account", NpgsqlDbType.Text) { Value = Session.AccountName });
                            updateRequest.Parameters.Add(new NpgsqlParameter("displayName", NpgsqlDbType.Text) { Value = Session.DisplayName });
                            updateRequest.Parameters.Add(new NpgsqlParameter("note", NpgsqlDbType.Text)
                            {
                                Value = string.IsNullOrWhiteSpace(reviewNote) ? DBNull.Value : reviewNote.Trim()
                            });
                            updateRequest.Parameters.Add(new NpgsqlParameter("appliedIn", NpgsqlDbType.Timestamp)
                            {
                                Value = newStatus == "Approved" ? appliedIn!.Value : DBNull.Value
                            });
                            updateRequest.Parameters.Add(new NpgsqlParameter("appliedOut", NpgsqlDbType.Timestamp)
                            {
                                Value = newStatus == "Approved" && appliedOut.HasValue ? appliedOut.Value : DBNull.Value
                            });
                            updateRequest.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Bigint) { Value = requestId });
                            int updated = updateRequest.ExecuteNonQuery();
                            if (updated != 1)
                                return 0;
                        }

                        transaction.Commit();
                        return 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not review punch correction request.", ex);
            }
        }
    }
}
