# Dealora demo

## Public preview

The customer marketplace is designed to run as a static site with built-in sample data. It does not require a live API or database to show the current demo experience.

After the GitHub Pages workflow is merged and Pages is enabled, the site will be published at:

`https://amit020892.github.io/Dealora/`

## Publish with GitHub Pages

1. Open the repository **Settings → Pages**.
2. Under **Build and deployment**, choose **GitHub Actions** as the source.
3. Merge the demo-site change into `main` (or run **Deploy demo site** manually from the Actions tab).
4. Open the Pages URL above. The first deployment may take a few minutes.

The workflow builds Angular with the repository subpath, injects an empty API URL to activate demo data, and publishes the static site. No Netlify account, deployment token, database server or backend hosting is needed.

## Local preview

```powershell
cd src/web/dealora-customer
npm install
npm start
```

Open `http://localhost:4200`. The empty API URL in `src/assets/config.js` activates the sample catalogue.

## Connect a local API (optional)

1. Start the .NET API using `scripts/run-api.ps1`.
2. Set `globalThis.DEALORA_API_URL = "http://localhost:5000";` in `src/web/dealora-customer/src/assets/config.js`.
3. Refresh the web app.

If the API cannot be reached, the customer app falls back to its built-in sample catalogue.

## Demo limitations

All merchants, offers, prices and images are illustrative sample content. Sign-in, checkout, payments, vendor onboarding and admin workflows are not part of this public preview. Do not use sample offers to make real purchases.
