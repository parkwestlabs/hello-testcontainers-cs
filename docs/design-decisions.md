# Design decisions

Reasons behind choices that are not obvious from the code, and not already stated in the README or CLAUDE.md.

## Testing

### Real PostgreSQL, not a shared database

Tests use a real PostgreSQL from Testcontainers, so their results do not depend on what a developer has in their own database.

### Startup test

`AppStartupTests` runs the whole app. It catches failures in startup, dependency injection, and migrations, which unit and component tests cannot.

## Database and migrations

- **Migrations run at startup only in Development.** Running them automatically in production would apply schema changes without review.
- **The connection string comes from the `ConnectionStrings__Default` environment variable**, so the same code runs locally and in the cloud.

## Errors in the UI

- **The error boundary sits in `MainLayout`, not around the whole app.** When a page fails, the navigation menu still works.
