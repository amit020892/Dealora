# Access control baseline

- **Customer:** anonymous reads only for published categories and active offers. Checkout, profile and voucher actions require authenticated customer identity.
- **Partner:** authenticated users linked to an approved vendor. All offer writes are scoped to that vendor.
- **Admin:** no anonymous access and no public admin registration. Admin API routes require authentication and the Admin role. Provision admin identities out-of-band; never grant roles from public registration.

UI route guards are usability controls, not security boundaries. Enforce authorization in API endpoints and application services. Audit privileged changes, use MFA at the identity provider, rotate secrets and apply least privilege.

The starter API uses JWT bearer authentication and role claims. Configure a trusted issuer and audience before deploying protected operations.
