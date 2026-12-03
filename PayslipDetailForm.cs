using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using PdfSharp.Drawing;
using PdfSharp.Drawing.Layout;
using PdfSharp.Fonts;
using PdfSharp.Pdf;

namespace ApexPay
{
    public partial class PayslipDetailForm : Form
    {
        private DataRow? currentPayslip;
        private DataTable? lineItems;
        private DataTable? attendanceDetails;
        private readonly PrintDocument printDocument = new PrintDocument();

        public PayslipDetailForm()
        {
            InitializeComponent();
            printDocument.PrintPage += PrintDocument_PrintPage;
        }

        public void LoadData(DataRow row)
        {
            currentPayslip = row;
            lineItems = PayrollHelper.GetPaycheckLineItemsForEmployee(
                Convert.ToInt32(row["id"]), Session.EmployeeId);
            attendanceDetails = PayrollHelper.GetPaycheckAttendanceDetailsForEmployee(
                Convert.ToInt32(row["id"]), Session.EmployeeId);
            if (lineItems.Rows.Count == 0)
                lineItems = CreateLegacyLineItems(row);

            lblPeriod.Text = "Pay Period: " + row["pay_period"];
            lblEmployee.Text = "Employee: " + row["employee_name"];
            lblGross.Text = "Gross Pay: " + FormatMoney(row["gross_salary"]);
            lblTotalDed.Text = "Total Deductions: " + FormatMoney(row["total_deductions"]);
            lblNetPay.Text = "NET PAY: " + FormatMoney(row["net_pay"]);

            dgvLineItems.DataSource = lineItems;
            dgvLineItems.Columns["type"].HeaderText = "Type";
            dgvLineItems.Columns["description"].HeaderText = "Description";
            dgvLineItems.Columns["monthly_rate"].HeaderText = "Monthly Rate";
            dgvLineItems.Columns["daily_rate"].HeaderText = "Daily Rate";
            dgvLineItems.Columns["amount"].HeaderText = "Amount";
            dgvLineItems.Columns["percentage"].HeaderText = "Percent";
            dgvLineItems.Columns["monthly_rate"].DefaultCellStyle.Format = "₱#,##0.00";
            dgvLineItems.Columns["daily_rate"].DefaultCellStyle.Format = "₱#,##0.00";
            dgvLineItems.Columns["amount"].DefaultCellStyle.Format = "₱#,##0.00";
            dgvLineItems.Columns["percentage"].DefaultCellStyle.Format = "0.##'%'";

            lblAttendanceSummary.Text = attendanceDetails.ExtendedProperties.ContainsKey("AttendanceSchemaUnavailable")
                ? "Saved attendance details are unavailable because the database is missing the attendance snapshot schema. Ask an administrator to apply the payroll attendance and weekly-shift database migrations."
                : attendanceDetails.Rows.Count == 0
                    ? "No saved attendance reconciliation is available for this older paycheck."
                    : GetAttendanceSummaryText(row);
            dgvAttendanceDetails.DataSource = attendanceDetails;
            if (attendanceDetails.Columns.Count > 0)
            {
                dgvAttendanceDetails.Columns["work_date"].HeaderText = "Date";
                dgvAttendanceDetails.Columns["work_date"].DefaultCellStyle.Format = "MMM d, yyyy";
                dgvAttendanceDetails.Columns["is_scheduled"].HeaderText = "Scheduled";
                dgvAttendanceDetails.Columns["shift_start"].HeaderText = "Shift Start";
                dgvAttendanceDetails.Columns["shift_start"].DefaultCellStyle.Format = "hh\\:mm";
                dgvAttendanceDetails.Columns["shift_end"].HeaderText = "Shift End";
                dgvAttendanceDetails.Columns["shift_end"].DefaultCellStyle.Format = "hh\\:mm";
                dgvAttendanceDetails.Columns["holiday_name"].HeaderText = "Holiday";
                dgvAttendanceDetails.Columns["time_in"].HeaderText = "Clock In";
                dgvAttendanceDetails.Columns["time_in"].DefaultCellStyle.Format = "h:mm tt";
                dgvAttendanceDetails.Columns["time_out"].HeaderText = "Clock Out";
                dgvAttendanceDetails.Columns["time_out"].DefaultCellStyle.Format = "h:mm tt";
                dgvAttendanceDetails.Columns["approved_leave_type"].HeaderText = "Approved Leave";
                dgvAttendanceDetails.Columns["attendance_status"].HeaderText = "Status";
            }
        }

        private static string GetAttendanceSummaryText(DataRow paycheck)
        {
            return "ATTENDANCE USED FOR PAYROLL — Scheduled: " + paycheck["scheduled_workdays"] +
                " | Complete punches: " + paycheck["complete_attendance_days"] +
                " | Approved leave: " + paycheck["approved_leave_days"] +
                " | Absences: " + paycheck["absence_days"] +
                " | Incomplete punches: " + paycheck["incomplete_punches"] +
                " | Days worked entered: " + paycheck["attendance_days"];
        }

        private static string FormatMoney(object value) =>
            Convert.ToDecimal(value).ToString("₱#,##0.00");

        private static DataTable CreateLegacyLineItems(DataRow row)
        {
            var items = new DataTable();
            items.Columns.Add("type", typeof(string));
            items.Columns.Add("description", typeof(string));
            items.Columns.Add("monthly_rate", typeof(decimal));
            items.Columns.Add("daily_rate", typeof(decimal));
            items.Columns.Add("amount", typeof(decimal));
            items.Columns.Add("percentage", typeof(decimal));

            items.Rows.Add("Earning", "Basic Salary", 0m, 0m, Convert.ToDecimal(row["basic_salary"]), DBNull.Value);
            items.Rows.Add("Earning", "Allowance", 0m, 0m, Convert.ToDecimal(row["allowance"]), DBNull.Value);
            items.Rows.Add("Earning", "Overtime Pay", 0m, 0m, Convert.ToDecimal(row["overtime_pay"]), DBNull.Value);
            items.Rows.Add("Deduction", "SSS", 0m, 0m, Convert.ToDecimal(row["sss"]), DBNull.Value);
            items.Rows.Add("Deduction", "PhilHealth", 0m, 0m, Convert.ToDecimal(row["philhealth"]), DBNull.Value);
            items.Rows.Add("Deduction", "Pag-IBIG", 0m, 0m, Convert.ToDecimal(row["pagibig"]), DBNull.Value);
            items.Rows.Add("Deduction", "Withholding Tax", 0m, 0m, Convert.ToDecimal(row["tax"]), DBNull.Value);
            items.Rows.Add("Deduction", "Other Deductions", 0m, 0m, Convert.ToDecimal(row["manual_deductions"]), DBNull.Value);
            items.Rows.Add("Deduction", "Attendance / Late Deduction", 0m, 0m, Convert.ToDecimal(row["attendance_deduction"]), DBNull.Value);
            return items;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnDownloadPdf_Click(object sender, EventArgs e)
        {
            if (currentPayslip == null)
                return;

            using (var dialog = new SaveFileDialog())
            {
                string period = Convert.ToString(currentPayslip["pay_period"]) ?? "Payslip";
                string employeeName = Convert.ToString(currentPayslip["employee_name"]) ?? "Employee";
                dialog.Filter = "PDF document (*.pdf)|*.pdf";
                dialog.FileName = "Payslip-" + MakeSafeFileName(employeeName) + "-" +
                    MakeSafeFileName(period.Replace(" ", "-")) + ".pdf";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    CreatePayslipPdf(dialog.FileName);
                    MessageBox.Show("Payslip PDF downloaded successfully.", "Download complete",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not create payslip PDF: " + ex.Message,
                        "PDF download failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void CreatePayslipPdf(string filePath)
        {
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;

            using var document = new PdfDocument();
            document.Info.Title = "ApexPay Payslip";
            PdfPage page = document.AddPage();
            page.Size = PdfSharp.PageSize.A4;

            using XGraphics graphics = XGraphics.FromPdfPage(page);
            var titleFont = new XFont("Arial", 21, XFontStyleEx.Bold);
            var headingFont = new XFont("Arial", 11, XFontStyleEx.Bold);
            var bodyFont = new XFont("Arial", 9, XFontStyleEx.Regular);
            var detailFont = new XFont("Arial", 8, XFontStyleEx.Regular);
            var totalFont = new XFont("Arial", 11, XFontStyleEx.Bold);
            var netFont = new XFont("Arial", 15, XFontStyleEx.Bold);

            XColor navy = XColor.FromArgb(30, 58, 95);
            XColor paleBlue = XColor.FromArgb(239, 246, 255);
            XColor lightGray = XColor.FromArgb(241, 245, 249);
            XColor lineColor = XColor.FromArgb(226, 232, 240);
            double pageWidth = page.Width.Point;
            double pageHeight = page.Height.Point;
            double margin = 42;
            double contentWidth = pageWidth - margin * 2;
            double amountColumnWidth = 128;
            double descriptionWidth = contentWidth - amountColumnWidth - 24;
            double amountX = margin + descriptionWidth + 24;
            double y;

            graphics.DrawRectangle(new XSolidBrush(navy), 0, 0, pageWidth, 112);
            graphics.DrawString("ApexPay Payslip", titleFont, XBrushes.White, margin, 48);
            graphics.DrawString("PAY STATEMENT", bodyFont,
                new XSolidBrush(XColor.FromArgb(213, 226, 242)), margin, 72);
            graphics.DrawString("PAY PERIOD", detailFont,
                new XSolidBrush(XColor.FromArgb(213, 226, 242)), amountX, 37);
            graphics.DrawString(Convert.ToString(currentPayslip!["pay_period"]) ?? "", headingFont,
                XBrushes.White, new XRect(amountX, 44, amountColumnWidth, 28), XStringFormats.TopLeft);

            double employeeCardY = 130;
            graphics.DrawRectangle(new XSolidBrush(lightGray), margin, employeeCardY, contentWidth, 66);
            graphics.DrawString("EMPLOYEE", detailFont, new XSolidBrush(navy), margin + 14, employeeCardY + 22);
            var employeeFormatter = new XTextFormatter(graphics);
            employeeFormatter.DrawString(Convert.ToString(currentPayslip["employee_name"]) ?? "",
                headingFont, XBrushes.Black,
                new XRect(margin + 14, employeeCardY + 29, contentWidth - 28, 27));

            y = employeeCardY + 92;
            graphics.DrawString("PAYROLL ITEMS", headingFont, new XSolidBrush(navy), margin, y);
            y += 14;

            const double tableHeaderHeight = 25;
            graphics.DrawRectangle(new XSolidBrush(navy), margin, y, contentWidth, tableHeaderHeight);
            graphics.DrawString("DESCRIPTION", detailFont, XBrushes.White,
                new XRect(margin + 10, y, descriptionWidth, tableHeaderHeight), XStringFormats.CenterLeft);
            graphics.DrawString("AMOUNT (PHP)", detailFont, XBrushes.White,
                new XRect(amountX, y, amountColumnWidth - 10, tableHeaderHeight), XStringFormats.CenterRight);
            y += tableHeaderHeight;

            bool alternateRow = false;
            foreach (DataRow item in lineItems!.Rows)
            {
                string description = Convert.ToString(item["type"]) + ": " +
                    Convert.ToString(item["description"]);
                string details = GetLineItemDetails(item).Trim();
                double descriptionX = margin + 10;
                double textWidth = descriptionWidth - 18;
                double descriptionHeight = GetPdfTextHeight(graphics, description, bodyFont, textWidth, 13);
                double detailsHeight = string.IsNullOrEmpty(details)
                    ? 0
                    : GetPdfTextHeight(graphics, details, detailFont, textWidth, 11);
                double rowHeight = Math.Max(27, descriptionHeight + detailsHeight + (detailsHeight > 0 ? 5 : 0) + 10);

                if (alternateRow)
                    graphics.DrawRectangle(new XSolidBrush(XColor.FromArgb(248, 250, 252)), margin, y, contentWidth, rowHeight);
                graphics.DrawLine(new XPen(lineColor, 0.6), margin, y + rowHeight, margin + contentWidth, y + rowHeight);

                var textFormatter = new XTextFormatter(graphics);
                textFormatter.DrawString(description, bodyFont, XBrushes.Black,
                    new XRect(descriptionX, y + 6, textWidth, descriptionHeight));
                if (detailsHeight > 0)
                    textFormatter.DrawString(details, detailFont, new XSolidBrush(XColor.FromArgb(100, 116, 139)),
                        new XRect(descriptionX, y + 6 + descriptionHeight, textWidth, detailsHeight));

                string amount = Convert.ToDecimal(item["amount"]).ToString("N2", System.Globalization.CultureInfo.InvariantCulture);
                graphics.DrawString(amount, bodyFont, XBrushes.Black,
                    new XRect(amountX, y + 6, amountColumnWidth - 10, 16), XStringFormats.CenterRight);
                y += rowHeight;
                alternateRow = !alternateRow;
            }

            y += 18;
            y = DrawPdfLine(graphics, "Gross Pay", "gross_salary", margin, amountX,
                amountColumnWidth - 10, y, totalFont, 22, lineColor);
            y = DrawPdfLine(graphics, "Total Deductions", "total_deductions", margin, amountX,
                amountColumnWidth - 10, y, totalFont, 22, lineColor);
            y += 6;

            graphics.DrawRectangle(new XSolidBrush(paleBlue), margin, y, contentWidth, 48);
            graphics.DrawString("NET PAY", totalFont, new XSolidBrush(navy),
                new XRect(margin + 12, y, descriptionWidth, 48), XStringFormats.CenterLeft);
            string netPay = Convert.ToDecimal(currentPayslip["net_pay"])
                .ToString("N2", System.Globalization.CultureInfo.InvariantCulture);
            graphics.DrawString(netPay, netFont,
                Convert.ToDecimal(currentPayslip["net_pay"]) < 0 ? XBrushes.Firebrick : new XSolidBrush(XColor.FromArgb(22, 101, 52)),
                new XRect(amountX, y, amountColumnWidth - 10, 48), XStringFormats.CenterRight);
            y += 66;

            graphics.DrawString("ATTENDANCE SUMMARY", headingFont, new XSolidBrush(navy), margin, y);
            y += 8;
            string attendanceSummary = GetAttendanceSummaryText(currentPayslip);
            double attendanceHeight = GetPdfTextHeight(graphics, attendanceSummary, bodyFont, contentWidth - 24, 13);
            graphics.DrawRectangle(new XSolidBrush(lightGray), margin, y, contentWidth,
                Math.Max(42, attendanceHeight + 20));
            var attendanceFormatter = new XTextFormatter(graphics);
            attendanceFormatter.DrawString(attendanceSummary, bodyFont, XBrushes.Black,
                new XRect(margin + 12, y + 10, contentWidth - 24, attendanceHeight));

            double footerY = Math.Min(pageHeight - 28, y + Math.Max(42, attendanceHeight + 20) + 14);
            graphics.DrawLine(new XPen(lineColor, 0.7), margin, footerY - 8, margin + contentWidth, footerY - 8);
            graphics.DrawString("ApexPay  |  Payroll record", detailFont,
                new XSolidBrush(XColor.FromArgb(100, 116, 139)), margin, footerY + 5);

            document.Save(filePath);
        }

        private static double GetPdfTextHeight(XGraphics graphics, string text, XFont font,
            double width, double lineHeight)
        {
            int lineCount = 1;
            string currentLine = "";
            foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                string candidate = currentLine.Length == 0 ? word : currentLine + " " + word;
                if (currentLine.Length > 0 && graphics.MeasureString(candidate, font).Width > width)
                {
                    lineCount++;
                    currentLine = word;
                }
                else
                {
                    currentLine = candidate;
                }
            }

            return lineCount * lineHeight;
        }

        private double DrawPdfLine(XGraphics graphics, string label, string columnName,
            double labelX, double amountX, double amountWidth, double y, XFont font,
            double lineHeight, XColor separatorColor)
        {
            decimal amount = Convert.ToDecimal(currentPayslip![columnName]);
            graphics.DrawString(label, font, XBrushes.Black,
                new XRect(labelX, y, amountX - labelX - 12, lineHeight), XStringFormats.CenterLeft);
            graphics.DrawString(amount.ToString("N2", System.Globalization.CultureInfo.InvariantCulture), font,
                XBrushes.Black, new XRect(amountX, y, amountWidth, lineHeight), XStringFormats.CenterRight);
            graphics.DrawLine(new XPen(separatorColor, 0.6), labelX, y + lineHeight,
                amountX + amountWidth, y + lineHeight);
            return y + lineHeight;
        }

        private static string MakeSafeFileName(string value)
        {
            foreach (char invalidCharacter in Path.GetInvalidFileNameChars())
                value = value.Replace(invalidCharacter, '-');

            return value.Trim();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (currentPayslip == null)
                return;

            using (var dialog = new PrintDialog())
            {
                dialog.Document = printDocument;
                dialog.AllowSelection = false;

                if (dialog.ShowDialog(this) == DialogResult.OK)
                    printDocument.Print();
            }
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (currentPayslip == null)
                return;

            using (var dialog = new SaveFileDialog())
            {
                string period = Convert.ToString(currentPayslip["pay_period"]) ?? "Payslip";
                dialog.Filter = "CSV spreadsheet (*.csv)|*.csv";
                dialog.FileName = "Payslip-" + period.Replace(" ", "-") + ".csv";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                var csv = new StringBuilder();
                csv.AppendLine("ApexPay Payslip");
                csv.AppendLine("Pay Period," + EscapeCsv(period));
                csv.AppendLine("Employee," + EscapeCsv(currentPayslip["employee_name"]));
                csv.AppendLine();
                csv.AppendLine("Type,Description,Monthly Rate,Daily Rate,Percentage,Amount");
                foreach (DataRow item in lineItems!.Rows)
                {
                    csv.AppendLine(string.Join(",",
                        EscapeCsv(item["type"]),
                        EscapeCsv(item["description"]),
                        CsvDecimal(item["monthly_rate"]),
                        CsvDecimal(item["daily_rate"]),
                        CsvDecimal(item["percentage"]),
                        CsvDecimal(item["amount"])));
                }
                csv.AppendLine("Gross Pay,,,,," + CsvDecimal(currentPayslip["gross_salary"]));
                csv.AppendLine("Total Deductions,,,,," + CsvDecimal(currentPayslip["total_deductions"]));
                csv.AppendLine("Net Pay,,,,," + CsvDecimal(currentPayslip["net_pay"]));
                csv.AppendLine();
                csv.AppendLine("Attendance Reconciliation");
                csv.AppendLine(EscapeCsv(GetAttendanceSummaryText(currentPayslip)));
                csv.AppendLine("Date,Scheduled,Shift Start,Shift End,Holiday,Clock In,Clock Out,Approved Leave,Status");
                if (attendanceDetails != null)
                {
                    foreach (DataRow day in attendanceDetails.Rows)
                    {
                        csv.AppendLine(string.Join(",",
                            EscapeCsv(FormatDatabaseDate(day["work_date"])),
                            EscapeCsv(day["is_scheduled"]),
                            EscapeCsv(day["shift_start"] == DBNull.Value ? "" : Convert.ToString(day["shift_start"])),
                            EscapeCsv(day["shift_end"] == DBNull.Value ? "" : Convert.ToString(day["shift_end"])),
                            EscapeCsv(day["holiday_name"]),
                            EscapeCsv(day["time_in"] == DBNull.Value ? "" : Convert.ToDateTime(day["time_in"]).ToString("HH:mm")),
                            EscapeCsv(day["time_out"] == DBNull.Value ? "" : Convert.ToDateTime(day["time_out"]).ToString("HH:mm")),
                            EscapeCsv(day["approved_leave_type"]),
                            EscapeCsv(day["attendance_status"])));
                    }
                }

                try
                {
                    File.WriteAllText(dialog.FileName, csv.ToString(), new UTF8Encoding(true));
                    MessageBox.Show("Payslip exported successfully.", "Export complete",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not export payslip: " + ex.Message,
                        "Export failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string FormatDatabaseDate(object value)
        {
            return value is DateOnly dateOnly
                ? dateOnly.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)
                : Convert.ToDateTime(value, System.Globalization.CultureInfo.InvariantCulture).ToString(
                    "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        }

        private static string CsvDecimal(object value)
        {
            return value == DBNull.Value
                ? ""
                : Convert.ToDecimal(value).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
        }

        private static string GetLineItemDetails(DataRow item)
        {
            var details = new StringBuilder();
            if (item["monthly_rate"] != DBNull.Value)
                details.Append(" (Monthly: ").Append(FormatMoney(item["monthly_rate"])).Append(')');
            if (item["daily_rate"] != DBNull.Value)
                details.Append(" (Daily: ").Append(FormatMoney(item["daily_rate"])).Append(')');
            if (item["percentage"] != DBNull.Value)
                details.Append(" (").Append(Convert.ToDecimal(item["percentage"]).ToString("0.##")).Append("%)");
            return details.ToString();
        }

        private static string EscapeCsv(object value)
        {
            string text = Convert.ToString(value) ?? "";

            if (text.Contains(',') || text.Contains('"') || text.Contains('\n') || text.Contains('\r'))
                return "\"" + text.Replace("\"", "\"\"") + "\"";

            return text;
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (currentPayslip == null)
                return;

            Graphics graphics = e.Graphics!;
            float x = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;

            using var titleFont = new Font("Segoe UI", 16, FontStyle.Bold);
            using var headerFont = new Font("Segoe UI", 11, FontStyle.Bold);
            using var bodyFont = new Font("Segoe UI", 10);
            using var netPayFont = new Font("Segoe UI", 14, FontStyle.Bold);

            graphics.DrawString("ApexPay Payslip", titleFont, Brushes.Black, x, y);
            y += 40;
            graphics.DrawString("Pay Period: " + currentPayslip["pay_period"], bodyFont, Brushes.Black, x, y);
            y += 22;
            graphics.DrawString("Employee: " + currentPayslip["employee_name"], bodyFont, Brushes.Black, x, y);
            y += 35;

            graphics.DrawString("PAYROLL ITEMS", headerFont, Brushes.Black, x, y);
            y += 28;

            foreach (DataRow item in lineItems!.Rows)
            {
                string description = Convert.ToString(item["type"]) + ": " +
                    Convert.ToString(item["description"]) + GetLineItemDetails(item);
                string amount = Convert.ToDecimal(item["amount"]).ToString("₱#,##0.00");
                graphics.DrawString(description + "  " + amount, bodyFont, Brushes.Black, x, y);
                y += 22;
            }

            y += 10;
            y = DrawPrintLine(graphics, "Gross Pay", "gross_salary", x, y, bodyFont);
            y = DrawPrintLine(graphics, "Total Deductions", "total_deductions", x, y, bodyFont);
            y += 20;

            graphics.DrawString(
                "NET PAY: " + Convert.ToDecimal(currentPayslip["net_pay"]).ToString("₱#,##0.00"),
                netPayFont,
                Brushes.DarkGreen,
                x,
                y);
            y += 30;
            graphics.DrawString(GetAttendanceSummaryText(currentPayslip), bodyFont, Brushes.Black, x, y);

            e.HasMorePages = false;
        }

        private float DrawPrintLine(Graphics graphics, string label, string columnName,
            float x, float y, Font font)
        {
            decimal amount = Convert.ToDecimal(currentPayslip![columnName]);
            graphics.DrawString(label + ": " + amount.ToString("₱#,##0.00"),
                font, Brushes.Black, x, y);
            return y + 22;
        }
    }
}
