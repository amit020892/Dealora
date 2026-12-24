# Separate portal hosting

Dealora's customer, admin and vendor frontends are separate Angular build targets. Host each output as its own static site and use one shared API.

| Site | Build command | Publish directory | Suggested hostname |
|---|---|---|---|
| Customer | `npm run build:customer` | `dist/dealora-customer` | `www.dealora.com` |
| Admin | `npm run build:admin` | `dist/dealora-admin` | `admin.dealora.com` |
| Vendor | `npm run build:partner` | `dist/dealora-partner` | `partner.dealora.com` |

All builds run from `src/web/dealora-customer`. For Netlify, create three separate sites connected to the same repository and select the matching configuration file:

- Customer: `netlify.toml`
- Admin: `netlify.admin.toml`
- Vendor: `netlify.partner.toml`

Set `DEALORA_API_URL` in each site's build environment to the shared API base URL (for example, `https://api.dealora.com`). The build configuration writes this value into `src/assets/config.js`; do not put credentials or secrets in this file. The API must be deployed over HTTPS.

## API CORS

Configure the API's `Cors:AllowedOrigins` with the exact three production origins, e.g.:

- `https://www.dealora.com`
- `https://admin.dealora.com`
- `https://partner.dealora.com`

Do not use wildcard origins with bearer-token requests. Local defaults allow ports 4200, 4300 and 4400.

## Authentication boundary

- Admin UI is a separate static application, but the security boundary is the API. Every administrative API endpoint must continue to require the Admin role.
- Vendor endpoints require the Vendor role and scope records using the signed `vendor_id` claim. Never trust a vendor ID supplied by the browser to determine ownership.
- Customer public endpoints expose only active, published offers.
- The Development-only demo login route must not be enabled in production. Use a trusted identity provider and HTTPS.

A separate URL improves deployment and navigation separation; it does not replace server-side authorization.
