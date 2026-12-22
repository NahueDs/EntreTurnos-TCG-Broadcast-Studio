@echo off
setlocal
cd /d "%~dp0"
title Entre Turnos - Modo red local
if exist "runtime\node.exe" (
  "runtime\node.exe" --use-system-ca studio\server.js --lan --open
) else (
  node --use-system-ca studio\server.js --lan --open
)
echo.
pause
