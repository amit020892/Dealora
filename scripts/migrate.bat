@echo off
set ROOT=%~dp0..
where dotnet-ef >nul 2>nul
if errorlevel 1 dotnet tool install --global dotnet-ef --version 10.*
if errorlevel 1 exit /b 1
dotnet ef database update --project "%ROOT%\src\backend\Dealora.Api\Dealora.Api.csproj" --startup-project "%ROOT%\src\backend\Dealora.Api\Dealora.Api.csproj"
exit /b %errorlevel%
