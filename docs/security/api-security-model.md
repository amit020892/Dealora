# Dealora API security model

## Default rule

The ASP.NET Core API applies a fallback authorization policy requiring an authenticated user. New endpoints are protected unless the route is explicitly marked with `AllowAnonymous()`. Existing Admin and vendor endpoint groups retain their role-specific authorization policies.

## Intentionally public routes

These routes are public by product design or are required to obtain/establish credentials:

| Route | Reason | Protection |
|---|---|---|
| `GET /api/v1/health` | Hosting health probe | Minimal status only |
| `GET /api/v1/categories` | Public marketplace discovery | Read-only |
| `GET /api/v1/offers` | Public marketplace discovery | Read-only |
| `POST /api/v1/demo/login` | Local demo only | Development environment only; rate-limited |
| `POST /api/v1/vendor-onboarding/login` | Vendor obtains an access token | Password validation; rate-limited |
| `POST /api/v1/vendor-onboarding/register` | Invited vendor registration | One-time invitation token; rate-limited |

Customer browsing remains anonymous so the public storefront can be discovered without signing in. Customer account, cart, order, payment and voucher endpoints must require a customer access token when implemented.

## Protected operations

- Admin routes require a validated bearer JWT with the `Admin` role.
- Vendor portal routes require the `VendorBearer` JWT scheme, the `Vendor` role and a server-issued `vendor_id` claim. Data access is filtered by that claim.
- Any future API endpoint is protected by the fallback policy unless explicitly and deliberately made anonymous.
- Vendor approval/rejection and all Admin management operations remain protected by the Admin policy. Possession of an invitation or approval link is not a substitute for Admin authentication.

## Authentication throttling

Credential and registration entry points share a fixed-window IP rate limit: 10 requests per five minutes, with excess requests receiving HTTP 429. Production hosting behind a reverse proxy must configure trusted forwarded headers before relying on client IP partitioning; do not trust arbitrary forwarded headers from untrusted clients.

## Swagger / OpenAPI

- Swagger JSON and Swagger UI are enabled only in Development.
- The OpenAPI document describes HTTP Bearer JWT authentication and marks protected operations with the security requirement.
- Public routes are shown without a bearer requirement.
- Production API documentation should be published through a separately controlled process if external documentation is required; do not expose the development Swagger UI on a public production endpoint.

## Dependency security

The API updates its EF Core and ASP.NET Core authentication/test packages to 10.0.13, pins `System.Security.Cryptography.Pkcs` 10.0.13 to override a vulnerable transitive 9.0.4 resolution, and uses the SQLitePCLRaw 3.0.3 bundle/core to replace the vulnerable deprecated 2.1.11 native SQLite bundle. Re-run NuGet vulnerability checks after dependency updates; do not suppress advisory warnings as a substitute for upgrading. The SQLite native provider change must remain covered by database integration tests on supported development and deployment platforms.

## Production configuration checklist

1. Configure the Admin identity provider's `Authentication:Authority` and `Authentication:Audience`.
2. Store `Authentication:VendorSigningKey` in a secret manager such as Azure Key Vault; it must be at least 32 bytes. Never commit it.
3. Keep demo login unavailable outside Development and remove demo credentials from production configuration.
4. Enforce HTTPS at the hosting platform/load balancer and retain HSTS.
5. Set exact allowed web origins in `Cors:AllowedOrigins`; do not use wildcard origins with credentials.
6. Configure trusted proxy/forwarded-header handling before IP-based rate limiting when deployed behind a gateway.
7. Add customer identity, token refresh/rotation, revocation and account recovery before enabling customer-specific commerce endpoints.
8. Add audit logging, security monitoring, dependency scanning and automated authorization tests before real transactions.

## Current scope and limitations

This change adds default-deny authorization, explicit anonymous route declarations, endpoint rate limiting, Swagger bearer metadata and integration tests. It does not create a customer identity provider, refresh-token store, token revocation service, payment security lifecycle or production Azure deployment. The API must not be described as fully production-certified based on these changes alone.
