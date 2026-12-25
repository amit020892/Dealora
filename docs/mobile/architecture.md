# Dealora mobile architecture

## Decision

Use React Native with Expo and TypeScript for the Dealora mobile customer app. Deliver Android first while maintaining one cross-platform codebase for iOS. The project starts on Expo SDK 58 stable; upgrade Expo and its paired React Native/React dependencies together using the official Expo upgrade process.

## Repository layout

    src/backend/                 Shared ASP.NET Core .NET 10 API
    src/web/dealora-customer/     Angular customer marketplace
    src/web/dealora-admin/       Angular Admin portal
    src/web/dealora-partner/     Angular vendor portal
    src/mobile/dealora-app/      React Native + Expo app

## Responsibilities

- Mobile: native customer experience, navigation, presentation, local UI state, secure device storage, push-notification presentation and device capabilities.
- API: authentication, catalog, pricing, customer identity, cart/order state, payment lifecycle, voucher issuance/redemption, refunds, vendor operations and audit history.
- Database: authoritative marketplace data. The mobile app must never connect directly to SQLite or SQL Server.

## Cross-platform rules

1. Prefer platform-neutral TypeScript components and services.
2. Use Expo config plugins for native configuration; avoid manual native edits unless unavoidable.
3. Isolate platform-specific code behind .android.tsx / .ios.tsx files only when required.
4. Never hard-code API hosts, secrets, signing credentials or payment keys.
5. Treat client-side prices, permissions, payment state and voucher status as untrusted; validate on the API.
6. Preserve accessibility, reduced-motion preferences, responsive layouts and safe-area handling.
7. The first mobile app is customer-facing only. Admin and vendor capabilities remain separate.

## Native project generation

The app uses Expo Continuous Native Generation (CNG). Generate native projects on demand:

- npx expo prebuild --platform android
- npx expo prebuild --platform ios

Generated native folders are ignored so they can be recreated from app config and dependencies. If custom native changes become necessary, capture them in Expo config plugins or deliberately revise the CNG strategy.

## Delivery stages

1. Android-first app foundation and device preview.
2. API-backed discovery, categories and offer details.
3. Customer authentication, saved offers and cart.
4. Real orders/payments only after provider integration, verified webhooks, idempotency and refund operations are implemented.
5. Secure voucher wallet and server-authoritative QR/code redemption.
6. iOS build and store-readiness validation using the same app codebase.
