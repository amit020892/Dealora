$ErrorActionPreference = "Stop"
$functionsPath = Join-Path $PSScriptRoot "..\src\backend\Dealora.Functions"
if (-not (Test-Path (Join-Path $functionsPath "host.json"))) {
    throw "Dealora Functions project was not found: $functionsPath"
}
if (-not (Get-Command func -ErrorAction SilentlyContinue)) {
    throw "Azure Functions Core Tools v4 is required. Install it, then rerun this script."
}
Push-Location $functionsPath
try {
    func start
}
finally { Pop-Location }
