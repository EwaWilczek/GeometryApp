@echo off
echo ========================================
echo  URUCHAMIANIE RESOURCE MANAGER SYSTEM
echo ========================================
echo.

cd /d "%~dp0"

echo [1/3] Przywracanie pakietow NuGet...
dotnet restore
if %errorlevel% neq 0 (
    echo BLAD: Nie udalo sie przywrocic pakietow!
    pause
    exit /b 1
)

echo.
echo [2/3] Budowanie projektu...
dotnet build
if %errorlevel% neq 0 (
    echo BLAD: Nie udalo sie zbudowac projektu!
    pause
    exit /b 1
)

echo.
echo [3/3] Uruchamianie aplikacji...
echo.
echo Uruchamianie API (port 7001)...
start "Resource Manager API" cmd /k "cd src\ResourceManager.API && dotnet run"

timeout /t 5 /nobreak > nul

echo Uruchamianie UI (port 7002)...
start "Resource Manager UI" cmd /k "cd src\ResourceManager.UI && dotnet run"

echo.
echo ========================================
echo  APLIKACJA URUCHOMIONA!
echo ========================================
echo.
echo API Swagger: https://localhost:7001/swagger
echo UI:          https://localhost:7002
echo.
echo Aby zatrzymac aplikacje, zamknij okna terminali.
echo.
pause
