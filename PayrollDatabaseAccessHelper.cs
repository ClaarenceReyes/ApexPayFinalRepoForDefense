using System;
using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace ApexPay
{
    internal static class PayrollHelper
    {
        // UPDATED: Accept percentages
        public static decimal ComputeSSS(decimal basicSalary, decimal percent)
        {
            return Math.Round(basicSalary * (percent / 100m), 2);
        }

        public static decimal ComputePhilHealth(decimal basicSalary, decimal percent)
        {
            return Math.Round(basicSalary * (percent / 100m), 2);
        }

        public static decimal ComputePagIBIG(decimal basicSalary, decimal percent)
        {
            decimal baseAmount = Math.Min(basicSalary, 10000m);
            return Math.Round(baseAmount * (percent / 100m), 2);
        }

        public static decimal ComputeTax(decimal taxableIncome)
        {
            if (taxableIncome <= 20833m) return 0m;
            if (taxableIncome <= 33333m) return Math.Round((taxableIncome - 20833m) * 0.15m, 2);
            if (taxableIncome <= 66667m) return Math.Round(1875m + (taxableIncome - 33333m) * 0.20m, 2);
            if (taxableIncome <= 166667m) return Math.Round(8541.67m + (taxableIncome - 66667m) * 0.25m, 2);
            if (taxableIncome <= 666667m) return Math.Round(33541.67m + (taxableIncome - 166667m) * 0.30m, 2);
            return Math.Round(183541.67m + (taxableIncome - 666667m) * 0.35m, 2);
        }

        public static decimal ComputeOvertimePay(decimal basicSalary, decimal overtimeHours)
        {
            if (overtimeHours <= 0) return 0m;
            decimal hourlyRate = (basicSalary / 26m) / 8m;
            return Math.Round(hourlyRate * 1.25m * overtimeHours, 2);
        }

        // UPDATED: Added the 3 percentage parameters
        public static int CreatePaycheck(
            int employeeId, string payPeriod,
            decimal basicSalary, decimal allowance,
            decimal overtimeHours, decimal manualDeductions,
            decimal sssPercent, decimal phPercent, decimal pagibigPercent,
            int issuedBy)
        {
            decimal overtimePay = ComputeOvertimePay(basicSalary, overtimeHours);
            decimal grossSalary = basicSalary + allowance + overtimePay;

            // Use the dynamic percentages
            decimal sss = ComputeSSS(basicSalary, sssPercent);
            decimal philhealth = ComputePhilHealth(basicSalary, phPercent);
            decimal pagibig = ComputePagIBIG(basicSalary, pagibigPercent);

            // Taxable Income = Gross - Government Contributions - Manual Deductions
            decimal taxableIncome = grossSalary - sss - philhealth - pagibig - manualDeductions;
            if (taxableIncome < 0) taxableIncome = 0; // Prevent negative taxable income

            decimal tax = ComputeTax(taxableIncome);

            // Total Deductions = Gov Contributions + Tax + Manual Deductions
            decimal totalDeductions = sss + philhealth + pagibig + tax + manualDeductions;
            decimal netPay = grossSalary - totalDeductions;

            string sql =
                "INSERT INTO paycheck " +
                "(employee_id, pay_period, basic_salary, allowance, overtime_hours, overtime_pay, gross_salary, " +
                " sss, philhealth, pagibig, tax, manual_deductions, total_deductions, net_pay, issued_by, " +
                " sss_percent, philhealth_percent, pagibig_percent) " + // Added percentage columns
                "VALUES (@empId, @period, @basic, @allowance, @otHours, @otPay, @gross, " +
                "        @sss, @philhealth, @pagibig, @tax, @manualDed, @totalDed, @netPay, @issuedBy, " +
                "        @sssPerc, @phPerc, @pagPerc);"; // Added percentage values

            try
            {
                using (var conn = new NpgsqlConnection(DatabaseConfiguration.ConnectionString))
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.Add(new NpgsqlParameter("empId", NpgsqlDbType.Integer) { Value = employeeId });
                    cmd.Parameters.Add(new NpgsqlParameter("period", NpgsqlDbType.Text) { Value = payPeriod });
                    cmd.Parameters.Add(new NpgsqlParameter("basic", NpgsqlDbType.Numeric) { Value = basicSalary });
                    cmd.Parameters.Add(new NpgsqlParameter("allowance", NpgsqlDbType.Numeric) { Value = allowance });
                    cmd.Parameters.Add(new NpgsqlParameter("otHours", NpgsqlDbType.Numeric) { Value = overtimeHours });
                    cmd.Parameters.Add(new NpgsqlParameter("otPay", NpgsqlDbType.Numeric) { Value = overtimePay });
                    cmd.Parameters.Add(new NpgsqlParameter("gross", NpgsqlDbType.Numeric) { Value = grossSalary });
                    cmd.Parameters.Add(new NpgsqlParameter("sss", NpgsqlDbType.Numeric) { Value = sss });
                    cmd.Parameters.Add(new NpgsqlParameter("philhealth", NpgsqlDbType.Numeric) { Value = philhealth });
                    cmd.Parameters.Add(new NpgsqlParameter("pagibig", NpgsqlDbType.Numeric) { Value = pagibig });
                    cmd.Parameters.Add(new NpgsqlParameter("tax", NpgsqlDbType.Numeric) { Value = tax });
                    cmd.Parameters.Add(new NpgsqlParameter("manualDed", NpgsqlDbType.Numeric) { Value = manualDeductions });
                    cmd.Parameters.Add(new NpgsqlParameter("totalDed", NpgsqlDbType.Numeric) { Value = totalDeductions });
                    cmd.Parameters.Add(new NpgsqlParameter("netPay", NpgsqlDbType.Numeric) { Value = netPay });
                    cmd.Parameters.Add(new NpgsqlParameter("issuedBy", NpgsqlDbType.Integer) { Value = issuedBy });

                    // Add the percentage parameters
                    cmd.Parameters.Add(new NpgsqlParameter("sssPerc", NpgsqlDbType.Numeric) { Value = sssPercent });
                    cmd.Parameters.Add(new NpgsqlParameter("phPerc", NpgsqlDbType.Numeric) { Value = phPercent });
                    cmd.Parameters.Add(new NpgsqlParameter("pagPerc", NpgsqlDbType.Numeric) { Value = pagibigPercent });

                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not create paycheck.", ex);
            }
        }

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