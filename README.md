# Testcontainers C# .NET 11 Example

## Quick Start

```bash
# start the local PostgreSQL (compose.yaml, port 5432). stop: docker compose down
docker compose up -d

# connection string for the app (ConnectionStrings:Default)
export ConnectionStrings__Default="Host=localhost;Port=5432;Database=myapp;Username=postgres;Password=postgres"

# format, build, tests, and coverage gate (80% line and branch)
./scripts/check.sh

# open the HTML coverage report (macOS)
open artifacts/coverage-report/index.html

# run the app with hot reload while editing (http://localhost:5137)
dotnet watch run --project src/MyApp
```

## New projects

To set up a new project with the same conventions, see [docs/dotnet-new-project.md](docs/dotnet-new-project.md).

## Error handling

* `AppErrorBoundary` (in `MainLayout`) wraps every page. An error on a page shows a message instead of breaking the whole screen, and the navigation menu stays visible.
* A `DbException` (for example, the database is down) shows a database-specific message. Other errors show a generic message.
* The details of every error are written to the server log by Blazor's `ErrorBoundary`. The message shown to users does not include them.
* The error state is cleared when the user navigates to another page.

## Migrations

* Migrations are generated from `MyDbContext` into `src/MyApp/Migrations`.
* In Development, the app applies pending migrations at startup. Outside Development, apply the SQL from `migrations script --idempotent` before deploying.
* `dotnet ef database update` applies migrations directly. Use it only for local or throwaway databases.

```bash
# add a migration after changing the model
dotnet ef migrations add <Name> --project src/MyApp --output-dir Migrations

# review the SQL before applying it (idempotent: safe to run on any database state)
dotnet ef migrations script --idempotent --project src/MyApp -o artifacts/sql/<Name>.sql
```

* `.editorconfig` marks `Migrations/` as generated code, because EF Core writes it.

## Update Packages

```bash
# check all versions
dotnet package list --outdated
# or check minor only
dotnet package list --outdated --highest-minor

# update all packages
dotnet package update
# or specific package
dotnet package update Microsoft.EntityFrameworkCore.Design@11.0.0

# (optional) re-generate packages.lock.json (in case error)
dotnet restore --force-evaluate
```

## Update .NET SDK

```bash
dotnet --list-sdks
# 11.0.100 [/usr/local/share/dotnet/sdk]
```

* update sdk version in `global.json`
* update `TargetFramework` in `Directory.Build.props`

```bash
./scripts/check.sh
```
