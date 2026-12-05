# CLAUDE.md

Guidance for AI coding agents working in this repository. See `README.md` for setup, and `docs/design-decisions.md` for the reasons behind some of the choices here.

## Verify before reporting done

- Run `./scripts/check.sh` and report success only when it exits 0. It covers format, build, tests, and the coverage gate. Warnings are errors (`CI=false ./scripts/check.sh` relaxes this).
- The tests need Docker running (Testcontainers).
- CI runs `scripts/check.sh`, so a change to it changes what CI checks.
- Do not claim a README command works without running it.

## Running the app locally

- The database is `docker compose up -d` (`127.0.0.1:5432`). The connection string comes from the `ConnectionStrings__Default` environment variable, not from tracked config.
- In Development, the app applies pending migrations at startup.
- Humans run `dotnet watch run --project src/MyApp` (http://localhost:5137) to edit with hot reload.
- Agents do not start or stop the app. To check the running app, ask the user to start it. `dotnet watch` leaves child processes that are hard to stop from outside the terminal.

## Tests

- Database:
  - Tests that need a database get their own through `TestSetup.CreateDatabaseAsync`.
  - Tests that use DbContext directly call `MigrateAsync` to apply the real migrations. `AppStartupTests` applies them through app startup instead.
- Folders (new tests go in the matching folder):
  - `Unit/`: no DB, no UI
  - `Components/`: bUnit
  - `Integration/`: DB or the whole app
- In files that import `Bunit`, `TestContext` is ambiguous. Use `Microsoft.VisualStudio.TestTools.UnitTesting.TestContext` there.
- `TestContext` properties need `= null!` with the comment, or `dotnet format` reports CS8618.

## Code

- Do not hand-edit `src/MyApp/Migrations`. Change the model and run `dotnet ef migrations add`.
- New components count toward coverage by default. Exclude a file in `coverage.settings.xml` only if it is generated or template code with no tests planned.
- `AppErrorBoundary` (in `MainLayout`) wraps every page. Blazor's `ErrorBoundary` already logs what it catches, so do not add separate logging.

## Git

- Commits and pushes need an explicit request from the user (enforced by the `ask` rules in `.claude/settings.json`). When asked, push straight to `main`. This demo repo does not use PRs.
- Do not discard uncommitted changes (`git checkout --`, `git restore`) without asking.
- Never commit real credentials. The local compose password `postgres` is a documented dev-only value and may appear in README and `compose.yaml`. `.gitignore` does not cover credentials, so check `git status` before committing.

## Decisions

- No pre-commit hooks. CI is the enforcement point.
