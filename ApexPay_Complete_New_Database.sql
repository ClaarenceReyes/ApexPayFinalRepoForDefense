-- ApexPay complete schema for a fresh PostgreSQL database.
-- In pgAdmin: create an empty database first, connect to it, then run this entire file.
-- This script deliberately does not contain CREATE DATABASE because pgAdmin's Query Tool
-- is connected to one database and CREATE DATABASE cannot run inside a transaction.

BEGIN;

CREATE TABLE employee (
	id SERIAL PRIMARY KEY,
	first_name TEXT,
	middle_initial TEXT,
	last_name TEXT,
	age INTEGER NOT NULL,
	gender TEXT NOT NULL,
	birthday DATE NOT NULL,
	maritalstatus TEXT NOT NULL,
	accountname TEXT NOT NULL UNIQUE,
	password TEXT NOT NULL,
	position TEXT NOT NULL,
	email TEXT NOT NULL UNIQUE,
	salary NUMERIC(10,2) NOT NULL DEFAULT 0,
	is_admin BOOLEAN NOT NULL DEFAULT FALSE
);

-- Kept for the database-backed admin authentication path if it is enabled in the app.
CREATE TABLE admin (
	id SERIAL PRIMARY KEY,
	username TEXT NOT NULL UNIQUE,
	password TEXT NOT NULL
);

CREATE TABLE attendance (
	id BIGSERIAL PRIMARY KEY,
	employee_id INTEGER NOT NULL REFERENCES employee(id) ON DELETE CASCADE,
	attendance_date DATE NOT NULL,
	time_in TIMESTAMP,
	time_out TIMESTAMP,
	status TEXT NOT NULL DEFAULT 'Present',
	CONSTRAINT ck_attendance_positive_shift_duration
		CHECK (time_in IS NULL OR time_out IS NULL OR time_out > time_in)
);
CREATE UNIQUE INDEX ux_attendance_employee_date
	ON attendance(employee_id, attendance_date);
CREATE UNIQUE INDEX ux_attendance_one_open_shift
	ON attendance(employee_id) WHERE time_out IS NULL;

CREATE TABLE leave_request (
	id SERIAL PRIMARY KEY,
	employee_id INTEGER NOT NULL REFERENCES employee(id) ON DELETE CASCADE,
	leave_type TEXT NOT NULL CHECK (length(trim(leave_type)) > 0),
	start_date DATE NOT NULL,
	end_date DATE NOT NULL,
	reason TEXT NOT NULL CHECK (length(trim(reason)) BETWEEN 1 AND 1000),
	status TEXT NOT NULL DEFAULT 'Pending'
		CHECK (status IN ('Pending', 'Approved', 'Rejected')),
	reviewed_by INTEGER REFERENCES employee(id) ON DELETE SET NULL,
	reviewed_at TIMESTAMP,
	created_at TIMESTAMP NOT NULL DEFAULT NOW(),
	CONSTRAINT ck_leave_request_date_order CHECK (end_date >= start_date)
);
CREATE INDEX ix_leave_request_employee_dates
	ON leave_request(employee_id, start_date, end_date);

CREATE TABLE paycheck (
	id SERIAL PRIMARY KEY,
	employee_id INTEGER NOT NULL REFERENCES employee(id) ON DELETE RESTRICT,
	pay_period TEXT NOT NULL,
	basic_salary NUMERIC(12,2) NOT NULL DEFAULT 0 CHECK (basic_salary >= 0),
	allowance NUMERIC(12,2) NOT NULL DEFAULT 0 CHECK (allowance >= 0),
	overtime_hours NUMERIC(10,2) NOT NULL DEFAULT 0 CHECK (overtime_hours >= 0),
	overtime_pay NUMERIC(12,2) NOT NULL DEFAULT 0 CHECK (overtime_pay >= 0),
	gross_salary NUMERIC(12,2) NOT NULL DEFAULT 0 CHECK (gross_salary >= 0),
	sss NUMERIC(12,2) NOT NULL DEFAULT 0 CHECK (sss >= 0),
	philhealth NUMERIC(12,2) NOT NULL DEFAULT 0 CHECK (philhealth >= 0),
	pagibig NUMERIC(12,2) NOT NULL DEFAULT 0 CHECK (pagibig >= 0),
	tax NUMERIC(12,2) NOT NULL DEFAULT 0 CHECK (tax >= 0),
	manual_deductions NUMERIC(12,2) NOT NULL DEFAULT 0 CHECK (manual_deductions >= 0),
	attendance_deduction NUMERIC(12,2) NOT NULL DEFAULT 0 CHECK (attendance_deduction >= 0),
	attendance_days INTEGER NOT NULL DEFAULT 0 CHECK (attendance_days >= 0),
	missed_workdays INTEGER NOT NULL DEFAULT 0 CHECK (missed_workdays >= 0),
	scheduled_workdays INTEGER NOT NULL DEFAULT 0 CHECK (scheduled_workdays >= 0),
	complete_attendance_days INTEGER NOT NULL DEFAULT 0 CHECK (complete_attendance_days >= 0),
	approved_leave_days INTEGER NOT NULL DEFAULT 0 CHECK (approved_leave_days >= 0),
	absence_days INTEGER NOT NULL DEFAULT 0 CHECK (absence_days >= 0),
	incomplete_punches INTEGER NOT NULL DEFAULT 0 CHECK (incomplete_punches >= 0),
	total_deductions NUMERIC(12,2) NOT NULL DEFAULT 0 CHECK (total_deductions >= 0),
	net_pay NUMERIC(12,2) NOT NULL DEFAULT 0 CHECK (net_pay >= 0),
	status TEXT NOT NULL DEFAULT 'Pending'
		CHECK (status IN ('Pending', 'Paid', 'Voided')),
	issued_by INTEGER,
	issued_at TIMESTAMP NOT NULL DEFAULT NOW(),
	paid_at TIMESTAMP,
	sss_percent NUMERIC(7,4) NOT NULL DEFAULT 5.00 CHECK (sss_percent BETWEEN 0 AND 100),
	philhealth_percent NUMERIC(7,4) NOT NULL DEFAULT 2.50 CHECK (philhealth_percent BETWEEN 0 AND 100),
	pagibig_percent NUMERIC(7,4) NOT NULL DEFAULT 2.00 CHECK (pagibig_percent BETWEEN 0 AND 100),
	prepared_by INTEGER REFERENCES employee(id) ON DELETE SET NULL,
	reviewed_by INTEGER REFERENCES employee(id) ON DELETE SET NULL,
	reviewed_at TIMESTAMPTZ,
	voided_by INTEGER REFERENCES employee(id) ON DELETE SET NULL,
	voided_at TIMESTAMPTZ,
	void_reason TEXT,
	correction_of_id INTEGER REFERENCES paycheck(id) ON DELETE RESTRICT,
	correction_reason TEXT,
	CONSTRAINT ck_paycheck_correction_reason CHECK (
		(correction_of_id IS NULL AND correction_reason IS NULL) OR
		(correction_of_id IS NOT NULL AND correction_reason IS NOT NULL AND
		 length(trim(correction_reason)) BETWEEN 1 AND 1000)
	),
	CONSTRAINT ck_paycheck_void_reason CHECK (
		status <> 'Voided' OR (voided_at IS NOT NULL AND void_reason IS NOT NULL AND
		 length(trim(void_reason)) BETWEEN 1 AND 1000)
	)
);
CREATE INDEX ix_paycheck_employee_issued_at
	ON paycheck(employee_id, issued_at DESC);
CREATE UNIQUE INDEX ux_paycheck_active_original_employee_period
	ON paycheck(employee_id, pay_period)
	WHERE status <> 'Voided' AND correction_of_id IS NULL;
CREATE UNIQUE INDEX ux_paycheck_one_active_correction
	ON paycheck(correction_of_id)
	WHERE status <> 'Voided' AND correction_of_id IS NOT NULL;

CREATE TABLE paycheck_line_item (
	id BIGSERIAL PRIMARY KEY,
	paycheck_id INTEGER NOT NULL REFERENCES paycheck(id) ON DELETE CASCADE,
	is_earning BOOLEAN NOT NULL,
	description TEXT NOT NULL,
	monthly_rate NUMERIC(12,2),
	daily_rate NUMERIC(12,2),
	amount NUMERIC(12,2) NOT NULL CHECK (amount >= 0),
	percentage NUMERIC(7,4) CHECK (percentage IS NULL OR percentage BETWEEN 0 AND 100),
	amount_is_manual BOOLEAN NOT NULL DEFAULT FALSE,
	created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
CREATE INDEX ix_paycheck_line_item_paycheck_id ON paycheck_line_item(paycheck_id);

CREATE TABLE paycheck_attendance_detail (
	id BIGSERIAL PRIMARY KEY,
	paycheck_id INTEGER NOT NULL REFERENCES paycheck(id) ON DELETE CASCADE,
	work_date DATE NOT NULL,
	is_scheduled BOOLEAN NOT NULL,
	holiday_name TEXT,
	time_in TIMESTAMP,
	time_out TIMESTAMP,
	approved_leave_type TEXT,
	attendance_status TEXT NOT NULL,
	UNIQUE (paycheck_id, work_date)
);
CREATE INDEX ix_paycheck_attendance_detail_paycheck_date
	ON paycheck_attendance_detail(paycheck_id, work_date);

CREATE TABLE overtime (
	id SERIAL PRIMARY KEY,
	employee_id INTEGER NOT NULL REFERENCES employee(id) ON DELETE CASCADE,
	ot_date DATE NOT NULL,
	hours NUMERIC(6,2) NOT NULL CHECK (hours > 0 AND hours <= 24),
	reason TEXT NOT NULL CHECK (length(trim(reason)) > 0),
	status TEXT NOT NULL DEFAULT 'Pending'
		CHECK (status IN ('Pending', 'Approved', 'Rejected', 'Processed')),
	payroll_paycheck_id INTEGER REFERENCES paycheck(id) ON DELETE SET NULL
);
CREATE INDEX ix_overtime_employee_date ON overtime(employee_id, ot_date);
CREATE INDEX ix_overtime_payroll_paycheck_id
	ON overtime(payroll_paycheck_id) WHERE payroll_paycheck_id IS NOT NULL;

CREATE TABLE employee_work_schedule (
	employee_id INTEGER NOT NULL REFERENCES employee(id) ON DELETE CASCADE,
	iso_weekday SMALLINT NOT NULL CHECK (iso_weekday BETWEEN 1 AND 7),
	shift_start TIME,
	shift_end TIME,
	PRIMARY KEY (employee_id, iso_weekday)
);

CREATE TABLE company_holiday (
	holiday_date DATE PRIMARY KEY,
	holiday_name TEXT NOT NULL CHECK (length(trim(holiday_name)) > 0),
	created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE employee_work_schedule_override (
	employee_id INTEGER NOT NULL REFERENCES employee(id) ON DELETE CASCADE,
	work_date DATE NOT NULL,
	is_workday BOOLEAN NOT NULL,
	shift_start TIME,
	shift_end TIME,
	PRIMARY KEY (employee_id, work_date),
	CHECK (is_workday OR (shift_start IS NULL AND shift_end IS NULL)),
	CHECK (shift_start IS NULL OR shift_end IS NULL OR shift_start <> shift_end)
);

CREATE TABLE employee_holiday (
	employee_id INTEGER NOT NULL REFERENCES employee(id) ON DELETE CASCADE,
	holiday_date DATE NOT NULL,
	holiday_name TEXT NOT NULL CHECK (length(trim(holiday_name)) > 0),
	created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
	PRIMARY KEY (employee_id, holiday_date)
);

CREATE TABLE attendance_punch_correction_request (
	id BIGSERIAL PRIMARY KEY,
	attendance_id BIGINT NOT NULL REFERENCES attendance(id) ON DELETE RESTRICT,
	employee_id INTEGER NOT NULL REFERENCES employee(id) ON DELETE RESTRICT,
	requested_time_in TIMESTAMP,
	requested_time_out TIMESTAMP,
	reason TEXT NOT NULL CHECK (length(trim(reason)) > 0 AND length(reason) <= 1000),
	status TEXT NOT NULL DEFAULT 'Pending'
		CHECK (status IN ('Pending', 'Approved', 'Rejected')),
	submitted_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
	reviewed_by INTEGER REFERENCES employee(id) ON DELETE SET NULL,
	reviewed_account TEXT,
	reviewed_display_name TEXT,
	reviewed_at TIMESTAMPTZ,
	review_note TEXT,
	original_time_in TIMESTAMP,
	original_time_out TIMESTAMP,
	applied_time_in TIMESTAMP,
	applied_time_out TIMESTAMP,
	CHECK (requested_time_in IS NOT NULL OR requested_time_out IS NOT NULL)
);
CREATE INDEX ix_attendance_correction_status
	ON attendance_punch_correction_request(status, submitted_at);
CREATE UNIQUE INDEX ux_attendance_one_pending_correction
	ON attendance_punch_correction_request(attendance_id) WHERE status = 'Pending';

CREATE TABLE payroll_audit_event (
	id BIGSERIAL PRIMARY KEY,
	paycheck_id INTEGER NOT NULL REFERENCES paycheck(id) ON DELETE RESTRICT,
	actor_employee_id INTEGER REFERENCES employee(id) ON DELETE SET NULL,
	actor_account TEXT NOT NULL,
	actor_display_name TEXT NOT NULL,
	action TEXT NOT NULL
		CHECK (action IN ('Issued', 'Reviewed', 'Paid', 'Voided', 'CorrectionIssued')),
	reason TEXT NOT NULL DEFAULT '',
	old_status TEXT,
	new_status TEXT,
	details JSONB NOT NULL DEFAULT '{}'::jsonb,
	occurred_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
CREATE INDEX ix_payroll_audit_event_paycheck_time
	ON payroll_audit_event(paycheck_id, occurred_at);

CREATE TABLE app_session (
	session_id UUID PRIMARY KEY,
	employee_id INTEGER REFERENCES employee(id) ON DELETE SET NULL,
	account_name TEXT NOT NULL,
	display_name TEXT NOT NULL,
	role TEXT NOT NULL,
	started_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
	last_activity_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
	ended_at TIMESTAMPTZ,
	end_reason TEXT
);
CREATE INDEX ix_app_session_started_at ON app_session(started_at DESC);

CREATE TABLE app_session_activity (
	id BIGSERIAL PRIMARY KEY,
	session_id UUID NOT NULL REFERENCES app_session(session_id) ON DELETE CASCADE,
	activity_type TEXT NOT NULL,
	details TEXT NOT NULL DEFAULT '',
	occurred_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
CREATE INDEX ix_app_session_activity_session_id_occurred_at
	ON app_session_activity(session_id, occurred_at DESC);

-- Payroll workflow enforcement and append-only history.
CREATE OR REPLACE FUNCTION enforce_paycheck_workflow()
RETURNS TRIGGER AS $$
BEGIN
	IF TG_OP = 'DELETE' THEN
		RAISE EXCEPTION 'Paycheck records cannot be deleted; void a pending check or create a linked correction.';
	END IF;
	IF ROW(
		NEW.employee_id, NEW.pay_period, NEW.basic_salary, NEW.allowance, NEW.overtime_hours,
		NEW.overtime_pay, NEW.gross_salary, NEW.sss, NEW.philhealth, NEW.pagibig, NEW.tax,
		NEW.manual_deductions, NEW.attendance_deduction, NEW.attendance_days, NEW.missed_workdays,
		NEW.scheduled_workdays, NEW.complete_attendance_days, NEW.approved_leave_days,
		NEW.absence_days, NEW.incomplete_punches, NEW.total_deductions, NEW.net_pay,
		NEW.issued_by, NEW.issued_at, NEW.sss_percent, NEW.philhealth_percent, NEW.pagibig_percent,
		NEW.prepared_by, NEW.correction_of_id, NEW.correction_reason
	) IS DISTINCT FROM ROW(
		OLD.employee_id, OLD.pay_period, OLD.basic_salary, OLD.allowance, OLD.overtime_hours,
		OLD.overtime_pay, OLD.gross_salary, OLD.sss, OLD.philhealth, OLD.pagibig, OLD.tax,
		OLD.manual_deductions, OLD.attendance_deduction, OLD.attendance_days, OLD.missed_workdays,
		OLD.scheduled_workdays, OLD.complete_attendance_days, OLD.approved_leave_days,
		OLD.absence_days, OLD.incomplete_punches, OLD.total_deductions, OLD.net_pay,
		OLD.issued_by, OLD.issued_at, OLD.sss_percent, OLD.philhealth_percent, OLD.pagibig_percent,
		OLD.prepared_by, OLD.correction_of_id, OLD.correction_reason
	) THEN
		RAISE EXCEPTION 'Issued paycheck values are immutable; use the payroll correction workflow.';
	END IF;
	IF NEW.status IS DISTINCT FROM OLD.status AND NOT (OLD.status = 'Pending' AND NEW.status IN ('Paid', 'Voided')) THEN
		RAISE EXCEPTION 'Only pending paychecks can transition to paid or voided.';
	END IF;
	IF NEW.reviewed_by IS NOT NULL AND NEW.reviewed_by = NEW.prepared_by THEN
		RAISE EXCEPTION 'A paycheck must be reviewed by a different administrator than the preparer.';
	END IF;
	IF OLD.reviewed_by IS NOT NULL AND NEW.reviewed_by IS DISTINCT FROM OLD.reviewed_by THEN
		RAISE EXCEPTION 'Payroll review history cannot be changed.';
	END IF;
	IF OLD.reviewed_at IS NOT NULL AND NEW.reviewed_at IS DISTINCT FROM OLD.reviewed_at THEN
		RAISE EXCEPTION 'Payroll review timestamps cannot be changed.';
	END IF;
	IF NEW.reviewed_by IS NOT NULL AND NEW.reviewed_at IS NULL THEN
		RAISE EXCEPTION 'Payroll review must include its timestamp.';
	END IF;
	IF OLD.paid_at IS NOT NULL AND NEW.paid_at IS DISTINCT FROM OLD.paid_at THEN
		RAISE EXCEPTION 'Payment timestamps cannot be changed.';
	END IF;
	IF OLD.voided_at IS NOT NULL AND (NEW.voided_at IS DISTINCT FROM OLD.voided_at OR
		NEW.voided_by IS DISTINCT FROM OLD.voided_by OR NEW.void_reason IS DISTINCT FROM OLD.void_reason) THEN
		RAISE EXCEPTION 'Payroll void history cannot be changed.';
	END IF;
	IF NEW.status = 'Paid' AND (NEW.reviewed_by IS NULL OR NEW.paid_at IS NULL) THEN
		RAISE EXCEPTION 'A paycheck must be independently reviewed before payment.';
	END IF;
	IF NEW.status = 'Voided' AND (NEW.voided_at IS NULL OR NEW.void_reason IS NULL OR length(trim(NEW.void_reason)) NOT BETWEEN 1 AND 1000) THEN
		RAISE EXCEPTION 'Voiding a paycheck requires a timestamp and reason.';
	END IF;
	RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_enforce_paycheck_workflow
	BEFORE UPDATE OR DELETE ON paycheck
	FOR EACH ROW EXECUTE FUNCTION enforce_paycheck_workflow();

CREATE OR REPLACE FUNCTION prevent_paycheck_detail_mutation()
RETURNS TRIGGER AS $$
DECLARE
	parent_paycheck_id INTEGER;
	parent_status TEXT;
BEGIN
	IF TG_OP = 'INSERT' THEN
		parent_paycheck_id := NEW.paycheck_id;
	ELSE
		RAISE EXCEPTION 'Issued paycheck detail is immutable; void a pending check or create a linked correction.';
	END IF;
	SELECT status INTO parent_status FROM paycheck WHERE id = parent_paycheck_id;
	IF parent_status IS DISTINCT FROM 'Pending' OR EXISTS (
		SELECT 1 FROM payroll_audit_event
		WHERE paycheck_id = parent_paycheck_id AND action IN ('Issued', 'CorrectionIssued')
	) THEN
		RAISE EXCEPTION 'Paycheck details can only be recorded during initial paycheck issuance.';
	END IF;
	RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_paycheck_line_item_immutable
	BEFORE INSERT OR UPDATE OR DELETE ON paycheck_line_item
	FOR EACH ROW EXECUTE FUNCTION prevent_paycheck_detail_mutation();
CREATE TRIGGER trg_paycheck_attendance_detail_immutable
	BEFORE INSERT OR UPDATE OR DELETE ON paycheck_attendance_detail
	FOR EACH ROW EXECUTE FUNCTION prevent_paycheck_detail_mutation();

CREATE OR REPLACE FUNCTION prevent_payroll_audit_mutation()
RETURNS TRIGGER AS $$
BEGIN
	RAISE EXCEPTION 'Payroll audit history is append-only.';
END;
$$ LANGUAGE plpgsql;
CREATE TRIGGER trg_payroll_audit_immutable
	BEFORE UPDATE OR DELETE ON payroll_audit_event
	FOR EACH ROW EXECUTE FUNCTION prevent_payroll_audit_mutation();

CREATE OR REPLACE FUNCTION require_payroll_audit_event()
RETURNS TRIGGER AS $$
DECLARE
	required_action TEXT;
BEGIN
	IF TG_OP = 'INSERT' THEN
		required_action := CASE WHEN NEW.correction_of_id IS NULL THEN 'Issued' ELSE 'CorrectionIssued' END;
	ELSIF NEW.status IS DISTINCT FROM OLD.status THEN
		required_action := CASE NEW.status WHEN 'Paid' THEN 'Paid' WHEN 'Voided' THEN 'Voided' ELSE NULL END;
	ELSIF OLD.reviewed_by IS DISTINCT FROM NEW.reviewed_by AND NEW.reviewed_by IS NOT NULL THEN
		required_action := 'Reviewed';
	ELSE
		RETURN NULL;
	END IF;
	IF required_action IS NOT NULL AND NOT EXISTS (
		SELECT 1 FROM payroll_audit_event
		WHERE paycheck_id = NEW.id AND action = required_action
	) THEN
		RAISE EXCEPTION 'Payroll workflow transition requires a matching immutable audit event.';
	END IF;
	RETURN NULL;
END;
$$ LANGUAGE plpgsql;
CREATE CONSTRAINT TRIGGER trg_require_payroll_audit_event
	AFTER INSERT OR UPDATE ON paycheck
	DEFERRABLE INITIALLY DEFERRED
	FOR EACH ROW EXECUTE FUNCTION require_payroll_audit_event();



-- Punch correction request history is immutable after review.
CREATE OR REPLACE FUNCTION enforce_attendance_punch_correction()
RETURNS TRIGGER AS $$
BEGIN
	IF TG_OP = 'DELETE' THEN
		RAISE EXCEPTION 'Punch correction history cannot be deleted.';
	END IF;
	IF TG_OP = 'INSERT' THEN
		IF NEW.status <> 'Pending' OR NEW.reviewed_at IS NOT NULL OR NEW.reviewed_by IS NOT NULL THEN
			RAISE EXCEPTION 'Punch correction requests must start pending and unreviewed.';
		END IF;
		IF COALESCE(NEW.requested_time_in, NEW.original_time_in) IS NULL THEN
			RAISE EXCEPTION 'Punch correction requests must include or preserve a clock-in.';
		END IF;
		IF COALESCE(NEW.requested_time_out, NEW.original_time_out) IS NOT NULL AND
		   COALESCE(NEW.requested_time_out, NEW.original_time_out) <= COALESCE(NEW.requested_time_in, NEW.original_time_in) THEN
			RAISE EXCEPTION 'Corrected clock-out must be later than corrected clock-in.';
		END IF;
		RETURN NEW;
	END IF;
	IF OLD.status <> 'Pending' THEN
		RAISE EXCEPTION 'Reviewed punch correction history is immutable.';
	END IF;
	IF ROW(NEW.attendance_id, NEW.employee_id, NEW.requested_time_in, NEW.requested_time_out,
		NEW.reason, NEW.submitted_at, NEW.original_time_in, NEW.original_time_out)
		IS DISTINCT FROM ROW(OLD.attendance_id, OLD.employee_id, OLD.requested_time_in, OLD.requested_time_out,
		OLD.reason, OLD.submitted_at, OLD.original_time_in, OLD.original_time_out) THEN
		RAISE EXCEPTION 'Submitted punch correction details cannot be changed.';
	END IF;
	IF NEW.status NOT IN ('Approved', 'Rejected') OR NEW.reviewed_at IS NULL OR
	   NEW.reviewed_account IS NULL OR length(trim(NEW.reviewed_account)) = 0 OR
	   NEW.reviewed_display_name IS NULL OR length(trim(NEW.reviewed_display_name)) = 0 THEN
		RAISE EXCEPTION 'Punch correction review must include a decision and reviewer identity.';
	END IF;
	IF NEW.status = 'Approved' AND (NEW.applied_time_in IS NULL OR
	   (NEW.applied_time_out IS NOT NULL AND NEW.applied_time_out <= NEW.applied_time_in)) THEN
		RAISE EXCEPTION 'Approved punch correction must contain valid applied timestamps.';
	END IF;
	IF NEW.status = 'Rejected' AND (NEW.applied_time_in IS NOT NULL OR NEW.applied_time_out IS NOT NULL) THEN
		RAISE EXCEPTION 'Rejected punch correction cannot record applied timestamps.';
	END IF;
	IF NEW.status = 'Rejected' AND (NEW.review_note IS NULL OR length(trim(NEW.review_note)) = 0) THEN
		RAISE EXCEPTION 'Rejecting a punch correction requires a review note.';
	END IF;
	RETURN NEW;
END;
$$ LANGUAGE plpgsql;
CREATE TRIGGER trg_enforce_attendance_punch_correction
	BEFORE INSERT OR UPDATE OR DELETE ON attendance_punch_correction_request
	FOR EACH ROW EXECUTE FUNCTION enforce_attendance_punch_correction();

COMMIT;
