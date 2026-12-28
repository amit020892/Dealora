# Dealora market-readiness review

**Review date:** 25 December 2026  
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
