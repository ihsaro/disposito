# Disposito

Disposito is a digital disposable camera for events such as weddings, parties and festivals. Guests upload the photos and videos they take, and admins approve the ones that everyone gets to see.

- **Guests** sign up, then upload photos and videos to an event. They see their own uploads and everything that has been shared, and can delete their account along with all they uploaded. An event can limit how many shots each person gets, just like a real disposable camera, or how many megabytes.
- **Admins** create the events, decide which uploads are shared, and manage the accounts. In the settings, they can choose to approve everyone who signs up. They are guests too: they can switch to guest at any time to upload their own photos.

It runs as six containers:

| Container | What it does |
| --- | --- |
| `web` | The website, made with Blazor |
| `api` | The API behind it, made with ASP.NET Core |
| `database` | PostgreSQL, for the accounts, the events and the details of each upload |
| `mail` | Mailpit, which catches the emails of the application instead of sending them |
| `migrations` | Creates the tables of the database or updates them, then stops |
| `storage` | The uploaded photos and videos |

## Running it locally

These steps are the same on Windows, macOS and Linux.

### What you need

- [Git](https://git-scm.com/downloads)
- Docker:
  - **Windows**: [Docker Desktop](https://docs.docker.com/desktop/setup/install/windows-install/)
  - **macOS**: [Docker Desktop](https://docs.docker.com/desktop/setup/install/mac-install/)
  - **Linux**: [Docker Engine](https://docs.docker.com/engine/install/) with its Compose plugin. To use it without `sudo`, follow its [post-installation steps](https://docs.docker.com/engine/install/linux-postinstall/).

Everything is built inside Docker, so .NET doesn't have to be installed. Use PowerShell on Windows, and the terminal on macOS and Linux.

### 1. Get the code

```shell
git clone https://github.com/ihsaro/disposito.git
cd disposito
```

Run every other command on this page from this folder too.

### 2. Start the application

Make sure that Docker is running, then:

```shell
docker compose up -d --build
```

The first time takes a few minutes, as Docker has to download everything. The tables of the database are created along the way.

### 3. Open it

| What | Where |
| --- | --- |
| Website | <http://localhost:5145> |
| Emails sent by the application, whatever their address | <http://localhost:8025> |
| API documentation | <http://localhost:5037/scalar> |
| Database | `localhost:5432`, database `disposito`, user and password `postgres` |

There is nothing to see yet. Next, [create an admin](#creating-an-admin), who can then create events or [add test data](#seeding-test-data).

### Everyday commands

| To | Run |
| --- | --- |
| Apply changes made to the code, including to the database | `docker compose up -d --build` |
| Follow the logs | `docker compose logs -f` |
| Find out why the API doesn't start | `docker compose logs migrations` |
| Stop the application, keeping its data | `docker compose down` |
| Stop it and **delete all accounts, events and uploads** | `docker compose down -v` |

## Creating an admin

Everyone who signs up is a guest. The first admin is made with a script, [`scripts/create-admin.sql`](scripts/create-admin.sql), from an account that already exists.

1. Sign up on <http://localhost:5145/register>. The email doesn't have to exist, as nothing is really sent.

2. Open the email that was caught on <http://localhost:8025>, and confirm it with its link.

3. Run the script, with the email of that account instead of `admin@example.com`.

   Windows (PowerShell):

   ```powershell
   Get-Content scripts/create-admin.sql | docker compose exec -T database psql -U postgres -d disposito -v email=admin@example.com
   ```

   macOS and Linux:

   ```bash
   docker compose exec -T database psql -U postgres -d disposito -v email=admin@example.com < scripts/create-admin.sql
   ```

   It worked if the output contains `"admin@example.com" is now an admin.` If no account has that email, or if it isn't confirmed, the script fails and changes nothing.

4. Log in. If you already were, log out first, as roles are only read when logging in.

The account keeps its password, and can still be used as a guest.

Admins can then create others on the website, without the script. On the **People** page, **New admin** creates a new account and sends it a link to choose a password, and **Make admin** on the page of a confirmed account makes it an admin. **Revoke admin** on the page of another admin turns them back into a guest.

## Seeding test data

For development, [`scripts/seed-test-data.sql`](scripts/seed-test-data.sql) fills the database with:

- **9 guests**, from `alice@example.com` to `ivan@example.com`. They get the password that account 1 has at that moment.
- **8 events**, which are past, happening now or coming up. Some limit the shots per person, and one is a draft that only admins see. They have no photos yet.

> [!WARNING]
> Never run it on a database that real people use: whoever knows the password of account 1 can log in as any of these guests.

It needs account 1, which is the first one that signed up on a new database. If you followed [Creating an admin](#creating-an-admin), that is your admin.

Windows (PowerShell):

```powershell
Get-Content scripts/seed-test-data.sql | docker compose exec -T database psql -U postgres -d disposito
```

macOS and Linux:

```bash
docker compose exec -T database psql -U postgres -d disposito < scripts/seed-test-data.sql
```

It worked if the output contains `9 test users created.` and `8 test events created.` If there is no account 1, the script fails and changes nothing.

Running it again only adds what is missing. The dates of the events are counted from the day they are created, so to get fresh ones, delete the events and run the script again.
