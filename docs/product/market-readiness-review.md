# Dealora market-readiness review

**Review date:** 29 December 2026  
**Repository reviewed:** [amit020892/Dealora](https://github.com/amit020892/Dealora)  
**Scope:** Customer storefront, Admin portal, vendor portal, API, commerce lifecycle, delivery and operational readiness.

> This is a product and technical readiness assessment based on the repository and publicly available user feedback. It is not a certification, legal opinion, penetration test, payment-provider approval, or evidence of interviews with Dealora customers. Public reviews and forum posts are anecdotal and may not represent the wider customer base.

## Executive assessment

Dealora has a useful demo foundation: three separate Angular portals, a shared ASP.NET Core .NET 10 API, vendor invitation and approval, offer moderation, rich offer content, regional display preferences, and a simulated customer purchase journey.

**It is not yet market-ready for real transactions.** The repository's own README says that checkout, payment confirmation and voucher claim codes are simulated. Durable orders/vouchers, payment processing, refunds, QR redemption, commissions and settlements, customer identity, and production operations are still future work. The customer checkout UI also explicitly labels its payment methods as demo-only.

The recommended strategy is to launch in one controlled market first (Patna/Bihar or another explicitly chosen pilot geography), with a small verified vendor cohort and a narrow set of service categories. Do not open multiple countries/currencies as real commerce markets until payment, tax, settlement, support and legal operations are implemented for each market.

## 1. Feedback research by track

The following themes were identified in public sources reviewed on 25 December 2026. They are qualitative observations, not Dealora user research.

### Track A — Customer review platforms

**Signals**
- Customers value strong savings, broad choice, and a quick purchase experience.
- Negative reviews repeatedly mention unclear or misleading offer descriptions, difficulty reaching support, and refunds that are delayed, denied, or converted to store credit.
- Some customers report that the advertised terms and the merchant's actual requirements do not match.

**Dealora response**
- Show the final payable price, exclusions, validity, blackout dates, booking requirements, location, merchant identity, and refund/cancellation policy before the purchase action.
- Require vendors to attest to offer accuracy; Admin review must check completeness and suspicious claims.
- Add a support entry point to every order and a documented dispute escalation path.
- Store a versioned snapshot of offer terms with each order so later edits cannot rewrite what a buyer agreed to.

Sources: [Groupon Trustpilot review summary](https://www.trustpilot.com/review/www.groupon.com), [ConsumerAffairs Groupon reviews](https://www.consumeraffairs.com/online/groupon.html).

### Track B — Mobile app-store reviews

**Signals**
- Reviewers report checkout/payment attempts that remain pending or fail, duplicate charges, voucher pages that fail to load, and region/country settings that are hard to correct.
- Positive feedback highlights easy discovery, useful local deals and convenience.

**Dealora response**
- Use server-created payment intents/orders and idempotency keys; never trust a browser-only success screen.
- Confirm payment only from a verified provider webhook, with reconciliation for delayed/duplicate callbacks.
- Keep voucher access available from the account/order page and provide a printable/downloadable fallback.
- Make region, language and currency controls predictable, and clearly distinguish display conversion from the currency actually charged.
- Add mobile browser testing for low-bandwidth connections, refreshes, back navigation and interrupted payment flows.

Sources: [Google Play Groupon listing and reviews](https://play.google.com/store/apps/details?id=com.groupon), [Google Play Groupon India listing](https://play.google.com/store/apps/details?gl=in&id=com.groupon).

### Track C — Customer community discussions

**Signals**
- Customers describe merchants not answering booking requests, unavailable booking slots, vouchers incorrectly marked redeemed, and difficulty getting refunds after a merchant fails to provide the service.
- Customers need clear evidence and status updates when a purchase is disputed.

**Dealora response**
- Add merchant response-time expectations and booking confirmation before purchase for capacity-limited experiences.
- Use a one-time voucher state machine: Issued → Reserved (optional) → Redeemed, with explicit Cancelled/Refunded/Expired states and immutable redemption events.
- Make redemption atomic and auditable; the same voucher must never be successfully redeemed twice.
- Provide order-linked support tickets, evidence uploads, status history, response deadlines and human escalation.
- Define fair rules for merchant cancellation, merchant non-response, customer cancellation and expiry before taking real payments.

Sources: [Reddit: unresponsive merchant and refund discussion](https://www.reddit.com/r/groupon/comments/1q034jd), [Reddit: booking and expiry support discussion](https://www.reddit.com/r/groupon/comments/1yrbl6c), [Reddit: booking availability and cancellation discussion](https://www.reddit.com/r/groupon/comments/1up8404).

### Track D — Merchant community discussions

**Signals**
- Merchants report confusion about the voucher redemption procedure, missing redemption confirmation, delayed or unclear payouts, and difficulty reaching merchant support.
- An unredeemed or incorrectly redeemed voucher can create a direct payment dispute between the marketplace and a merchant.

**Dealora response**
- Provide a fast mobile-friendly merchant redemption screen with code/QR scan, clear customer/offer/validity details, confirmation and receipt.
- Show each voucher's redemption state and who/when performed the action.
- Give vendors an earnings ledger: gross sales, marketplace commission, taxes/adjustments, refunds, reserves, payout eligibility, payout status and payout references.
- Publish payout frequency, minimum thresholds, dispute reserves, commission rules and settlement timelines before vendors accept a campaign.
- Provide vendor support and a way to dispute a redemption or payout record.

Sources: [Reddit merchant voucher redemption/payment discussion](https://www.reddit.com/r/groupon/comments/1l139rk), [Reddit merchant payout discussion](https://www.reddit.com/r/groupon/comments/1va4b3v).

### Track E — Marketplace seller-platform reviews

**Signals**
- Sellers appreciate centralized seller management, flexible commissions, clear dashboards, split-payment/payout visibility, manageable onboarding and responsive support.
- Feature breadth is useful only when setup and daily operations remain understandable.

**Dealora response**
- Build a vendor onboarding checklist and a clear application status timeline.
- Add subscription plans with explicit limits and entitlements, not just a plan selector.
- Show offer performance, orders, redemptions, customer feedback, commission and payout summaries in one dashboard.
- Keep vendor tasks actionable: missing documents, offer corrections, inventory/capacity, bookings, pending payouts and support tickets.

Sources: [Shopify App Store Webkul MultiVendor reviews](https://apps.shopify.com/multi-vendor-marketplace/reviews), [Webkul MultiVendor Marketplace product reviews](https://apps.shopify.com/multi-vendor-marketplace).

## 2. Repository findings

### What is already present
- Separate customer, Admin and vendor Angular workspaces.
- ASP.NET Core .NET 10 API with SQLite demo configuration and SQL Server provider support.
- Admin-protected agent/vendor/offer operations.
- Invitation-led vendor registration, automated checks and Admin approval.
- Vendor-scoped API policy using the vendor identity claim.
- Offer moderation and a rich offer-details model.
- Customer category/offer discovery, offer detail page, cart and a simulated checkout/confirmation journey.
- Region/language/currency display preferences and translation resources.
- CI builds the API and all three Angular portals independently.

### Blocking gaps confirmed by repository documentation/code
1. **No real commerce lifecycle:** the README and customer checkout describe payment as simulated. The repository does not yet provide a durable customer order, payment intent/provider integration, verified webhook processing, refunds, or order reconciliation.
2. **No durable voucher lifecycle:** demo claim codes are not a secure, one-time, auditable redemption system. A production voucher ledger and merchant redemption flow are required.
3. **No complete customer account area:** customer identity, order history, voucher wallet, profile/consent and order-linked support are not yet a complete production journey.
4. **No settlement/commission operations:** merchant earnings, marketplace commission, refunds/adjustments and payout reconciliation are not implemented as a ledger-backed workflow.
5. **Subscription entitlements need implementation:** plans must enforce feature/usage limits server-side and expose usage, billing state, renewal, cancellation and upgrade/downgrade behavior.
6. **Production database lifecycle needs work:** SQLite startup uses EnsureCreated plus custom schema alterations. The README itself says a provider-specific migration baseline is required before production.
7. **Operational security hardening remains:** review production authentication configuration, rate limiting, request validation, secret rotation, audit logs, security headers, CORS, Swagger exposure, error handling, dependency scanning and backup/restore. Swagger is currently enabled in the API startup path and should be restricted appropriately in production.
8. **Automated test coverage is not visible in the repository tree:** add unit, API integration, authorization/tenant-scope, migration, browser end-to-end and accessibility tests. A successful build alone is not a release-quality test.
9. **Trust and legal operations are incomplete:** merchant verification evidence, verified-purchase reviews, moderation/reporting, privacy/consent, terms, refund policy, tax invoices and jurisdiction-specific compliance need formal implementation and review.
10. **Production reliability and observability are missing from the demonstrated baseline:** add structured logs, correlation IDs, metrics, tracing, uptime checks, alerting, error reporting, backup drills and incident procedures.

## 3. Prioritized market-readiness roadmap

### P0 — Required before accepting real money
- [ ] Select the first launch country, currency, geography and legal operating entity.
- [ ] Customer identity, secure sessions, account recovery and order history.
- [ ] Durable order and order-line model with immutable price/offer-terms snapshots.
- [ ] Payment-provider integration for the launch market; server-side payment intent creation, signed webhook verification, idempotency, retries and reconciliation.
- [ ] Refund and cancellation state machine tied to payment-provider operations.
- [ ] Secure voucher generation, delivery, one-time redemption, QR/code validation, revocation and audit trail.
- [ ] Merchant redemption portal and a vendor support workflow.
- [ ] Commission, merchant balance and payout ledger; payout reconciliation and statements.
- [ ] Production database migrations, backups, restore testing and data-retention policy.
- [ ] Production authentication, authorization, rate limiting, security review and secret management.
- [ ] Published terms, privacy notice, refund/cancellation rules, vendor agreement and customer support contact/escalation.

### P1 — Required for a trustworthy public launch
- [ ] Merchant verification workflow with business identity, contact, address and payout-account checks appropriate to the launch jurisdiction.
- [ ] Verified-purchase reviews, merchant responses, review moderation and abuse reporting.
- [ ] Booking availability/capacity controls and merchant response SLAs.
- [ ] Customer support tickets, evidence attachments, dispute timelines and escalation.
- [ ] Vendor dashboard: sales, redemptions, conversion, commission, payout and offer status.
- [ ] Admin operations: risk flags, audit history, refunds, disputes, vendor suspension, offer takedown and support queues.
- [ ] Server-enforced subscription plans, entitlements, quotas and billing lifecycle.
- [ ] Accessibility, SEO metadata, structured data, image optimization, mobile performance and browser compatibility.
- [ ] Email templates and delivery monitoring for invitation, approval, purchase, voucher, refund and payout events.

### P2 — Growth and optimization
- [ ] Personalized discovery and saved/favourite offers.
- [ ] Search filters for distance, availability, price, rating and redemption type.
- [ ] Referral and campaign attribution with fraud controls.
- [ ] Gift vouchers and family/group purchase handling.
- [ ] Loyalty/rewards only after unit economics are validated.
- [ ] Multi-city and multi-country expansion with market-specific payment, tax, support and legal rules.
- [ ] Native mobile apps after the responsive web commerce lifecycle is reliable.

## 4. Release gates

A production release must not be approved solely because Angular and .NET compile.

| Gate | Minimum evidence |
|---|---|
| Build | API and all portals build in Release mode. |
| Automated tests | Unit + integration + end-to-end tests pass. |
| Commerce | Payment success, failure, timeout, duplicate webhook, refund and reconciliation tests pass in provider sandbox. |
| Voucher | Valid redemption, duplicate redemption, revoked voucher, expired voucher and concurrent redemption tests pass. |
| Security | Role/vendor isolation, input validation, rate limiting, secret scan, dependency scan and production configuration review pass. |
| Data | Migration from the previous release and backup/restore rehearsal pass. |
| UX/accessibility | Mobile and desktop journeys tested; keyboard and screen-reader basics checked. |
| Operations | Logs, alerts, support runbook, incident owner and rollback plan exist. |
| Legal/finance | Launch-market terms, privacy, tax and merchant settlement rules reviewed by qualified local professionals. |

## 5. How Dealora should collect its own feedback

Competitor feedback is useful for hypotheses, but it cannot replace feedback from Dealora customers and merchants. Before public launch, run a moderated pilot with real, consenting participants.

### Pilot tracks
- **Customers:** 8–12 people across mobile and desktop; test discovery, understanding terms, checkout, voucher access, booking and support.
- **Vendors:** 5–8 local businesses; test invitation, onboarding, offer creation, correction requests, redemption and earnings clarity.
- **Admin/operations:** 2–3 operators; test approval, moderation, suspension, refund/dispute handling and audit history.
- **Accessibility/usability:** include keyboard-only use, zoom, contrast, screen-reader basics and slower mobile connections.
- **Post-transaction:** collect short feedback after purchase, redemption, cancellation/refund and support closure.

### Questions to measure
- Could the customer understand exactly what was included and excluded before buying?
- Did the merchant respond and confirm the booking?
- Could the customer find and redeem the voucher without help?
- Was the refund/cancellation outcome understandable and timely?
- Could the vendor explain gross sales, commission, adjustments and payout amount?
- Which step caused hesitation, abandonment or a support request?

Track funnel metrics: offer view → add to cart → checkout started → payment confirmed → voucher issued → redeemed; separately track refund rate, failed payment rate, duplicate payment incidents, merchant response time, redemption failure rate, support first-response time, vendor activation and payout disputes.

Do not publish invented testimonials, ratings, user counts or conversion statistics. Obtain explicit consent before using pilot feedback publicly.

## 6. Recommended launch approach

1. Keep the existing public site as a demo until the P0 gates are complete.
2. Choose one launch geography and a small number of categories, with verified vendors and real redemption capacity.
3. Run a closed pilot; resolve the highest-severity customer and vendor problems before expanding.
4. Launch publicly only after payment, voucher, refund, settlement, legal and operational gates have evidence.
5. Expand geography and subscription complexity only after the pilot's unit economics and service quality are sustainable.

## Research limitations

- Public review/forum sources reflect self-selected posters and may contain inaccurate or one-sided accounts.
- Competitor product ratings are not directly comparable to Dealora's intended market or launch geography.
- No Dealora customer, vendor or admin interviews were conducted as part of this repository review.
- Legal, tax, payment-provider and security sign-off must be completed for the actual operating jurisdiction before launch.

## 6. Daily reassessment — 26 December 2026

### Repository and delivery evidence

- `main` is at [09486de](https://github.com/amit020892/Dealora/commit/09486de7f08bccb7ba738bf07c43dc7b472bb572) (25 December 2026), following the shared vendor-onboarding processor/Azure Functions host change.
- No open pull requests were found. The latest main-branch Build and Unit Tests runs both completed successfully on 25 December 2026: [Build](https://github.com/amit020892/Dealora/actions/runs/51807064419) and [Unit Tests](https://github.com/amit020892/Dealora/actions/runs/51807064510).
- No GitHub Releases are published yet. The main branch is not protected and reports no required status checks; this is a governance gap because merge safety currently depends on process rather than branch enforcement.
- Three distinct Angular workspaces remain present: customer, `src/web/dealora-admin`, and `src/web/dealora-partner`; the .NET API, API tests, and Functions host are separate projects. The backend model/context inspected still contains catalog, vendor and onboarding records but no durable customer/order/payment/voucher entities.

### Fresh public feedback and product research

These are external observations, not Dealora pilot feedback or interviews. Reviews are self-selected and anecdotal; product documentation describes vendor capabilities rather than proving outcomes for Dealora.

| Track | Fresh public signal (reviewed 26 Dec 2026) | Product requirement for Dealora |
|---|---|---|
| Customer review platform | [Trustpilot Groupon review summary](https://www.trustpilot.com/review/www.groupon.com) highlights savings and easy purchase/code activation, alongside difficulty reaching support, expired-voucher resolution, misleading descriptions and refunds. | Preserve clear savings and fast discovery, but show complete exclusions/validity/merchant terms and accessible human escalation for order disputes. |
| Customer app store | [Google Play Groupon reviews](https://play.google.com/store/apps/details?id=com.groupon) include reports of country-setting friction, payment processing loops, multiple charges and voucher screen crashes; other reviewers praise convenience and broad selection. | Persist payment attempts idempotently, expose pending/failed states accurately, make region controls predictable, and make order/voucher details robust on mobile and low bandwidth. |
| Customer community | [Reddit discussion, 22–24 Dec 2026](https://www.reddit.com/r/groupon/comments/1yrbl6c/why_is-groupon-so-bad-now-unresponsive-merchant/) describes repeated unanswered booking calls and an unresolved expired-voucher refund request. | Booking request tracking, merchant response deadlines, contact attempt history and an escalation path before expiry. |
| Merchant community | This run did not establish a new independent merchant-forum sample with sufficient evidence. | Do not claim fresh merchant sentiment. Validate redemption, payout statement clarity and support response with consenting pilot vendors. |
| Seller-platform reviews / competitor documentation | [Groupon Merchant Center](https://partner.groupon.com/merchant/merchant-center/) documents self-service campaign editing, voucher caps/capacity, booking, invoicing, redemption and customer feedback in one merchant workspace. [Groupon merchant onboarding](https://partner.groupon.com/merchant) describes verification before launch and transaction-linked sales/redemption/payout detail. | Vendor workflow should join campaign setup, capacity, verification, redemption, feedback and payout evidence; expose actionable status and clear reasons for every review/hold. |

Additional competitor references: [Groupon voucher redemption guide](https://partner.groupon.com/merchant/blog/how-to-redeem-groupon-vouchers/) explains code/barcode validation and warns that refunded or pending purchases must not be treated as valid. The [Groupon FAQ](https://partner.groupon.com/merchant/frequently-asked-questions/) describes mobile scanning and manual code redemption. These are product-pattern references, not a recommendation to copy proprietary UI or policy.

### Updated priority and next vertical slice

**P0 remains unchanged and is still the launch blocker.** The most valuable next slice is a customer order aggregate with immutable order-line snapshots, not another portal dashboard. It should span API, persistence, migration, tests and customer order retrieval:

1. Persist a customer-owned order and line items with offer ID as a reference plus immutable title, merchant, quantity, unit price, currency, discount, final amount and serialized terms/details snapshot captured server-side at order creation.
2. Calculate totals only on the server from current published offers; reject stale/unpublished/expired offers and invalid quantities. The browser must never submit an authoritative payable total.
3. Give every order a unique public-safe reference and explicit `PendingPayment`/`PaymentRequired` state, but do not connect a provider or issue vouchers in this slice. Keep checkout explicitly simulated.
4. Add migration-backed SQLite and SQL Server-compatible schema, customer ownership authorization tests, tamper tests for client-submitted price, offer-edit-after-order snapshot tests, and duplicate create/idempotency behavior before connecting payment.
5. Only after this foundation is reviewed should the launch-market payment-provider integration be selected and implemented with signed webhook verification and reconciliation.

This slice is not marked complete: this run was limited to repository/research reassessment and roadmap maintenance; no application code, schema or runtime behavior was changed.

### Governance and pilot follow-up

- Configure `main` branch protection/required Build + Unit Tests checks before relying on automated merge safety. No deployment triggers should be added as part of this change.
- Keep Netlify manual-only; no Netlify workflow was dispatched or modified. No release is warranted for a documentation-only research update.
- Recruit a closed pilot only after order/payment/voucher and support controls are safe: customers, vendors, Admin operators and accessibility participants. Obtain explicit consent, minimize collected data, redact identities from notes, and label feedback with role, task and date. No Dealora pilot feedback is currently claimed.

## 7. Daily reassessment — 27 December 2026

### Repository state and CI

- Latest `main` commit is [7b10906](https://github.com/amit020892/Dealora/commit/7b109060da83498254a352c8a891128acbd9f591), merging the 26 December roadmap refresh.
- PR #23 is merged and closed: [market-readiness evidence refresh](https://github.com/amit020892/Dealora/pull/23).
- Both workflows on the merged commit completed successfully: [Build](https://github.com/amit020892/Dealora/actions/runs/51949778145) and [Unit Tests](https://github.com/amit020892/Dealora/actions/runs/51949778157).
- No open PRs were present in the current repository listing; no GitHub Releases are published.
- Rechecked the three independent Angular application roots (`dealora-customer`, `dealora-admin`, `dealora-partner`), .NET API, API tests, Functions host and workflow tree. The EF model still contains Category, Offer, Agent, Vendor and onboarding entities only; no customer account/order aggregate or order-line snapshot model exists.
- Build and unit-test workflows passed on main. No local runtime/test execution was available through the connected GitHub interface in this run; no claim is made that a new application test was run.

### Current public evidence — reviewed 27 December 2026

These are third-party public observations and competitor product claims, not Dealora interviews or pilot data. Reviews and forum posts are self-selected, anecdotal, and cannot establish prevalence.

| Track | Observed signal and source | Product requirement / inference |
|---|---|---|
| Customer review platforms | [Groupon Trustpilot](https://www.trustpilot.com/review/www.groupon.com) shows positive recent comments about easy checkout and immediate voucher receipt alongside complaints about merchant non-performance and refund outcomes. | Preserve fast purchase and immediate, trustworthy order confirmation; do not show a voucher as valid until payment settlement and issuance are confirmed. Offer a clear order-linked refund/dispute path. |
| Customer app stores | [Groupon Google Play listing](https://play.google.com/store/apps/details?id=com.groupon) remains a useful app-store feedback source; the current review sample was not independently enumerated in this run. | Treat mobile reliability, accessible voucher retrieval and clear payment states as launch requirements; do not present an unverified aggregate sentiment claim. |
| Customer communities | Prior documented customer-community sample remains [booking and expiry support discussion](https://www.reddit.com/r/groupon/comments/1yrbl6c). This run did not identify a stronger new customer-community sample. | Track booking attempts, merchant response deadlines and customer-visible escalation history. |
| Merchant communities | Public merchant posts report campaign terms changing without clear authorization, difficulty cancelling campaigns, lack of timely support, unclear redemption requirements and payout delays: [campaign cancellation and inaccurate offer details](https://www.reddit.com/r/groupon/comments/1pvomt1), [onboarding, revenue split and redemption confusion](https://www.reddit.com/r/groupon/comments/1kumvx5), [redemption required before merchant payment](https://www.reddit.com/r/groupon/comments/1l139rk), and [reported payout delays](https://www.reddit.com/r/groupon/comments/1va4b3v). These are individual allegations, not verified platform-wide facts. | Require vendor approval of every published price/term revision, a versioned change history, explicit pause/end controls, a plain-language commission agreement, redemption receipts, payout statements and a support escalation route. |
| Marketplace seller-platform reviews | [Webkul MultiVendor Shopify App reviews](https://apps.shopify.com/multi-vendor-marketplace/reviews) include positive feedback about seller/product/order management, commission controls, dashboards and responsive onboarding support; negative reviews also describe payout setup/automation confusion, complex instructions and refund/support dissatisfaction. | Build an actionable vendor dashboard, make payout state and responsibility explicit (scheduled vs initiated vs settled), provide guided onboarding and show commissions/adjustments transparently. |
| Competitor/product documentation | [Groupon Merchant Center](https://partner.groupon.com/merchant/merchant-center/) combines campaign editing, capacity limits, booking, invoicing, redemption and customer feedback. [Groupon booking tool guide](https://partner.groupon.com/merchant/blog/groupon-booking-tool-guide/) documents calendar, capacity and schedule views. [Groupon voucher redemption guide](https://partner.groupon.com/merchant/blog/how-to-redeem-groupon-vouchers/) explains code/barcode validation and non-usable pending/rejected vouchers. [Groupon merchant FAQ](https://partner.groupon.com/merchant/frequently-asked-questions/) describes sales caps, pausing and booking slots. | Treat capacity and voucher validity as server-side business rules; keep a reliable audit trail connecting order, payment, voucher, booking/check-in, redemption and vendor settlement. |

### Repeated themes and positive signals

**Observed recurring pain points:** payout ambiguity and delay; merchant inability to control/correct campaign terms; unclear redemption mechanics; hard-to-reach support; customer booking non-response and refund uncertainty. Because the sources are self-selected and often concern a competitor, these are qualitative risk signals, not measured rates.

**Observed positive signals:** buyers value savings and low-friction checkout; marketplace operators value a single seller workspace, useful performance reporting, flexible commission configuration, and responsive onboarding/support.

**Inferences for Dealora:** trust requires that each money movement and offer-term change be explainable to both sides. A dashboard that says “paid” when a payout is only queued is worse than no dashboard. Offer editing must preserve what a customer purchased and what a vendor approved.

### Roadmap decision and implementation status

The highest-priority ready-to-design slice remains **P0 customer order persistence with immutable server-calculated snapshots**. It is not implemented in this run. The repository model has no customer/order records, and the current API has no customer-account/order ownership flow. Adding only a DTO or UI page would create a false impression of durable commerce; the slice must include schema migration strategy, order aggregate, order-line snapshot, server-side total calculation, customer ownership, idempotent creation and tests for price tampering and offer edits after purchase.

The immediate technical prerequisite is to settle the customer identity subject/claim contract and migration strategy before creating order ownership. SQLite currently bootstraps through `EnsureCreated` and custom schema alterations, while SQL Server uses EF migrations; introducing production-grade order tables without reconciling that split risks divergent schemas. Keep the demo database zero-install, but establish and test a repeatable migration path for both providers before marking this slice complete.

### Closed-pilot requirements

Before real-money testing, recruit a small consented cohort spanning customers, vendors, Admin operators and accessibility participants. Use scripted tasks for offer comprehension, checkout interruption/retry, order lookup, booking requests, voucher retrieval/redemption simulation, vendor offer correction, payout-statement comprehension and keyboard/screen-reader access. Record role, task, date, consent and anonymized findings only; separate observed behavior from interpretation. No Dealora pilot feedback is claimed as available.

### Safety and release decision

- No application code or database schema was changed in this run; no untested order implementation was committed.
- No payment provider was connected, no production processing was enabled, and checkout remains simulated.
- Netlify workflow was not dispatched or modified; no deployment was initiated.
- No release is warranted: this is a research/roadmap-only update and no release artifacts were built.
- Main branch remains the current validated baseline; enforce required Build and Unit Tests checks before relying on branch protection as a merge gate.


## 7. Daily reassessment — 28 December 2026

### Repository and application inspection

- Main remains at [7b10906](https://github.com/amit020892/Dealora/commit/7b109060da83498254a352c8a891128acbd9f591), dated 26 December 2026. The latest main Build ([run 51949778145](https://github.com/amit020892/Dealora/actions/runs/51949778145)) and Unit Tests ([run 51949778157](https://github.com/amit020892/Dealora/actions/runs/51949778157)) completed successfully.
- [PR #24](https://github.com/amit020892/Dealora/pull/24), the 27 December research refresh, remains open. It has no submitted reviews. Its current check state was not independently obtainable from the available workflow-run lookup; do not treat it as passed or merge it on that basis.
- No GitHub Releases are published. The open PR's branch is present. No release or deployment is warranted for documentation-only work.
- Rechecked the three independent Angular workspaces and their build configurations: `src/web/dealora-customer`, `src/web/dealora-admin`, and `src/web/dealora-partner`. Their package manifests remain Angular 20; each has its own build target. The backend remains .NET 10 with SQLite and SQL Server EF Core providers and fallback authenticated API authorization. README continues to identify checkout/payment/voucher confirmation as simulated and SQLite startup as EnsureCreated.
- No durable customer order aggregate is established by the reviewed README/roadmap evidence. No payment provider, verified webhook, real voucher wallet or payout ledger is claimed.

### Fresh public evidence (28 December 2026)

Public sources below are external signals, not Dealora interviews or pilot results. Review-site aggregates and forum posts are self-selected; competitor product documentation describes capabilities, not independent proof of outcomes.

| Track | Observed evidence | Product requirement / inference |
|---|---|---|
| Customer review platforms | [Trustpilot's current Groupon page](https://www.trustpilot.com/review/www.groupon.com) displayed 71,570 reviews and a 3.8 score when checked on 28 Dec 2026. Its review summary praises value and quick purchase/code activation while noting support access, expired-voucher resolution, misleading descriptions and refunds. | Retain simple discovery and fast access, but pair it with precise terms, durable order records and reachable order-linked support. Aggregate score is not a Dealora benchmark. |
| Customer app stores | No new independently verified app-store review sample was added in this run. Existing Google Play references remain hypotheses to validate, not fresh evidence. | Keep mobile payment interruption, region settings and voucher retrieval in the closed-pilot test plan; do not present old review snippets as new findings. |
| Customer communities/forums | This run did not establish a new dated customer-community sample with enough corroboration to change the existing requirements. | Continue to test booking non-response, expiry/refund disputes and voucher status clarity with real consenting pilot users. |
| Merchant communities/forums | Two anecdotal Reddit merchant reports dated 24 May and 1 June 2025 describe alleged commission-term changes/poor economics and a redemption-code process that left a merchant believing payment was delayed. These are individual allegations, not verified platform-wide facts: [commission/terms experience](https://www.reddit.com/r/groupon/comments/1kumvx5), [redemption/payment experience](https://www.reddit.com/r/groupon/comments/1l139rk). | Give each vendor a versioned accepted commission agreement, clear redemption confirmation and transaction-level settlement trace. Do not rely on an informal sales promise or an unlogged redemption step. |
| Marketplace seller-platform reviews | The Shopify App Store's [Webkul MultiVendor Marketplace review page](https://apps.shopify.com/multi-vendor-marketplace/reviews) showed 367 reviews and 4.7 stars in the captured result, with a positive merchant summary for vendor management, commission rules, seller dashboards, setup and support. A specific older 18 Aug 2023 review alleges payout configuration failure and confusing notifications; the developer response attributes it to missing PayPal payout enablement. These are app-specific opinions, not Dealora outcomes. | Make payout readiness a visible onboarding gate, explain external provider prerequisites, and show per-vendor terms, commissions, payout status and actionable setup errors. |
| Competitor/product documentation | [Groupon Merchant Center](https://www.groupon.com/merchant/merchant-center) describes campaign controls, voucher caps, booking, invoicing, redemption and customer feedback. [Groupon's redemption guide](https://partner.groupon.com/merchant/blog/how-to-redeem-groupon-vouchers/) explains code/barcode validation and avoiding repeat redemption. [Groupon Booking Tool guide (April 2026)](https://partner.groupon.com/merchant/blog/groupon-booking-tool-guide/) describes calendar, capacity and schedule views. | Treat capacity, booking and redemption as connected operational records. Redemption should create a durable receipt/event and be the only authoritative signal used by subsequent settlement rules. |

A significant strategic signal comes from Groupon's Q3 2026 shareholder letter, published in November 2026: its Trust & Quality section reports that the average rating of new reviews on an independent review site improved from about 2.8 earlier in 2026 to 3.9 in September after customer-service changes, while refunds grew double digits year-over-year and low-quality merchants could be paused. See [Q3 2026 shareholder letter, Trust & Quality section](https://s22.q4cdn.com/731250486/files/content_files/GRPN-Q3-2026-Shareholder-Letter.pdf#page=7). This is company-reported context, not causal proof that any single intervention produced the rating change. It reinforces that quality moderation and fair refund operations are core marketplace controls, not optional support polish.

### Readiness decision and next slice

P0 customer identity, durable orders and immutable offer/price snapshots remain the first launch blocker. The next implementation should still be one API/persistence vertical slice, not a portal-only change:

1. Define the authenticated customer identity source and enforce order ownership at the API boundary.
2. Create durable order and order-line records with server-derived currency/amount and immutable offer, merchant, terms and price snapshots.
3. Reject unpublished/expired offers and invalid quantities; ignore/reject client-authoritative totals.
4. Define idempotent order creation and explicit payment-required/simulated states without creating a provider payment or voucher.
5. Establish a migration baseline for both SQLite and SQL Server before adding commerce tables; test fresh database creation and upgrade paths.
6. Add tests for ownership isolation, price tampering, offer edits after order creation, duplicate requests, concurrency and persistence across restart.

Do not begin live payment until the selected launch market, provider credentials, signed webhook verification, reconciliation/refund operations and legal policies are approved and sandbox-tested. Keep demo checkout explicitly simulated.

### Research and pilot limitations

- Merchant-forum evidence is still sparse and anecdotal. Do not infer prevalence from two Reddit posts or turn them into Dealora feedback.
- No Dealora customer, vendor, Admin or accessibility pilot feedback was available in this run. Do not invent participants, consent, metrics or testimonials.
- The closed-pilot recommendation remains: consenting customers, vendors, Admin operators and accessibility participants, with privacy-minimized notes and separate feedback after discovery, purchase simulation, booking, redemption simulation and support tasks.
- Netlify remains manual-only; no deployment workflow was dispatched or changed. No application code, tests or runtime behavior changed in this documentation/research run.


## 7. Portal delivery update — 28 December 2026

A coordinated offer-lifecycle usability slice has now been implemented in all three web portals:

- **Customer marketplace:** offer cards and detail pages show availability state and validity dates when the API supplies them. Upcoming offers are visible as coming soon but cannot be added to cart or purchased. Expired/unavailable offers are excluded from the active discovery list, and cart/checkout rechecks availability before proceeding. New customer-facing availability and cart messages are translated in English, Hindi, Japanese, Vietnamese and Indonesian.
- **Admin portal:** campaign management now supports search and filters for needs-review, live, scheduled, expired and rejected offers. Each row shows its campaign date window and derived lifecycle state; existing approval/rejection actions remain intact.
- **Vendor/partner portal:** the campaign tracker now supports search and lifecycle filters, and shows each vendor's own offer status and active date window. Existing vendor-scoped API access is unchanged.

This slice uses existing offer status and date fields; it does not add a new order, payment or voucher backend. Availability checks in the browser improve clarity but are not a substitute for server-side validation at a future order/payment boundary. Checkout remains simulated. The changes are pending pull-request CI and review before being considered merged.


## 7. Daily reassessment — 29 December 2026

### Repository, CI and portal inspection

- The current `main` head is [9d8e853](https://github.com/amit020892/Dealora/commit/9d8e853223083eb8c70acb08458f42c3d63f510f), which merged [PR #25](https://github.com/amit020892/Dealora/pull/25) on 28 December 2026.
- PR #25 delivered a coordinated offer-lifecycle slice across all three portals: customer availability/validity and cart guards with English, Hindi, Japanese, Vietnamese and Indonesian messages; Admin campaign search/lifecycle filters; and vendor-scoped campaign search/lifecycle filters. This is now merged, not pending.
- Main-branch CI for the merge completed successfully: [Build run 52239367657](https://github.com/amit020892/Dealora/actions/runs/52239367657), [Unit Tests run 52239367776](https://github.com/amit020892/Dealora/actions/runs/52239367776), and the existing GitHub Pages demo workflow [run 52239367744](https://github.com/amit020892/Dealora/actions/runs/52239367744). The Pages update followed the existing workflow. No Netlify workflow was run.
- No open PRs were returned by the repository-scoped open-PR search. The GitHub Releases API returned an empty list; no release has been published.
- Re-inspected `src/web/dealora-customer`, `src/web/dealora-admin`, `src/web/dealora-partner`, the .NET API, EF model/context, API tests and Build/Unit Tests/Netlify workflows. All three web workspaces remain separate Angular 20 applications.
- **P0 implementation blocker confirmed:** the customer storefront still has no customer sign-in/account flow wired to an authenticated customer identity. The Development demo login only issues Admin and Vendor roles; the API fallback policy requires authentication, but there is no customer account/order endpoint. `DealoraDbContext` currently exposes categories, offers, agents, vendors, invitations and applications, not customer accounts or orders. The customer checkout remains simulated.
- **Migration prerequisite refined:** SQL Server uses EF Core migrations (initial marketplace and offer-details migrations are present), while SQLite startup still calls `EnsureCreated` and applies hand-written schema adjustments. The task is not to invent a migration baseline from scratch; it is to make SQLite upgrades repeatable and aligned with the existing EF model/migration history, then test both providers.
- PR #25's browser-side availability guards are helpful UX but are not server-side order validation. Do not mark P0 ordering as complete based on those guards.

### Fresh public evidence — checked 29 December 2026

These are third-party public observations and competitor documentation, not Dealora interviews or pilot feedback. Individual reviews and forum posts are self-selected and anecdotal; app-store aggregates are platform snapshots, not a representative survey.

| Track | Observed evidence and source | Product requirement / inference |
|---|---|---|
| Customer review platforms | [Groupon Trustpilot](https://www.trustpilot.com/review/www.groupon.com) currently displays a 3.8 score and more than 71,000 reviews in the search snapshot. Its review summary praises savings, quick purchases and code activation, while noting support access, expired-voucher resolution, misleading descriptions and refunds. | Preserve fast discovery and purchase, but make offer terms precise and provide a reachable, order-linked support/refund route. Do not use competitor scores as a Dealora target or claim causation from reviews. |
| Customer app stores | [Google Play Groupon listing](https://play.google.com/store/apps/details?id=com.groupon) showed a 4.0 rating and about 1.73 million reviews in the India-localized result. Individual displayed reviews include an April 17 2026 report of a PayPal processing loop, an August 4 2026 report of country-switching friction, a June 14 2026 report of voucher-screen crashes, and a July 30 2026 report alleging repeated charges/refund difficulty. Other reviews praise easy discovery and convenience. | Use durable order/payment attempt identifiers, idempotency and explicit pending/failed states; make country/region changes predictable; ensure voucher access is not dependent on a fragile single screen. These are competitor-app anecdotes, not Dealora defects. |
| Customer communities/forums | [22 December 2026 Reddit thread](https://www.reddit.com/r/groupon/comments/1yrbl6c) describes a buyer unable to reach a merchant to book and difficulty getting a clear refund answer near expiry. A [1 July 2026 travel-voucher thread](https://www.reddit.com/r/groupon/comments/1ukkjgo) alleges a service was treated as rendered despite no confirmed itinerary. | Booking request/response history, merchant response deadlines, customer-visible evidence and a human dispute path should be tied to an order. Distinguish survey/form submission from actual service delivery. |
| Merchant communities/forums | A [24 December 2026 merchant post](https://www.reddit.com/r/groupon/comments/1ysq7yr) alleges a campaign was sold without the merchant's knowledge and that descriptions/commission terms had changed. A [29 July 2026 merchant post](https://www.reddit.com/r/groupon/comments/1va4b3v) alleges redeemed vouchers were not followed by expected payouts. A [1 June 2025 redemption discussion](https://www.reddit.com/r/groupon/comments/1l139rk) describes confusion about the merchant-side redemption step. These are allegations by individual posters, not independently verified facts. | Require vendor approval of every campaign version and commission schedule; preserve an immutable accepted-terms record; make redemption receipt and settlement status traceable from one transaction ledger. |
| Marketplace vendor/seller-platform reviews | [Webkul MultiVendor Shopify reviews](https://apps.shopify.com/multi-vendor-marketplace/reviews) show positive feedback around seller dashboards, flexible commissions, marketplace operations and support; a specific older review reports payout setup and notification complexity. [Shipturtle Multi-Vendor reviews](https://apps.shopify.com/reviews/2376477) include a 28 September 2026 positive account of onboarding, commission rules, payout calculation and invoicing managed in one workspace. These are app-specific reviews, not proof of Dealora demand. | Prioritize clear onboarding, per-vendor accepted terms, payout prerequisites, ledger-backed statements and actionable payout errors rather than an unverified “paid” label. |
| Competitor/product documentation | [Groupon Merchant Center](https://partner.groupon.com/merchant/merchant-center/) describes campaign editing, capacity limits, booking, invoicing, redemption and customer feedback. [Groupon Merchant FAQ](https://partner.groupon.com/merchant/frequently-asked-questions/) describes campaign caps, pausing, booking, voucher validation and refund handling. | Model offer capacity and booking constraints server-side; connect order, payment, voucher, redemption and settlement records with explicit state transitions and audit history. |

### Repeated themes and positive signals

**Observed qualitative pain points:** unclear refund escalation; merchant non-response; ambiguous proof of service/redemption; payment processing and duplicate-charge allegations; merchant concern about campaign/commission changes; payout setup and status ambiguity.

**Observed positive signals:** customers value savings, variety and quick discovery; sellers value a unified operations workspace, transparent commission/payout calculations, guided onboarding and responsive human support.

**Inference for Dealora:** immutable terms and financial traceability should be foundational. Customer support needs access to a coherent order/booking/redemption timeline; merchants need an equally clear record of what they approved and what qualifies for settlement. Public sources are hypotheses for product design, not direct Dealora user research.

### Implementation decision and safety gate

The next engineering slice remains P0 customer identity plus durable orders and immutable offer/price snapshots. It is not yet implementation-ready until the customer identity contract is made explicit. Current Development demo login has only Admin and Vendor roles; adding a browser-generated customer ID or trusting an email submitted by the client would create an account-takeover/order-disclosure risk. Do not use that shortcut.

Before coding the cross-portal order slice:

1. Define the production customer subject/issuer/audience contract and a safe local-demo customer authentication path that is isolated from Admin/Vendor credentials and unavailable in production.
2. Persist a customer account keyed by a validated immutable identity subject; never authorize orders by an email or customer ID supplied in the request body.
3. Add durable orders and lines with server-calculated totals and immutable offer, merchant, currency, price and terms snapshots.
4. Use an idempotency key scoped to the authenticated customer and define duplicate/retry behavior.
5. Expose customer-owned order history, Admin order operations/read-only audit context, and vendor-scoped order-line visibility only after authorization and privacy rules are defined. Keep payment and voucher status explicitly simulated/not issued.
6. Align SQLite migration/upgrade behavior with EF Core migrations and retain SQL Server compatibility; test fresh creation and upgrades on both providers.
7. Add integration tests for anonymous denial, customer-to-customer isolation, Admin/Vendor boundaries, vendor-to-vendor isolation, price tampering, post-order offer edits, idempotency and persistence.

No safe implementation was committed in this run: the repository does not yet have the customer identity contract needed to protect order ownership, and a client-only checkout change would be superficial and unsafe. PR #25 already provides the latest coordinated user-visible change across all three portals; the next order slice should extend all three together after the identity prerequisite is resolved.

### Pilot, deployment and release

- No Dealora customer, vendor, Admin or accessibility pilot feedback was available. Continue to recommend a consented closed pilot across those four participant groups after simulated order, support and voucher journeys are testable. Minimize and anonymize notes; record explicit consent and separate observation from interpretation.
- Checkout remains simulated. No payment provider or production processing was activated.
- Netlify remains `workflow_dispatch` only; it was not dispatched or modified. GitHub Pages ran only through its existing workflow after the successful merge.
- No release was created; no version was incremented because no new product change was merged in this run.


## 7. Daily reassessment — 30 December 2026

### Repository and delivery evidence

- Reviewed the public repository on 30 December. The latest main commit is `4605bce4` (merge of PR #26, 29 December 2026). The previous report's PR #26 is now merged; there are no open pull requests at this review.
- Main-branch Build and Unit Tests for `4605bce4` both completed successfully: [Build](https://github.com/amit020892/Dealora/actions/runs/52466716519) and [Unit Tests](https://github.com/amit020892/Dealora/actions/runs/52466716421).
- No GitHub Releases are published. No release or version bump is justified by this documentation-only reassessment.
- Re-inspected the customer, Admin and partner Angular workspaces and the shared API models/endpoints. The customer checkout remains explicitly simulated and collects checkout contact fields in the browser; these are not a durable customer account or trusted identity. The API's marketplace model currently has Category, Offer and vendor/onboarding entities, but no customer/order/payment/voucher aggregate. Admin offer operations are under an Admin-only route group; partner offer reads and submissions are scoped by the vendor identity claim.
- The API currently uses SQLite `EnsureCreated` plus custom schema initialization in the demo path, while non-SQLite providers use EF migrations. A migration baseline and tested upgrade path are required before durable commerce entities are introduced. The three Angular workspaces are independent and must remain so.
- This review did not modify application code or workflows. No Netlify workflow was dispatched or altered.

### Fresh public research — 30 December 2026

Public reviews and forum posts below are external, self-selected observations, not Dealora interviews or pilot feedback.

| Track | Observed public evidence | Product inference / requirement |
|---|---|---|
| Customer review platform | [Trustpilot Groupon page](https://www.trustpilot.com/review/www.groupon.com), accessed 30 Dec, displays 71,612 reviews and a 3.8 TrustScore. Its generated recent-review summary praises value and intuitive purchases but notes difficult support and long response times. Individual dated reviews describe merchant refusal/limited capacity and refund-to-credit dissatisfaction. | Keep offer capacity and redemption conditions explicit; provide an order-linked human escalation path and transparent refund status/policy. Do not treat the platform score as a Dealora target or representative sample. |
| App store | [Google Play Groupon listing](https://play.google.com/store/apps/details?hl=en_IN&id=com.groupon), accessed 30 Dec, displays 4.5 and approximately 16.5 lakh reviews in the India listing. Individual reviews dated 17 Apr and 30 Jul 2026 report a payment processing loop/failed payment and alleged repeated charges; another dated 14 Jun 2026 reports a voucher screen loading/crashing issue. Other reviewers praise local discovery and convenience. | Require provider-confirmed payment state, idempotent attempts, visible pending/failure states, reconciliation, and a resilient customer voucher view. These are anecdotal reports, not measured incident rates. |
| Customer community | [Reddit customer thread, 29 Dec 2026](https://www.reddit.com/r/groupon/comments/1ywlrnk/groupon_stole_my_money/) describes an unreachable merchant and refund escalation concerns. [Reddit customer thread, 22 Dec 2026](https://www.reddit.com/r/groupon/comments/1yrbl6c/why_is_groupon_so_bad_now_unresponsive_merchant/) describes repeated unanswered booking attempts and difficulty reaching a human. | Record booking contact attempts and merchant response deadlines; let customers open a case against a purchase and see its evidence/status history. Do not infer prevalence from individual posts. |
| Merchant community | The same public discussions include merchant-side allegations about unauthorized listing/sales and funds not being remitted; these are unverified allegations in a thread, not established facts. [Groupon merchant payout and campaign explanation](https://partner.groupon.com/merchant/how-groupon-works/) describes payment held until redemption/refund and payout after redeemed service. | Require vendor authorization and offer-approval records, immutable redemption events, commission terms accepted by the vendor, and a traceable settlement ledger before any real transaction. |
| Marketplace seller-platform reviews | [Shopify App Store Webkul MultiVendor reviews](https://apps.shopify.com/multi-vendor-marketplace/reviews?search_id=53680338-a1a6-4b21-90ef-b264a19632aa), accessed 30 Dec, displays 368 reviews and 4.7. A dated 28 Oct 2026 review praises the seller-management scope and support while describing a Stripe checkout issue. The page's generated summary highlights vendor management, commission rules, seller dashboards and onboarding/support. | Seller operations should connect offers, orders, commissions, payouts and support in one vendor-scoped experience; payment integration needs clear error and reconciliation handling. App ratings are not comparable across products or markets. |
| Competitor/product documentation | [Groupon Merchant Center](https://partner.groupon.com/merchant/merchant-center/) documents campaign editing, voucher caps, booking, invoicing and customer feedback. [Groupon redemption guide](https://partner.groupon.com/merchant/blog/how-to-redeem-groupon-vouchers/) describes code/barcode redemption and marking a voucher to prevent reuse. [Groupon FAQ](https://partner.groupon.com/merchant/frequently-asked-questions/) documents capacity caps, pausing, and 90%-sold notifications. [Groupon Booking Tool guide](https://partner.groupon.com/merchant/blog/groupon-booking-tool-guide/) describes calendar, capacity and schedule views. | Keep booking capacity and voucher quantity as separate controls; pause only new sales while honoring existing purchases; make redemption atomic and observable; notify vendors before capacity is exhausted. |

### Readiness decision and next vertical slice

The highest-priority blocker remains P0 #1: trusted customer identity, durable orders and immutable offer/price snapshots. The current repository does not yet expose a production customer authentication/account flow or order aggregate. It would be unsafe to create orders using the email/name fields currently submitted by the demo checkout, because browser-supplied contact details are not proof of customer identity or order ownership.

Before implementing the order slice, settle the customer identity/session contract and test setup, then add:
1. server-derived customer subject and ownership checks;
2. durable order and line entities with immutable offer, merchant, currency, unit-price, discount, tax/fee (when applicable), and terms snapshots;
3. server-side price calculation and idempotent order creation;
4. Admin order lookup/actions with explicit audit trail and no customer-secret exposure;
5. vendor-only visibility of their own order lines, with no access to other vendors' lines;
6. customer order history and clearly simulated payment status until provider integration is sandbox-validated;
7. SQLite and SQL Server migration tests, API integration tests, cross-customer and cross-vendor authorization tests, concurrency/idempotency tests, and browser tests.

This is not ready to implement safely as a UI-only change. A coordinated three-portal order slice should be delivered once the identity and persistence contracts are implemented together. No real payments or production processing are authorized by this review.

### Pilot and evidence limitations

Retain the closed-pilot recommendation: consenting customers, vendors, Admin operators and accessibility participants should test discovery, purchase comprehension, booking, voucher access/redemption, refunds, moderation and payout clarity. Collect only necessary data, record consent for research/public quotation separately, and publish no identifiable feedback without explicit permission. No Dealora pilot interviews or metrics were available in this review.


## 8. Daily reassessment — 31 December 2026

### Repository and CI verification

- Rechecked the public repository on 31 December. The default branch is `main`; the latest main commit at the start of this review is `4605bce4` (merge of PR #26). PR #27 remains open at head `8e6faae9`.
- PR #27's Build (run 52665402923) and Unit Tests (run 52665402951) both completed successfully for head `8e6faae9`. The latest main-branch checks previously recorded for `4605bce4` passed; no release is published.
- Re-inspected all three independent Angular application roots and package manifests, plus the backend project/test/Functions roots. Customer, Admin and partner applications remain separate; no production order or voucher aggregate was found in the existing readiness assessment. This run did not change application code.

### Fresh public evidence — 31 December 2026

These are public, self-selected competitor observations, not Dealora customer/vendor interviews, and individual allegations are not independently verified.

| Track | Observed evidence | Product requirement / inference |
|---|---|---|
| Customer review platform | [Groupon Trustpilot](https://www.trustpilot.com/review/www.groupon.com), accessed 31 Dec, displayed 71,638 reviews and a 3.8 TrustScore. Its recent-review summary praises value and intuitive purchases while noting difficulty reaching support and slow responses. | Keep value and discovery strong, but attach an accessible, human-escalation support route to each durable order; show refund status and next action. The score is not a Dealora benchmark. |
| Customer app store | [Google Play Groupon India](https://play.google.com/store/apps/details?hl=en-IN&id=com.groupon), accessed 31 Dec, displayed 4.5 stars and about 17.3 lakh reviews; listing updated 11 Dec 2026 and describes purchase/redemption and customer reviews. This listing metadata is not a sample of individual complaints. | Test interrupted mobile journeys, persistent voucher access and clear payment state; do not infer incident rates from the store rating. |
| Customer communities | [Reddit discussion, 22–30 Dec 2026](https://www.reddit.com/r/groupon/comments/1yrbl6c/why_is_groupon_so_bad_now_unresponsive_merchant/) describes unanswered booking attempts, difficulty obtaining human support and a later merchant-side comment alleging unauthorized relisting/price changes. [Reddit discussion, 29 Dec](https://www.reddit.com/r/groupon/comments/1ywlrnk/groupon_stole_my_money/) describes an unreachable merchant and refund escalation. | Track booking contact attempts, merchant response deadlines, customer case status and evidence. Preserve a clear separation between merchant and marketplace refund responsibilities. |
| Merchant communities | The 30 Dec merchant-side comment in the [22–30 Dec thread](https://www.reddit.com/r/groupon/comments/1yrbl6c/why_is_groupon_so_bad_now_unresponsive_merchant/) alleges campaigns/prices changed or products relisted without consent and difficulty getting funds/removal. Treat as an unverified anecdote, not an established fact. | Require vendor approval/version records for every published offer and material edit, immutable commission terms, takedown audit, and transaction-level settlement records. |
| Marketplace seller-platform reviews | [Shopify App Store Webkul MultiVendor](https://apps.shopify.com/multi-vendor-marketplace), accessed 31 Dec, showed 363 reviews and 4.7; generated merchant summary praises seller management, commission rules, dashboards, setup and support. | Connect vendor onboarding, orders, commissions, payouts and support in one vendor-scoped workflow. This generated summary is not an independent audit and the rating is not comparable to Dealora. |
| Competitor/product documentation | [Groupon Merchant Center](https://www.groupon.com/merchant/merchant-center/) describes campaign editing, voucher caps, capacity, booking, invoicing and feedback. [Groupon voucher redemption guide](https://partner.groupon.com/merchant/blog/how-to-redeem-groupon-vouchers/) explains code/barcode validation and duplicate-use prevention. [Groupon FAQ](https://partner.groupon.com/merchant/frequently-asked-questions/) explains redemption, pending/rejected voucher states and payment implications. | Keep offer quantity and booking capacity distinct; require payment-confirmed eligibility before issuing vouchers; use atomic one-time redemption with an audit receipt and explicit pending/rejected/refunded states. |

### Readiness and delivery decision

P0 #1 remains the highest blocker: trusted customer identity, durable orders and immutable offer/price snapshots. No customer identity or order aggregate was added in this documentation-only run. The existing demo checkout's browser-entered contact fields must not be treated as authenticated ownership. The next implementation must establish a trusted customer subject and safe local-demo authentication contract, then deliver a single integrated slice across customer order history, Admin order oversight and vendor-scoped order lines with server-side price snapshots and cross-role isolation tests.

The three-portal daily feature requirement was not satisfied in this run: no customer, Admin or partner application behavior changed. Avoiding disconnected UI-only work is safer than representing mock order data as commerce. The next engineering run must prioritize a genuinely shared backend/API contract and role-specific portal surfaces; if identity cannot be made safe, report the exact blocker rather than fabricate an order workflow.

No Dealora pilot feedback was available. Continue the closed pilot recommendation with consenting customers, vendors, Admin operators and accessibility participants; record consent separately for research notes and any public quotation. No real payments, production processing, Netlify deployment, version bump or release is authorized by this research update.


## 8. Daily reassessment — 1 January 2027

### Current public evidence and launch-market implications

This refresh distinguishes public observations from product inference. Competitor reviews and forum posts are self-selected and are not Dealora customer interviews or pilot feedback.

| Track | Observed evidence (accessed 1 Jan 2027) | Product inference / requirement |
|---|---|---|
| Customer review platforms | [Groupon Trustpilot](https://www.trustpilot.com/review/www.groupon.com) remains a large public review corpus; reviews are mixed and should be sampled by topic/date rather than treating an aggregate score as representative. | Track refund resolution, merchant fulfilment and support outcomes separately; do not set a target based on competitor ratings. |
| Customer app stores | [Groupon Google Play](https://play.google.com/store/apps/details?id=com.groupon) includes a 30 July 2026 review alleging multiple charges after checkout errors and a 14 June 2026 report of a voucher screen loading loop. These are individual allegations, not incident-rate evidence. | Payment attempts need idempotency and provider reconciliation; voucher retrieval must survive refreshes and transient network failures. |
| Customer communities | [Reddit: unresponsive merchant and refund escalation (22 Dec 2026)](https://www.reddit.com/r/groupon/comments/1yrbl6c/why_is_groupon_so_bad_now_unresponsive_merchant/) and [merchant-cancelled trip/refund dispute (2 Dec 2026)](https://www.reddit.com/r/groupon/comments/1yapfcd/beware-merchant-canceled-groupon-refusing/) describe difficulty obtaining service and original-payment refunds. | Record booking contact attempts, merchant response deadlines, cancellation reason, refund method and customer-visible case history. |
| Merchant communities / merchant app | [Groupon Merchants Google Play](https://play.google.com/store/apps/details?id=com.groupon.redemption) shows a 2.6 rating and approximately 4.01K reviews in the captured listing; its stated core jobs are scanning/redeeming vouchers and viewing customer feedback. Individual reviews include older complaints about mobile layout and campaign-management usability. | Merchant redemption must be fast and usable on small screens; expose redemption receipt, campaign state and support path. The displayed rating is not proof of specific defect prevalence. |
| Marketplace vendor/seller-platform | [Webkul MultiVendor Shopify reviews](https://apps.shopify.com/multi-vendor-marketplace/reviews) and [Shipturtle reviews](https://apps.shopify.com/reviews/2376477) surface seller management, commission rules, onboarding, payout calculation and invoicing as important capabilities. | Connect vendor onboarding, approved terms, commission calculation and payout statement in one vendor-scoped workflow. |
| Competitor product documentation | [Groupon Merchant FAQ](https://partner.groupon.com/merchant/frequently-asked-questions/) explains voucher redemption, duplicate-use prevention, refund requests and payment timing. [Groupon pricing](https://partner.groupon.com/merchant/pricing/) describes agreed commission, redemption-linked settlement and voucher caps. | Preserve a traceable order → voucher → redemption → commission → settlement chain. Never mark a vendor as paid merely because a payout was requested. |

### Payment-provider selection is a launch-market gate

[Stripe Connect marketplace documentation](https://stripe.com/connect/marketplaces) describes connected-account onboarding, verification, fee collection and payouts. However, [Stripe's India marketplace support page](https://support.stripe.com/questions/stripe-india-support-for-marketplaces) currently states that Stripe services in India are invite-only and lists restrictions: separate charges and transfers and standalone transfers are not supported for all India Connect configurations, and some capabilities require contacting sales.

**Decision:** do not assume Stripe Connect is available or suitable for Dealora's India-first scenario. The operating country, legal entity, marketplace funds flow, merchant-of-record/agency model, refund liability, tax treatment and settlement model must be confirmed before selecting a provider. Obtain written provider eligibility and capability confirmation for the exact flow. This is a blocker to provider-specific implementation, not a reason to add a fake or generic payment adapter and claim readiness.

### Implementation and delivery status

- PR #27 (market-readiness documentation) was merged on 1 January 2027 as `2e7622c7810a929e83a9ab74d780e73187a24bdf`. Its PR Build and Unit Tests passed before merge; main-branch Build and Unit Tests were queued immediately after merge at the time of this entry.
- Re-inspected `src/backend/Dealora.Api/Program.cs` and `Data/DealoraDbContext.cs`: Development demo login currently issues Admin or Vendor tokens; there is no customer role/account issuance path. The DbContext has no Customer or Order sets. Do not authorize customer orders using a submitted email or browser-generated identifier.
- The API already has a default authenticated fallback policy, an Admin policy and a separate VendorBearer policy. A customer identity contract must be designed without weakening these boundaries or allowing Admin registration.
- The three independent Angular workspaces remain present. No customer, Admin or vendor feature was added in this reassessment. The daily coordinated three-portal feature requirement remains outstanding and must be met by the next safe implementation slice, not by unrelated UI-only edits.
- The Netlify workflow was inspected and remains `workflow_dispatch` only. No deployment was dispatched or modified.

### Next implementation gate

Before building the coordinated P0 order slice, define a trusted customer identity subject/issuer/audience contract and a Development-only demo customer path that is distinct from Admin/Vendor authentication and cannot run in production. Then implement durable customer accounts, immutable offer/price/terms snapshots, idempotent order creation and customer/Admin/vendor-scoped order surfaces with cross-role and cross-vendor integration tests. Payment and voucher state must remain explicitly simulated/not issued until the later provider and voucher gates pass.

No Dealora pilot feedback was available in this run. Continue to recommend a closed, consented pilot with customers, vendors, Admin operators and accessibility participants; keep participant notes private and separate observed behavior from interpretation.


## 9. Daily reassessment — 2 January 2027

### Repository delivery and verification

- Rechecked the public repository, default branch, open PRs, recent merges, CI and all three web application workspaces. PRs #29 (demo payment-provider labels and expanded catalogue), #30 (customer offer discovery/card and simulated membership preview), #32 (CI-gated merge workflow), and #33 (vendor/Admin offer listing-readiness guidance) are merged. No open PR was returned by the repository PR search at this check.
- PR #33 merged as `e04b3a3b3c92b2066113922300b1499a187794e4`. Its Build run 53160475429 succeeded. Its first Unit Tests run was cancelled during merge; after a rerun request, the subsequent main commit `65b34319e716b04272af270313d980d91bcd08fb` completed Build run 53160505508 and Unit Tests run 53160505501 successfully. Treat the latest main CI as green.
- PR #29 and #30 Build and Unit Tests passed; their existing GitHub Pages demo workflow also ran after those merges. No Netlify workflow was dispatched. PR #32's auto-merge workflow passed Build and Unit Tests. A follow-up commit `65b34319e716b04272af270313d980d91bcd08fb` changed the privileged workflow trigger from `pull_request_target` to `pull_request`; this reduces exposure to privileged-token execution of untrusted PR context. Keep the owner-only condition and CI-success gate.
- The customer, Admin and partner Angular workspaces remain independent. Recent merged portal changes add customer discovery/category and card improvements (#30), plus shared offer listing-quality guidance in the vendor campaign tracker and Admin moderation list (#33). These are user-visible improvements, but listing completeness is guidance only: it is not server-enforced validation and does not prove offer accuracy.
- The API still has no durable customer/order/payment/voucher aggregate in the inspected baseline. Demo checkout remains simulated. The roadmap's P0 identity/order and migration blockers remain open.

### Fresh India marketplace payment research — accessed 2 January 2027

This is current public product documentation, not provider approval or legal advice. Product availability, eligibility and contract terms must be confirmed directly for Dealora's entity and funds flow.

| Provider / source | Observed public documentation | Dealora implication |
|---|---|---|
| Cashfree Easy Split | [Easy Split overview](https://www.cashfree.com/docs/api-reference/payments/latest/split/easy-split-overview) documents vendor creation, static split, split-after-payment, settlement lookup, refunds and on-demand transfers. [Cashfree FAQ](https://cashfreepayments-d00050e9.mintlify.dev/docs/payments/split/faq) describes vendor onboarding/KYC, split schemes, refunds and settlements. | Worth including in a formal provider evaluation. Obtain written confirmation of Dealora's eligibility, permitted funds flow, connected-vendor requirements, settlement timing, refund/reversal behavior, fees, webhook signing and sandbox access before implementation. Do not infer unrestricted availability from public API documentation. |
| Razorpay Route | [Official Route FAQ](https://razorpay.com/docs/payments/route/faqs) states eligibility includes domestic turnover above ₹40 lakh or export turnover above ₹5 lakh in FY25 or FY26, plus payer-payee transparency. It says Route services were discontinued from 1 January 2026 for accounts not meeting the criteria. | Do not assume Route is an available default. Obtain written eligibility for the actual Dealora entity and verify supported split/refund operations. If ineligible, do not silently substitute manual settlement without legal/finance approval and controls. |
| Zoho Payments Split | [Developer documentation](https://www.zoho.com/in/payments/developerdocs/split/) describes connected-account transfers and settlement; [Split help](https://www.zoho.com/in/payments/help/split/) says the feature is early access; [Zoho terms](https://www.zoho.com/in/payments/terms.html) specify turnover eligibility and prior written approval for marketplace collection on behalf of sellers. | A possible evaluation candidate, not a selected provider. Confirm early-access status, turnover criteria, prior approval, partial-refund limitations, connected-account verification, transfer reversals and sandbox capabilities in writing. |
| Cashfree commercial/product material | [Easy Split product/pricing page](https://www.cashfree.com/payment-gateway-charges/) describes commission splitting and refund adjustment; [vendor settlement docs](https://cashfreepayments-d00050e9.mintlify.dev/docs/payments/split/settlements/standard) list schedule options and note bank approval and risk/category dependencies. | Vendor ledger must remain the marketplace's source of truth. Model payment captured, split created, vendor payable, transfer initiated, bank settlement confirmed, refund/reversal and reconciliation as distinct states. Never mark a vendor paid on transfer request alone. |

**Provider decision remains blocked.** Dealora must confirm the launch country/market, legal entity, marketplace/merchant-of-record model, payer-payee relationship, vendor contract, tax/TDS/GST treatment, refund liability, reserve/negative-balance handling and support obligations. Request written eligibility and sandbox access from shortlisted providers. Provider documentation is not a substitute for qualified legal, tax or payment compliance review.

### Updated product requirements

1. Add vendor payout/KYC readiness to the onboarding gate, with sensitive bank/PAN data held only by the approved payment provider where possible; never store raw credentials or unnecessary financial identity data in Dealora.
2. Persist an internal double-entry or otherwise auditable sub-ledger for order gross, vendor share, platform commission, taxes/withholding, refunds, reversals, reserves and payable balance. Reconcile it against provider settlement reports.
3. Distinguish payment authorization/capture, split allocation, transfer initiation and confirmed bank settlement in Admin and vendor experiences.
4. Keep offer listing readiness advisory until a separately reviewed server-side moderation policy is implemented; do not let a UI score auto-approve an offer or replace Admin judgment.
5. Preserve the customer-visible distinction between a simulated demo checkout and a real provider-confirmed payment. No provider-specific code or live processing is authorized by this research update.

### Delivery status and next safe slice

- Recent merged portal work across #30 and #33 advances customer discovery, vendor listing guidance and Admin review context. It does not create authenticated customer accounts, orders, payment intents or vouchers.
- The next P0 implementation remains trusted customer identity plus durable orders and immutable offer/price/terms snapshots. It must include customer-owned history, Admin oversight and vendor-scoped order lines; no browser-supplied customer ID/email may establish ownership. Add API integration tests for unauthenticated access, cross-customer access, cross-vendor isolation, price tampering, duplicate idempotency key, concurrent creation and snapshot immutability.
- Before that slice, inspect and align SQLite demo schema initialization with the SQL Server EF migration strategy. Do not create production schema via ad hoc EnsureCreated changes.
- No Dealora pilot feedback was available. Continue the closed pilot recommendation with consenting customers, vendors, Admin operators and accessibility participants; record consent and protect participant identity. Public competitor feedback remains anecdotal and is not Dealora interview evidence.
- Netlify remains manual-only and untouched. No real payment, production processing, version bump or release is authorized by this reassessment.


### Refreshed customer and merchant feedback tracks — accessed 2 January 2027

Public feedback below is self-selected competitor feedback. It is not Dealora customer research, and individual allegations are not verified findings about the named businesses.

| Track | Observed public signal | Requirement / inference |
|---|---|---|
| Customer review platform | [Groupon Trustpilot](https://www.trustpilot.com/review/www.groupon.com), accessed 2 Jan, displayed 71,681 reviews and 3.8 TrustScore. Its recent-review summary mentions value and easy purchase/activation alongside hard-to-reach support, slow email responses and voucher expiry/non-honour complaints. | Preserve the discovery/value strengths, but make final terms, expiry, merchant response and a human support escalation route clear before purchase and in every order case. Aggregate score is not a product-quality target. |
| Customer app store | [Groupon Google Play India](https://play.google.com/store/apps/details?hl=en-IN&id=com.groupon), accessed 2 Jan, displayed 4.5 stars, 17.3 lakh reviews and 100M+ downloads. Store metadata is not a review sample and does not establish payment/voucher incident rates. | Test the end-to-end mobile journey and persistent voucher access; separately sample dated written reviews before asserting recurring technical defects. |
| Customer communities | [Reddit customer discussion, 22 Dec 2026](https://www.reddit.com/r/groupon/comments/1yrbl6c/why_is_groupon_so_bad_now_unresponsive_merchant/) describes unanswered merchant booking calls and an unresolved refund escalation; [another customer thread, 18 Nov 2026](https://www.reddit.com/r/groupon/comments/1xzjhvy/how_to_contact_an_actual_person_at_groupon/) describes difficulty reaching human support and refund-method disagreement. | Store booking attempts, contact channels, response SLA, cancellation reason, customer evidence and refund status in a case history. Provide a visible human escalation path and clearly disclose refund method/policy. |
| Merchant communities | In the 22 Dec thread, a 30 Dec commenter alleges unauthorized relisting/price changes and funds not remitted; this is an unverified merchant allegation, not established fact. | Require vendor authorization and versioned approval for material offer/price/terms changes, plus a takedown path and auditable campaign/payment records. |
| Marketplace seller-platform reviews | [Webkul MultiVendor Shopify App Store](https://apps.shopify.com/multi-vendor-marketplace), accessed 2 Jan, displayed 363 reviews and 4.7 stars. Its generated review summary highlights centralized seller management, flexible commissions/payouts, split carts, dashboards and support. This is platform-generated summary text, not independent qualitative coding. | Keep vendor operations integrated across onboarding, catalogue, orders, commission, payout and support; measure actual Dealora usability in a closed pilot rather than adopting competitor scores as targets. |

Repeated external themes remain: customers want savings and simple discovery but need responsive support and reliable fulfilment; merchants need control over approved campaigns, clear redemption evidence and predictable settlement; marketplace operators need a traceable order-to-redemption-to-payout chain. Treat these as hypotheses to validate with Dealora's own consented pilot participants.
