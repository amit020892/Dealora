$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
if(-not(Get-Command dotnet -ErrorAction SilentlyContinue)){throw '.NET 10 SDK is required.'}
if(-not(Get-Command npm -ErrorAction SilentlyContinue)){throw 'Node.js LTS and npm are required.'}
dotnet restore (Join-Path $root 'src/backend/Dealora.Api/Dealora.Api.csproj');if($LASTEXITCODE -ne 0){throw 'dotnet restore failed.'}
Push-Location (Join-Path $root 'src/web/dealora-customer')
try{npm install;if($LASTEXITCODE -ne 0){throw 'npm install failed.'}}finally{Pop-Location}
Write-Host 'Dealora setup complete.' -ForegroundColor Green
