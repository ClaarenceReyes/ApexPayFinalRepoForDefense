using System;
using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace ApexPay
{
    internal static class PayrollHelper
    {
        

        // computation methods for deductions and taxes

        // SSS employee share — simplified: 5% of basic
        public static decimal ComputeSSS(decimal basicSalary)
        {
            return Math.Round(basicSalary * 0.05m, 2);
        }

        // PhilHealth employee share — 2.5% of basic
        public static decimal ComputePhilHealth(decimal basicSalary)
        {
            return Math.Round(basicSalary * 0.025m, 2);
        }

        // Pag-IBIG — 2% of basic, capped at ₱10,000 base (max ₱200)
        public static decimal ComputePagIBIG(decimal basicSalary)
        {
            decimal baseAmount = Math.Min(basicSalary, 10000m);
            return Math.Round(baseAmount * 0.02m, 2);
        }

        // BIR withholding tax — monthly table (2023 onwards)
        public static decimal ComputeTax(decimal taxableIncome)
        {
            if (taxableIncome <= 20833m) return 0m;
            if (taxableIncome <= 33333m) return Math.Round((taxableIncome - 20833m) * 0.15m, 2);
            if (taxableIncome <= 66667m) return Math.Round(1875m + (taxableIncome - 33333m) * 0.20m, 2);
            if (taxableIncome <= 166667m) return Math.Round(8541.67m + (taxableIncome - 66667m) * 0.25m, 2);
            if (taxableIncome <= 666667m) return Math.Round(33541.67m + (taxableIncome - 166667m) * 0.30m, 2);
            return Math.Round(183541.67m + (taxableIncome - 666667m) * 0.35m, 2);
        }

        // Overtime pay — hourly rate × 1.25 × OT hours
        public static decimal ComputeOvertimePay(decimal basicSalary, decimal overtimeHours)
        {
            if (overtimeHours <= 0) return 0m;
            decimal hourlyRate = (basicSalary / 26m) / 8m;
            return Math.Round(hourlyRate * 1.25m * overtimeHours, 2);
        }


        // paycheck creation method

        public static int CreatePaycheck(
            int employeeId, string payPeriod,
            decimal basicSalary, decimal allowance,
            decimal overtimeHours, int issuedBy)
        {
            decimal overtimePay = ComputeOvertimePay(basicSalary, overtimeHours);
            decimal grossSalary = basicSalary + allowance + overtimePay;

            decimal sss = ComputeSSS(basicSalary);
            decimal philhealth = ComputePhilHealth(basicSalary);
            decimal pagibig = ComputePagIBIG(basicSalary);

            decimal taxableIncome = grossSalary - sss - philhealth - pagibig;
            decimal tax = ComputeTax(taxableIncome);

            decimal totalDeductions = sss + philhealth + pagibig + tax;
            decimal netPay = grossSalary - totalDeductions;


            // SQL command to insert paycheck record
            string sql =
                "INSERT INTO paycheck " +
                "(employee_id, pay_period, basic_salary, allowance, overtime_hours, overtime_pay, gross_salary, " +
                " sss, philhealth, pagibig, tax, total_deductions, net_pay, issued_by) " +
                "VALUES (@empId, @period, @basic, @allowance, @otHours, @otPay, @gross, " +
                "        @sss, @philhealth, @pagibig, @tax, @totalDed, @netPay, @issuedBy);";
           
            
            
            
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
                    cmd.Parameters.Add(new NpgsqlParameter("totalDed", NpgsqlDbType.Numeric) { Value = totalDeductions });
                    cmd.Parameters.Add(new NpgsqlParameter("netPay", NpgsqlDbType.Numeric) { Value = netPay });
                    cmd.Parameters.Add(new NpgsqlParameter("issuedBy", NpgsqlDbType.Integer) { Value = issuedBy });
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Could not create paycheck.", ex);
            }
        }


        //retrieve paycheck records

        public static DataTable GetPaychecksByEmployee(int employeeId)
        {
            var dt = new DataTable();
            string sql =
                        "SELECT p.id, " +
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


        // Retrieve all paychecks for admin view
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


        // update paycheck status to 'Paid' and set paid_at timestamp

        public static int MarkAsPaid(int paycheckId)
        {
            string sql =
                "UPDATE paycheck SET status = 'Paid', paid_at = NOW() " +
                "WHERE id = @id AND status = 'Pending';";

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