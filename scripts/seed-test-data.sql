-- Fills the database with data for testing:
--   9 users, which makes 10 in total with the account that has the id 1.
--   8 events, which are past, happening now or coming up on the day this is run.
-- The users all get the password of account 1, so never run this on a database that real people use.
-- Run this from the root of the repository.
--
-- PowerShell:
--   Get-Content scripts/seed-test-data.sql | docker compose exec -T database psql -U postgres -d disposito
--
-- Bash:
--   docker compose exec -T database psql -U postgres -d disposito < scripts/seed-test-data.sql
--
-- Any other database:
--   psql "<connection string>" -f scripts/seed-test-data.sql

\set ON_ERROR_STOP on

BEGIN;

DO $$
DECLARE
    password_hash text;
    created integer;
BEGIN
    -- The salt is part of the hash, so a copy of it works for any account.
    SELECT "PasswordHash" INTO password_hash
    FROM "AspNetUsers"
    WHERE "Id" = 1;

    IF password_hash IS NULL THEN
        RAISE EXCEPTION 'No account with a password has the id 1.';
    END IF;

    -- Emails that are already taken are skipped, so running this again only brings back deleted users.
    WITH test_user AS (
        INSERT INTO "AspNetUsers" (
            "UserName",
            "NormalizedUserName",
            "Email",
            "NormalizedEmail",
            "EmailConfirmed",
            "PasswordHash",
            "SecurityStamp",
            "ConcurrencyStamp",
            "PhoneNumberConfirmed",
            "TwoFactorEnabled",
            "LockoutEnabled",
            "AccessFailedCount"
        )
        SELECT
            email,
            upper(email),
            email,
            upper(email),
            false,
            password_hash,
            upper(replace(gen_random_uuid()::text, '-', '')),
            gen_random_uuid()::text,
            false,
            false,
            true,
            0
        FROM unnest(ARRAY[
            'alice@example.com',
            'ben@example.com',
            'chloe@example.com',
            'daniel@example.com',
            'emma@example.com',
            'farah@example.com',
            'george@example.com',
            'hannah@example.com',
            'ivan@example.com'
        ]) AS email
        ON CONFLICT ("NormalizedUserName") DO NOTHING
        RETURNING "Id"
    )
    INSERT INTO "AspNetUserRoles" ("UserId", "RoleId")
    SELECT test_user."Id", role."Id"
    FROM test_user
    CROSS JOIN "AspNetRoles" AS role
    WHERE role."NormalizedName" = 'USER';

    GET DIAGNOSTICS created = ROW_COUNT;

    RAISE NOTICE '% test users created.', created;

    -- Events have nothing unique but their id, so the ones made by an earlier run are found by name.
    INSERT INTO "Event" (
        "Name",
        "Description",
        "StartDate",
        "EndDate",
        "PerPersonItemLimit",
        "IsPublished",
        "CreatedAt",
        "CreatedBy",
        "UpdatedAt",
        "UpdatedBy"
    )
    SELECT
        test_event.name,
        test_event.description,
        current_date + test_event.starts_in,
        current_date + test_event.ends_in,
        test_event.item_limit,
        test_event.is_published,
        now(),
        1,
        now(),
        1
    FROM (VALUES
        -- Past
        ('Weekend in the Mountains', 'Two nights in the cabin, one very long hike.', -40, -38, NULL, true),
        ('Graduation Day', 'Caps in the air. Catch them if you can.', -12, NULL, 5, true),
        -- Happening now
        ('Street Food Festival', NULL, -3, 4, NULL, true),
        ('Lea and Tom''s Wedding', 'Be our photographers for the weekend.', -1, 1, 24, true),
        ('Office Party', 'Three shots each, so make them count.', 0, NULL, 3, true),
        -- Coming up
        ('Emma''s 30th Birthday', 'It is a surprise, so not a word to Emma.', 7, NULL, 10, true),
        ('Lakeside Music Festival', 'Three days of music by the water.', 30, 32, NULL, true),
        ('Family Reunion', 'Still looking for a place.', 45, 46, 12, false)
    ) AS test_event (name, description, starts_in, ends_in, item_limit, is_published)
    WHERE NOT EXISTS (
        SELECT
        FROM "Event"
        WHERE "Name" = test_event.name
    );

    GET DIAGNOSTICS created = ROW_COUNT;

    RAISE NOTICE '% test events created.', created;
END
$$;

COMMIT;
