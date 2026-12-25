# Disposito

A disposable camera for events: guests upload their photos and videos, and admins approve the ones that everyone gets to see.

## Website

`docker compose up -d --build` runs everything, with the website on <http://localhost:5145> and the API on <http://localhost:5037>. A new database also needs [its tables](#1-start-the-application).

- **Rendering**: pages are only rendered on the server. `blazor.web.js` updates them in place while navigating, but nothing is interactive.
- **API address**: the website reads it from `Api:BaseUrl` (`Api__BaseUrl` as an environment variable). Browsers never call the API themselves, so it only has to be reachable from the website.
- **Roles**: admins are users too. They start out as admins when logging in, and switch to guest from the account menu, or with **Upload as a guest** on an event, to upload their own photos. The website tells the API which role is in use with the `X-Active-Role` header, and the API then ignores the other one. Without the header, every role of the account applies.
- **Libraries**: Bootstrap, its icons and the fonts are part of the repository, in `src/Disposito.Web/wwwroot/lib`. To update one, change its version in `libman.json`, then run this from `src/Disposito.Web`:

  ```shell
  dotnet tool restore
  dotnet libman restore
  ```

## Creating an admin

Everyone who registers gets the `User` role. Admins have the `Admin` role on top of it, and only an admin can create other admins. To create the first one, register an account, then run [`scripts/create-admin.sql`](scripts/create-admin.sql).

Run every command below from the root of the repository.

### 1. Start the application

```shell
docker compose up -d --build
```

On a new database, create the tables too:

```shell
dotnet tool restore
dotnet ef database update --project src/Disposito.Infrastructure
```

### 2. Register the account

Sign up on <http://localhost:5145/register>.

> [!IMPORTANT]
> Only use an account you registered yourself. Emails are not verified, so if the email is already taken, someone else may know the password of that account.

### 3. Create the admin

PowerShell:

```powershell
Get-Content scripts/create-admin.sql | docker compose exec -T database psql -U postgres -d disposito -v email=admin@example.com
```

Bash:

```bash
docker compose exec -T database psql -U postgres -d disposito -v email=admin@example.com < scripts/create-admin.sql
```

For a database outside of Docker Compose, with `psql` installed:

```shell
psql "<connection string>" -v email=admin@example.com -f scripts/create-admin.sql
```

It worked if the output contains `"admin@example.com" is now an admin.` If no account has that email, the script fails and changes nothing.

### 4. Log in again

Roles are only read when logging in, so log out and in again if the account was already logged in.

### Creating more admins

Once logged in, an admin can create others from the People page, without the script:

- **New admin** creates a new admin account from an email and a password.
- **Make admin**, on the page of an existing account, makes it an admin.

### Good to know

- The account keeps its `User` role and its password.
- Running the script again on the same account is harmless. It also gives the `User` role back to admins who lost it, as becoming an admin used to replace it.

## Adding test data

[`scripts/seed-test-data.sql`](scripts/seed-test-data.sql) fills the database with users and events to try the application with:

- **9 users**, from `alice@example.com` to `ivan@example.com`, with the `User` role. They get the password that account 1 has at that moment.
- **8 events**, spread over past, happening now and coming up. Some limit the shots per person, and one is a draft that only admins see. They have no photos.

> [!WARNING]
> Never run it on a database that real people use: whoever knows the password of account 1 can log in as any of these users.

It needs the account with the id 1, which is the first one registered on a new database. Follow [Creating an admin](#creating-an-admin) to get one, then run this from the root of the repository.

PowerShell:

```powershell
Get-Content scripts/seed-test-data.sql | docker compose exec -T database psql -U postgres -d disposito
```

Bash:

```bash
docker compose exec -T database psql -U postgres -d disposito < scripts/seed-test-data.sql
```

For a database outside of Docker Compose, with `psql` installed:

```shell
psql "<connection string>" -f scripts/seed-test-data.sql
```

It worked if the output contains `9 test users created.` and `8 test events created.` If there is no account 1, the script fails and changes nothing.

Running it again only adds what is missing, going by the emails of the users and the names of the events. Dates are counted from the day an event is created and never move afterwards, so to get fresh ones, delete the events and run the script again.
