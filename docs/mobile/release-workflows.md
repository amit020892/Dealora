# Dealora mobile delivery workflows

Dealora mobile delivery is separate from the Angular web portal deployment.

## 1. Mobile Build

Workflow: `.github/workflows/mobile-build.yml`

- Runs for mobile changes in pull requests and pushes to `main`, and can be started manually.
- Installs the Expo dependencies, runs TypeScript and Expo Doctor checks, generates the Android project with Expo Prebuild, and compiles a debug APK.
- Uploads `dealora-android-debug` as a GitHub Actions artifact for 14 days.
- This is a validation/debug APK, not a signed Play Store release.

## 2. Mobile Release Build

Workflow: `.github/workflows/mobile-release.yml`

- Manual dispatch only. Select `preview` or `production`.
- Uses Expo Application Services (EAS) to create a signed Android APK/AAB according to the selected EAS profile.
- Uploads the resulting binary as a GitHub Actions artifact for 30 days.
- It does not submit to Google Play. Store submission remains a separate, explicit release action.
- The workflow does not run automatically on every merge or tag.

### One-time EAS setup

1. Create/sign in to an Expo account at https://expo.dev.
2. From `src/mobile/dealora-app`, run `npx eas-cli@latest init` and select/create the Dealora Expo project.
3. Commit the generated `extra.eas.projectId` value in `app.json`.
4. Create an Expo access token and add it to GitHub repository Actions secrets as `EXPO_TOKEN`.
5. Configure Android signing credentials in EAS. Review the credentials in the Expo dashboard before a production build.

The workflow deliberately fails with a clear setup message if the Expo token or project ID is missing. Do not put the token or signing material in the repository or an Expo public environment variable.

## 3. Netlify

The existing `.github/workflows/netlify.yml` remains the manual-only deployment workflow for the Angular customer website. Netlify does not install or distribute native Android APK/AAB or iOS IPA binaries. Native distribution is handled by EAS and, when approved, Google Play Console or Apple App Store Connect.

If an Expo web/PWA target is added later, it can have its own separately named Netlify deployment. It must not be confused with native app distribution.

## Platform expansion

Android is the first release target. The EAS project and app configuration reserve iOS support; when iOS delivery starts, add Apple signing credentials and an iOS build/release job to this workflow. Local iOS native compilation requires macOS/Xcode, while EAS can build iOS in its cloud environment.
