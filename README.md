# Dealora

**Discover Deals. Unlock Experiences.**

Dealora is a multi-vendor offers marketplace with three separately hosted web applications backed by one shared API.

## Applications and URLs

| Application | Purpose | Production URL pattern |
|---|---|---|
| Customer marketplace | Browse categories and discover offers | `www.dealora.com` |
| Admin portal | Create agents and vendors, manage vendor status, create offers and moderate submissions | `admin.dealora.com` |
| Vendor portal | Submit offers and track approval status for the signed-in vendor | `partner.dealora.com` |
| Shared API | Data, authentication and role-protected business operations | `api.dealora.com` |

These are proposed domain patterns. The repository does not claim that these domains are deployed. The applications are separate Angular build targets and can be deployed to independent hosting sites/domains.

## Local development (Windows)

Requirements: .NET 10 SDK and Node.js 22+. Run `scripts/setup.ps1` or `scripts/setup.bat`; they install missing prerequisites through Windows Package Manager (`winget`), then restore .NET and npm packages. If winget is unavailable, install/update App Installer and rerun setup. An internet connection is required.

Open separate terminals:

1. `scripts/run-api.ps1` — shared API at `http://localhost:5000`.
2. `scripts/run-web.ps1` — customer marketplace at `http://localhost:4200`.
3. `scripts/run-admin.ps1` — admin portal at `http://localhost:4300`.
4. `scripts/run-partner.ps1` — vendor portal at `http://localhost:4400`.

Each command has a matching `.bat` launcher. The API uses a local SQLite database at `src/backend/Dealora.Api/dealora.db`; no SQL Server or PostgreSQL installation is needed.

## Admin and vendor capabilities

- Admin: create and list field agents; onboard vendors; assign agents; update vendor status; create offers for Dealora or a selected vendor; approve/reject vendor-submitted offers.
- Vendor: submit offers and view moderation status. API access is scoped to the `vendor_id` JWT claim.
- Customer: browse active, published offers and categories.

The Admin application is a separate build and URL. The customer marketplace does not link to or expose the Admin workspace. The Vendor application is also independently built and hosted.

## Authentication and security

Admin operations require a bearer token from the configured trusted identity provider with the `Admin` role. Vendors are invited by an Admin, register with a 12+ character password, pass automated checks, and then wait for an Admin approval link. Approved vendor accounts receive a short-lived Vendor JWT with a `vendor_id` claim. No public admin registration or production signing secret is shipped. Configure SMTP, `Authentication__VendorSigningKey`, portal URLs and CORS for production. Local demo vendor sign-in is enabled only when the API runs in Development. Tokens are held in page memory and cleared on refresh.

## Build artifacts

From `src/web/dealora-customer`:

- `npm run build:customer` → `dist/dealora-customer`
- `npm run build:admin` → `dist/dealora-admin`
- `npm run build:partner` → `dist/dealora-partner`
- `npm run build:all` → builds all three applications

GitHub Actions builds all three independent artifacts. Netlify deployment is manual-only: builds, pull requests and merges never deploy to Netlify. Netlify configuration files are provided: `netlify.toml` (customer), `netlify.admin.toml` and `netlify.partner.toml`. Create a separate hosting site for each portal, set `DEALORA_API_URL` to the deployed HTTPS API base URL, and use the matching config file when linking/deploying each site.

## Scope

This is a demo foundation, not a production commerce platform. The customer UI includes a simulated cart, checkout, payment confirmation and demo voucher claim codes. Real payment processing, durable orders/vouchers, customer identity, QR redemption, commissions, settlements and production hosting remain future work. SQLite uses `EnsureCreated` for the demo; create and test a provider-specific migration baseline before production.

See [Demo guide](docs/demo.md), [Vendor onboarding](docs/vendor-onboarding.md), [Offer content standard](docs/offer-content-standard.md), [Architecture](docs/architecture/overview.md), [Access control](docs/security/access-control.md) and [Deployment](docs/deployment/pipelines.md).
