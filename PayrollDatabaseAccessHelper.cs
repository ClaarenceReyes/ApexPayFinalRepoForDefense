using System;
using System.Data;
using System.Collections.Generic;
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
            if (overtimeHours <= 0) return 0m;
            decimal hourlyRate = (basicSalary / 26m) / 8m;
            return Math.Round(hourlyRate * 1.25m * overtimeHours, 2);
        }

        // UPDATED: Added the 3 percentage parameters
        public static int CreatePaycheck(int employeeId,
                                         string payPeriod,
                                         DateTime periodDate,
                                         decimal basicSalary,
                                         decimal allowance,
                                         decimal manualDeductions,
                                         int issuedBy,
                                         bool includeApprovedOvertime)
        {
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

                        decimal overtimePay = ComputeOvertimePay(basicSalary, overtimeHours);
                        decimal grossSalary = basicSalary + allowance + overtimePay;

                        decimal sss = ComputeSSS(basicSalary);
                        decimal philhealth = ComputePhilHealth(basicSalary);
                        decimal pagibig = ComputePagIBIG(basicSalary);

                        decimal sssPercent = 5m;
                        decimal phPercent = 2.5m;
                        decimal pagibigPercent = basicSalary <= 1500m ? 1m : 2m;

                        decimal taxableIncome =
                            grossSalary - sss - philhealth - pagibig - manualDeductions;

                        if (taxableIncome < 0)
                            taxableIncome = 0;

                        decimal tax = ComputeTax(taxableIncome);
                        decimal totalDeductions = sss + philhealth + pagibig + tax + manualDeductions;
                        decimal netPay = grossSalary - totalDeductions;

                        if (netPay < 0)
                        {
                            throw new DataAccessException(
                                "Total deductions exceed gross pay. Reduce the manual deduction or contribution rates.",
                                new InvalidOperationException("Calculated net pay was negative."));
                        }

                        string paycheckSql =
                            "INSERT INTO paycheck " +
                            "(employee_id, pay_period, basic_salary, allowance, overtime_hours, overtime_pay, gross_salary, " +
                            "sss, philhealth, pagibig, tax, manual_deductions, total_deductions, net_pay, issued_by, " +
                            "sss_percent, philhealth_percent, pagibig_percent) " +
                            "VALUES (@empId, @period, @basic, @allowance, @otHours, @otPay, @gross, " +
                            "@sss, @philhealth, @pagibig, @tax, @manualDed, @totalDed, @netPay, @issuedBy, " +
                            "@sssPerc, @phPerc, @pagPerc);";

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
                                new NpgsqlParameter("totalDed", NpgsqlDbType.Numeric) { Value = totalDeductions });
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("netPay", NpgsqlDbType.Numeric) { Value = netPay });
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("issuedBy", NpgsqlDbType.Integer) { Value = issuedBy });
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("sssPerc", NpgsqlDbType.Numeric) { Value = sssPercent });
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("phPerc", NpgsqlDbType.Numeric) { Value = phPercent });
                            paycheckCmd.Parameters.Add(
                                new NpgsqlParameter("pagPerc", NpgsqlDbType.Numeric) { Value = pagibigPercent });

                            paycheckCmd.ExecuteNonQuery();
                        }

                        // Mark the approved overtime records as processed
                        foreach (int overtimeId in overtimeIds)
                        {
                            const string updateOvertimeSql =
                                "UPDATE overtime SET status = 'Processed' " +
                                "WHERE id = @id AND status = 'Approved';";

                            using (var updateCmd =
                                   new NpgsqlCommand(updateOvertimeSql, conn, transaction))
                            {
                                updateCmd.Parameters.Add(
                                    new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = overtimeId });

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



        // method to get paychecks by employee id
        public static DataTable GetPaychecksByEmployee(int employeeId)
        {
            var dt = new DataTable();
            string sql =
                        "SELECT p.id, p.employee_id, " +
                        "CONCAT(e.first_name, ' ', COALESCE(e.middle_initial || '. ', ''), e.last_name) AS employee_name, " +
                        "p.pay_period, " +
                        "p.basic_salary, p.allowance, p.overtime_pay, p.gross_salary, " +
                        "p.sss, p.philhealth, p.pagibig, p.tax, p.manual_deductions, p.total_deductions, " +
                        "p.net_pay, p.status, p.issued_at, p.paid_at " +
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

        // method to get all paychecks
        public static DataTable GetAllPaychecks()
        {
            var dt = new DataTable();
            string sql =
                "SELECT p.id, p.employee_id, " +
                "CONCAT(e.first_name, ' ', COALESCE(e.middle_initial || '. ', ''), e.last_name) AS employee_name, " +
                "p.pay_period, p.gross_salary, p.total_deductions, p.net_pay, p.status, p.issued_at, p.paid_at " +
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

        // method to mark a paycheck as paid
        public static int MarkAsPaid(int paycheckId)
        {
            string sql = "UPDATE paycheck SET status = 'Paid', paid_at = NOW() WHERE id = @id AND status = 'Pending';";
            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = paycheckId });
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not mark paycheck as paid.", ex);
            }
        }
    }
}