# Dealora Azure Functions

.NET 10 isolated-worker Azure Functions for asynchronous and scheduled Dealora processing.

## Current function

- `ProcessVendorApplications`: runs every minute and calls the same `VendorApplicationBatchProcessor` service used by the API's local development worker.
- Handles automated vendor-application validation and retryable notification delivery for vendor approval/admin review.
- Uses the shared `DealoraDbContext` and `IDealoraEmailSender`; business rules are not duplicated in the Functions project.

The ASP.NET Core API remains the public REST API for Angular and React Native clients. This Functions app is a background-processing host, not a replacement HTTP API. Swagger/OpenAPI and JWT endpoint policies remain in the API.

## Local development

Requirements:
- .NET 10 SDK
- Azure Functions Core Tools v4
- Azurite (TimerTrigger requires Azure Storage; use the Azurite emulator locally)

Copy `local.settings.example.json` to `local.settings.json`, then configure SMTP and database values. Do not commit `local.settings.json` or production secrets.

From this directory:

    func start

The default local database path points to the API demo SQLite database. Ensure the API has initialized the database before running the Function. For production, configure `Database__Provider=SqlServer` and a secure SQL Server connection string.

## Production deployment configuration

Configure these Function App application settings in Azure:

- `FUNCTIONS_WORKER_RUNTIME=dotnet-isolated`
- `AzureWebJobsStorage` using a secured Azure Storage account
- `Database__Provider=SqlServer`
- `ConnectionStrings__DefaultConnection` using Key Vault references or another managed secret source
- `Email__SmtpHost`, `Email__Port`, `Email__UseSsl`, `Email__Username`, `Email__Password`, `Email__From`, `Email__AdminReviewTo`
- `PortalUrls__Admin` and `PortalUrls__Partner`

Use managed identity and Key Vault references where supported. Do not place credentials in source control or local app settings committed to Git.

## Avoid duplicate processing

When the Function App is deployed and its timer is enabled, set the API App Service setting:

    VendorProcessing__Mode=Functions

The API then stops its 15-second in-process vendor worker while continuing to serve HTTP requests. The Function App becomes the only production host for the vendor batch processor. If the setting is omitted, the API defaults to `Api` mode for local/demo development.

The timer uses Azure's monitored timer trigger and a one-minute schedule. Do not run multiple independent API polling workers alongside the Function timer in production.

## Database ownership

The API remains responsible for database schema initialization/migrations. Deploy the API and apply the database schema before enabling this Function App. The Function uses the same EF Core DbContext and connection string; it does not create a second database or a separate data model.
