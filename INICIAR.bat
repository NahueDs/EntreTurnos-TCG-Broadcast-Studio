@echo off
setlocal
cd /d "%~dp0"
title Entre Turnos - TCG Broadcast Studio
if exist "runtime\node.exe" (
  "runtime\node.exe" --use-system-ca studio\server.js --open
) else (
  node --use-system-ca studio\server.js --open
)
echo.
echo El estudio se ha cerrado. Los cambios quedaron guardados en studio-data.
pause
