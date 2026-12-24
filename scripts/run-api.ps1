$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
$previousEnvironment=$env:ASPNETCORE_ENVIRONMENT
$env:ASPNETCORE_ENVIRONMENT='Development'
try {
    dotnet run --project (Join-Path $root 'src/backend/Dealora.Api/Dealora.Api.csproj')
    if($LASTEXITCODE -ne 0){exit $LASTEXITCODE}
}
finally {
    $env:ASPNETCORE_ENVIRONMENT=$previousEnvironment
}
