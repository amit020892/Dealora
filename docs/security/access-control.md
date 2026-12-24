# Access control baseline

- **Customer:** anonymous reads only for active categories and published offers. Profile, checkout and voucher actions will require customer identity.
- **Admin:** agent, vendor, offer and moderation APIs require an authenticated JWT with the `Admin` role. There is no public admin registration.
- **Vendor:** accounts can only be created from a single-use, seven-day admin invitation. Registration passwords are stored using PBKDF2-HMAC-SHA256. Background validation never approves an account; an Admin must use a single-use, 48-hour email approval link. Vendor login is enabled only after approval and issues a short-lived Vendor JWT. Partner APIs require the Vendor role and matching `vendor_id` claim, and re-check that the vendor is still Approved before offer submission.

The Angular workspaces accept a bearer token issued by a trusted identity provider. The repository intentionally contains no shared demo passwords, role-granting public registration endpoint or signing secret. Configure JWT authority and audience in API settings/environment variables and provision roles out-of-band.

UI visibility and route selection are usability features, not security boundaries. Enforce authorization in the API. Before production, add MFA, audit records for privileged changes, token lifetime/rotation policies, rate limiting and least-privilege operations.
\n\nVendor invitations, application validation, approval tokens and email configuration are documented in [Vendor onboarding](../vendor-onboarding.md). Do not enable production registration until SMTP, the dedicated vendor signing key, HTTPS portal URLs and SQL Server migrations have been configured.\n