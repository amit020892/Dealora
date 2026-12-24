@echo off
setlocal
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0setup.ps1"
set RESULT=%errorlevel%
if not "%RESULT%"=="0" (
  echo.
  echo Dealora setup failed. Review the message above.
)
exit /b %RESULT%
