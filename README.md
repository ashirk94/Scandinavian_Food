# Scandinavian_Food

An ASP.NET Core MVC site about Scandinavian food, with a forum (posts, replies, ratings), a quiz, and user
registration/login with an admin role. Originally built while learning ASP.NET Core in CS 295 and CS 296 at
Lane Community College, and since modernized to .NET 10 with a local SQLite database.

Features: ASP.NET Core Identity with an Admin role, Entity Framework Core (SQLite), the repository pattern, and
xUnit tests.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Run it (demo mode)

```powershell
dotnet run --project Scandinavian_Food
```

Then open http://localhost:5000 (or https://localhost:5001).

The app runs in **demo mode** by default. It uses a throwaway database (`App_Data/scandinavian_food_demo.db`),
fills it with sample users, posts, replies and ratings, and shows a banner with the demo logins:

| User        | Password  | Role    |
|-------------|-----------|---------|
| `demoadmin` | `demo123` | Admin   |
| `LeifE`     | `demo123` | User    |
| `SolaireA`  | `demo123` | User    |
| `LautrecC`  | `demo123` | User    |

The demo database is deleted and re-seeded every time the app starts. These demo passwords are public on purpose:
the accounts only exist in the demo database and are never created in the real one.

## Run it with real data

Turn demo mode off with the `Real data (no demo)` launch profile, or:

```powershell
$env:DemoMode__Enabled = "false"; dotnet run --project Scandinavian_Food
```

Real data is stored in `App_Data/scandinavian_food.db`, which is created and migrated automatically on startup.
Database files are git-ignored.

### Admin password

No password is stored in the repository. On startup the app creates an `admin` user in the Admin role, but only
when an admin password is configured. Otherwise it logs a warning and skips it.

For local development, use [user secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets)
(stored in your user profile, outside the repo):

```powershell
dotnet user-secrets set "Admin:Password" "<your password>" --project Scandinavian_Food
```

On a server or in a container, use environment variables instead:

```powershell
$env:Admin__Password = "<your password>"
$env:Admin__UserName = "admin"   # optional, defaults to "admin"
```

Passwords need at least 5 characters, one digit and one lowercase letter. The admin account is only created if it
doesn't exist yet. To change the password later, log in and manage users from the Admin pages, or delete the
database file.

## Configuration

`Scandinavian_Food/appsettings.json` holds the non-secret defaults and is safe to commit:

| Setting                          | Default                                     |
|----------------------------------|---------------------------------------------|
| `ConnectionStrings:DefaultConnection` | `Data Source=App_Data/scandinavian_food.db` |
| `ConnectionStrings:DemoConnection`    | `Data Source=App_Data/scandinavian_food_demo.db` |
| `DemoMode:Enabled`               | `true`                                      |
| `DemoMode:ResetOnStartup`        | `true`                                      |

The admin account settings are deliberately not in this file. Set `Admin:Password` (and optionally
`Admin:UserName`, which defaults to `admin`) with user secrets or environment variables, as described above.

## Tests

```powershell
dotnet test
```

## Database migrations

Migrations live in `Scandinavian_Food/Migrations`. After changing the models:

```powershell
dotnet tool restore
dotnet ef migrations add <Name> --project Scandinavian_Food
```

## Docker

```powershell
docker build -f Scandinavian_Food/Dockerfile -t scandinavian-food .
docker run -p 8080:8080 scandinavian-food
```

The container runs in demo mode by default. Pass `-e DemoMode__Enabled=false -e Admin__Password=...` (and mount a
volume at `/app/App_Data`) to keep real data.
