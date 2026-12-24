# Dealora

**Discover Deals. Unlock Experiences.**

Multi-vendor offers marketplace. Initial customer experience: public browsing of published offers and categories. Customer purchase actions will require customer authentication; partner operations require an approved vendor account; admin console and APIs require authenticated Admin role access.

## Structure
- `src/backend/Dealora.Api` — ASP.NET Core .NET 10 API and EF Core.
- `src/web/dealora-customer` — Angular customer marketplace.
- `docs` — architecture, security and database decisions.
- `scripts` — PowerShell and BAT helpers.
- `.github/workflows` — CI.

## Database
SQL Server is the initial relational system of record. PostgreSQL is a credible alternative and can be evaluated before production; EF Core migrations are provider-specific. Cosmos DB is not selected as the primary store because orders, payments, vouchers, redemption and settlements need relational constraints and transactional workflows. See `docs/architecture/decisions/0001-database-selection.md`.

## Local setup
Requirements: .NET 10 SDK, Node.js LTS/npm and SQL Server. Run `scripts/setup.ps1` or `scripts/setup.bat`; start API with `scripts/run-api.ps1` / `.bat`, web with `scripts/run-web.ps1` / `.bat`, and apply migrations with `scripts/migrate.ps1` / `.bat`. Set `ConnectionStrings__DefaultConnection`; never commit credentials.

The API seeds starter categories and offers. Admin routes are protected server-side by the Admin role. Configure a trusted JWT issuer/audience before using protected endpoints in a deployed environment.
