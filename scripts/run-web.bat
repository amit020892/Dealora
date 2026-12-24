@echo off
set ROOT=%~dp0..
pushd "%ROOT%\src\web\dealora-customer"
call npm start
set RESULT=%errorlevel%
popd
exit /b %RESULT%
