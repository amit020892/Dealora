$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
Push-Location (Join-Path $root 'src/web/dealora-customer')
try{npm start;if($LASTEXITCODE -ne 0){exit $LASTEXITCODE}}finally{Pop-Location}
