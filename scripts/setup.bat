@echo off
set ROOT=%~dp0..
where dotnet >nul 2>nul || (echo .NET 10 SDK required.& exit /b 1)
where npm >nul 2>nul || (echo Node.js LTS and npm required.& exit /b 1)
dotnet restore "%ROOT%\src\backend\Dealora.Api\Dealora.Api.csproj" || exit /b 1
pushd "%ROOT%\src\web\dealora-customer"
call npm install
set RESULT=%errorlevel%
popd
exit /b %RESULT%
