-- Creates an admin from an existing account, which stays a user as well and keeps its password.
-- Sign up on the website and confirm the email first, then run this from the root of the repository.
--
-- PowerShell:
--   Get-Content scripts/create-admin.sql | docker compose exec -T database psql -U postgres -d disposito -v email=admin@example.com
--
-- Bash:
--   docker compose exec -T database psql -U postgres -d disposito -v email=admin@example.com < scripts/create-admin.sql
--
-- Any other database:
--   psql "<connection string>" -v email=admin@example.com -f scripts/create-admin.sql

\set ON_ERROR_STOP on

BEGIN;

-- Hands the email over to the block below, as psql does not replace its variables in there.
SET LOCAL create_admin.email = :'email';

DO $$
DECLARE
    email text := current_setting('create_admin.email');
    account_id integer;
    is_confirmed boolean;
BEGIN
    SELECT "Id", "EmailConfirmed" INTO account_id, is_confirmed
    FROM "AspNetUsers"
    WHERE "NormalizedEmail" = upper(email);

    IF account_id IS NULL THEN
        RAISE EXCEPTION 'No account has the email "%".', email;
    END IF;

    -- Until then, anyone could have signed up with that email.
    IF NOT is_confirmed THEN
        RAISE EXCEPTION 'The email "%" is not confirmed yet.', email;
    END IF;

    -- Accounts are users from the start, but the ones made admins in the past lost that role. Adding
    -- both gives it back to them, without changing anything for the others.
    INSERT INTO "AspNetUserRoles" ("UserId", "RoleId")
    SELECT account_id, "Id"
    FROM "AspNetRoles"
    WHERE "NormalizedName" IN ('ADMIN', 'USER')
    ON CONFLICT DO NOTHING;

    RAISE NOTICE '"%" is now an admin.', email;
END
$$;

COMMIT;
