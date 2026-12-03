BEGIN;

ALTER TABLE overtime
	ADD COLUMN IF NOT EXISTS payroll_paycheck_id INTEGER;

DO $$
BEGIN
	IF NOT EXISTS (
		SELECT 1
		FROM pg_constraint
		WHERE conname = 'fk_overtime_payroll_paycheck'
		  AND conrelid = 'overtime'::regclass
	) THEN
		ALTER TABLE overtime
			ADD CONSTRAINT fk_overtime_payroll_paycheck
			FOREIGN KEY (payroll_paycheck_id)
			REFERENCES paycheck(id)
			ON DELETE RESTRICT;
	END IF;
END $$;

DO $$
DECLARE
	status_constraint RECORD;
BEGIN
	FOR status_constraint IN
		SELECT conname
		FROM pg_constraint
		WHERE conrelid = 'overtime'::regclass
		  AND contype = 'c'
	LOOP
		EXECUTE format('ALTER TABLE overtime DROP CONSTRAINT %I', status_constraint.conname);
	END LOOP;

	ALTER TABLE overtime
		ADD CONSTRAINT ck_overtime_status
		CHECK (status IN ('Pending', 'Approved', 'Rejected', 'Processed'));
END $$;

CREATE INDEX IF NOT EXISTS ix_overtime_paycheck_id
	ON overtime(payroll_paycheck_id)
	WHERE payroll_paycheck_id IS NOT NULL;

COMMIT;
