# CI, release and deployment

Dealora keeps validation and deployment separate:

1. **Build** (`.github/workflows/build.yml`) runs for pull requests and pushes to `main`. It builds the .NET API and all three Angular portals and uploads build artifacts.
2. **Release** (`.github/workflows/release.yml`) runs for semantic version tags or manual dispatch with an existing tag. It packages the API and all three portals into a GitHub Release.
3. **Netlify** (`.github/workflows/netlify.yml`) is **manual-only**. It has no push or pull-request trigger. Running it requires an explicit manual action from GitHub Actions. Routine builds, pull requests and merges never deploy to Netlify.

## Manual Netlify deployment

The current Netlify workflow deploys the customer portal. The admin and partner portals have separate configuration files (`netlify.admin.toml` and `netlify.partner.toml`) and can be deployed separately when explicitly requested. Create one Netlify site per portal and set its API URL and CORS origin before deployment.

Repository secrets required by the customer workflow:

- `NETLIFY_AUTH_TOKEN` — Netlify personal access token.
- `NETLIFY_SITE_ID` — customer site API ID.
- `DEALORA_API_URL` — public HTTPS base URL of the deployed Dealora API.

Configure secrets under GitHub Settings → Secrets and variables → Actions. The API must be deployed separately and allow the exact portal origins in its CORS allow-list. Never commit secrets.

## Release process

Push a semantic version tag such as `v0.1.0` to create a GitHub Release. The workflow can also be run manually from Actions by supplying an existing tag. Review artifacts and release notes before announcing a production release.
