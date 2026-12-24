# Architecture overview

Dealora is a modular-monolith demo:

- **Web:** Angular single-page application with customer catalogue, admin console and vendor workspace.
- **API:** ASP.NET Core on .NET 10 using minimal APIs.
- **Persistence:** EF Core with SQLite for local/demo use; SQL Server or PostgreSQL can be introduced later with provider-specific migrations.
- **Authorization:** JWT bearer authentication; admin operations require the Admin role and vendor operations require the Vendor role plus a vendor ownership claim.

## Request flow

```text
Customer / Admin / Vendor browser
             |
        Angular SPA
             |
      ASP.NET Core API
        /          \
 Public reads    Protected workspaces
        \          /
          EF Core
             |
       SQLite file
```

## API routes

| Method | Route | Access |
|---|---|---|
| GET | `/api/v1/health` | Public |
| GET | `/api/v1/categories` | Public |
| GET | `/api/v1/offers` | Public published offers |
| GET/POST/PUT | `/api/v1/admin/agents` | Admin |
| GET/POST/PUT | `/api/v1/admin/vendors` | Admin |
| GET/POST/PUT | `/api/v1/admin/offers` | Admin |
| POST | `/api/v1/admin/offers/{id}/approve` | Admin |
| POST | `/api/v1/admin/offers/{id}/reject` | Admin |
| GET/POST | `/api/v1/partner/offers` | Vendor; scoped by vendor_id |

## Business workflow

1. Admin creates an agent.
2. Admin onboards a vendor and optionally assigns the agent.
3. Admin can create a draft or published offer for a vendor.
4. An approved vendor submits offers from the partner workspace.
5. Vendor submissions enter PendingApproval and remain hidden from the customer catalogue.
6. Admin approves or rejects the submission. Only published active offers are returned to customers.

## Persistence notes

SQLite uses EF Core EnsureCreated for the fresh demo database. This is intentionally simple for a zero-install demo and is not a production schema migration strategy. EF Core migration sets are provider-specific; generate and test a clean migration baseline for the selected production provider before launch.

## Production readiness

The repository does not ship an identity provider, checkout, payment integration, audit log, image upload service, vouchers, QR redemption, commission ledger or settlement engine. Add integration tests, rate limits, audit logging, observability, backups and secure secret management before production.
