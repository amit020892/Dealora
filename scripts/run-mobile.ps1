$ErrorActionPreference = "Stop"
$mobilePath = Join-Path $PSScriptRoot "..\src\mobile\dealora-app"
if (-not (Test-Path (Join-Path $mobilePath "package.json"))) { throw "Dealora mobile app not found: $mobilePath" }
Push-Location $mobilePath
try {
    if (-not (Test-Path "node_modules")) { npm install }
    npm run start
}
finally { Pop-Location }
