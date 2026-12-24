# Dealora

**Discover Deals. Unlock Experiences.**

Dealora is a multi-vendor offers marketplace with a customer catalogue, an operations console and a vendor workspace.

## Preview and local demo

- **Public customer preview:** after GitHub Pages is enabled and the demo workflow deploys, visit https://amit020892.github.io/Dealora/.
- **Local admin/vendor demo:** requires the .NET API and a JWT from a trusted identity provider. No SQL Server or PostgreSQL installation is needed.

On Windows, run `scripts/setup.ps1` (PowerShell) or `scripts/setup.bat`. The setup scripts check for the **.NET 10 SDK** and **Node.js 22+** and install missing prerequisites through **Windows Package Manager (winget)**. They then restore .NET packages and install Angular npm packages. If winget is unavailable, install/update **App Installer** from Microsoft Store and rerun setup. An internet connection is required for first-time installation and package restore.

1. Run `scripts/setup.ps1` or `scripts/setup.bat`.
2. Run `scripts/run-api.ps1` in one terminal.
3. Run `scripts/run-web.ps1` in another terminal.
4. Open http://localhost:4200.
5. Use **Admin** or **Vendor portal** in the navigation to open the relevant workspace.

The API creates a local SQLite database at `src/backend/Dealora.Api/dealora.db` and seeds sample agents, vendors, categories and offers. SQLite is file-based; no database server or account is required.

Set `globalThis.DEALORA_API_URL = "http://localhost:5000";` in `src/web/dealora-customer/src/assets/config.js` to connect the web app to the local API. Keep it empty for the read-only static customer preview.

## Demo workflows

- Admin: create agents, onboard vendors, assign agents, create offers and approve/reject vendor-submitted offers.
- Vendor: submit offers and track review status. Vendor access is scoped by the `vendor_id` JWT claim.
- Customer: browse active published offers and categories.

The portal asks for a bearer token from a configured identity provider. The repository does not contain shared demo passwords, public admin registration or a token-signing secret. Configure a trusted JWT issuer/audience and provision Admin/Vendor roles out-of-band before using protected operations.

## Structure

- `src/backend/Dealora.Api` — ASP.NET Core .NET 10 API and EF Core.
- `src/web/dealora-customer` — Angular customer, admin and vendor workspaces.
- `docs` — demo, setup, architecture, security and deployment notes.
- `scripts` — Windows setup and run helpers.
- `.github/workflows` — build, release, Netlify and GitHub Pages automation.

## Scope

This is a demo foundation, not a production commerce platform. Checkout, payments, customer identity, vouchers, QR redemption, commissions and settlement are future work. SQLite uses `EnsureCreated` for a fresh demo database; choose a provider and create a tested migration baseline before production.

See [Demo guide](docs/demo.md), [Architecture](docs/architecture/overview.md) and [Access control](docs/security/access-control.md).
