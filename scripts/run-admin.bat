@echo off
set ROOT=%~dp0..
set WEB=%ROOT%\src\web\dealora-admin
echo globalThis.DEALORA_API_URL = "http://localhost:5000";> "%WEB%\src\assets\config.js"
pushd "%WEB%"
call npm start
set RESULT=%errorlevel%
popd
exit /b %RESULT%
