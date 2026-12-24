$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
dotnet run --project (Join-Path $root 'src/backend/Dealora.Api/Dealora.Api.csproj')
if($LASTEXITCODE -ne 0){exit $LASTEXITCODE}
