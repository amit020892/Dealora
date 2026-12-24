# Database schema changes

## SQLite demo

The default SQLite database is created from the current EF Core model with `EnsureCreated` when the API starts. This is intended for a fresh local/demo database. It is not a migration strategy for a long-lived production database.

To reset the demo schema and sample data, stop the API and delete the local `dealora.db` file. The API recreates it on next start.

## SQL Server

The committed initial EF Core migration targets SQL Server. For a SQL Server environment, set the provider and connection string before using the migration scripts:

```powershell
$env:Database__Provider = "SqlServer"
$env:ConnectionStrings__DefaultConnection = "Server=YOUR_SERVER;Database=Dealora;Trusted_Connection=True;TrustServerCertificate=True"
./scripts/migrate.ps1
```

Create a migration after changing the model:

```powershell
./scripts/migrate.ps1 -AddMigration -Name AddYourChange
```

Review generated migration and model snapshot before committing. Never edit an already-applied production migration; add a forward migration instead. Back up production data and use a controlled deployment identity before applying schema changes.

## Other providers

PostgreSQL can be added later with the Npgsql EF Core provider and its own generated, tested migration baseline. Do not share provider-specific migration sets between SQLite, SQL Server and PostgreSQL.
