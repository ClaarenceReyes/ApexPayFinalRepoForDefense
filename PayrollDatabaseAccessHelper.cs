using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using Npgsql;
using NpgsqlTypes;

namespace ApexPay
{
    internal static class PayrollHelper
    {
        private static decimal RoundMoney(decimal amount)
        {
            return decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
        }

        public static decimal ComputeSSS(decimal monthlyBasicSalary)
        {
            if (monthlyBasicSalary < 0)
                throw new ArgumentOutOfRangeException(nameof(monthlyBasicSalary));

            // MSC bands increase by ₱500. The minimum MSC is ₱5,000
            // and the maximum MSC is ₱35,000.
            decimal salaryCredit = decimal.Floor((monthlyBasicSalary + 250m) / 500m) * 500m;
            salaryCredit = Math.Max(5000m, Math.Min(salaryCredit, 35000m));

            // Employee share: 5% of the applicable Monthly Salary Credit.
            return RoundMoney(salaryCredit * 0.05m);
        }

        public static decimal ComputePhilHealth(decimal monthlyBasicSalary)
        {
            if (monthlyBasicSalary < 0)
                throw new ArgumentOutOfRangeException(nameof(monthlyBasicSalary));

            // 5% total premium, split equally between employer and employee.
            // The employee share is 2.5%, applied to the ₱10,000–₱100,000 base.
            decimal contributionBase = Math.Max(
                10000m,
                Math.Min(monthlyBasicSalary, 100000m));

            return RoundMoney(contributionBase * 0.025m);
        }

        public static decimal ComputePagIBIG(decimal monthlyBasicSalary)
        {
            if (monthlyBasicSalary < 0)
                throw new ArgumentOutOfRangeException(nameof(monthlyBasicSalary));

            decimal contributionBase = Math.Min(monthlyBasicSalary, 10000m);
            decimal employeeRate = monthlyBasicSalary <= 1500m ? 0.01m : 0.02m;

            return RoundMoney(contributionBase * employeeRate);
        }

        public static decimal ComputeTax(decimal monthlyTaxableCompensation)
        {
            if (monthlyTaxableCompensation < 0)
                throw new ArgumentOutOfRangeException(nameof(monthlyTaxableCompensation));

            if (monthlyTaxableCompensation <= 20833m)
                return 0m;

            if (monthlyTaxableCompensation <= 33332m)
                return RoundMoney((monthlyTaxableCompensation - 20833m) * 0.15m);

            if (monthlyTaxableCompensation <= 66666m)
                return RoundMoney(1875m + (monthlyTaxableCompensation - 33333m) * 0.20m);

            if (monthlyTaxableCompensation <= 166666m)
                return RoundMoney(8541.80m + (monthlyTaxableCompensation - 66667m) * 0.25m);

            if (monthlyTaxableCompensation <= 666666m)
                return RoundMoney(33541.80m + (monthlyTaxableCompensation - 166667m) * 0.30m);

            return RoundMoney(183541.80m + (monthlyTaxableCompensation - 666667m) * 0.35m);
        }





        public static decimal ComputeOvertimePay(decimal basicSalary, decimal overtimeHours)
        {
            if (basicSalary < 0)
                throw new ArgumentOutOfRangeException(nameof(basicSalary));
            if (overtimeHours <= 0)
                return 0m;

            decimal hourlyRate = (basicSalary / 26m) / 8m;
            return RoundMoney(hourlyRate * 1.25m * overtimeHours);
        }

        private static int CountWeekdays(DateTime startInclusive, DateTime endExclusive)
        {
            int weekdays = 0;

            for (DateTime date = startInclusive.Date; date < endExclusive.Date; date = date.AddDays(1))
            {
                if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                    weekdays++;
            }

            return weekdays;
        }

        // Use the reviewed manual payroll workflow instead of legacy automatic attendance deductions.
        [Obsolete("Use CreateManualPaycheck so attendance is reviewed and payroll is audited.")]
        public static int CreatePaycheck(int employeeId,
                                         string payPeriod,
                                         DateTime periodDate,
                                         decimal basicSalary,
                                         decimal allowance,
                                         decimal manualDeductionPercent,
                                         int issuedBy,
                                         bool includeApprovedOvertime)
        {
            AuthorizationHelper.RequireAdminIssuer(issuedBy);

            if (string.IsNullOrWhiteSpace(payPeriod))
                throw new ArgumentException("Pay period is required.", nameof(payPeriod));
            if (basicSalary < 0)
                throw new ArgumentOutOfRangeException(nameof(basicSalary));
            if (allowance < 0)
                throw new ArgumentOutOfRangeException(nameof(allowance));
            if (manualDeductionPercent < 0 || manualDeductionPercent > 100)
                throw new ArgumentOutOfRangeException(nameof(manualDeductionPercent),
                    "Manual deduction percentage must be between 0 and 100.");
            if (includeApprovedOvertime)
                throw new InvalidOperationException(
                    "Approved overtime must be selected for an exact pay period and paid manually through the manual payroll form.");

            basicSalary = RoundMoney(basicSalary);
            allowance = RoundMoney(allowance);

            DateTime monthStart = new DateTime(periodDate.Year, periodDate.Month, 1);
            DateTime nextMonth = monthStart.AddMonths(1);


            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                {
                    conn.Open();

                    using (var transaction = conn.BeginTransaction())
                    {
                        decimal overtimeHours = 0m;
                        var overtimeIds = new List<int>();

                        if (includeApprovedOvertime)
                        {
                            string overtimeSql =
                                "SELECT id, hours FROM overtime " +
                                "WHERE employee_id = @empId AND status = 'Approved' " +
                                "AND payroll_paycheck_id IS NULL " +
                                "AND ot_date >= @monthStart AND ot_date < @nextMonth " +
                                "FOR UPDATE;";

                            using (var overtimeCmd = new NpgsqlCommand(overtimeSql, conn, transaction))
                            {
                                overtimeCmd.Parameters.Add(
                                    new NpgsqlParameter("empId", NpgsqlDbType.Integer) { Value = employeeId });
                                overtimeCmd.Parameters.Add(
                                    new NpgsqlParameter("monthStart", NpgsqlDbType.Date) { Value = monthStart });
                                overtimeCmd.Parameters.Add(
                                    new NpgsqlParameter("nextMonth", NpgsqlDbType.Date) { Value = nextMonth });

                                using (var reader = overtimeCmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        overtimeIds.Add(reader.GetInt32(0));
                                        overtimeHours += reader.GetDecimal(1);
                                    }
                                }
                            }
                        }

                        int totalWorkdays = CountWeekdays(monthStart, nextMonth);
                        DateTime attendanceEndExclusive = DateTime.Today < nextMonth
                            ? DateTime.Today
                            : nextMonth;
                        if (attendanceEndExclusive < monthStart)
                            attendanceEndExclusive = monthStart;

                        int expectedWorkdays = CountWeekdays(monthStart, attendanceEndExclusive);
                        const string attendanceSql =
                            "SELECT COUNT(DISTINCT attendance_date) FROM attendance " +
                            "WHERE employee_id = @empId AND attendance_date >= @monthStart " +
                            "AND attendance_date < @attendanceEnd AND time_in IS NOT NULL " +
                            "AND EXTRACT(ISODOW FROM attendance_date) < 6;";

                        int attendedWorkdays;
                        using (var attendanceCmd = new NpgsqlCommand(attendanceSql, conn, transaction))
                        {
                            attendanceCmd.Parameters.Add(
                                new NpgsqlParameter("empId", NpgsqlDbType.Integer) { Value = employeeId });
                            attendanceCmd.Parameters.Add(
                                new NpgsqlParameter("monthStart", NpgsqlDbType.Date) { Value = monthStart });
                            attendanceCmd.Parameters.Add(
                                new NpgsqlParameter("attendanceEnd", NpgsqlDbType.Date) { Value = attendanceEndExclusive });
                            attendedWorkdays = Convert.ToInt32(attendanceCmd.ExecuteScalar());
                        }

                        int missedWorkdays = Math.Max(0, expectedWorkdays - attendedWorkdays);
                        decimal dailyRate = totalWorkdays == 0 ? 0m : basicSalary / totalWorkdays;
                        decimal attendanceDeduction = RoundMoney(
                            Math.Min(basicSalary, dailyRate * missedWorkdays));

                        decimal overtimePay = ComputeOvertimePay(basicSalary, overtimeHours);
                        decimal grossSalary = RoundMoney(basicSalary + allowance + overtimePay);
                        decimal manualDeductions = RoundMoney(
                            basicSalary * manualDeductionPercent / 100m);

                        decimal sss = ComputeSSS(basicSalary);
                        decimal philhealth = ComputePhilHealth(basicSalary);
                        decimal pagibig = ComputePagIBIG(basicSalary);

                        decimal sssPercent = 5m;
                        decimal philhealthPercent = 2.5m;
                        decimal pagibigPercent = basicSalary <= 1500m ? 1m : 2m;

                        // Manual deductions such as loans or other post-tax deductions do not reduce taxable compensation.
                        decimal taxableIncome = Math.Max(
                            0m,
                            grossSalary - sss - philhealth - pagibig - attendanceDeduction);
                        decimal tax = ComputeTax(taxableIncome);
                        decimal totalDeductions = RoundMoney(
                            sss + philhealth + pagibig + tax + manualDeductions + attendanceDeduction);
                        decimal netPay = RoundMoney(grossSalary - totalDeductions);

                        if (netPay < 0)
                        {
                            throw new DataAccessException(
                                "Total deductions exceed gross pay. Reduce the manual deduction percentage.",
                                new InvalidOperationException("Calculated net pay was negative."));
                        }

                        string paycheckSql =
                            "INSERT INTO paycheck " +
                            "(employee_id, pay_period, basic_salary, allowance, overtime_hours, overtime_pay, gross_salary, " +
                            "sss, philhealth, pagibig, tax, manual_deductions, attendance_deduction, " +
                            "attendance_days, missed_workdays, total_deductions, net_pay, issued_by, " +
                            "sss_percent, philhealth_percent, pagibig_percent) " +
                            "VALUES (@empId, @period, @basic, @allowance, @otHours, @otPay, @gross, " +
                            "@sss, @philhealth, @pagibig, @tax, @manualDed, @attendanceDed, " +
                            "@attendanceDays, @missedWorkdays, @totalDed, @netPay, @issuedBy, " +
                            "@sssPerc, @phPerc, @pagPerc) RETURNING id;";

                        int newPaycheckId;
                        // Insert the paycheck record
                        using (var paycheckCmd = new NpgsqlCommand(paycheckSql, conn, transaction))
                        {
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("empId", NpgsqlDbType.Integer) { Value = employeeId });
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("period", NpgsqlDbType.Text) { Value = payPeriod });
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("basic", NpgsqlDbType.Numeric) { Value = basicSalary });
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("allowance", NpgsqlDbType.Numeric) { Value = allowance });
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("otHours", NpgsqlDbType.Numeric) { Value = overtimeHours });
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("otPay", NpgsqlDbType.Numeric) { Value = overtimePay });
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("gross", NpgsqlDbType.Numeric) { Value = grossSalary });
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("sss", NpgsqlDbType.Numeric) { Value = sss });
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("philhealth", NpgsqlDbType.Numeric) { Value = philhealth });
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("pagibig", NpgsqlDbType.Numeric) { Value = pagibig });
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("tax", NpgsqlDbType.Numeric) { Value = tax });
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("manualDed", NpgsqlDbType.Numeric) { Value = manualDeductions });
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("attendanceDed", NpgsqlDbType.Numeric) { Value = attendanceDeduction });
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("attendanceDays", NpgsqlDbType.Integer) { Value = attendedWorkdays });
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("missedWorkdays", NpgsqlDbType.Integer) { Value = missedWorkdays });
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("totalDed", NpgsqlDbType.Numeric) { Value = totalDeductions });
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("netPay", NpgsqlDbType.Numeric) { Value = netPay });
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("issuedBy", NpgsqlDbType.Integer) { Value = issuedBy });
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("sssPerc", NpgsqlDbType.Numeric) { Value = sssPercent });
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("phPerc", NpgsqlDbType.Numeric) { Value = philhealthPercent });
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("pagPerc", NpgsqlDbType.Numeric) { Value = pagibigPercent });

                            newPaycheckId = Convert.ToInt32(paycheckCmd.ExecuteScalar());
                        }

                        // Mark the approved overtime records as processed
                        foreach (int overtimeId in overtimeIds)
                        {
                            const string updateOvertimeSql =
                                "UPDATE overtime SET status = 'Processed', payroll_paycheck_id = @paycheckId " +
                                "WHERE id = @id AND status = 'Approved' AND payroll_paycheck_id IS NULL;";

                            using (var updateCmd =
                                   new NpgsqlCommand(updateOvertimeSql, conn, transaction))
                            {
                                updateCmd.Parameters.Add(
                                    new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = overtimeId });
                                updateCmd.Parameters.Add(
                                    new NpgsqlParameter("paycheckId", NpgsqlDbType.Integer) { Value = newPaycheckId });

                                if (updateCmd.ExecuteNonQuery() != 1)
                                {
                                    throw new InvalidOperationException(
                                        "An approved overtime record could not be marked as processed.");
                                }
                            }
                        }

                        transaction.Commit();
                        return 1;
                    }
                }
            }
            catch (DataAccessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not create paycheck.", ex);
            }
        }



        public static DataTable GetApprovedOvertimeForPeriod(int employeeId, DateTime periodStart, DateTime periodEnd)
        {
            AuthorizationHelper.RequireAdmin();
            if (employeeId <= 0)
                throw new ArgumentOutOfRangeException(nameof(employeeId));
            if (periodStart.Date > periodEnd.Date)
                throw new ArgumentException("Pay period start must be on or before its end.");

            var table = new DataTable();
            const string sql =
                "SELECT id, ot_date, hours, reason FROM overtime " +
                "WHERE employee_id = @employeeId AND status = 'Approved' " +
                "AND payroll_paycheck_id IS NULL AND ot_date >= @periodStart " +
                "AND ot_date <= @periodEnd ORDER BY ot_date, id;";
            try
            {
                using (var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var command = new NpgsqlCommand(sql, connection))
                using (var adapter = new NpgsqlDataAdapter(command))
                {
                    command.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer) { Value = employeeId });
                    command.Parameters.Add(new NpgsqlParameter("periodStart", NpgsqlDbType.Date) { Value = periodStart.Date });
                    command.Parameters.Add(new NpgsqlParameter("periodEnd", NpgsqlDbType.Date) { Value = periodEnd.Date });
                    adapter.Fill(table);
                }
                return table;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not load approved overtime for this pay period.", ex);
            }
        }

        public static int CreateManualPaycheck(
            int employeeId,
            string payPeriod,
            List<ManualPayrollLineItem> lineItems,
            decimal daysWorked,
            int issuedBy,
            DateTime periodStart,
            DateTime periodEnd,
            List<int> approvedOvertimeIds,
            string attendanceReviewFingerprint,
            decimal lateDeductionRatePerMinute,
            int? correctionOfId = null,
            string correctionReason = "")
        {
            AuthorizationHelper.RequireAdminIssuer(issuedBy);

            if (employeeId <= 0)
                throw new ArgumentOutOfRangeException(nameof(employeeId));
            if (string.IsNullOrWhiteSpace(payPeriod))
                throw new ArgumentException("Pay period is required.", nameof(payPeriod));
            if (daysWorked < 0 || daysWorked > 31 || decimal.Truncate(daysWorked) != daysWorked)
                throw new ArgumentOutOfRangeException(nameof(daysWorked), "Days worked must be a whole number from 0 to 31.");
            if (lineItems == null || lineItems.Count == 0)
                throw new ArgumentException("At least one payroll line is required.", nameof(lineItems));
            if (periodStart.Date > periodEnd.Date)
                throw new ArgumentException("Pay period start must be on or before its end.");
            if (approvedOvertimeIds == null || approvedOvertimeIds.Exists(id => id <= 0) ||
                approvedOvertimeIds.Distinct().Count() != approvedOvertimeIds.Count)
                throw new ArgumentException("Selected overtime request IDs must be unique positive IDs.", nameof(approvedOvertimeIds));
            if (string.IsNullOrWhiteSpace(attendanceReviewFingerprint))
                throw new ArgumentException("Review the attendance reconciliation before issuing payroll.", nameof(attendanceReviewFingerprint));
            if (lateDeductionRatePerMinute < 0)
                throw new ArgumentOutOfRangeException(nameof(lateDeductionRatePerMinute));
            lateDeductionRatePerMinute = RoundMoney(lateDeductionRatePerMinute);
            if (correctionOfId.HasValue && correctionOfId.Value <= 0)
                throw new ArgumentOutOfRangeException(nameof(correctionOfId));
            if (correctionOfId.HasValue && string.IsNullOrWhiteSpace(correctionReason))
                throw new ArgumentException("A reason is required for a payroll correction.", nameof(correctionReason));
            if (correctionReason?.Trim().Length > 1000)
                throw new ArgumentException("The correction reason cannot exceed 1,000 characters.", nameof(correctionReason));
            if (approvedOvertimeIds.Count > 0 && !lineItems.Exists(item => item.IsEarning &&
                item.Description.Equals("OT Regular Day", StringComparison.OrdinalIgnoreCase) && item.Amount > 0))
                throw new ArgumentException("Enter a positive OT Regular Day amount before processing approved overtime.", nameof(lineItems));

            foreach (ManualPayrollLineItem item in lineItems)
            {
                if (string.IsNullOrWhiteSpace(item.Description))
                    throw new ArgumentException("Every payroll line must have a description.", nameof(lineItems));
                if (item.Amount < 0)
                    throw new ArgumentOutOfRangeException(nameof(lineItems), "Payroll line amounts cannot be negative.");
                if (item.MonthlyRate < 0 || item.DailyRate < 0)
                    throw new ArgumentOutOfRangeException(nameof(lineItems), "Payroll rates cannot be negative.");
                if (item.Percentage is < 0 or > 100)
                    throw new ArgumentOutOfRangeException(nameof(lineItems), "Deduction percentages must be between 0 and 100.");

                item.Amount = RoundMoney(item.Amount);
                if (item.MonthlyRate.HasValue)
                    item.MonthlyRate = RoundMoney(item.MonthlyRate.Value);
                if (item.DailyRate.HasValue)
                    item.DailyRate = RoundMoney(item.DailyRate.Value);
                if (item.Percentage.HasValue)
                    item.Percentage = decimal.Round(item.Percentage.Value, 4, MidpointRounding.AwayFromZero);
            }

            decimal grossSalary = RoundMoney(lineItems
                .Where(item => item.IsEarning)
                .Sum(item => item.Amount));

            foreach (ManualPayrollLineItem item in lineItems.Where(item => !item.IsEarning))
            {
                if (item.Percentage.HasValue && !item.IsAmountManual)
                    item.Amount = RoundMoney(grossSalary * item.Percentage.Value / 100m);
            }

            decimal totalDeductions = RoundMoney(lineItems
                .Where(item => !item.IsEarning)
                .Sum(item => item.Amount));
            decimal netPay = RoundMoney(grossSalary - totalDeductions);

            if (grossSalary <= 0)
                throw new ArgumentException("Gross pay must be greater than zero.", nameof(lineItems));
            if (netPay < 0)
                throw new ArgumentException("Total deductions cannot be greater than gross pay.", nameof(lineItems));

            decimal basicSalary = lineItems.FirstOrDefault(item => item.IsEarning &&
                item.Description.Equals("Basic Taxable Salary", StringComparison.OrdinalIgnoreCase))?.Amount ?? 0m;
            decimal overtimePay = lineItems.Where(item => item.IsEarning &&
                (item.Description.Contains("OT", StringComparison.OrdinalIgnoreCase) ||
                 item.Description.Contains("Overtime", StringComparison.OrdinalIgnoreCase)))
                .Sum(item => item.Amount);
            decimal allowance = grossSalary - basicSalary - overtimePay;
            decimal sss = GetManualDeductionAmount(lineItems, "sss");
            decimal philhealth = GetManualDeductionAmount(lineItems, "philhealth");
            decimal pagibig = GetManualDeductionAmount(lineItems, "pag-ibig", "pagibig");
            decimal tax = GetManualDeductionAmount(lineItems, "withholding tax", "tax");
            decimal attendanceDeduction = GetManualDeductionAmount(lineItems, "attendance deduction", "late deduction");
            decimal otherDeductions = RoundMoney(lineItems.Where(item => !item.IsEarning &&
                !IsNamedDeduction(item.Description, "sss", "philhealth", "pag-ibig", "pagibig", "withholding tax", "tax", "attendance deduction", "late deduction"))
                .Sum(item => item.Amount));
            decimal sssPercent = GetManualDeductionPercent(lineItems, "sss");
            decimal philhealthPercent = GetManualDeductionPercent(lineItems, "philhealth");
            decimal pagibigPercent = GetManualDeductionPercent(lineItems, "pag-ibig", "pagibig");

            const string paycheckSql =
                "INSERT INTO paycheck " +
                "(employee_id, pay_period, basic_salary, allowance, overtime_hours, overtime_pay, gross_salary, " +
                "sss, philhealth, pagibig, tax, manual_deductions, attendance_deduction, " +
                "attendance_days, missed_workdays, scheduled_workdays, complete_attendance_days, " +
                "approved_leave_days, absence_days, incomplete_punches, total_deductions, net_pay, issued_by, " +
                "sss_percent, philhealth_percent, pagibig_percent, prepared_by, correction_of_id, correction_reason) " +
                "VALUES (@employeeId, @period, @basic, @allowance, @overtimeHours, @overtimePay, @gross, " +
                "@sss, @philhealth, @pagibig, @tax, @otherDeductions, @attendanceDeduction, " +
                "@daysWorked, @absenceDays, @scheduledWorkdays, @completeAttendanceDays, " +
                "@approvedLeaveDays, @absenceDays, @incompletePunches, @totalDeductions, @netPay, @issuedBy, " +
                "@sssPercent, @philhealthPercent, @pagibigPercent, @issuedBy, @correctionOfId, @correctionReason) " +
                "RETURNING id, correction_of_id;";

            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction(IsolationLevel.Serializable))
                    {
                        using (var employeeLock = new NpgsqlCommand(
                            "SELECT id FROM employee WHERE id = @employeeId FOR UPDATE;", conn, transaction))
                        {
                            employeeLock.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer) { Value = employeeId });
                            if (employeeLock.ExecuteScalar() == null)
                                throw new InvalidOperationException("The selected employee no longer exists.");
                        }
                        bool isPaidAdjustment = false;
                        if (correctionOfId.HasValue)
                        {
                            const string correctionParentSql =
                                "SELECT employee_id, pay_period, status, correction_of_id FROM paycheck WHERE id = @id FOR UPDATE;";
                            using (var parentCommand = new NpgsqlCommand(correctionParentSql, conn, transaction))
                            {
                                parentCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = correctionOfId.Value });
                                using (var parentReader = parentCommand.ExecuteReader())
                                {
                                    if (!parentReader.Read() || parentReader.GetInt32(0) != employeeId ||
                                        !string.Equals(parentReader.GetString(1), payPeriod.Trim(), StringComparison.Ordinal) ||
                                        (parentReader.GetString(2) != "Paid" && parentReader.GetString(2) != "Voided"))
                                        throw new InvalidOperationException("Corrections must link to an existing paid or voided paycheck for the same employee and pay period.");
                                    isPaidAdjustment = parentReader.GetString(2) == "Paid";
                                }
                            }
                        }
                        if (isPaidAdjustment &&
                            (basicSalary != 0m || overtimePay != 0m || approvedOvertimeIds.Count > 0 ||
                             !lineItems.Exists(item => item.IsEarning && item.Amount > 0 &&
                                 item.Description.Contains("adjustment", StringComparison.OrdinalIgnoreCase)) ||
                             lineItems.Exists(item => item.IsEarning && item.Amount > 0 &&
                                 !item.Description.Contains("adjustment", StringComparison.OrdinalIgnoreCase))))
                            throw new InvalidOperationException("A correction to a paid paycheck must be an additive adjustment: use the Payroll Adjustment earning line only, and do not include base salary or approved overtime.");
                        AttendanceReconciliation attendanceSummary = AttendanceReconciliationHelper.LoadForPayroll(
                            conn, transaction, employeeId, periodStart.Date, periodEnd.Date);
                        if (!attendanceSummary.HasConfiguredSchedule)
                            throw new InvalidOperationException("Configure this employee's weekly work schedule before issuing payroll.");
                        if (attendanceSummary.PendingPunchCorrections > 0)
                            throw new InvalidOperationException("Resolve pending punch correction requests for this pay period before issuing payroll.");
                        if (!string.Equals(attendanceSummary.Fingerprint, attendanceReviewFingerprint, StringComparison.Ordinal))
                            throw new InvalidOperationException("Attendance, leave, schedule, or holiday data changed after review. Reload and review the attendance summary before issuing payroll.");

                        ManualPayrollLineItem? lateDeductionLine = lineItems.SingleOrDefault(item => !item.IsEarning &&
                            item.Description.Equals("Late Deduction", StringComparison.OrdinalIgnoreCase));
                        decimal expectedLateDeduction = RoundMoney(attendanceSummary.LateMinutes * lateDeductionRatePerMinute);
                        if (lateDeductionLine == null && expectedLateDeduction > 0m)
                            throw new InvalidOperationException("A Late Deduction line is required when the per-minute rate produces a deduction.");
                        if (lateDeductionLine != null)
                        {
                            if (lateDeductionLine.Amount != expectedLateDeduction)
                                throw new InvalidOperationException("The Late Deduction amount does not match the reviewed late minutes and the entered per-minute rate. Reload the attendance review and recalculate payroll.");
                            lateDeductionLine.Description = string.Format(
                                System.Globalization.CultureInfo.InvariantCulture,
                                "Late Deduction ({0} min @ ₱{1:0.####}/min)",
                                attendanceSummary.LateMinutes,
                                lateDeductionRatePerMinute);
                        }

                        decimal overtimeHours = 0m;
                        if (approvedOvertimeIds.Count > 0)
                        {
                            const string lockOvertimeSql =
                                "SELECT id, hours FROM overtime WHERE id = ANY(@overtimeIds) " +
                                "AND employee_id = @employeeId AND status = 'Approved' " +
                                "AND payroll_paycheck_id IS NULL AND ot_date >= @periodStart " +
                                "AND ot_date <= @periodEnd ORDER BY id FOR UPDATE;";
                            int lockedCount = 0;
                            using (var overtimeCmd = new NpgsqlCommand(lockOvertimeSql, conn, transaction))
                            {
                                overtimeCmd.Parameters.Add(new NpgsqlParameter("overtimeIds", NpgsqlDbType.Array | NpgsqlDbType.Integer)
                                {
                                    Value = approvedOvertimeIds.ToArray()
                                });
                                overtimeCmd.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer) { Value = employeeId });
                                overtimeCmd.Parameters.Add(new NpgsqlParameter("periodStart", NpgsqlDbType.Date) { Value = periodStart.Date });
                                overtimeCmd.Parameters.Add(new NpgsqlParameter("periodEnd", NpgsqlDbType.Date) { Value = periodEnd.Date });
                                using (var reader = overtimeCmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        lockedCount++;
                                        overtimeHours += reader.GetDecimal(1);
                                    }
                                }
                            }

                            if (lockedCount != approvedOvertimeIds.Count)
                                throw new InvalidOperationException("One or more selected overtime requests are no longer approved or do not belong to this employee and pay period. Reload overtime and try again.");

                            ManualPayrollLineItem overtimeLine = lineItems.Find(item => item.IsEarning &&
                                item.Description.Equals("OT Regular Day", StringComparison.OrdinalIgnoreCase))!;
                            overtimeLine.Description += " (approved overtime: " + lockedCount + " request(s), " +
                                overtimeHours.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + " hours)";
                        }

                        int newPaycheckId;
                        int? linkedCorrectionId;
                        using (var cmd = new NpgsqlCommand(paycheckSql, conn, transaction))
                        {
                            cmd.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer) { Value = employeeId });
                            cmd.Parameters.Add(new NpgsqlParameter("period", NpgsqlDbType.Text) { Value = payPeriod.Trim() });
                            cmd.Parameters.Add(new NpgsqlParameter("basic", NpgsqlDbType.Numeric) { Value = basicSalary });
                            cmd.Parameters.Add(new NpgsqlParameter("allowance", NpgsqlDbType.Numeric) { Value = allowance });
                            cmd.Parameters.Add(new NpgsqlParameter("overtimeHours", NpgsqlDbType.Numeric) { Value = overtimeHours });
                            cmd.Parameters.Add(new NpgsqlParameter("overtimePay", NpgsqlDbType.Numeric) { Value = overtimePay });
                            cmd.Parameters.Add(new NpgsqlParameter("gross", NpgsqlDbType.Numeric) { Value = grossSalary });
                            cmd.Parameters.Add(new NpgsqlParameter("sss", NpgsqlDbType.Numeric) { Value = sss });
                            cmd.Parameters.Add(new NpgsqlParameter("philhealth", NpgsqlDbType.Numeric) { Value = philhealth });
                            cmd.Parameters.Add(new NpgsqlParameter("pagibig", NpgsqlDbType.Numeric) { Value = pagibig });
                            cmd.Parameters.Add(new NpgsqlParameter("tax", NpgsqlDbType.Numeric) { Value = tax });
                            cmd.Parameters.Add(new NpgsqlParameter("otherDeductions", NpgsqlDbType.Numeric) { Value = otherDeductions });
                            cmd.Parameters.Add(new NpgsqlParameter("attendanceDeduction", NpgsqlDbType.Numeric) { Value = attendanceDeduction });
                            cmd.Parameters.Add(new NpgsqlParameter("daysWorked", NpgsqlDbType.Integer) { Value = (int)daysWorked });
                            cmd.Parameters.Add(new NpgsqlParameter("absenceDays", NpgsqlDbType.Integer) { Value = attendanceSummary.AbsenceDays });
                            cmd.Parameters.Add(new NpgsqlParameter("scheduledWorkdays", NpgsqlDbType.Integer) { Value = attendanceSummary.ScheduledWorkdays });
                            cmd.Parameters.Add(new NpgsqlParameter("completeAttendanceDays", NpgsqlDbType.Integer) { Value = attendanceSummary.CompleteAttendanceDays });
                            cmd.Parameters.Add(new NpgsqlParameter("approvedLeaveDays", NpgsqlDbType.Integer) { Value = attendanceSummary.ApprovedLeaveDays });
                            cmd.Parameters.Add(new NpgsqlParameter("incompletePunches", NpgsqlDbType.Integer) { Value = attendanceSummary.IncompletePunches });
                            cmd.Parameters.Add(new NpgsqlParameter("totalDeductions", NpgsqlDbType.Numeric) { Value = totalDeductions });
                            cmd.Parameters.Add(new NpgsqlParameter("netPay", NpgsqlDbType.Numeric) { Value = netPay });
                            cmd.Parameters.Add(new NpgsqlParameter("issuedBy", NpgsqlDbType.Integer) { Value = issuedBy });
                            cmd.Parameters.Add(new NpgsqlParameter("sssPercent", NpgsqlDbType.Numeric) { Value = sssPercent });
                            cmd.Parameters.Add(new NpgsqlParameter("philhealthPercent", NpgsqlDbType.Numeric) { Value = philhealthPercent });
                            cmd.Parameters.Add(new NpgsqlParameter("pagibigPercent", NpgsqlDbType.Numeric) { Value = pagibigPercent });
                            cmd.Parameters.Add(new NpgsqlParameter("correctionOfId", NpgsqlDbType.Integer)
                            {
                                Value = correctionOfId.HasValue ? correctionOfId.Value : DBNull.Value
                            });
                            cmd.Parameters.Add(new NpgsqlParameter("correctionReason", NpgsqlDbType.Text)
                            {
                                Value = correctionOfId.HasValue ? correctionReason.Trim() : DBNull.Value
                            });
                            using (var reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new InvalidOperationException("The paycheck record was not returned after insertion.");
                                newPaycheckId = reader.GetInt32(0);
                                linkedCorrectionId = reader.IsDBNull(1) ? null : reader.GetInt32(1);
                            }
                        }

                        AttendanceReconciliationHelper.SaveSnapshot(conn, transaction, newPaycheckId, attendanceSummary);

                        const string lineSql =
                            "INSERT INTO paycheck_line_item " +
                            "(paycheck_id, is_earning, description, monthly_rate, daily_rate, amount, percentage, amount_is_manual) " +
                            "VALUES (@paycheckId, @isEarning, @description, @monthlyRate, @dailyRate, @amount, @percentage, @amountIsManual);";

                        foreach (ManualPayrollLineItem item in lineItems)
                        {
                            using (var cmd = new NpgsqlCommand(lineSql, conn, transaction))
                            {
                                cmd.Parameters.Add(new NpgsqlParameter("paycheckId", NpgsqlDbType.Integer) { Value = newPaycheckId });
                                cmd.Parameters.Add(new NpgsqlParameter("isEarning", NpgsqlDbType.Boolean) { Value = item.IsEarning });
                                cmd.Parameters.Add(new NpgsqlParameter("description", NpgsqlDbType.Text) { Value = item.Description.Trim() });
                                cmd.Parameters.Add(new NpgsqlParameter("monthlyRate", NpgsqlDbType.Numeric) { Value = item.MonthlyRate.HasValue ? item.MonthlyRate.Value : DBNull.Value });
                                cmd.Parameters.Add(new NpgsqlParameter("dailyRate", NpgsqlDbType.Numeric) { Value = item.DailyRate.HasValue ? item.DailyRate.Value : DBNull.Value });
                                cmd.Parameters.Add(new NpgsqlParameter("amount", NpgsqlDbType.Numeric) { Value = item.Amount });
                                cmd.Parameters.Add(new NpgsqlParameter("percentage", NpgsqlDbType.Numeric) { Value = item.Percentage.HasValue ? item.Percentage.Value : DBNull.Value });
                                cmd.Parameters.Add(new NpgsqlParameter("amountIsManual", NpgsqlDbType.Boolean) { Value = item.IsAmountManual });
                                cmd.ExecuteNonQuery();
                            }
                        }

                        PayrollAuditDatabaseHelper.RecordEvent(
                            conn, transaction, newPaycheckId,
                            linkedCorrectionId.HasValue ? "CorrectionIssued" : "Issued",
                            linkedCorrectionId.HasValue ? correctionReason.Trim() : "",
                            null, "Pending",
                            linkedCorrectionId.HasValue ? "{\"correctionOfId\":" + linkedCorrectionId.Value + "}" : "{}");

                        if (approvedOvertimeIds.Count > 0)
                        {
                            const string processOvertimeSql =
                                "UPDATE overtime SET status = 'Processed', payroll_paycheck_id = @paycheckId " +
                                "WHERE id = ANY(@overtimeIds) AND employee_id = @employeeId " +
                                "AND status = 'Approved' AND payroll_paycheck_id IS NULL;";
                            using (var command = new NpgsqlCommand(processOvertimeSql, conn, transaction))
                            {
                                command.Parameters.Add(new NpgsqlParameter("paycheckId", NpgsqlDbType.Integer) { Value = newPaycheckId });
                                command.Parameters.Add(new NpgsqlParameter("overtimeIds", NpgsqlDbType.Array | NpgsqlDbType.Integer)
                                {
                                    Value = approvedOvertimeIds.ToArray()
                                });
                                command.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer) { Value = employeeId });
                                if (command.ExecuteNonQuery() != approvedOvertimeIds.Count)
                                    throw new InvalidOperationException("One or more overtime requests could not be marked as processed. The paycheck was not issued.");
                            }
                        }

                        transaction.Commit();
                        return newPaycheckId;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not create manual paycheck.", ex);
            }
        }

        private static decimal GetManualDeductionAmount(IEnumerable<ManualPayrollLineItem> lineItems, params string[] names)
        {
            return RoundMoney(lineItems.Where(item => !item.IsEarning &&
                IsNamedDeduction(item.Description, names)).Sum(item => item.Amount));
        }

        private static decimal GetManualDeductionPercent(IEnumerable<ManualPayrollLineItem> lineItems, params string[] names)
        {
            return lineItems.FirstOrDefault(item => !item.IsEarning &&
                item.Percentage.HasValue && IsNamedDeduction(item.Description, names))?.Percentage ?? 0m;
        }

        private static bool IsNamedDeduction(string description, params string[] names)
        {
            foreach (string name in names)
            {
                if (description.Contains(name, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        public static DataTable GetPaycheckLineItemsForEmployee(int paycheckId, int employeeId)
        {
            AuthorizationHelper.RequireOwnEmployeeRecord(employeeId);
            if (paycheckId <= 0)
                throw new ArgumentOutOfRangeException(nameof(paycheckId));

            var dt = new DataTable();
            const string sql =
                "SELECT CASE WHEN li.is_earning THEN 'Earning' ELSE 'Deduction' END AS type, " +
                "li.description, li.monthly_rate, li.daily_rate, li.amount, li.percentage " +
                "FROM paycheck p JOIN paycheck_line_item li ON li.paycheck_id = p.id " +
                "WHERE p.id = @paycheckId AND p.employee_id = @employeeId " +
                "ORDER BY li.id;";

            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var adapter = new NpgsqlDataAdapter(cmd))
                {
                    cmd.Parameters.Add(new NpgsqlParameter("paycheckId", NpgsqlDbType.Integer) { Value = paycheckId });
                    cmd.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer) { Value = employeeId });
                    adapter.Fill(dt);
                }
                return dt;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not load paycheck line items.", ex);
            }
        }

        public static DataTable GetPaycheckAttendanceDetailsForEmployee(int paycheckId, int employeeId)
        {
            AuthorizationHelper.RequireOwnEmployeeRecord(employeeId);
            if (paycheckId <= 0)
                throw new ArgumentOutOfRangeException(nameof(paycheckId));

            var dt = new DataTable();
            const string sql =
                "SELECT detail.work_date, detail.is_scheduled, detail.shift_start, detail.shift_end, " +
                "detail.holiday_name, detail.time_in, detail.time_out, " +
                "detail.approved_leave_type, detail.attendance_status " +
                "FROM paycheck p JOIN paycheck_attendance_detail detail ON detail.paycheck_id = p.id " +
                "WHERE p.id = @paycheckId AND p.employee_id = @employeeId ORDER BY detail.work_date;";
            try
            {
                using (var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var command = new NpgsqlCommand(sql, connection))
                using (var adapter = new NpgsqlDataAdapter(command))
                {
                    command.Parameters.Add(new NpgsqlParameter("paycheckId", NpgsqlDbType.Integer) { Value = paycheckId });
                    command.Parameters.Add(new NpgsqlParameter("employeeId", NpgsqlDbType.Integer) { Value = employeeId });
                    adapter.Fill(dt);
                }
                return dt;
            }
            catch (PostgresException ex) when (
                ex.SqlState == PostgresErrorCodes.UndefinedTable ||
                ex.SqlState == PostgresErrorCodes.UndefinedColumn)
            {
                var unavailableDetails = CreateEmptyPaycheckAttendanceDetails();
                unavailableDetails.ExtendedProperties["AttendanceSchemaUnavailable"] = true;
                return unavailableDetails;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not load paycheck attendance details.", ex);
            }
        }

        private static DataTable CreateEmptyPaycheckAttendanceDetails()
        {
            var details = new DataTable();
            details.Columns.Add("work_date", typeof(DateTime));
            details.Columns.Add("is_scheduled", typeof(bool));
            details.Columns.Add("shift_start", typeof(TimeSpan));
            details.Columns.Add("shift_end", typeof(TimeSpan));
            details.Columns.Add("holiday_name", typeof(string));
            details.Columns.Add("time_in", typeof(DateTime));
            details.Columns.Add("time_out", typeof(DateTime));
            details.Columns.Add("approved_leave_type", typeof(string));
            details.Columns.Add("attendance_status", typeof(string));
            return details;
        }

        // method to get paychecks by employee id
        public static DataTable GetPaychecksByEmployee(int employeeId)
        {
            AuthorizationHelper.RequireOwnEmployeeRecord(employeeId);

            var dt = new DataTable();
            string sql =
                        "SELECT p.id, p.employee_id, " +
                        "CONCAT(e.first_name, ' ', COALESCE(e.middle_initial || '. ', ''), e.last_name) AS employee_name, " +
                        "p.pay_period, " +
                        "p.basic_salary, p.allowance, p.overtime_hours, p.overtime_pay, p.gross_salary, " +
                        "p.sss, p.philhealth, p.pagibig, p.tax, p.manual_deductions, " +
                        "p.attendance_deduction, p.attendance_days, p.missed_workdays, p.scheduled_workdays, " +
                        "p.complete_attendance_days, p.approved_leave_days, p.absence_days, p.incomplete_punches, p.total_deductions, " +
                        "p.net_pay, p.status, p.issued_at, p.paid_at, p.prepared_by, p.reviewed_by, " +
                        "p.correction_of_id, p.correction_reason, p.void_reason " +
                        "FROM paycheck p JOIN employee e ON e.id = p.employee_id " +
                        "WHERE p.employee_id = @empId " +
                        "ORDER BY p.issued_at DESC;";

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
                throw new DataAccessException("Could not load paychecks.", ex);
            }
        }

        public static DataRow GetCorrectionSource(int paycheckId)
        {
            AuthorizationHelper.RequireAdmin();
            if (paycheckId <= 0)
                throw new ArgumentOutOfRangeException(nameof(paycheckId));
            var source = new DataTable();
            const string sql =
                "SELECT p.employee_id, p.pay_period, p.status, p.correction_of_id, " +
                "EXISTS (SELECT 1 FROM paycheck child WHERE child.correction_of_id = p.id AND child.status <> 'Voided') AS has_active_correction, " +
                "MIN(detail.work_date)::timestamp AS period_start, MAX(detail.work_date)::timestamp AS period_end " +
                "FROM paycheck p LEFT JOIN paycheck_attendance_detail detail ON detail.paycheck_id = p.id " +
                "WHERE p.id = @id GROUP BY p.id;";
            try
            {
                using (var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var command = new NpgsqlCommand(sql, connection))
                using (var adapter = new NpgsqlDataAdapter(command))
                {
                    command.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = paycheckId });
                    adapter.Fill(source);
                }
                if (source.Rows.Count != 1)
                    throw new InvalidOperationException("The selected paycheck does not exist.");
                if (!string.Equals(Convert.ToString(source.Rows[0]["status"]), "Paid", StringComparison.Ordinal) &&
                    !string.Equals(Convert.ToString(source.Rows[0]["status"]), "Voided", StringComparison.Ordinal))
                    throw new InvalidOperationException("Only paid or voided paychecks can be corrected.");
                if (Convert.ToBoolean(source.Rows[0]["has_active_correction"]))
                    throw new InvalidOperationException("This paycheck already has an active correction. Select the latest paid correction or void the pending correction first.");
                if (source.Rows[0]["period_start"] == DBNull.Value || source.Rows[0]["period_end"] == DBNull.Value)
                    throw new InvalidOperationException("This legacy paycheck has no saved attendance-period snapshot and cannot be replaced from this screen.");
                return source.Rows[0];
            }
            catch (Exception ex) when (ex is not DataAccessException)
            {
                throw new DataAccessException("Could not load paycheck correction details.", ex);
            }
        }

        // method to get all paychecks
        public static DataTable GetAllPaychecks()
        {
            AuthorizationHelper.RequireAdmin();

            var dt = new DataTable();
            string sql =
                "SELECT p.id, p.employee_id, " +
                "CONCAT(e.first_name, ' ', COALESCE(e.middle_initial || '. ', ''), e.last_name) AS employee_name, " +
                "p.pay_period, p.overtime_hours, p.overtime_pay, p.gross_salary, p.attendance_deduction, " +
                "p.total_deductions, p.net_pay, p.status, p.issued_at, p.paid_at, p.prepared_by, p.reviewed_by, " +
                "p.correction_of_id, p.correction_reason, p.void_reason, " +
                "EXISTS (SELECT 1 FROM paycheck child WHERE child.correction_of_id = p.id AND child.status <> 'Voided') AS has_active_correction " +
                "FROM paycheck p JOIN employee e ON e.id = p.employee_id " +
                "ORDER BY p.issued_at DESC;";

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
                throw new DataAccessException("Could not load paychecks.", ex);
            }
        }

        public static int ReviewPaycheck(int paycheckId)
        {
            AuthorizationHelper.RequireAdmin();
            if (paycheckId <= 0)
                throw new ArgumentOutOfRangeException(nameof(paycheckId));

            try
            {
                using (var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                    {
                        int? preparedBy;
                        string status;
                        int? reviewedBy;
                        using (var command = new NpgsqlCommand(
                            "SELECT prepared_by, status, reviewed_by FROM paycheck WHERE id = @id FOR UPDATE;",
                            connection, transaction))
                        {
                            command.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = paycheckId });
                            using (var reader = command.ExecuteReader())
                            {
                                if (!reader.Read())
                                    return 0;
                                preparedBy = reader.IsDBNull(0) ? null : reader.GetInt32(0);
                                status = reader.GetString(1);
                                reviewedBy = reader.IsDBNull(2) ? null : reader.GetInt32(2);
                            }
                        }

                        if (status != "Pending" || reviewedBy.HasValue)
                            return 0;
                        if (!preparedBy.HasValue || preparedBy.Value == Session.EmployeeId)
                            throw new InvalidOperationException("A different administrator must review this paycheck than the one who prepared it.");

                        using (var update = new NpgsqlCommand(
                            "UPDATE paycheck SET reviewed_by = @reviewer, reviewed_at = NOW() WHERE id = @id AND status = 'Pending' AND reviewed_by IS NULL;",
                            connection, transaction))
                        {
                            if (Session.EmployeeId <= 0)
                                throw new InvalidOperationException("Use an administrator account linked to an employee record to review payroll.");
                            update.Parameters.Add(new NpgsqlParameter("reviewer", NpgsqlDbType.Integer) { Value = Session.EmployeeId });
                            update.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = paycheckId });
                            int updated = update.ExecuteNonQuery();
                            if (updated != 1)
                                return 0;
                        }

                        PayrollAuditDatabaseHelper.RecordEvent(connection, transaction, paycheckId,
                            "Reviewed", "", "Pending", "Pending");
                        transaction.Commit();
                        return 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not review paycheck.", ex);
            }
        }

        public static int MarkAsPaid(int paycheckId)
        {
            AuthorizationHelper.RequireAdmin();
            if (paycheckId <= 0)
                throw new ArgumentOutOfRangeException(nameof(paycheckId));

            try
            {
                using (var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                    {
                        using (var command = new NpgsqlCommand(
                            "SELECT status, reviewed_by, prepared_by FROM paycheck WHERE id = @id FOR UPDATE;",
                            connection, transaction))
                        {
                            command.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = paycheckId });
                            using (var reader = command.ExecuteReader())
                            {
                                if (!reader.Read() || reader.GetString(0) != "Pending")
                                    return 0;
                                if (reader.IsDBNull(1) || reader.IsDBNull(2) || reader.GetInt32(1) == reader.GetInt32(2))
                                    throw new InvalidOperationException("This paycheck must be reviewed by a different administrator before it can be marked as paid.");
                            }
                        }

                        using (var update = new NpgsqlCommand(
                            "UPDATE paycheck SET status = 'Paid', paid_at = NOW() WHERE id = @id AND status = 'Pending' AND reviewed_by IS NOT NULL;",
                            connection, transaction))
                        {
                            update.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = paycheckId });
                            int updated = update.ExecuteNonQuery();
                            if (updated != 1)
                                return 0;
                        }

                        PayrollAuditDatabaseHelper.RecordEvent(connection, transaction, paycheckId,
                            "Paid", "", "Pending", "Paid");
                        transaction.Commit();
                        return 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not mark paycheck as paid.", ex);
            }
        }

        public static int VoidPendingPaycheck(int paycheckId, string reason)
        {
            AuthorizationHelper.RequireAdmin();
            if (paycheckId <= 0)
                throw new ArgumentOutOfRangeException(nameof(paycheckId));
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length > 1000)
                throw new ArgumentException("Enter a reason of 1 to 1,000 characters for voiding this paycheck.", nameof(reason));

            try
            {
                using (var connection = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                    {
                        using (var lockCommand = new NpgsqlCommand(
                            "SELECT status FROM paycheck WHERE id = @id FOR UPDATE;", connection, transaction))
                        {
                            lockCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = paycheckId });
                            if (!string.Equals(Convert.ToString(lockCommand.ExecuteScalar()), "Pending", StringComparison.Ordinal))
                                return 0;
                        }

                        using (var overtime = new NpgsqlCommand(
                            "UPDATE overtime SET status = 'Approved', payroll_paycheck_id = NULL " +
                            "WHERE payroll_paycheck_id = @id AND status = 'Processed';", connection, transaction))
                        {
                            overtime.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = paycheckId });
                            overtime.ExecuteNonQuery();
                        }

                        using (var update = new NpgsqlCommand(
                            "UPDATE paycheck SET status = 'Voided', voided_by = @actor, voided_at = NOW(), void_reason = @reason " +
                            "WHERE id = @id AND status = 'Pending';", connection, transaction))
                        {
                            update.Parameters.Add(new NpgsqlParameter("actor", NpgsqlDbType.Integer)
                            {
                                Value = Session.EmployeeId > 0 ? Session.EmployeeId : DBNull.Value
                            });
                            update.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Text) { Value = reason.Trim() });
                            update.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = paycheckId });
                            int updated = update.ExecuteNonQuery();
                            if (updated != 1)
                                return 0;
                        }

                        PayrollAuditDatabaseHelper.RecordEvent(connection, transaction, paycheckId,
                            "Voided", reason.Trim(), "Pending", "Voided");
                        transaction.Commit();
                        return 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not void pending paycheck.", ex);
            }
        }
    }
}