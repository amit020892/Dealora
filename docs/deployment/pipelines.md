# CI, release and Netlify deployment

Dealora uses three separate GitHub Actions workflows:

1. Build (.github/workflows/build.yml) runs for pull requests and pushes to main; builds the .NET API and Angular customer app and uploads artifacts.
2. Release (.github/workflows/release.yml) runs when a semantic version tag is pushed or manually from Actions with an existing tag; publishes API and web assets as a GitHub Release ZIP.
3. Netlify (.github/workflows/netlify.yml) deploys the Angular customer app to the configured Netlify production site after customer-web changes reach main.

## Netlify repository secrets

Configure these in GitHub: Settings → Secrets and variables → Actions → New repository secret.

- NETLIFY_AUTH_TOKEN — personal access token from Netlify.
- NETLIFY_SITE_ID — site API ID from Netlify site configuration.
- DEALORA_API_URL — public HTTPS base URL of the deployed Dealora API.

The workflow intentionally fails if Netlify credentials are absent; it does not silently publish to an unintended site. The API must be deployed separately and configured with the Netlify site origin in its CORS allow-list. Do not put secrets in source control.

## Release process

Push a semantic version tag such as v0.1.0 to create a GitHub Release. The workflow can also be run manually from Actions by supplying an existing tag. Review artifacts and release notes before announcing a production release.
