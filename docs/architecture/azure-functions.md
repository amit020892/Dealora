# Dealora Azure Functions and EF Core architecture

## Decision

Keep the ASP.NET Core .NET 10 API as the synchronous REST API consumed by the Angular portals and React Native app. Add a .NET 10 Azure Functions isolated-worker app for asynchronous and scheduled background work.

Azure Functions can host HTTP APIs and use EF Core, but moving the existing public REST surface into Functions would add migration risk without improving the current client contract. The API already provides route groups, JWT authorization, Swagger/OpenAPI and EF Core. The Functions host is therefore introduced first for work that benefits from timer/event-driven execution.

## Current implementation

- Project: `src/backend/Dealora.Functions`
- Runtime: Azure Functions v4, .NET 10 isolated worker
- Persistence: shared `DealoraDbContext` and the API's EF Core SQLite/SQL Server providers
- Current trigger: `ProcessVendorApplications`, scheduled once per minute
- Shared workflow: `VendorApplicationBatchProcessor`, used by both the local API BackgroundService and the Functions timer
- Email: shared `IDealoraEmailSender` abstraction

This avoids copying validation, token hashing, notification and retry rules into a second project.

## Hosting modes

### Local/demo

The API uses `VendorProcessing:Mode=Api` by default and runs the 15-second BackgroundService. This keeps the current zero-setup demo behavior.

### Azure production

1. Deploy the API and apply its EF Core database migrations.
2. Deploy the Function App and configure its SQL Server connection, Azure Storage and email settings.
3. Verify the timer is healthy and test a controlled vendor-application workflow.
4. Set the API App Service setting `VendorProcessing__Mode=Functions`.
5. Confirm only the Function App processes vendor applications and approval notifications.

If the mode is `Functions`, the API does not register its in-process worker. This prevents duplicate processing when the Function App is active.

## Security and operations

- Store database and SMTP credentials in Azure Key Vault or managed secret references.
- Use managed identity for Azure Storage and Key Vault access where supported.
- Enable Application Insights and alerts for function failures, timer delays and repeated email failures.
- Timer execution is monitored by Azure Storage; configure a production Storage account.
- The Function App uses the same DB tables and email settings as the API. It does not expose public HTTP routes or bypass API JWT authorization.
- Keep API schema migrations owned by the API deployment pipeline. Deploy the schema before enabling timer processing.

## Next candidates

After this first vertical slice is validated, move independent asynchronous tasks into Functions one at a time: voucher expiry reminders, booking reminders, payment reconciliation jobs, email notifications and scheduled reporting. Payment state transitions must remain server-authoritative and idempotent.
