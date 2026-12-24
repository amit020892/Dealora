# Access control baseline

- **Customer:** anonymous reads only for active categories and published offers. Profile, checkout and voucher actions will require customer identity.
- **Admin:** agent, vendor, offer and moderation APIs require an authenticated JWT with the `Admin` role. There is no public admin registration.
- **Vendor:** partner APIs require an authenticated JWT with the `Vendor` role and a `vendor_id` claim matching the vendor record. Vendor offer queries and submissions are scoped to that vendor. Only Approved vendors can submit offers.

The Angular workspaces accept a bearer token issued by a trusted identity provider. The repository intentionally contains no shared demo passwords, role-granting public registration endpoint or signing secret. Configure JWT authority and audience in API settings/environment variables and provision roles out-of-band.

UI visibility and route selection are usability features, not security boundaries. Enforce authorization in the API. Before production, add MFA, audit records for privileged changes, token lifetime/rotation policies, rate limiting and least-privilege operations.
