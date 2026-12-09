@echo off
title HACKSEEK Installer
cd /d "%~dp0"

echo.
echo   HACKSEEK . DSH Desktop 1.3.8
echo   Checking base app - deploying skills - launching
echo.

powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0install\install-hackseek.ps1"

if errorlevel 1 (
  echo.
  echo [FAILED] Installation did not finish. See the messages above.
) else (
  echo.
  echo [DONE] You can close this window.
)

pause
