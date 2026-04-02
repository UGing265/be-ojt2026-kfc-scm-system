@echo off
title Launching Microservices Supply Chain

echo ======================================================
echo   KFC Supply Chain Management System - Startup Script
echo ======================================================

echo.
echo [1/4] Dang khoi dong Authentication Service...
start "Authentication Service" cmd /k "dotnet watch run --project .\Services\Authentication\Authentication.Presentation\Authentication.Presentation.csproj"

timeout /t 3 /nobreak > nul

echo [2/4] Dang khoi dong Inventory Service...
start "Inventory Service" cmd /k "dotnet watch run --project .\Services\Inventory\Inventory.Presentation\Inventory.Presentation.csproj"

timeout /t 3 /nobreak > nul

echo [3/4] Dang khoi dong Gateway API...
start "Gateway API" cmd /k "dotnet watch run --project .\GatewayAPI\GatewayAPI.csproj"

timeout /t 3 /nobreak > nul

echo [4/4] Dang khoi dong Gateway API...
start "System Maintenance" cmd /k "dotnet watch run --project .\Services\System\System.Presentation\System.Presentation.csproj"

echo.
echo ======================================================
echo   Tat ca cac dich vu dang duoc khoi chay!
echo   Cac cua so lenh moi da duoc mo.
echo ======================================================
echo Nhan phim bat ky de dong cua so nay.
pause > nul
