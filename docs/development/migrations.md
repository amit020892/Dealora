# Database migrations

The API applies committed EF Core migrations during startup using `Database.MigrateAsync()`.

- Apply latest schema: `scripts/migrate.ps1` or `scripts/migrate.bat`.
- Create a migration after changing the model: `./scripts/migrate.ps1 -AddMigration -Name AddYourChange`.
- Review generated migration and model snapshot before committing.
- Never edit an already-applied production migration; add a forward migration instead.
- Back up production data and use a controlled deployment identity before applying schema changes.

The committed initial migration targets SQL Server. If PostgreSQL is selected later, configure the Npgsql provider and generate a separate PostgreSQL migration set; do not apply SQL Server migrations to PostgreSQL.
