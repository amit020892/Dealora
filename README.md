# Dealora

**Discover Deals. Unlock Experiences.**

Dealora is a multi-vendor offers marketplace. The current demo includes a customer-facing offers catalogue, categories, sample merchants and a .NET API backed by a local SQLite database.

## See the demo

The customer site can run without SQL Server, PostgreSQL, cloud hosting or API credentials. It includes a small built-in demo catalogue and can be published as a static GitHub Pages site.

## Run locally

Requirements: .NET 10 SDK and Node.js 22 or later.

1. Run `scripts/setup.ps1` (Windows PowerShell) or `scripts/setup.bat`.
2. Run `scripts/run-api.ps1` in one terminal.
3. Run `scripts/run-web.ps1` in another terminal.
4. Open the Angular URL printed by the web command (normally http://localhost:4200).

The API creates `src/backend/Dealora.Api/dealora.db` automatically on first run and seeds sample categories/offers. No database server is required.

To use the API from the web app, change `src/web/dealora-customer/src/assets/config.js` to set `globalThis.DEALORA_API_URL = "http://localhost:5000";`. Leave it empty to use the static demo data.

## Repository map

- `src/backend/Dealora.Api` — ASP.NET Core .NET 10 API and EF Core.
- `src/web/dealora-customer` — Angular customer marketplace.
- `docs` — short setup, demo and architecture notes.
- `scripts` — Windows setup and run helpers.
- `.github/workflows` — build, release, Netlify and GitHub Pages automation.

## Current scope

This is an early demo, not a production marketplace. Customer sign-in, checkout/payments, vendor onboarding, offer administration, voucher redemption and settlement workflows are not implemented yet. Admin API access remains protected by the Admin role; configure a trusted JWT issuer/audience before exposing protected endpoints.

See [Demo guide](docs/demo.md) and [Architecture overview](docs/architecture/overview.md).
