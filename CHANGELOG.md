# Dealora release notes

This file is the running, repository-level record of user-visible changes to Dealora.
Entries are added newest first. Each dated entry should describe what changed, who benefits,
and any important limitations. Keep unreleased work separate from shipped changes.

The GitHub Releases page remains the source of truth for tagged, published releases:
https://github.com/amit020892/Dealora/releases

## Unreleased

### Documentation
- Add the 1 January 2027 payment-market reassessment: record current customer and merchant feedback evidence, Groupon redemption/commission patterns, and Stripe Connect's India availability and funds-flow limitations. Keep provider selection blocked pending launch-jurisdiction and legal/funds-flow confirmation; no application behavior changed.

### Documentation
- Add the 31 December market-readiness reassessment with refreshed customer review/app-store metadata, customer and merchant community discussion, seller-platform reviews and current Groupon merchant documentation. Record evidence limitations and confirm the three-portal feature requirement remains outstanding; no application behavior changed.

### Documentation
- Add the 30 December market-readiness reassessment with current customer review, app-store, customer-community, merchant-community, seller-platform and Groupon product evidence; verify PR #26 merge and main CI; reconfirm the customer-identity/order and database migration prerequisites. No application behavior changed.

### Documentation
- Add the 29 December market-readiness reassessment with fresh customer app-store, customer-community, merchant-community and seller-platform evidence; correct the status of merged PR #25 and document the customer-identity/migration prerequisites for the P0 order slice. No application behavior changed.

### Added
- Coordinated offer-lifecycle visibility across the customer, Admin and vendor portals: customers see localized availability and validity dates with unavailable offers blocked from cart/checkout; Admins can search and filter campaigns by review and lifecycle state; vendors can search and track their own campaign states and date windows.


### Documentation
- Add the 28 December market-readiness reassessment with current customer-review, merchant-forum, seller-platform and competitor evidence; reaffirm the P0 durable-order slice and research limitations. Documentation only; no application behavior changed.

### Documentation
- Add the 27 December market-readiness reassessment with fresh merchant-community and marketplace seller-platform evidence, competitor workflow references, and explicit limitations. No application behavior or commerce capability changed.

### Documentation
- Refresh the market-readiness roadmap with the 26 December repository/CI review, fresh external customer and competitor signals, evidence limitations, and the next P0 order-snapshot vertical slice. This is research and planning only; no commerce capability is claimed as implemented.

### Added
- Azure Functions isolated-worker host for scheduled vendor-application validation and approval notifications, reusing the API's Entity Framework Core DbContext and shared processing service.
- API worker-mode switch so local/demo uses the in-process worker while Azure production can delegate scheduled processing to the Function App.
- Integration tests for valid and invalid vendor application processing, one-time approval-link generation and email notification behavior.
- Dedicated Android mobile Build workflow that runs Expo diagnostics and TypeScript checks, generates the native Android project and uploads a debug APK artifact.
- Manual-only Mobile Release workflow using EAS to create signed preview/production Android binaries, with an explicit Expo token/project setup requirement.
- Documentation clarifying that Netlify deploys the web storefront only; native Android/iOS distribution uses app build and store tooling.
- Android-first Dealora customer mobile app foundation using React Native, Expo SDK 58 and TypeScript, with iOS bundle configuration for future cross-platform delivery.
- Initial mobile discovery screen, EAS APK/AAB build profiles, Windows run scripts, mobile architecture documentation and independent mobile CI validation.
- System light/dark appearance support across customer, Admin, and vendor portals, following
  the visitor's operating-system preference.
- Visible keyboard-focus styling and reduced-motion support across the web portals.
- A dedicated backend unit-test project and CI workflow, separate from application build CI.
- Initial automated checks for category slug uniqueness, repeatable catalog seeding, and
  the default vendor-application validation state.

### Security
- Apply default-deny JWT authorization to API endpoints, with explicit anonymous exceptions for public catalog discovery, health checks and credential/invitation entry points.
- Rate-limit vendor login/registration and development demo login; restrict Swagger UI/OpenAPI to Development and document Bearer JWT requirements for protected operations.
- Pin patched System.Security.Cryptography.Pkcs and Microsoft.Bcl.Cryptography 10.0.16 packages, update IdentityModel/JWT dependencies and replace the vulnerable SQLitePCLRaw 2.1.11 native bundle with 3.0.3 after CI dependency auditing.
- Enable NuGet vulnerability auditing for .NET projects and fail restore on NU1901–NU1904 advisories.
- Add API integration coverage for anonymous routes, Admin/vendor authorization, Swagger security metadata and authentication throttling.

### Changed
- Build CI and Unit Tests CI now run independently for pull requests and every push to
  `main`; both must pass before a change is considered merge-ready.
- Test results are retained as workflow artifacts for diagnosis.

### Documentation
- Establish this release-notes file as the maintained changelog for customer, Admin,
  vendor, API, infrastructure, and developer-experience changes.
- Future entries must identify the affected portal or service and link to the relevant
  pull request, release tag, or commit when available.

## Current repository baseline

The following capabilities are already represented in the repository. This section is a
baseline summary, not a claim that a new release was published on this date.

### Customer marketplace
- Separate Angular customer storefront with category and offer discovery.
- Offer detail pages with rich descriptions, highlights, inclusions and exclusions,
  redemption instructions, booking information, validity, restrictions, location,
  cancellation/refund policies, and other offer terms.
- Cart, similar-offer recommendations, and a simulated checkout/voucher confirmation flow.
- Region, language, and display-currency preferences for India, Australia, Japan,
  Vietnam, and Indonesia; indicative currency conversion is presentation-only.

### Admin portal
- Separate Angular Admin application for authorized operations.
- Dashboard summaries, agent creation/listing, vendor onboarding and status management,
  offer creation, and moderation of vendor-submitted offers.
- Admin access is protected; there is no public Admin registration.

### Vendor portal and onboarding
- Separate Angular vendor application.
- Invitation-based vendor registration, automated validation checks, and an explicit
  Admin approval step before a vendor can operate.
- Vendor API access is scoped to the authenticated vendor identity.

### Platform and delivery
- Shared ASP.NET Core .NET 10 API with SQLite as the zero-install demo database and
  SQL Server compatibility as a planned/maintained provider path.
- Independent Angular workspaces and build outputs for customer, Admin, and vendor portals.
- Windows setup, run, and build scripts plus GitHub Actions build/release workflows.
- GitHub Pages customer demo: https://amit020892.github.io/Dealora/
- Netlify deployment is manual-only. CI, pull requests, merges, and releases must not
  trigger a Netlify deployment.

### Known demo limitations
- Checkout and voucher confirmation are simulated; this baseline does not imply live
  payment processing, production order settlement, or real voucher redemption.
- Production hosting, identity-provider configuration, SMTP, signing keys, and deployment
  secrets must be configured separately.
- SQLite demo initialization currently uses EnsureCreated; a provider-specific migration
  baseline must be created and tested before production use.

---

## Changelog maintenance rules

1. Add a concise entry under **Unreleased** for each meaningful merged change.
2. Group changes under **Added**, **Changed**, **Fixed**, **Security**, or **Removed**.
3. When a release is actually published, move the relevant entries into a dated/versioned
   heading (for example, `## [1.2.0] - YYYY-MM-DD`) and link its GitHub Release.
4. Include the release tag, PR, and commit links where available; do not invent them.
5. Record breaking changes, configuration/migration steps, and known limitations.
6. Do not describe an unmerged PR, failed build, or unverified deployment as shipped.
7. Do not publish an empty release merely to create a daily release. Release only a meaningful,
   validated change.

### Documentation
- Add the 2 January 2027 India marketplace payment reassessment: compare official Cashfree Easy Split, Razorpay Route and Zoho Payments Split documentation; record provider eligibility/approval and settlement-state constraints; update payout-ledger and moderation requirements. No provider selected and no application/payment behavior changed.
