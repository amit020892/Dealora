@echo off
set ROOT=%~dp0..
set ASPNETCORE_ENVIRONMENT=Development
dotnet run --project "%ROOT%\src\backend\Dealora.Api\Dealora.Api.csproj"
exit /b %errorlevel%
