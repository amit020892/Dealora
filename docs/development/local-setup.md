# Local development

Requirements: .NET 10 SDK, Node.js LTS/npm and SQL Server LocalDB, Developer Edition or container.

Set `ConnectionStrings__DefaultConnection`. Example LocalDB connection: `Server=(localdb)\\mssqllocaldb;Database=Dealora;Trusted_Connection=True;TrustServerCertificate=True`.

For protected routes set `Authentication__Authority` and `Authentication__Audience` to the trusted JWT issuer and audience. Never commit credentials.

Commands:
- `dotnet restore src/backend/Dealora.Api/Dealora.Api.csproj`
- `dotnet ef database update --project src/backend/Dealora.Api --startup-project src/backend/Dealora.Api`
- `dotnet run --project src/backend/Dealora.Api`
- `cd src/web/dealora-customer && npm install && npm start`

The API seeds sample categories/offers on first run. Angular defaults to `http://localhost:5000`; configure the API URL for your local environment.
