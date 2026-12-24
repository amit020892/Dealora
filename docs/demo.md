# Dealora demo

## Separate applications

Dealora has three independently built Angular applications that share one API:

- Customer marketplace: `http://localhost:4200`
- Admin portal: `http://localhost:4300`
- Vendor portal: `http://localhost:4400`
- Shared API: `http://localhost:5000`

Production hosting should use separate domains such as `www.dealora.com`, `admin.dealora.com`, `partner.dealora.com` and `api.dealora.com`. These are proposed URLs, not deployed endpoints.

## Local Windows setup

Requirements: .NET 10 SDK and Node.js 22+. Run `scripts/setup.ps1` or `scripts/setup.bat`. The scripts install missing prerequisites using `winget`, restore .NET packages and install npm dependencies. If winget is unavailable, install/update Microsoft App Installer and rerun setup.

Start the API, then start each application in a separate terminal:

1. `scripts/run-api.ps1`
2. `scripts/run-web.ps1`
3. `scripts/run-admin.ps1`
4. `scripts/run-partner.ps1`

Matching `.bat` launchers are available. The API creates the SQLite database `src/backend/Dealora.Api/dealora.db` and seeds demo records. No database server is required. If an earlier demo database has an outdated schema, stop the API and delete that local database file to recreate it.

## Admin workflow

Admin is a standalone Angular application, not a route inside the customer marketplace. Sign in using an Admin bearer token. Admin can:
- Create and list agents.
- Onboard vendors and assign field agents.
- Update vendor status (Pending, Approved, Suspended).
- Create offers for Dealora or a selected vendor.
- Review and approve/reject vendor-submitted offers.

## Vendor workflow

The Vendor portal is also a separate Angular application. Vendors can only register from an admin-issued invitation. Registration is validated asynchronously, then emailed to an administrator for manual approval. The vendor sees an awaiting-approval confirmation immediately after submission. Once approved, the vendor receives an email, can sign in with the password created during registration, and can submit offers. The API issues a short-lived Vendor JWT and scopes every request to its `vendor_id` claim. New offers are marked `PendingApproval` and are not visible to customers until an administrator approves them. See [Vendor onboarding](vendor-onboarding.md) for validation rules and SMTP configuration.

## Customer workflow

The public marketplace displays categories and active published offers. Its hero section includes a three-slide carousel that advances automatically every five seconds, with previous/next controls. The GitHub Pages preview is the customer application only; no admin or vendor UI is bundled into its navigation.

## API and authentication configuration

Local launchers set the API base URL to `http://localhost:5000`. For production hosting, set the `DEALORA_API_URL` environment variable for each static site build and configure the API CORS allow-list for all three exact HTTPS origins. Configure SMTP, admin/partner portal URLs and a dedicated `Authentication:VendorSigningKey` as described in [Vendor onboarding](vendor-onboarding.md). The API's Development-only demo login endpoint is not available in Production. Provision Admin and Vendor identities through a trusted identity provider; do not publish demo passwords or signing secrets.

## Build and deployment

Each application has its own Angular workspace and must be built from its own folder:

- Customer: `cd src/web/dealora-customer && npm install && npm run build`
- Admin: `cd src/web/dealora-admin && npm install && npm run build`
- Vendor: `cd src/web/dealora-partner && npm install && npm run build`

The outputs are `dist/dealora-customer`, `dist/dealora-admin` and `dist/dealora-partner` inside their respective application folders. Use `scripts/build-i18n.ps1 -Sync` or `scripts/build-i18n.bat` to synchronize/validate customer translation keys and build all three applications.

GitHub Actions builds and uploads three separate artifacts. GitHub Pages contains only the customer preview. Netlify deployment remains manual-only; the customer, admin and vendor sites each have their own Netlify configuration.
