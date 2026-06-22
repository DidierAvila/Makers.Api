CREATE EXTENSION IF NOT EXISTS pgcrypto;

CREATE SCHEMA IF NOT EXISTS loan;

CREATE TABLE IF NOT EXISTS loan.loans (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id uuid NOT NULL,
    amount numeric(18,2) NOT NULL,
    term_months integer NOT NULL,
    status integer NOT NULL,
    review_comment character varying(1000),
    reviewed_at timestamp without time zone,
    reviewed_by_user_id uuid,
    created_at timestamp without time zone NOT NULL DEFAULT now(),
    updated_at timestamp without time zone,
    deleted_at timestamp without time zone,
    CONSTRAINT ck_loans_amount_positive CHECK (amount > 0),
    CONSTRAINT ck_loans_term_months_positive CHECK (term_months > 0),
    CONSTRAINT ck_loans_status_valid CHECK (status IN (1, 2, 3)),
    CONSTRAINT fk_loans_user
        FOREIGN KEY (user_id)
        REFERENCES authentication.users (id)
        ON DELETE CASCADE,
    CONSTRAINT fk_loans_reviewed_by_user
        FOREIGN KEY (reviewed_by_user_id)
        REFERENCES authentication.users (id)
        ON DELETE SET NULL
);

CREATE INDEX IF NOT EXISTS ix_loans_user_id
    ON loan.loans (user_id);

CREATE INDEX IF NOT EXISTS ix_loans_status
    ON loan.loans (status);

CREATE INDEX IF NOT EXISTS ix_loans_created_at
    ON loan.loans (created_at DESC);

CREATE INDEX IF NOT EXISTS ix_loans_reviewed_by_user_id
    ON loan.loans (reviewed_by_user_id);
