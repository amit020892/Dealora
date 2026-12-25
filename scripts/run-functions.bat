@echo off
setlocal
cd /d "%~dp0..\src\backend\Dealora.Functions"
if not exist host.json (echo Dealora Functions project was not found.& exit /b 1)
where func >nul 2>nul
if errorlevel 1 (echo Azure Functions Core Tools v4 is required. Install it, then rerun this script.& exit /b 1)
func start
exit /b %errorlevel%
