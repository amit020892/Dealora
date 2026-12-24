[CmdletBinding()]
param([switch]$Sync)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$script = Join-Path $root 'scripts/i18n/build.mjs'
if (-not (Get-Command node -ErrorAction SilentlyContinue)) {
    throw 'Node.js 22 or newer is required. Run scripts/setup.ps1 first.'
}
$arguments = @($script)
if ($Sync) { $arguments += '--sync' }
Write-Host 'Validating Dealora translation resources...' -ForegroundColor Cyan
node @arguments
if ($LASTEXITCODE -ne 0) { throw "i18n build failed with exit code $LASTEXITCODE." }
Write-Host 'Dealora localized build completed.' -ForegroundColor Green
