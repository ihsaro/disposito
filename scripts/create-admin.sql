-- Creates an admin from an existing account. Admin replaces any role the account has, and its password stays the same.
-- Register the account through the API first, then run this from the root of the repository.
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
BEGIN
    SELECT "Id" INTO account_id
    FROM "AspNetUsers"
    WHERE "NormalizedEmail" = upper(email);

    IF account_id IS NULL THEN
        RAISE EXCEPTION 'No account has the email "%".', email;
    END IF;

    DELETE FROM "AspNetUserRoles"
    WHERE "UserId" = account_id;

    INSERT INTO "AspNetUserRoles" ("UserId", "RoleId")
    SELECT account_id, "Id"
    FROM "AspNetRoles"
    WHERE "NormalizedName" = 'ADMIN';

    RAISE NOTICE '"%" is now an admin.', email;
END
$$;

COMMIT;
