# Testcontainers C# .NET 11 Example

## Quick Start

```bash
# start the local PostgreSQL (compose.yaml, port 5432). stop: docker compose down
docker compose up -d

# connection string for the app (ConnectionStrings:Default). set it in the same terminal as `dotnet watch`
export ConnectionStrings__Default="Host=localhost;Port=5432;Database=myapp;Username=postgres;Password=postgres"

dotnet restore
dotnet tool restore

./check.sh

dotnet test

dotnet watch run --project src/MyApp
```

* test with coverage

```bash
dotnet test --coverage --coverage-output-format cobertura

dotnet reportgenerator \
  -reports:"artifacts/test/**/*.cobertura.xml" \
  -targetdir:"artifacts/coverage-report" \
  -reporttypes:"TextSummary;MarkdownSummaryGithub;Html" \
  minimumCoverageThresholds:lineCoverage=80 \
  minimumCoverageThresholds:branchCoverage=80

cat artifacts/coverage-report/Summary.txt
open artifacts/coverage-report/index.html
```

* Measured: all app code except `Program.cs` and `Migrations/`.
* Template pages (Counter, Weather, etc.) are excluded in `coverage.settings.xml`.

## Init Project

```bash
dotnet --version
# 11.0.100

dotnet new update
# All template packages are up-to-date.

mkdir src tests

dotnet new blazor -o src/MyApp --interactivity Server

# test framework: MSTest
# test runner: MTP (Microsoft.Testing.Platform)
# coverage tool: Microsoft.CodeCoverage
dotnet new mstest -o tests/MyApp.Tests --sdk \
  --test-runner Microsoft.Testing.Platform \
  --coverage-tool Microsoft.CodeCoverage

dotnet add tests/MyApp.Tests reference src/MyApp

dotnet new sln -n MyApp
dotnet sln MyApp.slnx add src/MyApp
dotnet sln MyApp.slnx add tests/MyApp.Tests
```

```bash
# create UseArtifactsOutput true in Directory.Build.props
dotnet new buildprops --use-artifacts

# create Directory.Build.targets
dotnet new buildtargets

# enable CPM (Central Package Management) in Directory.Packages.props
dotnet new packagesprops

# to ensure dotnet version
dotnet new globaljson \
  --sdk-version 11.0.100 \
  --roll-forward latestPatch \
  --test-runner Microsoft.Testing.Platform

# create coverage settings
touch coverage.settings.xml

dotnet new tool-manifest
dotnet tool install dotnet-reportgenerator-globaltool
```

```bash
dotnet add src/MyApp package SonarAnalyzer.CSharp
```

* This adds `<PackageReference>` to `MyApp.csproj`.
* Analyzer should apply to all projects so move the whole block to `Directory.Build.props`.
* Keep the version in `Directory.Packages.props` (CPM).

```bash
dotnet add src/MyApp package Microsoft.EntityFrameworkCore.Design
dotnet add src/MyApp package Npgsql.EntityFrameworkCore.PostgreSQL

dotnet add tests/MyApp.Tests package Testcontainers.PostgreSql
dotnet add tests/MyApp.Tests package bunit
```

### fix CRLF to LF

```bash
# unset core.autocrlf to use .gitattributes only
git config --show-origin --get-all core.autocrlf

git config --global --unset core.autocrlf
git config --local --unset core.autocrlf
```

```bash
# find and convert CRLF to LF based on .gitattributes
git ls-files --eol | grep crlf

# update index to lf
git add --renormalize .
git status
git commit -m "chore: convert crlf to lf"

# update working tree to lf
# WARNING: `git reset --hard` discards all uncommitted changes.
# Commit or stash your work first.
git rm --cached -r .
git reset --hard HEAD

# (optional) fix end_of_line based on .editorconfig
dotnet format whitespace
```

### remove BOM

- **Why**: `.editorconfig` sets `charset = utf-8` (without BOM). Templates may add a BOM.
- **How**: remove the BOM from all tracked files. Files without a BOM are unchanged.

```bash
# list tracked files that start with a BOM (EF BB BF)
for f in $(git ls-files); do head -c3 "$f" | xxd -p | grep -q '^efbbbf' && echo "$f"; done

# remove the BOM from all tracked files
perl -i -pe 's/\A\xEF\xBB\xBF//' $(git ls-files)
git status
```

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

* `Migrations/` is excluded from code style rules via `.editorconfig` because it is generated.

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
dotnet restore
dotnet build
dotnet test
```
