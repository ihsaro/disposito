# Disposito

A digital disposable camera for events such as weddings, parties and festivals. Guests upload photos and videos to an event, admins approve the ones that everyone gets to see. It is an ASP.NET Core API and a static Blazor website on .NET 11 and C# 15, with PostgreSQL, running in Docker.

This file holds everything an agent needs to know: how to work here, what the application does, how it is built and why. It was written on 27 December 2026 from commit `f9053b1`. If it disagrees with the code, the code is right: fix this file in the same change. [README.md](README.md) is for people who want to run the application.

Paths are shortened: `Domain/Entities` stands for `src/Disposito.Domain/Entities`.

## 1. Working in this repository

The owner asked for these:

- **Leave every change unstaged.** Only they stage and commit, after reviewing. Never run `git add`, `commit` or `push`, and never touch what is already staged: the index marks what they have reviewed. New files stay untracked. When done, say which files changed.
- **Always update this file when the domain or the structure changes**, in the same change and without being asked. The domain is what the application does: entities, rules, roles, who sees what, words. The structure is how it is built: projects and their references, folders, layers, agents, endpoints, pages, containers, settings. Correct every section that mentions what changed, remove what is no longer true, and add the reason to [Decisions](#13-decisions-and-their-reasons) if there was a choice to make.
- **Run `dotnet ef` from the Infrastructure project only**, never from or through the API: no `--startup-project`, and no EF design package in the API.
- **Don't add thumbnails.** They were proposed and turned down.
- **`compose.yaml` stays whole, and for development.** Production has a file of its own, `compose.production.yaml`, which the owner asked for. Neither builds on the other, so a change to a container is often needed in both.
- **Words:** say "create admin" or "make admin", never "promote". Don't say "batch" for the endpoints of items.
- **The README has four topics only:** what the application is, running it locally with Docker on Windows, macOS and Linux, creating an admin, and seeding test data. Technical notes go here instead.

These were learned along the way:

- **Ask before starting, stopping or restarting Docker Desktop.** It once hung after being restarted during a task, and the owner had to reboot. Check with `docker version` first, and put a timeout on docker commands.
- **Test on a [throwaway copy](#12-testing)**, never on the containers and volumes of the `disposito` project, which hold the owner's data.
- The owner works on Windows: give them commands in PowerShell.
- A change is done once the code is formatted, builds without warnings, has no missing migration, was tried for real, and this file and the README still tell the truth.
- The owner's commits look like `[PHASE-2] feat : what changed.`, with `feat`, `improvement` or `refacto`. Everything is on `master`. There is no CI.
- The license is Apache 2.0. The GitHub repository, `ihsaro/disposito`, was private when this was written.

## 2. What the application does

### Words

| In the code | On the website | Meaning |
| --- | --- | --- |
| `User` role | Guest | What everyone gets when signing up. Uploads items |
| `Admin` role | Admin | Manages events, items and accounts |
| `Item` | Photo, video, upload, shot | One uploaded file |
| `IsApproved` | Shared / In review | Whether all guests see the item |
| Revoke approval | Stop sharing | Hides the item from other guests, without deleting it |
| Revoke admin | Revoke admin | Turns an admin back into a guest, without deleting the account |
| `IsPublished` | Draft, when false | Whether guests see the event |
| `PerPersonItemLimit` | Shots per person | How many items each person can have in an event |
| `PerPersonMegabyteLimit` | Megabytes per person | How much each person can have in an event, instead of a number of items |
| `IsAwaitingApproval` | Waiting for approval | An account that an admin still has to approve. Not to be confused with `IsApproved`, for items |
| Users | People | The accounts |

### Events

- Admins create, edit, publish and delete them. An event has a name, an optional description, a first day, an optional last day (without one it lasts a single day), an optional limit on the uploads, and is a draft until published.
- **The limit is a number of items or a size, never both**, and applies to each person, in that event only. The size is in megabytes, of a million bytes each. An event with neither has no limit. The API refuses both, and the website clears the one that isn't used.
- **Changing the limit never touches what is already uploaded.** Whoever has more than the new one keeps everything, and only can't add to it.
- **There is no membership or invitation**: every logged in person sees every published event. The owner decided this.
- Dates are only shown, and used to sort events into Happening now, Coming up and Past. They don't limit uploads: past and future events accept them too.
- Deleting an event deletes its items and their files.

### Items

1. A guest uploads one or more files at once. Either all of them are saved or none. Each starts out not approved.
2. An admin approves some of them. Everyone can then see and download these.
3. An admin can stop sharing an item, or delete it.

| Item | Its uploader | Other guests | Admins |
| --- | --- | --- | --- |
| Not approved | Sees it | No | See it |
| Approved | Sees it | See it | See it |
| Any, in a draft event | No | No | See it |

- Guests delete their own items only, even once approved. Admins delete any.
- Guests are not told who uploaded an item: the API only gives them an id. Admins see the email.
- The [limit](#events) counts what the person currently has in the event, so deleting an item gives its shot or its space back.
- Only pictures and videos are accepted, recognised by their content and not by their name: JPEG, PNG, GIF, WebP, AVIF, HEIC, HEIF, MP4, MOV, 3GP, WebM, MKV, AVI.
- A request can hold about 30 MB in total, which is the default of .NET, as the owner asked for.
- Several items can be downloaded as one zip, by guests and admins alike.

### Accounts

- Signing up takes an email and a password. A link valid for 24 hours is sent, and **logging in is refused until the email is confirmed**. The login page then offers a new link.
- If the [settings](#settings) ask for it, the link is only sent once an admin approves the account with **Approve**, on its page or on People, where the ones waiting come first. Until then, logging in is refused and says why, and asking for a new link or a new password sends nothing, without telling. If the email can't be sent, the account keeps waiting. Turning someone down is done by deleting the account, and no email is sent then. Admins aren't told when someone signs up.
- "Forgot your password?" sends a link valid for 1 hour, which works once. Using it also confirms the email and lifts a lockout, as it proves that the email belongs to the person. The answer is the same whether or not the account exists.
- Links open a page with a button instead of acting right away, because some mail scanners open every link.
- Changing the password takes the current one. Every other session ends, and the current one goes on.
- A new password is asked for twice, when signing up, choosing one from a link or changing it, to catch typing mistakes. Only the website compares them: the API gets the password once.
- **Guests can delete their own account**, with **Delete account** on their page **Settings**, which asks for their password. Everything they uploaded is deleted with it, shared or not, and all their sessions end. No email is sent, and the same address can sign up again. Admins can't, see [below](#admins).
- Passwords need 6 characters, with an upper and a lower case letter, a digit and a symbol. After 5 wrong ones, the account is locked for 5 minutes, for logging in, changing the password and deleting the account together. These are the defaults of ASP.NET Core Identity.
- An email that can be asked for by anyone (new confirmation link, password reset) is sent at most once a minute per address. The ones sent at sign-up and to a new admin don't count.
- If the first email can't be sent, the account is deleted again, so that the person can retry with the same address.

### Admins

- **Admins always have both roles.** On the website they act as admin after logging in, and can switch to guest, for example to upload. They then see exactly what guests see.
- The first admin is made with `scripts/create-admin.sql`, from a confirmed account.
- Admins create others with **People > New admin**, which takes an email that has no account yet and sends an invitation: a link valid for 1 hour to choose a password. **Make admin** does it for an existing account, if its email is confirmed. No email is sent then.
- Deleting an account deletes its items and their files. Admins can't delete their own account, so there is always one left. This is true even while they act as a guest: another admin has to revoke their rights first.
- **Revoke admin** turns another admin back into a guest, who keeps the account, the password and the uploads. It takes effect at once, by ending every session of that person. No email is sent. Admins can't revoke their own rights, for the same reason as above. For someone who hasn't accepted the invitation yet, its link stops working, and "Forgot your password?" gives a new one.
- Roles are read when logging in, so a new admin has to log out and in again. Admins created by email aren't affected.

### Settings

Admins choose these for the whole application, on the page **Settings** of the account menu. They are off at first, and apply right away. The page **Settings** of guests is another one, for their own account.

| Setting | When it is on |
| --- | --- |
| Approve who signs up | See [Accounts](#accounts). Turning it off doesn't approve the ones already waiting. Admins created by email are never concerned |

What people can upload isn't there: each [event](#events) has its own limit.

## 3. Architecture

| Project | Holds | References | Must not hold |
| --- | --- | --- | --- |
| Domain | Entities, `Result`, options, roles, interfaces of agents and repositories | Nothing, and no package | Anything technical |
| SharedKernel | Requests, responses, error codes and header names shared by the API and the website | Nothing | Entities, or logic other than validating a request |
| Application | Services (the rules), mappers, file types, zip | Domain, SharedKernel | EF Core, HTTP, or anything that has an interface in Domain |
| Infrastructure | Database, migrations, Identity, emails, file storage | Application | Rules of the application |
| API | Endpoints, tokens, authorization, what needs the HTTP request | Application, Infrastructure, SharedKernel | Rules, or uses of Infrastructure outside `Program.cs` |
| Web | The website, which only knows the API through HTTP | SharedKernel | References to any other project |

If something only compiles after adding a reference between two projects, it is in the wrong project.

**A request, from the browser to the database:** the browser sends a cookie to the website → the page calls `ApiClient` → `AccessTokenHandler` adds the token and active role → the endpoint of the API validates and calls one method of a service → the service uses repositories and agents, and returns a `Result` → the endpoint turns it into a status → the page shows the data or the error. The browser never talks to the API, so there is no CORS and no token in the browser.

**Registration:** each layer has one extension method called from `Program.cs`: `RegisterApiDependencies`, `RegisterApplicationDependencies`, `RegisterInfrastructureDependencies` and `RegisterWebDependencies`. Services are transient, agents and repositories scoped, except `EmailAgent`, a singleton because it remembers who just got an email.

## 4. Commands

| To | Run | From |
| --- | --- | --- |
| Start or update everything, tables included | `docker compose up -d --build` | root |
| Start or update [production](#production), on its server | `docker compose -f compose.production.yaml up -d --build` | root |
| Try production on a computer | `docker compose -f compose.production.yaml -f compose.local.yaml up -d --build` | root |
| Get the tools, once | `dotnet tool restore` | root |
| Format, or only check | `dotnet csharpier format src`, `dotnet csharpier check src` | root |
| Build | `dotnet build Disposito.slnx` | root |
| Create a migration | `dotnet ef migrations add AddThing --output-dir Persistence/Migrations`, then format | `src/Disposito.Infrastructure` |
| Check that none is missing | `dotnet ef migrations has-pending-model-changes` | `src/Disposito.Infrastructure` |
| Update the database without Docker's `migrations` | `dotnet ef database update` | `src/Disposito.Infrastructure` |
| Download the website's libraries again | `dotnet libman restore` | `src/Disposito.Web` |
| Look for vulnerable packages | `dotnet list Disposito.slnx package --vulnerable --include-transitive` | root |
| Follow the logs | `docker compose logs -f api` | root |
| See the stored files | `docker compose exec storage ls -l /items` | root |
| Delete everything, **data included** | `docker compose down -v` | root |

The .NET 11 SDK is only needed for developing. The tools are pinned in `dotnet-tools.json`, at the root.

**From an IDE:** start `docker compose up -d database mail migrations`, make sure that the `api` and `web` containers are stopped as they use the same ports, then run the API (`http://localhost:5037`, https on 7031) and Web (`http://localhost:5145`, https on 7032). Uploads then go to `src/Disposito.API/App_Data/items`, ignored by git, and not to the container.

| Address | What |
| --- | --- |
| <http://localhost:5145> | Website |
| <http://localhost:5037/scalar> | API documentation, in Development only. It has no field for the token: add the `Authorization` header by hand |
| <http://localhost:8025> | Mailpit, with every email sent |
| `localhost:5432` | Database `disposito`, user and password `postgres` |

To get a token for calling the API directly:

```powershell
(Invoke-RestMethod http://localhost:5037/authentication/login -Method Post -ContentType application/json -Body (@{ emailAddress = Read-Host Email; password = Read-Host Password } | ConvertTo-Json)).accessToken
```

### Scripts

Two SQL scripts do the work. They run with `psql`, stop at the first error and change nothing then. Their header has the commands for PowerShell, Bash and other databases.

- `scripts/create-admin.sql` takes `-v email=...`, refuses unknown or unconfirmed emails, and adds both roles to the account. The password is never involved.
- `scripts/seed-test-data.sql` adds 9 confirmed guests, `alice@example.com` to `ivan@example.com`, and 8 events that are past, current or coming up, one of them a draft. It needs account 1 and copies its password hash, so the guests have the same password. Running it again only adds what is missing. For development only.

Each has a `.ps1` for Windows and a `.sh` for macOS and Linux next to it, which run it in the database of `compose.yaml` from any folder, and fail when it fails. A change to one is needed in the other.

| | Windows | macOS and Linux |
| --- | --- | --- |
| Create an admin | `powershell -ExecutionPolicy Bypass -File scripts/create-admin.ps1 admin@example.com` | `sh scripts/create-admin.sh admin@example.com` |
| Add the test data | `powershell -ExecutionPolicy Bypass -File scripts/seed-test-data.ps1` | `sh scripts/seed-test-data.sh` |

- Windows refuses to run scripts by default, hence `-ExecutionPolicy Bypass`, which only counts for that run.
- They always use `compose.yaml`, so that test data can't end up in production, where the first admin is made with the command at the top of `compose.production.yaml`.

## 5. Data

`BaseEntity` has `Id` (int, generated). `AuditableBaseEntity` adds `CreatedAt`, `CreatedBy`, `UpdatedAt` and `UpdatedBy`. All the entities below are auditable. Tables have the singular name of the entity.

| `Event` | | `Item` | |
| --- | --- | --- | --- |
| `Name` | text | `EventId` | int, foreign key, deleted with the event |
| `Description` | text, optional | `FileName` | Name given by the uploader |
| `StartDate` | date | `FileReference` | Name of the file in the storage |
| `EndDate` | date, optional | `ContentType` | Found from the content |
| `IsPublished` | bool | `Size` | Bytes |
| `PerPersonItemLimit` | int, optional | `IsApproved` | bool |
| `PerPersonMegabyteLimit` | int, optional | `UploadedAtUtc` | timestamp |
| `Items` | Navigation | | |

- `Item` has an index on `EventId, CreatedBy`. **`CreatedBy` is the uploader**, and has no foreign key: `UserService` deletes the items itself, along with the account.
- `ApplicationSettings` has the [settings](#settings): `IsRegistrationApprovalRequired` (bool). The migration adds its only row, so nothing has to create it, and `FirstOrDefaultAsync` reads it.
- Accounts are in the tables of ASP.NET Core Identity (`AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`...), with `int` ids. The user name is the email. Emails are unique. They are the class `ApplicationUser`, which adds `IsAwaitingApproval` to the one of Identity. It never leaves Infrastructure: other layers know `UserAccount`, `AuthenticatedUser` or the id.
- Roles are seeded by the first migration through `RoleConfiguration`: `Admin` is 1 and `User` is 2. Their `ConcurrencyStamp` is written in the code, as a generated one would change with every migration.
- Points in time are `DateTime` in UTC, which PostgreSQL insists on. Days are `DateOnly`. Enums would be saved as text.
- Migrations: `InitialCreate`, `ItemApproval`, `Settings`, then `EventSizeLimit`. Their classes start with `_` and a timestamp, which is how EF Core 11 names them.

## 6. Backend

### Result and errors

```csharp
public union Result(Ok, Error);
public union Result<T>(T, Error);
```

Services return one of these instead of throwing for something a user can cause. Return a value or an `Error` directly, and tell them apart with a `switch`, which the compiler checks for missing cases. `Error` has a list of messages and an `ErrorType`, whose value is the HTTP status (400, 401, 403, 404, 429, 500).

- Messages are codes from `SharedKernel/Constants/Errors.cs`. The sentences are in `Web/Api/ErrorMessages.cs`. The exception is Identity, whose sentences about emails and passwords are passed on as they are.
- In interfaces under `Domain/Architecture`, `Result` without a type has to be written `Result.Result`, because of the namespace with that name.
- In endpoints, `Ok` clashes with the one of ASP.NET Core: for a plain `Result`, match `Error` first, then use `_`.
- As JSON, a `Result` is just the value, or the error. It can't be read back as a union, so `ApiClient` picks the type from the status.

### Validation

Requests implementing `IValidatableObject` are checked by `API/Filters/ValidationFilter.cs` before the endpoint runs, which answers 400 with every message. It covers the endpoints mapped on the group in `Program.cs` that has the filter. Only what the request says by itself is checked there, and the rest in the service.

### Repositories and saving

- `IRepository<T>` works for every entity without registering anything, and can count or add up what it finds in the database. `FirstOrDefaultAsync` takes no specification and gives the entity with the lowest id: it is meant for tables of a single row. Queries take a `Specification<T>` with `Criteria`, `Includes` and `IncludeStrings`. It neither sorts nor pages: services sort what they get.
- Repositories only prepare changes. The service saves once with `IApplicationDbContext.CommitAsync`, which fills in the audit fields from the current user. Never call `SaveChangesAsync`, which leaves them out, and never set them by hand.
- Copy what comes from the session to a variable before using it in `Criteria`.
- `DesignTimeDbContextFactory` creates the context for `dotnet ef` and the `migrations` container. It reads `ConnectionStrings__Disposito`, or uses the local database. If the options of the context change in `InfrastructureDependencyResolver`, change them there too.

### Agents

An agent gives services access to something that isn't a rule of the application. The interface is in `Domain/Architecture/<Name>/Interfaces`, next to its options.

| Agent | Where | Does |
| --- | --- | --- |
| `IIdentityAgent` | Infrastructure | Accounts, passwords, roles, link tokens, checking sessions |
| `IEmailAgent` | Infrastructure | Sends through SMTP with MailKit, limits to one a minute per address |
| `IStorageAgent` | Infrastructure | Saves, opens and deletes files |
| `ISessionAgent` | API | Id and roles of the current user. Throws if there is none |
| `ITokenAgent` | API | Creates access tokens |

An agent goes in the API only if it needs the HTTP request or the setup of the API.

### Files

- `StorageAgent` writes to one flat folder, `Storage:RootPath`. The database keeps the reference only: a version 7 GUID and the extension of the real type, such as `01a2b649....png`. A failed save leaves nothing behind.
- `MediaType.Detect` reads the first 64 bytes. The name and content type sent by the client are never trusted. Downloads get the extension of the real type, so that `page.html` can't be downloaded as a web page.
- `ItemService.CheckUploadLimit` enforces the limit of the event. `UploadForm` works out what is left on its own, only to show it, so both have to count the same way.
- **Deleting: files first, then the database, with `CancellationToken.None`** from there on. If it fails halfway, the reference is still there and it can be tried again. A missing file is then treated as not found.
- Uploading is the other way around: if saving to the database fails, the files are deleted.
- `ItemArchive` builds the zip while sending it, so it is never in memory or on disk. It has no known length and can't be resumed. Same names get a number, and characters that Windows refuses become `_`. It is named after the event, or `Disposito.zip` for several events. Entries are compressed although it hardly helps, because some apps can't read uncompressed ones in a streamed zip.

### Sessions and roles

- The access token is a JWT (HS256) lasting 1 hour, with `sub` (the id), `email`, one `role` per role, and `session_stamp`. There is no refresh token. Claims keep these short names, as `MapInboundClaims` is off.
- `session_stamp` is a hash of Identity's security stamp, which changes with the password. `RemoveRole` renews it too, as Identity doesn't when a role is removed. `SessionValidator` compares it on every request, for one small query. A session therefore ends at once when the password changes, a role is removed or the account is deleted. Adding a role doesn't end it.
- **`X-Active-Role` header:** `ActiveRoleTransformation` takes away every other role for that request. Without it, all roles apply, so an admin calling the API directly can also upload. It can only remove roles: an unknown one leaves none. ASP.NET Core runs it after each successful authentication, and only supports one `IClaimsTransformation`.
- Endpoints use `Policies.AdminOnly` and `Policies.UserOnly`, never the name of a role. What depends on data is checked in the service, with `session.UserId` and `session.IsInRole`. The latter only knows the active roles: what admins can't do even while acting as a guest takes the roles of `IIdentityAgent`, as in `UserService.DeleteOwnAccount`. What someone may not see gets the same 404 as what doesn't exist.

### Approving accounts

`UserService.ApproveUser` sends the email first and approves after, so that a failure can be tried again. Identity saves every column of an account at once, for example to count a wrong password, which could write back that it is still waiting. `IdentityAgent.ApproveUser` therefore renews the concurrency stamp too, which makes Identity give up on such a save. **Do the same for anything that changes an account without `UserManager`.**

### Emails

`AccountEmailService` writes the three emails, in HTML with the styles on the elements, and in text: `SendConfirmation` (at sign-up, or a new link), `SendInvitation` (only from `CreateAdmin`) and `SendPasswordReset`. The last two hold the same kind of link.

- Confirmation links use Identity's default token provider, 24 hours. They can be used again until the password changes. Every link stops working when the security stamp changes. The others use `PasswordResetTokenProvider`, 1 hour. If a duration changes, change the text of the emails and pages too.
- The tokens are protected by keys of ASP.NET Core data protection, kept in a volume.
- `Forgot password` and `resend confirmation` reserve the address with `TryReserve` before looking for the account, as the answers must not tell whether there is one.
- `AccountNotApproved` and `EmailNotConfirmed` are only answered to someone who knows the password, for the same reason. Signing up does tell that an email is taken.
- Sending gives up after 15 seconds. `UseTls` uses STARTTLS, or TLS from the start on port 465.
- `Infrastructure` references the ASP.NET Core framework for the token providers, so the `migrations` image is based on `aspnet` and not on `runtime`.

## 7. API reference

JSON is in camel case. A success is the value itself, or `{}` if there is none. An error is `{ "messages": ["EventNotFound"], "type": 404 }`. A 401 for a missing or ended session, a 403 for a missing role and a 413 have no body.

| Endpoint | Who | Body | Answers with | Errors |
| --- | --- | --- | --- | --- |
| `POST /authentication/register` | Anyone | `emailAddress`, `password` | 201, user, with `isAwaitingApproval` if no email was sent yet | 400, 500 `EmailNotSent` |
| `POST /authentication/confirm-email` | Anyone | `userId`, `token` | 200 | 400 `InvalidLink` |
| `POST /authentication/resend-confirmation` | Anyone | `emailAddress` | 200 | 429 `EmailSentRecently`, 500 |
| `POST /authentication/login` | Anyone | `emailAddress`, `password` | 200, `accessToken` | 401 `InvalidCredentials`, `AccountLockedOut` or `AccountNotApproved`, 403 `EmailNotConfirmed` |
| `POST /authentication/forgot-password` | Anyone | `emailAddress` | 200 | 429, 500 |
| `POST /authentication/reset-password` | Anyone | `userId`, `token`, `newPassword` | 200 | 400 `InvalidLink` or about the password |
| `POST /authentication/change-password` | Logged in | `currentPassword`, `newPassword` | 200, new `accessToken` | 400 `InvalidCurrentPassword`, `AccountLockedOut` or about the password |
| `POST /authentication/delete-account` | Logged in, except admins | `currentPassword` | 200 | 400 `InvalidCurrentPassword`, `AccountLockedOut` or `CannotDeleteOwnAccount` |
| `GET /events` | Logged in | | 200, events by start date | |
| `GET /events/{id}` | Logged in | | 200, event | 404 `EventNotFound` |
| `POST /events` | Admin | event | 201, event | 400 |
| `PUT /events/{id}` | Admin | event, whole | 200, event | 400, 404 |
| `DELETE /events/{id}` | Admin | | 200 | 404 |
| `GET /events/{id}/items` | Logged in | | 200, visible items | 404 |
| `POST /events/{id}/items` | User | Form, `files` | 201, items | 400 `NoItemUploaded`, `ItemLimitExceeded`, `SizeLimitExceeded`, `InvalidItemType`, 404, 413 |
| `GET /items/{id}/content` | Logged in | | The file, to be shown | 404 `ItemNotFound` |
| `GET /items/{id}/download` | Logged in | | The file, to be saved | 404 |
| `POST /items/download` | Logged in | `itemIds` | Zip | 400 `NoItemSelected`, 404 |
| `POST /items/approve` | Admin | `itemIds` | 200, items | 400, 404 |
| `POST /items/revoke-approval` | Admin | `itemIds` | 200, items | 400, 404 |
| `POST /items/delete` | Logged in | `itemIds` | 200, deleted ids | 400, 404 |
| `GET /settings` | Admin | | 200, settings | |
| `PUT /settings` | Admin | settings, whole | 200, settings | |
| `GET /users` | Admin | | 200, users | |
| `GET /users/{id}` | Admin | | 200, user | 404 `UserNotFound` |
| `GET /users/{id}/items` | Admin | | 200, items of all events | 404 |
| `POST /users/admins` | Admin | `emailAddress` | 201, user | 400, 500 `EmailNotSent` |
| `PUT /users/{id}/approval` | Admin | | 200, user | 404, 500 `EmailNotSent` |
| `PUT /users/{id}/admin` | Admin | | 200, user | 400 `EmailNotConfirmed`, 404 |
| `DELETE /users/{id}/admin` | Admin | | 200, user | 400 `CannotRevokeOwnAdminRights`, 404 |
| `DELETE /users/{id}` | Admin | | 200 | 400 `CannotDeleteOwnAccount`, 404 |

- **User:** `userId`, `emailAddress`, `isAwaitingApproval`, `isEmailConfirmed`, `roles`.
- **Event:** `eventId`, `name`, `description`, `startDate`, `endDate`, `perPersonItemLimit`, `perPersonMegabyteLimit`, `isPublished`. Requests have the same without the id. Errors: `InvalidEventName`, `InvalidEventDates`, `InvalidPerPersonItemLimit`, `InvalidPerPersonMegabyteLimit`, `MultipleUploadLimits`.
- **Settings:** `isRegistrationApprovalRequired`.
- **Item:** `itemId`, `eventId`, `fileName`, `contentType`, `size`, `isApproved`, `uploadedAtUtc`, `uploadedBy`.
- Actions on items take one or more ids. The ones that are gone or not allowed are skipped, and only if none is left does it answer 404.
- Files support ranges, for videos to be skipped through and downloads resumed.

## 8. Website

### How it renders

- **Static server side rendering only**, as the owner asked: no `@rendermode`, no `@onclick`, no state between requests. `@code` runs from scratch each time, also when a form is sent. `blazor.web.js` only updates the page in place when following links, and for forms with `data-enhance`.
- Pages get `HttpContext` as a cascading parameter, and pass `HttpContext.RequestAborted` to `ApiClient`, which has one method per endpoint and returns `ApiResult<T>`, or `ApiError?` when there is nothing else to get.
- After a success, call `HttpContext.ShowToast` with a short sentence, then go to a page with `NavigateTo`, so that reloading doesn't send the form again. Every operation has a toast, and errors are shown by `ErrorAlert` instead. Neither `NavigateTo` nor `NotFound` stops the method: `return` if there is more after it.
- Each form has its own name. Use an `EditForm`, or a `<form method="post" @formname @onsubmit>` with an `<AntiforgeryToken />`. The form has to be rendered again for its handler to run, which is why `ItemActions` is on the page even without items, the dialogs to make and revoke an admin whatever the role, `UserApproval` even if nobody is waiting, and `UploadForm` while uploading even if the limit was just lowered.
- **Forms with a `DataAnnotationsValidator` are checked in the browser by Blazor**, from the attributes of their model such as `[Required]`, and not by the browser itself: `required` or `min` on a field alone does nothing there. What `IValidatableObject` checks only runs on the server. A rule that depends on another field can still be an attribute, like `RequiredBySize` in `EventForm`. Disabled fields are skipped, and not sent.
- **The rules of a field inside another component never reach the browser**, only the server checks them then. A component for a field has to be the input itself, like `PasswordField`, which inherits `InputText`.
- **A checkbox that is off isn't sent either.** If nothing else is, `[SupplyParameterFromForm]` gives `null`, as if no form was submitted: `Settings.razor` creates an empty one then, or turning its only setting off would save nothing.
- Addresses from a link or a form go through `LocalUrl.OrDefault` before being opened.
- Hiding a button protects nothing: the API has to refuse it as well.
- **Buttons are disabled while their form is being handled**, by `busy.js` and for every form, without anything to add to a new one. All the buttons of the form are, as they would interfere with each other, and the one that was clicked gets a spinner before its text, in place of its icon if it has one. They are enabled again when the page is updated or left, when the download starts, when the user stops waiting, or when the server can't be reached. `data-busy` marks the ones it disabled, and is `clicked` for the one with the spinner, which is only made of CSS: Blazor could mistake an element for the icon while updating the page.
- **Toasts** go through the cookie `disposito-toast`, which `toast.js` shows and removes. It can be read by scripts, so it must never hold anything private. It lasts a minute at most.
- **The theme** is in the cookie `disposito-theme`, `dark` or `light`, and there is none when following the system. `theme.js` writes it and changes the page at once. `Theme.cs` reads it, for `App.razor` to send the page with the right `data-bs-theme`, and renews it for a year on every `GET`. It belongs to the browser, not to the account.

### Session

`HttpContext.StartSession` puts the token in the encrypted, `HttpOnly` cookie `disposito`, along with the id, the email, every role (`assigned_role`) and the active one (`role`). It ends together with the token. `User.IsAdmin` means acting as admin right now, `User.OtherRole` is the one to switch to, and `User.CanDeleteAccount` is false for admins whatever the role they act with. When the API answers 401 to a token, `SessionExpiredMiddleware` logs out and goes to the login page, with the way back in `returnUrl`.

The cookie is not the JWT itself, which is inside as the token `access_token`. To decrypt it: a `TicketDataFormat` with the keys of `web-keys-data`, the application name `/app/` (with the slash) and the purposes `Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationMiddleware`, `Cookies` and `v2`.

### Pages

| Address | Who | What |
| --- | --- | --- |
| `/` | Anyone | Landing page. Goes to `/events` if logged in |
| `/register`, `/login`, `/forgot-password`, `/resend-confirmation` | Anyone | Account forms. |
| `/confirm-email`, `/reset-password` | Anyone | Opened from emails, with `userId` and `token` |
| `/change-password` | Logged in | Keeps the session and the active role |
| `/account-settings` | Logged in | Settings of a guest's own account: deleting it. Admins have no link to it, not even while acting as a guest, as there is nothing for them |
| `/delete-account` | Logged in | Opened from there. Asks for the password, then logs out. Tells admins why they can't |
| `/events` | Logged in | Happening now, Coming up, Past |
| `/events/{id}?view=` | Logged in | Guests: `gallery` (approved) and `mine`, with the upload form. Admins: `review` and `gallery`. Opens the first view that has something |
| `/events/{id}/items/{itemId}?view=` | Logged in | One item in full, dark, with previous and next. Approving in `review` goes on to the next item |
| `/events/new`, `/events/{id}/edit` | Admin | Same form, with delete |
| `/settings` | Admin | [Settings](#settings) |
| `/users`, `/users/{id}`, `/users/new-admin` | Admin | People, their uploads, approve, make admin, revoke admin, delete |
| `/access-denied`, `/error/{status}`, `/not-found` | Anyone | Messages. An admin acting as guest is offered to switch |

Not pages: `POST /role` switches role. `GET /media/{id}` and `/media/{id}/download` and `POST /media/download` hand over the files of the API, because an `<img>` can't send a token. Files are cached for an hour by the browser only (`private`, `Vary: Cookie`) and sent with `nosniff`. `GET /media/download` only exists for coming back after an expired session.

### Components

- `ContactSheet`: the list of items, one per row: checkbox, picture, then details and actions. Needs `ItemActions` on the page, and `SelectionBar` before it.
- `SelectionBar`: always visible above the list and while scrolling, greyed out until something is selected. **Select all**, Approve, Stop sharing, Download, Delete, only showing what makes sense for the list.
- `ItemActions`: the forms that carry out these actions, for one or several items.
- `ConfirmDialog` (with `IsInPlace` to update the page without going back to its top, which makes it `data-permanent`, as an open dialog that Blazor updates would leave the page impossible to click on), `UploadForm` (shots or megabytes left, drop zone), `UserApproval` (the form that approves an account, for every `ApproveUserButton` of the page), `RoleSwitch` (in the account menu, and **Upload as a guest** on an event), `ThemeToggle` (in `Layout`, left of the avatar, or of **Log in** for visitors: a split button that switches between light and dark, with a menu for light, dark or system), `Thumbnail`, `EventSection`, `PasswordField` (for every password, with an eye to show it), `PasswordRules` (the text below a new one), `ResendConfirmationButton`, `ErrorAlert`, `ToastArea` (in `App.razor`), `EmptyState`, `PageMessage`, `CameraIllustration`. The form models are next to them.
- `Web/Display` words the responses, as extension members: dates, `IsViewable`, addresses of files.

JavaScript is limited to eight small modules in `wwwroot/js`, which listen on `document` as pages are updated in place: `selection.js` (checkboxes, also by clicking the empty space of a row, but not its texts, buttons or picture), `confirm.js` (fills in the delete dialog, with up to four previews, and closes it once done), `upload.js` (checks size and number of files), `busy.js` (disables buttons, and marks the one to show a spinner in), `theme.js`, `toast.js`, `password.js` (the eye, which is turned off when the form is sent, and checks the confirmation again when the password changes) and `toggle.js` (enables or disables fields along with a checkbox). They can import each other and Bootstrap, thanks to the `ImportMap` in `App.razor`: without it, Bootstrap would be loaded twice, as the names of the files change with their content, and handle each click twice. For anything else that moves, use the `data-bs-*` attributes of Bootstrap.

### Look

Minimal, elegant and responsive, as the owner asked: black and white with a single accent, `--film`, the orange of the dates printed on film. Geist for text, Geist Mono for stamps and counters. Items look like frames of a contact sheet. Light and dark follow the system unless the user chooses one, except for the viewer, which is always dark. In CSS, use `light-dark()` and never `prefers-color-scheme`, which ignores that choice. Texts are short, friendly and sometimes about film, like "Your film is still blank".

- **Bootstrap is version 6 (`6.0.0-alpha.2`)**, which differs from 5: `dropdown` is `menu`, `modal` is `dialog`, `btn btn-primary` is `btn-solid theme-primary`, `text-muted` is `fg-3`. Check <https://getbootstrap.com/docs/6.0/> rather than memory. It needs Chrome or Edge 138, Safari 26 or Firefox 147.
- Its styles are in CSS layers, so `wwwroot/app.css` wins without `!important`. Prefer its classes to adding new ones.
- Libraries are listed in `libman.json` and committed in `wwwroot/lib`. Never edit them there.
- Keep it accessible: labels on icon buttons, focus outlines, the title focused after each navigation, `prefers-reduced-motion`. The navigation bar is full on phones: the name next to the camera gives way when it has to, down to 320 px. Check phone and desktop sizes, light and dark, as an admin and as a guest.

## 9. Settings and Docker

In environment variables, `Email:Host` is written `Email__Host`.

| Setting | For | Development | Production |
| --- | --- | --- | --- |
| `ConnectionStrings:Disposito` | API, migrations | Local database | Required |
| `Jwt:SigningKey` | API | In `appsettings.Development.json` | Required, secret. Without it, requests fail |
| `Jwt:AccessTokenLifetime`, `Audience`, `Issuer` | API | 1 hour, `disposito`, `disposito` | Same |
| `Email:Host`, `SenderAddress`, `WebsiteUrl` | API | Mailpit, `no-reply@disposito.localhost`, `http://localhost:5145` | Required, or the API refuses to start |
| `Email:Port`, `UseTls`, `SenderName` | API | 1025, false, Disposito | 587, true, Disposito |
| `Email:Username`, `Password` | API | None | Those of the provider |
| `Storage:RootPath` | API | `App_Data/items`, or `/items` in Docker | `/items` |
| `Api:BaseUrl` | Web | `http://localhost:5037`, or `http://api:8080` in Docker | Required: the API as seen from the server of the website, not from the browser |

### Development

`compose.yaml` runs six containers, all Linux:

| Container | Image | Notes |
| --- | --- | --- |
| `api` | Built, .NET 11 on Ubuntu | Port 5037. Waits for the database, and for `migrations` to succeed |
| `web` | Built, .NET 11 on Ubuntu | Port 5145 |
| `database` | `postgres:18` | Port 5432 |
| `mail` | `axllent/mailpit:v1.35` | Ports 1025 and 8025. Catches emails instead of sending them |
| `migrations` | Built from Infrastructure | An EF Core bundle. Updates the tables, then exits, which is normal. If it fails, the API doesn't start: see its logs |
| `storage` | `ubuntu:26.04` | Only holds the volume and hands it to user 1654, which the API runs as. The API reads and writes `/items` directly |

- Volumes: `database-data`, `storage-data`, and `api-keys-data` and `web-keys-data` for the data protection keys. Without the keys, sent links stop working and everyone is logged out.
- Ports are open to this computer only. The containers run in Development mode, with passwords for local use.
- Dockerfiles are built from the root, and copy projects one by one. `.dockerignore` lets through only `src`, `Directory.Packages.props` and `dotnet-tools.json`. The website's restore needs `-p:RequiresAspNetWebAssets=true`, or `blazor.web.js` is missing.
- Rebuild `api` and `web` together when a contract changes.

### Production

`compose.production.yaml` runs the same images on one server, under the project name `disposito-production`. Nothing in it has to be edited: every value comes from `.env`, next to it, which is a copy of `.env.example` and is ignored by git. Its variables have no default in the file, so that nothing starts while one is missing, and Compose names it. **A new setting goes in both files**, with a value in `.env.example` if one suits everybody, or empty if not.

| Variables | For |
| --- | --- |
| `DOMAIN` | The certificate, and the links in the emails |
| `EMAIL_...` | The email provider. TLS can't be turned off |
| `JWT_SIGNING_KEY` | The sessions |
| `DATABASE_...`, `COMPOSE_PROFILES` | The database: the container by default, or one hosted by a provider when `COMPOSE_PROFILES` is empty |

What differs from development:

- `proxy` (`caddy:2`) is the only container with open ports, 80 and 443. It gets the certificate by itself, keeps it in the volume `proxy-data`, and has no limit on uploads. It is set up by its command alone, without a Caddyfile.
- `ASPNETCORE_FORWARDEDHEADERS_ENABLED` makes the website believe the proxy about HTTPS. Without it, the session cookie isn't marked as secure and HSTS isn't sent. It trusts whoever sends these headers, so `web` must never have open ports.
- There is no Mailpit, and `ASPNETCORE_ENVIRONMENT` isn't set, which means Production.
- Containers restart by themselves, and their logs are limited in size.
- The first admin is made with the command at the top of the file.

`compose.local.yaml` goes on top of it, to try it on a computer without a domain or a provider. It adds Mailpit on <http://localhost:8026>, turns off TLS for the emails, and opens the ports to this computer only. The values it needs in `.env` are in `.env.example` too, commented out below the real ones, as the owner asked, for them to only be uncommented on another computer. They are the ones of `compose.yaml` where it has them, so a change there goes in `.env.example` too. The website is then on <https://disposito.localhost>, with a certificate made by Caddy, which browsers warn about. `localhost` alone would share its cookies with development.

## 10. Conventions

- **CSharpier decides the formatting** of C# and project files. Razor, CSS and JavaScript are formatted by hand, like the files around: 4 spaces for Razor, 2 for CSS and JavaScript, which has no semicolons.
- **Alphabetical order** for properties, parameters of constructors and records, methods, endpoints, registrations and constants. Public members come before private ones, and navigation properties last. Constants of `Errors` and methods of `ApiClient` are grouped by feature first.
- Use what the code does already: primary constructors, namespaces without braces, `[]` for collections, `is null`, early returns instead of `else`, `extension` blocks, private fields as `_name`, `@event` for events.
- Names don't end in `Async`, except in repositories and `CommitAsync`. The last parameter is `CancellationToken ct`, passed on everywhere.
- Booleans start with `Is`, `Has` or `Can`. Ids are named in full in contracts (`EventId`), and points in time end in `Utc`.
- **Comments say why, never what**, in plain sentences. Interfaces of agents and repositories have a `<summary>`. In services, only what the name doesn't tell.
- Responses are records. Requests are classes with `required` properties. A request that both creates and updates is an `Upsert...Request`.
- Mappers are written by hand in `Application/Mappers`, name every argument and only convert. Services return contracts, never entities, and lists as `IEnumerable<T>` ending in `.ToList()`.
- Endpoints have the name of the service method they call, say where each parameter comes from, and list every status in the return type, as the API documentation is made from it. When there are too many, `JsonHttpResult` with `(int)error.Type` is used.
- Package versions are in `Directory.Packages.props`, and projects reference them without one. It also pins two transitive packages: one for a vulnerability, one to align versions. Prefer official images and packages.
- Never write down a real password or key. Outside of development they come from environment variables.

## 11. Adding a feature

Look at the closest existing feature first, usually events, and do it the same way, in this order:

| Step | Where |
| --- | --- |
| 1. Entity, without attributes | `Domain/Entities/Thing.cs`, from `AuditableBaseEntity`. If it can be saved without a logged in user, from `BaseEntity` |
| 2. Table | `Infrastructure/Persistence/Configurations/ThingConfiguration.cs`, from `BaseEntityConfiguration<Thing>`. It is found by itself and makes the entity part of the database: there is no `DbSet` |
| 3. Migration | See [Commands](#4-commands). Read it, above all if it drops something. Never edit one that was applied |
| 4. Contracts | `SharedKernel/Contracts/Things` |
| 5. Errors | A code in `Errors.cs`, and its sentence in `ErrorMessages.cs` |
| 6. Mappers | `Application/Mappers/ThingMappers.cs` |
| 7. Service | `Application/Services/Interfaces/IThingService.cs`, `Application/Services/ThingService.cs`, and `ApplicationDependencyResolver` |
| 8. Endpoints | `API/Routes/ThingsEndpoints.cs`, mapped in `Program.cs` on the group with the validation filter |
| 9. Website | Methods in `ApiClient.cs`, a page in `Web/Components/Pages`, and new namespaces in `_Imports.razor` |

An endpoint and a page look like this:

```csharp
private static async Task<
    Results<Ok<Result<EventResponse>>, NotFound<Result<EventResponse>>>
> GetEvent([FromRoute] int eventId, [FromServices] IEventService eventService, CancellationToken ct)
{
    var result = await eventService.GetEvent(eventId, ct);

    return result switch
    {
        EventResponse => TypedResults.Ok(result),
        Error => TypedResults.NotFound(result),
    };
}
```

```csharp
switch (await Api.ListEvents(HttpContext.RequestAborted))
{
    case List<EventResponse> events:
        _events = events;
        break;
    case ApiError error:
        _error = error;
        break;
}
```

- **New agent:** interface and options in `Domain/Architecture/Thing`, worded after what the application needs and without types of a package. Implementation in Infrastructure, or API if it needs the request.
- **Query that a specification can't do:** `IThingRepository : IRepository<Thing>` in Domain, and an internal `ThingRepository : Repository<Thing>` in Infrastructure, registered as scoped.
- **New role:** `Domain/Constants/Roles.cs`, `Web/Authentication/Roles.cs`, a policy, and `RoleConfiguration` with a migration. Never let a request choose the role of a new account.
- **New project:** also in `Disposito.slnx`, and in the Dockerfile of whatever uses it. New scripts are listed in `Disposito.slnx` too.

## 12. Testing

**There are no automated tests.** Changes are tried on a throwaway copy of the application, with its own name, ports and volumes, which can run next to the owner's. Put this in a file outside the repository, `override.yaml` here:

```yaml
services:
  api:
    environment:
      Email__WebsiteUrl: http://localhost:15145
    ports: !override ["127.0.0.1:15037:8080"]
  web:
    ports: !override ["127.0.0.1:15145:8080"]
  database:
    ports: !override ["127.0.0.1:15432:5432"]
  mail:
    ports: !override ["127.0.0.1:11025:1025", "127.0.0.1:18025:8025"]
```

```shell
docker compose -p dtest -f compose.yaml -f <path>/override.yaml up -d --build
docker compose -p dtest -f compose.yaml -f <path>/override.yaml down -v --rmi local
```

Always pass `-p dtest`: without it, these commands act on the owner's containers, and `down -v` deletes their data.

- Get the link of an email from Mailpit: `GET /api/v1/search?query=to:someone@example.com` gives the `ID`, then `/view/{ID}.txt` the text.
- For an admin: sign up, confirm, run `COMPOSE_PROJECT_NAME=dtest sh scripts/create-admin.sh <email>`, then log in. Without that variable, the scripts act on the owner's database.
- Try each rule as nobody, a guest, another guest, an admin, and an admin acting as guest. For pages, use a real browser.
- `compose.production.yaml` is tried together with `compose.local.yaml`, also with `-p dtest`: the owner may have their own copy running as `disposito-production`, which uses the same ports. To try the emails with TLS, use a mail server with a certificate instead of Mailpit as it is. MailKit checks that the certificate isn't revoked, so a homemade one needs a revocation list that the API can download.
- In Git Bash, `/items` is turned into a Windows path: put `MSYS_NO_PATHCONV=1` before the docker command.

## 13. Decisions and their reasons

| Decision | Why |
| --- | --- |
| Files on a volume shared with a plain Ubuntu container | The owner wanted something official and regular. MinIO is archived, and SeaweedFS was tried and replaced. Moving to S3 or Azure Blob only takes another `IStorageAgent` |
| First admin through SQL, from an existing account | The owner preferred a script. A `seed-admin` command in the API was built, then dropped. The password never appears in the script or in git |
| `POST /users/admins` refuses an email that has an account | Making an existing account an admin has to be done on purpose, with `PUT /users/{id}/admin` |
| Admins keep the `User` role | They want to upload too. An earlier version replaced the role, which was wrong |
| Deleting one's own account asks for the password | It can't be undone, and someone else could be holding the phone |
| The option is on a settings page, and the password on the next one | The owner wanted it with the settings rather than in the menu. Browsers fill in passwords by themselves, so having both on one page would delete an account in a single click |
| It is a `POST` with the other account actions, and not a `DELETE` | It has a body, for the password, which isn't reliable on a `DELETE` |
| Revoking admin rights ends the sessions of that person | The access token holds the roles, so they would have stayed an admin for up to an hour |
| Limits belong to each event, and not to the settings | They were in the settings at first, on top of the number that events already had. The owner had forgotten about that one, and wanted them only there |
| An event is limited by number or by size | The owner wanted one or the other, never both at once |
| Settings in the database, in a table with a column for each | Admins change them on the website, and they apply without restarting anything. The compiler knows their names and types |
| Accounts waiting are marked with `IsAwaitingApproval`, not `IsApproved` | False is right for every account that existed before, and for the ones added by the scripts |
| Switching the approval off leaves the waiting ones waiting | Approving them all at once, unseen, is not what turning it off says |
| Approved items are for all users | There was a first idea of people subscribing to events, which the owner dropped |
| Uploaders see their own items before approval | Asked for by the owner, unlike a real disposable camera |
| Items in a list and not a grid, with details and actions in each row | There is too much information for cards, and nobody should have to open an item to act on it |
| No "approve all" button | Selecting all, then approving, does the same. Approving doesn't ask for confirmation as it can be undone. Deleting does |
| One endpoint for one or many items, with `POST` | The single ones were redundant and removed. The ids go in the body, as an address is limited to about 8 KB, and a body on `GET` or `DELETE` isn't reliable |
| No thumbnails | Turned down by the owner. If it ever comes back: Magick.NET, as it reads HEIC, for pictures only, with the name derived from the original |
| `migrations` container | Running the application needs Docker only, and the API never changes the tables |
| `Disposito.Contract` became `SharedKernel` | It also holds constants, next to `Contracts` |
| A separate file for production, with every value in `.env` | The owner wanted to only fill in what depends on the providers. Secrets stay out of git, and `compose.yaml` stays as simple as it was |
| `compose.local.yaml` for trying production on a computer | The production file always encrypts emails, which Mailpit doesn't. Making that a setting would allow sending passwords unencrypted by mistake |
| Required values are empty in `.env.example`, and the ones for trying it on a computer are commented out | A forgotten one stops everything, while a made-up key or password would work and be known to anyone reading the repository |
| Token inside an encrypted cookie | Scripts can't steal it, and its content stays private |
| Login blocked until the email is confirmed | Simplest and safest rule, although guests have to open an email before their first photo |
| Toasts through a cookie, and not `TempData` | `TempData` only works in pages, while switching role and downloading a zip are endpoints, and a download opens no page at all. The same cookie tells `busy.js` that a download has started |
| The theme is in a cookie, and not in `localStorage` | The server sends the page in the right theme, so it never flashes in the wrong one. Updating the page in place would also remove a `data-bs-theme` that the server doesn't know about |
| The server renews the cookie of the theme | Safari forgets after a week the cookies that scripts write |
| Toasts replaced the notices of the login and change password pages | The owner asked for a toast after every operation, and both would say the same |
| MailKit, and Mailpit for development | Microsoft advises against `SmtpClient`. MailKit is used in production too, Mailpit isn't |
| A session check on every request | Tokens used to work for up to an hour after a password change or deletion. Revoking admin rights relies on it too |

**History:** projects, `Result`, entities and persistence (8 to 17 December 2026), authentication and events (22 and 23), Docker, items, users, viewing and approval (23 to 25), then on 25 December the website, both roles, seeding, selection and zip, SharedKernel and the migrations container. Emails and passwords came on 26 and 27 December, and the settings, the limit by size and deleting one's own account on 28 December.

**Related repositories of the owner:** `ihsaro/skills` has the skill `setup-clean-dotnet-application`, which creates new solutions with this architecture and doesn't follow later changes made here. `ihsaro/ihsaro.github.io` is their website, for which an article about Disposito was written.

## 14. Known limits

Known, and left as they are until the owner asks for more. Mention them when they matter.

**Before going to production**

- `compose.production.yaml` was only tried on a computer, with a certificate made by Caddy itself and a mail server made for the test. Not tested: a real domain with Let's Encrypt, a real email provider, and links expiring after 1 or 24 hours.
- There are no backups, and nothing watches whether the application is up.
- Everything has to run on one server: files and keys are in local volumes, and the limit on emails is in memory. A VPS suits it. Back up the database and the files together, as each is useless without the other.
- Nothing cleans up accounts that are never confirmed, and nothing limits how many people sign up, although the settings can make them wait for an approval. An event can limit what each person uploads, but not the space used in total.
- The antiforgery cookie isn't marked as secure, which is the default of ASP.NET Core. The session cookie is.

**Behaviour**

- Phone videos are often larger than the 30 MB that a request can hold.
- Lists load pictures in their original size, one by one while scrolling, and have no pages. This is slow for big events on mobile data.
- HEIC, HEIF, 3GP, MKV and AVI can't be shown by all browsers, so they appear as an icon and can only be downloaded.
- Several uploads at the same moment can exceed the shots or megabytes per person.
- Two admins revoking or deleting each other at the same moment can leave no admin. `scripts/create-admin.sql` makes one again.
- A file uploaded at the very moment its account is deleted can stay behind, without an uploader.
- If the API stops between saving a file and its reference, the file stays behind unused.
- Logins last 1 hour. The email of an account can't be changed.
- "Today" is the day of the server, which is UTC in Docker.
- After confirming their email, people land on the list of events, and not on the event whose link they first opened.
- Emails with characters other than letters, digits and `-._@+`, such as an apostrophe, are refused by Identity.
- `null` as an email or a password in the authentication requests gives a 500, as they have no validation. The website never sends it.
- If someone else deletes an item while its page is open, deleting it there shows a general error page.
- On phones 320 px wide, a long email makes the page of an item slightly too wide, for admins.
- Choosing a theme only reaches the other open tabs once they open another page.
- **Download** on a single item is a link that the browser handles by itself, so it is neither disabled nor followed by a toast.
