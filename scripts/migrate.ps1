param([switch]$AddMigration,[string]$Name='InitialCreate')
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
$project=Join-Path $root 'src/backend/Dealora.Api/Dealora.Api.csproj'
if(-not(Get-Command dotnet-ef -ErrorAction SilentlyContinue)){dotnet tool install --global dotnet-ef --version 10.*;if($LASTEXITCODE -ne 0){throw 'dotnet-ef installation failed.'}}
if($AddMigration){dotnet ef migrations add $Name --project $project --startup-project $project}else{dotnet ef database update --project $project --startup-project $project}
if($LASTEXITCODE -ne 0){throw 'EF Core migration operation failed.'}
