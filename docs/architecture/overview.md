# Architecture overview

Dealora currently uses a small modular-monolith foundation:

- **Customer web:** Angular 20 single-page application.
- **API:** ASP.NET Core on .NET 10 with minimal API endpoints.
- **Persistence:** EF Core; SQLite for the zero-install demo, SQL Server as a future hosted option.
- **Public read surface:** active categories, published offers and health endpoint.
- **Protected surface:** admin overview requires an authenticated principal in the Admin role.

## Request flow

```text
Browser (Angular)
  ├─ Demo mode → built-in sample catalogue
  └─ Live mode → ASP.NET Core API
                   └─ EF Core → SQLite (local/demo) or configured SQL Server
```

## Current API routes

| Method | Route | Access |
|---|---|---|
| GET | `/api/v1/health` | Public |
| GET | `/api/v1/categories` | Public |
| GET | `/api/v1/offers` | Public |
| GET | `/api/v1/admin/overview` | Admin role |

## Next implementation slices

1. Authentication and customer profile.
2. Vendor onboarding, verification and offer management.
3. Offer discovery filters and location.
4. Cart, checkout, payment integration and order history.
5. Voucher issuance, QR redemption and merchant settlement.

The current repository is a demo foundation, not a production-ready commerce system. Add integration tests, provider-specific migrations, observability, rate limits, payment security and deployment secrets before production use.
