# Dealora demo

## Public customer preview

The customer marketplace runs as a static site with built-in sample data. It does not require a live API or database.

After the GitHub Pages workflow is merged and Pages is enabled, visit:

`https://amit020892.github.io/Dealora/`

Enable **Settings → Pages → Build and deployment → GitHub Actions**, then merge the demo change into `main` or run **Deploy demo site** manually. The workflow publishes a static customer catalogue without Netlify credentials or backend hosting.

## Local full demo

Requirements: .NET 10 SDK and Node.js 22+.

1. Run `scripts/setup.ps1` or `scripts/setup.bat`.
2. Start the API with `scripts/run-api.ps1`.
3. Start Angular with `scripts/run-web.ps1`.
4. Open `http://localhost:4200`.
5. Open **Admin** or **Vendor portal** from the top navigation.

SQLite creates `src/backend/Dealora.Api/dealora.db` automatically and seeds a starter agent, vendor, categories and sample offers. The demo uses EF Core `EnsureCreated`; if you already ran an earlier schema version, stop the API and delete `src/backend/Dealora.Api/dealora.db` before restarting. This deletes only local demo data.

The `scripts/run-web.ps1` / `.bat` helpers automatically configure `http://localhost:5000` as the API URL. If you start Angular manually, set `globalThis.DEALORA_API_URL = "http://localhost:5000";` in `src/web/dealora-customer/src/assets/config.js`. The API CORS allow-list defaults to localhost:4200.

## Admin workflow

The admin workspace uses a bearer token from a trusted JWT identity provider with the `Admin` role. It supports:
- Create and list agents.
- Create vendors and assign an agent.
- Update vendor status (Pending, Approved, Suspended).
- Create offers linked to a category and optional vendor.
- Approve or reject offers submitted by vendors.

## Vendor workflow

The vendor workspace uses a bearer token with the `Vendor` role and a `vendor_id` claim containing the vendor record ID. Approved vendors can submit offers; submissions enter `PendingApproval` and are not visible to customers until an admin approves them.

## Authentication note

No shared demo credentials or production token-signing key are committed to the repository. Provision identities and role claims through a trusted identity provider, then paste the resulting access token into the relevant workspace. Configure `Authentication__Authority`, `Authentication__Audience` and `Cors__AllowedOrigins__0` for the API. Admin APIs require the Admin role; partner APIs require the Vendor role and enforce vendor ownership. Tokens are kept in page memory and are cleared on refresh.

## Important limitations

The GitHub Pages preview is the static customer catalogue only. Admin and vendor workspaces require a live API and configured authentication, so use them locally until the API and identity provider are deployed. Sample businesses, prices and imagery are illustrative, not live commercial offers.
