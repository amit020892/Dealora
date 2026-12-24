@echo off
set ROOT=%~dp0..
dotnet run --project "%ROOT%\src\backend\Dealora.Api\Dealora.Api.csproj"
exit /b %errorlevel%
