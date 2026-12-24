# Vendor invitation and approval workflow

## Lifecycle

1. An authenticated Admin sends an invitation from the Admin Portal. Invitations are bound to one email address, expire after 7 days, and can be consumed once.
2. The vendor opens the invitation in the Partner Portal and completes the registration form. The invited email is prefilled and cannot be changed. Passwords must be at least 12 characters.
3. The API stores the registration as `PendingValidation` and immediately responds with: **"Your registration has been submitted and is awaiting approval."**
4. A hosted background processor checks queued applications every 15 seconds. It validates required business/contact fields, email syntax, phone digit count (10–15), city, and duplicate vendor/application email.
5. Failed applications are marked `ValidationFailed` with reasons; they are not sent for approval.
6. Successful applications become `ValidatedAwaitingNotification`. The processor sends an email to the configured admin review address with a one-time, 48-hour approval link. After successful delivery the application is `AwaitingAdminApproval`.
7. The link opens the Admin Portal. An administrator must sign in with the Admin role and explicitly approve the application. The link is one-time and expires after 48 hours.
8. Approval creates an `Approved` vendor account, transfers the PBKDF2 password hash, and sends an approval email to the vendor. Only approved vendor accounts can sign in and create offers.
9. Vendor offer endpoints still verify both the signed Vendor role and the matching `vendor_id` claim, and re-check the vendor's database status.

## Automated validation rules

| Rule | Result |
|---|---|
| Business and contact names contain at least 2 characters | Required |
| Email has valid address syntax | Required |
| Phone has 10–15 digits after punctuation is removed | Required |
| Business city is supplied | Required |
| Email is not already registered or in another active application | Required |
| Invitation token is valid, email-matched, unused and within 7 days | Required |
| Password is at least 12 characters | Required; stored as PBKDF2-HMAC-SHA256 hash |
| Admin approval | Always manual; automation never grants approval |

These checks are initial onboarding hygiene checks, not legal/KYC verification. Before production launch, add GSTIN/PAN verification as appropriate, bank-account verification, business-document review, sanctions/fraud screening where legally applicable, audit trails, rate limits, and a documented manual exception process. Do not auto-approve solely because automated checks pass.

## Email and portal configuration

Configure these environment variables on the API host (use the platform's secret store; never commit credentials):

- `Email__SmtpHost`
- `Email__Port` (default 587)
- `Email__UseSsl` (default true)
- `Email__From`
- `Email__Username`
- `Email__Password`
- `Email__AdminReviewTo`
- `PortalUrls__Admin`
- `PortalUrls__Partner`
- `Authentication__VendorSigningKey` (at least 32 random bytes; production secret)

Local portal URLs default to ports 4300 (Admin) and 4400 (Partner). The development environment can use the local demo signing key for vendor tokens. Production must set a dedicated strong vendor signing key and use HTTPS. Admin authentication remains protected by the configured Admin identity provider.

If SMTP is unavailable, invitation creation returns an error and removes the unused invitation. A validated registration remains queued for admin email notification and is retried by the background processor; it is not made approvable until notification succeeds. Vendor approval is durable even if the vendor confirmation email is temporarily unavailable; resend support should be added before production.

## API routes

- `POST /api/v1/admin/vendor-onboarding/invitations` — Admin invite
- `GET /api/v1/admin/vendor-onboarding/applications` — Admin review queue
- `POST /api/v1/admin/vendor-onboarding/approve` — Admin approval using the emailed one-time token
- `POST /api/v1/admin/vendor-onboarding/reject` — Admin rejection using the emailed one-time token
- `POST /api/v1/vendor-onboarding/register` — public invitation registration
- `POST /api/v1/vendor-onboarding/login` — approved vendor sign-in

SQLite demo startup creates or upgrades the onboarding tables and vendor password-hash column. SQL Server production deployments must add/apply a provider-specific EF Core migration for these new entities and the `Vendors.PasswordHash` column before switching providers.
