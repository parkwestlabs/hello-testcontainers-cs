# CLAUDE.md

Guidance for AI coding agents working in this repository. See `README.md` for setup.

## Verify before reporting done

- Run `./check.sh` and report success only when it exits 0. It covers format, build, tests, and the coverage gate. Warnings are errors (`CI=false ./check.sh` relaxes this).
- The tests need Docker running (Testcontainers).
- CI runs `check.sh`, so a change to `check.sh` changes what CI checks.
- Do not claim a README command works without running it.

## Running the app locally

- The database is `docker compose up -d` (`127.0.0.1:5432`). The connection string comes from the `ConnectionStrings__Default` environment variable, not from tracked config.
- In Development, the app applies pending migrations at startup.
- `dotnet run` uses `Properties/launchSettings.json` (port 5137), which overrides `ASPNETCORE_URLS`. For ad-hoc checks: `dotnet run --no-build --no-launch-profile --urls http://127.0.0.1:5088`.
- macOS has no `timeout` command.
- Stop only the processes you started. Check with `pgrep -fl MyApp` and `lsof -iTCP:<port> -sTCP:LISTEN`.

## Tests

- Each test gets its own database through `TestSetup.CreateDatabaseAsync`, and `MigrateAsync` applies the real migrations.
- In files that import `Bunit`, `TestContext` is ambiguous. Use `Microsoft.VisualStudio.TestTools.UnitTesting.TestContext` there.
- `TestContext` properties need `= null!` with the comment, or `dotnet format` reports CS8618.

## Code

- Do not hand-edit `src/MyApp/Migrations`. Change the model and run `dotnet ef migrations add`.
- New components count toward coverage by default. Exclude a file in `coverage.settings.xml` only if it is template code with no tests planned.
- `AppErrorBoundary` (in `MainLayout`) wraps every page. Blazor's `ErrorBoundary` already logs what it catches, so do not add separate logging.

## Git

- Commits and pushes need an explicit request from the user (enforced by the `ask` rules in `.claude/settings.json`). When asked, push straight to `main`. This demo repo does not use PRs.
- Do not discard uncommitted changes (`git checkout --`, `git restore`) without asking.
- Never commit real credentials. The local compose password `postgres` is a documented dev-only value and may appear in README and `compose.yaml`. `.gitignore` does not cover credentials, so check `git status` before committing.

## Decisions

- No pre-commit hooks. CI is the enforcement point.
