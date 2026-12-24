# ADR-0001: Database choice for the demo

- Status: Accepted for demo and local development
- Date: 2026-12-24

## Decision

Use SQLite as Dealora's default database for the demo and local development. It is file-based, requires no database server or account, and is supported by EF Core. The default database file is `dealora.db` in the API working directory.

Keep SQL Server as the planned production relational option. PostgreSQL is also a valid future option. Both are supported conceptually by EF Core, but each provider needs its own tested migrations and deployment configuration. Do not mix provider-generated migration sets.

## Important implementation note

The current SQL Server migration files are retained for the SQL Server path. SQLite currently uses EF Core `EnsureCreated` on startup, which creates a fresh demo database from the current model. `EnsureCreated` is suitable for a disposable demo database, not a long-lived production schema-evolution strategy. Before production, choose one provider and introduce a provider-specific migration baseline.

## Revisit when

A hosted production environment, operational owner, backup policy and expected transaction volume are known.
