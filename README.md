# Disposito

## Creating an admin

Everyone who registers gets the `User` role, and only an admin can create other admins through the API. To create the first one, register an account, then run [`scripts/create-admin.sql`](scripts/create-admin.sql).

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

Open <http://localhost:5037/scalar> and send a `POST /authentication/register` request:

```json
{
  "emailAddress": "admin@example.com",
  "password": "<password>"
}
```

The password needs at least 6 characters, with an uppercase letter, a lowercase letter, a digit and a symbol.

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

The role is part of the access token, so a token issued before this step keeps the old role until it expires, one hour after login.

### Creating more admins

Once logged in, an admin can create others through the API, without the script:

- `POST /users/admins` creates a new admin account from an email and a password.
- `PUT /users/{userId}/admin` makes an existing account an admin.

### Good to know

- `Admin` replaces the `User` role, so an admin can manage events but can no longer upload items.
- The account keeps its password.
- Running the script again on the same account is harmless.
