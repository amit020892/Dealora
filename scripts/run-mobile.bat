@echo off
setlocal
cd /d "%~dp0..\src\mobile\dealora-app"
if not exist package.json (echo Dealora mobile app was not found.& exit /b 1)
if not exist node_modules call npm install
if errorlevel 1 exit /b %errorlevel%
call npm run start
exit /b %errorlevel%
