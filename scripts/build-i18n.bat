@echo off
setlocal
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0build-i18n.ps1" -Sync
if errorlevel 1 exit /b %errorlevel%
