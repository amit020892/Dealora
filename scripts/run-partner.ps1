$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
$web=Join-Path $root 'src/web/dealora-customer'
Set-Content -Path (Join-Path $web 'src/assets/config.js') -Value 'globalThis.DEALORA_API_URL = "http://localhost:5000";' -Encoding utf8
Push-Location $web
try { npm run start:partner; if($LASTEXITCODE -ne 0){exit $LASTEXITCODE} } finally { Pop-Location }
