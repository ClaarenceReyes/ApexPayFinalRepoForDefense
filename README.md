ApexPay is a Windows Forms desktop application built with C# and PostgreSQL. It provides a centralized platform for managing employee records, leave requests, attendance, and payroll.

## Login session history

The admin **Session** screen displays recorded logins, logouts, session status, duration, and dashboard modules opened. Apply `SessionAuditSchema.sql` to the configured PostgreSQL database before users sign in; successful login is blocked with an explicit error if the session cannot be recorded. Sessions that have no activity heartbeat for 15 minutes are displayed as timed out.

Run the schema script using your PostgreSQL client against the database configured by `APEXPAY_DB_CONNECTION`.

## Approved overtime in manual payroll

Apply `OvertimePayrollIntegration.sql` to an existing database before using overtime requests or manual payroll with approved overtime. It adds the paycheck link used to track processed requests. The payroll form lets an administrator select approved overtime requests for the employee and exact pay-period date range, then manually enter the overtime payout. Selected requests are linked to the new paycheck and marked processed in the same database transaction; voiding a pending paycheck returns its linked requests to the approved queue. Overtime pay is not calculated from hours because the request data does not contain an overtime category or pay rate.

The manual payroll form also reconciles attendance for the selected employee and exact pay-period dates. Configure each employee's recurring workdays and shift start/end times, and maintain company holidays with the **Schedule / Holidays** button. Date-specific shift overrides take precedence over recurring times. The preview classifies scheduled days as complete attendance, approved leave, absence, incomplete/invalid punches, late arrivals, or upcoming; holidays and non-working days are identified separately. Only past scheduled days without any punch or approved leave count as absences, and today's shift is not marked absent while it may still be in progress.
Complete punch counts include valid clock-in/clock-out pairs across the period; **Days Worked** is suggested only from complete punches on scheduled non-holiday workdays, and the administrator can edit it. Late arrivals are identified when clock-in is after the configured shift start (no grace period); each partial minute is rounded up to a whole late minute. Enter a manual peso-per-minute rate (for example, ₱1.00) in payroll; the **Late Deduction** amount is calculated from reviewed late minutes and the rate, revalidated when the paycheck is saved, and shown with the applied minutes and rate on the payslip. The preview flags scheduled days with missing shift times so admins can complete legacy schedules before relying on late-arrival detection.
The administrator must confirm review before issuing payroll. Payroll saves the reviewed per-day snapshot and counts with the paycheck.

For existing databases, apply `WeeklyShiftTimesAndAttendanceSnapshot.sql` after `PayrollAttendanceReconciliation.sql` before using weekly shift times or payroll attendance snapshots.

## Employee archive

Before using **Drop** in employee management on an existing database, apply `EmployeeArchive.sql`. Dropping an employee copies the employee record, including its stored password hash, into `employee_archive` and then deletes the active employee in one transaction. The archive records the drop time and administrator employee ID when available. If deletion is blocked by preserved related records such as payroll or punch-correction history, the transaction rolls back and no archive row is created; keep those employee records intact.

Before using payroll attendance reconciliation, apply `PayrollAttendanceReconciliation.sql` after the application's base payroll, leave, and attendance tables exist. Configure a weekly schedule for each employee before issuing a paycheck; no default schedule is assumed. The saved attendance snapshot is shown on the payslip and included in its CSV export.

## Leave validation and attendance exceptions

Leave submissions are validated again in `LeaveRequestDatabaseHelper` before database writes: the leave type and reason are required, dates must be ordered and not past, the request is limited to 366 calendar days, and pending or approved requests cannot overlap. Approval rechecks approved overlaps while locking the employee record. Payroll reconciliation reads approved leave and includes its state in the attendance review fingerprint, so changed attendance, schedule, holiday, or leave data invalidates an earlier review.

Attendance uses each employee's recurring weekday schedule plus date-specific overrides. A date override takes precedence for that date and can mark a day as scheduled or non-working; optional shift times may cross midnight. Company-wide and employee-specific holidays both exclude a date from scheduled workday counts. An overnight attendance record belongs to the clock-in date, and an employee can have only one open shift. Employees can request punch corrections with a reason; an administrator approves or rejects each pending request, and approval applies the validated change while preserving original and applied values.

Apply `PayrollWorkflowRules.sql` only after the base schema, `ManualPayrollSchema.sql`, `PayrollAttendanceReconciliation.sql`, and `OvertimePayrollIntegration.sql` are installed. Run it against a development copy first and keep a database backup.
The migration deliberately stops if it finds invalid punch order, multiple open shifts, unrecognized paycheck statuses, or duplicate active paychecks that need human resolution. No live PostgreSQL migration execution has been performed as part of this code change.

## Payroll review, audit, and correction

New paychecks start as `Pending`. A different administrator than the preparer must review them before they can be marked `Paid`. Pending checks can be voided only with a reason; their processed overtime is returned to the approved queue. The audit-history view records issuance, review, payment, void, and correction events. Database triggers prevent deleting paycheck records, changing issued payroll values or details, and altering audit history; corrections create linked check records instead of editing the original.

A voided check can be replaced with a newly reviewed full paycheck. A paid check can receive a separate linked additive adjustment using the `Payroll Adjustment` earning line only; the paid original stays unchanged and the adjustment appears as its own payslip. This workflow currently supports positive/additive corrections only, not negative deductions or repayment recovery. Existing payroll rows are not retroactively reconstructed into audit events; `prepared_by` is backfilled from `issued_by` where available.
