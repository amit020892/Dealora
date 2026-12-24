# Separate portal hosting

Dealora is organized as three independent Angular workspaces. Each application has its own folder, `package.json`, `angular.json`, TypeScript configuration, source tree, dependencies and build output. The applications share the backend API, not a frontend workspace.

| Application folder | Local URL | Install / run | Build output | Suggested hostname |
|---|---|---|---|---|
| `src/web/dealora-customer` | `http://localhost:4200` | `npm install && npm start` | `dist/dealora-customer` | `www.dealora.com` |
| `src/web/dealora-admin` | `http://localhost:4300` | `npm install && npm start` | `dist/dealora-admin` | `admin.dealora.com` |
| `src/web/dealora-partner` | `http://localhost:4400` | `npm install && npm start` | `dist/dealora-partner` | `partner.dealora.com` |

## Repository structure

```text
src/
  backend/
    Dealora.Api/
  web/
    dealora-customer/
      angular.json
      package.json
      src/
    dealora-admin/
      angular.json
      package.json
      src/
        main.ts
        index.html
        styles.css
        assets/config.js
    dealora-partner/
      angular.json
      package.json
      src/
        main.ts
        index.html
        styles.css
        assets/config.js
```

Run the applications independently from their respective folders. The root launch scripts set the shared API URL and start the correct workspace:

- `scripts/run-web.ps1` / `.bat`
- `scripts/run-admin.ps1` / `.bat`
- `scripts/run-partner.ps1` / `.bat`

Run `scripts/setup.ps1` or `scripts/setup.bat` to install prerequisites and npm dependencies for all three workspaces.

## Hosting

Create three independent hosting sites connected to the same repository and select the matching Netlify configuration:

- Customer: `netlify.toml`
- Admin: `netlify.admin.toml`
- Vendor: `netlify.partner.toml`

Each Netlify config builds from that portal's own folder. Set `DEALORA_API_URL` separately in each site's build environment to the shared API base URL (for example, `https://api.dealora.com`). No Netlify deployment is triggered by builds, pull requests or merges; deployment remains manual-only.

## API CORS

Configure the API `Cors:AllowedOrigins` with the exact production origins:

- `https://www.dealora.com`
- `https://admin.dealora.com`
- `https://partner.dealora.com`

Do not use wildcard origins with bearer-token requests. Local API defaults allow ports 4200, 4300 and 4400.

## Authentication boundary

- Admin UI is independently built and hosted, but the security boundary is the API. Every administrative endpoint requires the Admin role.
- Vendor endpoints require the Vendor role and scope records using the signed `vendor_id` claim. Never trust a vendor ID supplied by the browser to determine ownership.
- Customer public endpoints expose only active, published offers.
- The Development-only demo login route must not be enabled in production. Use a trusted identity provider and HTTPS.

A separate folder and URL improve code ownership and deployment separation; they do not replace server-side authorization.
