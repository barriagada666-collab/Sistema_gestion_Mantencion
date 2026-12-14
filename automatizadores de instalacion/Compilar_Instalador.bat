@echo off
setlocal
title Compilador de Instalador y Paquete Portable - Sistema de Gestion Mantencion (.NET 11)
cd /d "%~dp0"
where pwsh >nul 2>&1
if %errorlevel%==0 (
    pwsh -NoProfile -ExecutionPolicy Bypass -File "%~dp0Compilar_Instalador.ps1"
) else (
    powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Compilar_Instalador.ps1"
)
echo.
pause
