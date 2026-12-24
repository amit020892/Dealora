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

From `src/web/dealora-customer` run `npm run build:customer`, `npm run build:admin`, `npm run build:partner` or `npm run build:all`. Each command writes to its own directory under `dist`. GitHub Actions builds and uploads all three artifacts. Use `netlify.toml`, `netlify.admin.toml` and `netlify.partner.toml` to configure three independent Netlify sites.

## Demo limitations

Checkout, payments, customer authentication, vouchers, QR redemption, commissions, settlements and production identity/hosting are not implemented yet. Sample business data and offer imagery are illustrative.


## Customer shopping journey (demo)

The customer marketplace includes a complete front-end demonstration flow:

1. Browse offers across Food & Dining, Beauty & Wellness, Shopping, Experiences, Travel & Stays, Fitness, Home & Living, and Learning.
2. Open an offer detail page to review highlights, inclusions/exclusions, voucher validity, redemption/claim instructions, booking guidance, location, limits, cancellation/refund notes and fine print.
3. Add offers from offer cards, detail pages, or the similar-offers carousel. Review quantities, remove items and see cart totals/savings.
4. Enter customer contact details and choose a demo payment method.
5. Complete the simulated payment and view an order confirmation with demo voucher claim codes.

The cart is stored in browser local storage for this demo. Checkout and payment are simulated in the customer UI: no order is persisted by the API, no payment gateway is connected, no real charge is made, and the demo claim codes are not redeemable merchant vouchers. Do not enter real card or bank details. Production checkout requires customer authentication, server-side order/price validation, inventory reservation, payment-provider integration, verified payment webhooks, durable order/voucher records, refunds and merchant redemption validation.

The API startup seed adds four extra sample categories and offers idempotently for local/demo databases. Existing categories and offers are retained.
