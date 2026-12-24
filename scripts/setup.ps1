$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot

function Refresh-Path {
    $machinePath = [Environment]::GetEnvironmentVariable('Path', 'Machine')
    $userPath = [Environment]::GetEnvironmentVariable('Path', 'User')
    $env:Path = @($machinePath, $userPath) -join ';'
}

function Install-WithWinget([string]$PackageId, [string]$DisplayName) {
    if (-not (Get-Command winget -ErrorAction SilentlyContinue)) {
        throw "Cannot install $DisplayName automatically because winget is unavailable. Install or update Microsoft App Installer, then rerun scripts/setup.ps1 (or setup.bat)."
    }

    Write-Host "Installing $DisplayName..." -ForegroundColor Cyan
    winget install --id $PackageId --exact --source winget --silent --accept-package-agreements --accept-source-agreements
    if ($LASTEXITCODE -ne 0) {
        throw "winget could not install $DisplayName (exit code $LASTEXITCODE). Install it manually and rerun setup."
    }
    Refresh-Path
}

# Ensure the .NET 10 SDK is available (a newer SDK alone is not sufficient).
$hasDotNet10 = $false
if (Get-Command dotnet -ErrorAction SilentlyContinue) {
    $sdks = dotnet --list-sdks
    $hasDotNet10 = [bool]($sdks | Where-Object { $_ -match '^10\.' })
}
if (-not $hasDotNet10) {
    Install-WithWinget 'Microsoft.DotNet.SDK.10' '.NET 10 SDK'
}

# Angular requires a supported Node.js runtime and npm.
$hasSupportedNode = $false
if (Get-Command node -ErrorAction SilentlyContinue -and (Get-Command npm -ErrorAction SilentlyContinue)) {
    $nodeMajor = [int]((node --version).TrimStart('v').Split('.')[0])
    $hasSupportedNode = $nodeMajor -ge 22
}
if (-not $hasSupportedNode) {
    Install-WithWinget 'OpenJS.NodeJS.LTS' 'Node.js LTS (22 or newer)'
}

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw '.NET SDK installation completed, but dotnet is not on PATH. Close and reopen the terminal, then rerun setup.'
}
if (-not (Get-Command npm -ErrorAction SilentlyContinue)) {
    throw 'Node.js installation completed, but npm is not on PATH. Close and reopen the terminal, then rerun setup.'
}

$sdks = dotnet --list-sdks
if (-not ($sdks | Where-Object { $_ -match '^10\.' })) {
    throw '.NET 10 SDK was not detected. Close and reopen the terminal, then rerun setup.'
}
$nodeMajor = [int]((node --version).TrimStart('v').Split('.')[0])
if ($nodeMajor -lt 22) {
    throw "Node.js 22 or newer is required; detected $(node --version)."
}

Write-Host 'Restoring .NET packages...' -ForegroundColor Cyan
dotnet restore (Join-Path $root 'src/backend/Dealora.Api/Dealora.Api.csproj')
if ($LASTEXITCODE -ne 0) { throw 'dotnet restore failed.' }

foreach ($app in @('dealora-customer', 'dealora-admin', 'dealora-partner')) {
    Write-Host "Installing Angular packages for $app..." -ForegroundColor Cyan
    Push-Location (Join-Path $root "src/web/$app")
    try {
        npm install
        if ($LASTEXITCODE -ne 0) { throw "npm install failed for $app." }
    }
    finally {
        Pop-Location
    }
}

Write-Host 'Dealora setup complete. You can now run scripts/run-api.ps1 and scripts/run-web.ps1.' -ForegroundColor Green
