@echo off
setlocal EnableExtensions EnableDelayedExpansion
chcp 65001 >nul
cd /d "%~dp0"

title Elyndor Launcher
echo.
echo ========================================
echo            ELYNDOR LAUNCHER
echo ========================================
echo.

for /f "usebackq delims=" %%V in (`powershell.exe -NoProfile -Command "(Get-CimInstance Win32_Processor).VirtualizationFirmwareEnabled"`) do set "VIRTUALIZATION=%%V"
if /I not "%VIRTUALIZATION%"=="True" (
    echo [ERROR] Hardware virtualization is disabled.
    echo Enable SVM Mode in BIOS: OC ^> CPU Features ^> SVM Mode ^> Enabled.
    echo Then restart Windows and run this file again.
    echo.
    pause
    exit /b 1
)

where docker.exe >nul 2>&1
if errorlevel 1 (
    echo [ERROR] Docker CLI was not found.
    echo Install Docker Desktop and run this file again.
    pause
    exit /b 1
)

docker info >nul 2>&1
if errorlevel 1 (
    set "DOCKER_DESKTOP=C:\Program Files\Docker\Docker\Docker Desktop.exe"
    if not exist "!DOCKER_DESKTOP!" (
        echo [ERROR] Docker Desktop executable was not found.
        pause
        exit /b 1
    )

    echo [1/4] Starting Docker Desktop...
    start "" "!DOCKER_DESKTOP!"
    echo       Waiting for Docker Engine...
    for /L %%I in (1,1,60) do (
        docker info >nul 2>&1 && goto docker_ready
        timeout /t 2 /nobreak >nul
    )

    echo [ERROR] Docker Engine did not start within two minutes.
    echo Open Docker Desktop to see its diagnostic message.
    pause
    exit /b 1
)

:docker_ready
echo [2/4] Starting PostgreSQL...
docker compose up -d --wait postgres
if errorlevel 1 (
    echo [ERROR] PostgreSQL container failed to start.
    docker compose ps
    pause
    exit /b 1
)

set "DOTNET_EXE=C:\Program Files\dotnet\dotnet.exe"
if not exist "%DOTNET_EXE%" (
    echo [ERROR] .NET SDK was not found at %DOTNET_EXE%.
    pause
    exit /b 1
)

echo [3/4] Starting Elyndor API on http://localhost:5080 ...
start "Elyndor API" powershell.exe -NoExit -ExecutionPolicy Bypass -Command "Set-Location -LiteralPath '%~dp0'; & '%DOTNET_EXE%' run --project 'src\Elyndor.Api'"

echo       Waiting for Elyndor API...
for /L %%I in (1,1,45) do (
    curl.exe --fail --silent http://localhost:5080/health >nul 2>&1 && goto api_ready
    timeout /t 2 /nobreak >nul
)
echo [ERROR] Elyndor API did not become ready. Check the Elyndor API window.
pause
exit /b 1

:api_ready
echo [4/4] Starting Elyndor frontend on http://localhost:5173 ...
start "Elyndor Frontend" powershell.exe -NoExit -ExecutionPolicy Bypass -Command "Set-Location -LiteralPath '%~dp0frontend'; & npm.cmd run dev -- --host 0.0.0.0"

where cloudflared.exe >nul 2>&1
if errorlevel 1 (
    echo.
    echo Elyndor is starting locally: http://localhost:5173
    echo Install cloudflared to open it from Telegram:
    echo   winget install Cloudflare.cloudflared
) else (
    echo Starting a temporary HTTPS tunnel for Telegram...
    timeout /t 3 /nobreak >nul
    start "Elyndor HTTPS Tunnel" powershell.exe -NoExit -ExecutionPolicy Bypass -Command "cloudflared tunnel --protocol http2 --url http://localhost:5173"
    echo Copy the trycloudflare.com URL from the tunnel window into BotFather.
)

echo.
echo Elyndor services have been launched in separate windows.
echo Close those windows when you finish testing.
echo To stop PostgreSQL later, run: docker compose down
echo.
pause
