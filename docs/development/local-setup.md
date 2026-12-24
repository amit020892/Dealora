# Local setup

## Requirements

- .NET 10 SDK
- Node.js 22+ and npm
- Windows PowerShell for the helper scripts (or run the commands below manually)

No SQL Server or PostgreSQL installation is required.

## Quick start

From the repository root:

```powershell
./scripts/setup.ps1
```

Start the API and customer web app in separate terminals:

```powershell
./scripts/run-api.ps1
./scripts/run-web.ps1
```

The API creates and seeds the SQLite file automatically. By default it is created as `dealora.db` in the API working directory. The web app uses built-in demo data by default. To make it call the local API, edit `src/web/dealora-customer/src/assets/config.js`:

```js
globalThis.DEALORA_API_URL = "http://localhost:5000";
```

## Useful endpoints

- API health: `http://localhost:5000/api/v1/health`
- Categories: `http://localhost:5000/api/v1/categories`
- Offers: `http://localhost:5000/api/v1/offers`
- Swagger: `http://localhost:5000/swagger`

If the API reports a different local URL, use that URL in the config file.

## Reset demo data

Stop the API, delete `src/backend/Dealora.Api/dealora.db`, then start the API again. The database and sample catalogue are recreated.

## Database provider override

SQLite is the default. SQL Server can be selected by setting `Database__Provider=SqlServer` and supplying `ConnectionStrings__DefaultConnection`. SQL Server uses the checked-in SQL Server migrations. Do not point SQLite at the SQL Server migration history; SQLite currently uses `EnsureCreated` for a fresh demo database.
