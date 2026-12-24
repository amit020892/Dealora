@echo off
set ROOT=%~dp0..
echo globalThis.DEALORA_API_URL = "http://localhost:5000";> "%ROOT%\src\web\dealora-customer\src\assets\config.js"
pushd "%ROOT%\src\web\dealora-customer"
call npm run start:partner
set RESULT=%errorlevel%
popd
exit /b %RESULT%
