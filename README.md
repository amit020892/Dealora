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

These are proposed domain patterns. The repository does not claim that these domains are deployed. Each portal is a separate Angular workspace in its own folder (`src/web/dealora-customer`, `src/web/dealora-admin`, `src/web/dealora-partner`) with its own `package.json`, `angular.json`, TypeScript config, source tree, dependencies and build output. They share only the backend API.

## Local development (Windows)

Requirements: .NET 10 SDK and Node.js 22+. Run `scripts/setup.ps1` or `scripts/setup.bat`; they install missing prerequisites through Windows Package Manager (`winget`), then restore .NET and npm packages. If winget is unavailable, install/update App Installer and rerun setup. An internet connection is required.

Open separate terminals:

1. `scripts/run-api.ps1` — shared API at `http://localhost:5000`.
2. `scripts/run-web.ps1` — customer marketplace at `http://localhost:4200`.
3. `scripts/run-admin.ps1` — admin portal at `http://localhost:4300`.
4. `scripts/run-partner.ps1` — vendor portal at `http://localhost:4400`.
5. `scripts/run-mobile.ps1` — Expo mobile development server.

Each command has a matching `.bat` launcher. Each portal is maintained and installed independently in its own folder. The mobile app has its own npm dependencies and setup. The API uses a local SQLite database at `src/backend/Dealora.Api/dealora.db`; no SQL Server or PostgreSQL installation is needed.

## Mobile application

The customer mobile app is located at `src/mobile/dealora-app` and uses React Native, Expo and TypeScript. Android is the first target; the same codebase is configured for iOS later. See [Mobile architecture](docs/mobile/architecture.md) and [Mobile release workflows](docs/mobile/release-workflows.md). Run it on Windows with `scripts/run-mobile.ps1` or `scripts/run-mobile.bat`. Native projects are generated with Expo Prebuild. Mobile Build CI creates an Android debug APK artifact; the manual-only Mobile Release workflow uses EAS for signed preview/production binaries. EAS project setup and the `EXPO_TOKEN` secret are required for release builds.

## Admin and vendor capabilities

- Admin: create and list field agents; onboard vendors; assign agents; update vendor status; create offers for Dealora or a selected vendor; approve/reject vendor-submitted offers.
- Vendor: submit offers and view moderation status. API access is scoped to the `vendor_id` JWT claim.
- Customer: browse active, published offers and categories.

The Admin application is a separate build and URL. The customer marketplace does not link to or expose the Admin workspace. The Vendor application is also independently built and hosted.

## Authentication and security

Admin operations require a bearer token from the configured trusted identity provider with the `Admin` role. Vendors are invited by an Admin, register with a 12+ character password, pass automated checks, and then wait for an Admin approval link. Approved vendor accounts receive a short-lived Vendor JWT with a `vendor_id` claim. No public admin registration or production signing secret is shipped. Configure SMTP, `Authentication__VendorSigningKey`, portal URLs and CORS for production. Local demo vendor sign-in is enabled only when the API runs in Development. Tokens are held in page memory and cleared on refresh.

## Build artifacts

Build each application from its own folder:

- `cd src/web/dealora-customer && npm install && npm run build` → `dist/dealora-customer`
- `cd src/web/dealora-admin && npm install && npm run build` → `dist/dealora-admin`
- `cd src/web/dealora-partner && npm install && npm run build` → `dist/dealora-partner`

`scripts/build-i18n.ps1 -Sync` (or `scripts/build-i18n.bat`) validates/synchronizes customer translations and builds all three independent workspaces. GitHub Actions builds the API and three independent web artifacts. The dedicated Mobile Build workflow validates Expo/TypeScript and compiles an Android debug APK. The Mobile Release workflow is manual-only and creates signed EAS artifacts; Netlify remains manual-only for web portals. Netlify deployment is manual-only: builds, pull requests and merges never deploy to Netlify. Netlify configuration files are provided: `netlify.toml` (customer), `netlify.admin.toml` and `netlify.partner.toml`. Create a separate hosting site for each portal, set `DEALORA_API_URL` to the deployed HTTPS API base URL, and use the matching config file when linking/deploying each site.

## Scope

This is a demo foundation, not a production commerce platform. The customer UI includes a simulated cart, checkout, payment confirmation and demo voucher claim codes. Real payment processing, durable orders/vouchers, customer identity, QR redemption, commissions, settlements and production hosting remain future work. SQLite uses `EnsureCreated` for the demo; create and test a provider-specific migration baseline before production.

See [Demo guide](docs/demo.md), [Vendor onboarding](docs/vendor-onboarding.md), [Offer content standard](docs/offer-content-standard.md), [Architecture](docs/architecture/overview.md), [Access control](docs/security/access-control.md) and [Deployment](docs/deployment/pipelines.md).


## Regions, languages and currencies

The customer storefront supports these initial market profiles:

| Region | Default language | Locale | Currency |
|---|---|---|---|
| India | English (Hindi selectable) | en-IN / hi-IN | INR |
| Australia | English | en-AU | AUD |
| Japan | Japanese | ja-JP | JPY |
| Vietnam | Vietnamese | vi-VN | VND |
| Indonesia | Indonesian | id-ID | IDR |

Customers can independently change region, language and display currency from the storefront header. Region selection applies that market's default language and currency. The selected preferences are retained in browser local storage. Customer-facing offer prices, detail pages, cart totals, savings and demo checkout amounts are converted from the marketplace's INR base price and formatted with the selected locale using the browser Intl.NumberFormat API.

Daily exchange rates are loaded from [ExchangeRate-API Open Access](https://www.exchangerate-api.com), cached in the browser for 24 hours and shown with the provider's update timestamp and attribution. This feed is indicative and daily-updated, not a guaranteed transaction or settlement rate. If a currency rate is unavailable, the storefront displays the source INR amount rather than inventing a conversion. The demo checkout remains simulated; production orders must use server-calculated locked exchange rates and settlement rules.

Runtime translation JSON resources are in src/web/dealora-customer/src/assets/i18n (en, hi, ja, vi, id). The current translated UI covers primary navigation, category labels, offer discovery actions, cart, checkout and order confirmation. Vendor-authored offer descriptions and legal terms remain in the language supplied by the vendor.

### Build and validate translations (Windows)

- scripts/build-i18n.ps1 -Sync — synchronize missing translation keys from English, validate all locale files, then build customer, admin and vendor Angular portals.
- scripts/build-i18n.bat — same workflow from Command Prompt.
- node scripts/i18n/build.mjs — validate translation key parity and build without modifying translation files.

When a new UI key is introduced, add it to en.json and translate it in hi.json, ja.json, vi.json and id.json. Run the PowerShell or BAT script before submitting changes.
