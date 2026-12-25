# Dealora Mobile

React Native + Expo + TypeScript customer app. Android is the first target; the same project is configured for iOS.

## Run locally

Requirements: Node.js LTS supported by the selected Expo SDK and npm. Install Android Studio/Android SDK for a local emulator.

From this directory:

    npm install
    npm run start

Press a in Expo CLI to open Android, or run npm run android with an emulator/device ready. Expo Go can be used for an initial UI preview; a development build is recommended as native integrations are added.

## Android builds

Install and authenticate EAS CLI:

    npm install --global eas-cli
    eas login

Internal testing APK:

    npm run build:android:preview

Store distribution build:

    npm run build:android:production

Configure Android signing credentials in EAS before distributing builds. The production profile enables remote app-version auto-increment and uses EAS store-build defaults.

## iOS later

The iOS bundle identifier is already configured in app.json. When iOS development begins:

    npm run prebuild:ios
    npm run build:ios:preview

Local iOS native builds require macOS and Xcode. EAS cloud builds can be used for cloud-based iOS builds, subject to Apple signing and developer-account requirements.

## Expo Continuous Native Generation

Native android/ and ios/ projects are intentionally generated from app.json and Expo config plugins when required. They are not manually maintained at this stage. This keeps native configuration reproducible and allows both platforms to be generated from one TypeScript codebase.

## API and security

Set EXPO_PUBLIC_API_BASE_URL to the existing Dealora ASP.NET Core API. Never put secrets, signing keys, payment credentials or privileged Admin credentials in EXPO_PUBLIC variables. The mobile client must not connect directly to SQLite or SQL Server; all marketplace operations go through the API.

## Current scope

This first commit is a visual mobile foundation only. Categories and offers are placeholders. Live API loading, customer authentication, cart persistence, checkout, payment integration and voucher wallet are not implemented. Keep checkout simulated until the server-side payment and voucher lifecycle is implemented and validated.
