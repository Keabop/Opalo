param(
    [string]$Configuration = "Debug",
    [string]$Platform = "x64"
)

$dotnet = "D:\dotnet\dotnet.exe"
if (-not (Test-Path $dotnet)) {
    $dotnet = "dotnet"
}

Write-Host "=========================================" -ForegroundColor Cyan
Write-Host " Compilando Opalo ($Configuration|$Platform)" -ForegroundColor Cyan
Write-Host "=========================================" -ForegroundColor Cyan

# Cerrar instancias en ejecucion para liberar archivos dll
# Primero la app principal: el Watchdog detecta su cierre y restaura la barra de tareas/area de trabajo.
Get-Process -Name "Opalo", "Opalo.UI.WinUI", "Opalo*" -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
$watchdog = Get-Process -Name "Opalo.Watchdog" -ErrorAction SilentlyContinue
if ($watchdog) { $watchdog | Wait-Process -Timeout 5 -ErrorAction SilentlyContinue }
Get-Process -Name "Opalo.Watchdog" -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Milliseconds 800

# Compilar UI WinUI
Write-Host "`n>> Compilando Opalo.UI.WinUI..." -ForegroundColor Yellow
& $dotnet build src/Opalo/Opalo.UI.WinUI/Opalo.UI.WinUI.csproj -c $Configuration -p:Platform=$Platform
if ($LASTEXITCODE -ne 0) {
    Write-Error "Fallo en compilacion de Opalo.UI.WinUI"
    exit $LASTEXITCODE
}

# Compilar Core Opalo
Write-Host "`n>> Compilando Opalo Core..." -ForegroundColor Yellow
& $dotnet build src/Opalo/Opalo/Opalo.csproj -c $Configuration -p:Platform=$Platform
if ($LASTEXITCODE -ne 0) {
    Write-Error "Fallo en compilacion de Opalo Core"
    exit $LASTEXITCODE
}

# Compilar Watchdog (restaura la barra de Windows si el Core muere con el dock activo)
Write-Host "`n>> Compilando Watchdog..." -ForegroundColor Yellow
& $dotnet build src/Opalo/Opalo.Utility.Watchdog/Opalo.Utility.Watchdog.csproj -c Debug
if ($LASTEXITCODE -ne 0) {
    Write-Error "Fallo en compilacion de Watchdog"
    exit $LASTEXITCODE
}

# Configurar plugins en el Core
$coreDir = Join-Path $PSScriptRoot "src\Opalo\Opalo\bin\$Platform\$Configuration\net9.0-windows10.0.18362.0"
$pluginsDir = Join-Path $coreDir "plugins"
if (!(Test-Path $pluginsDir)) { New-Item -ItemType Directory -Path $pluginsDir -Force | Out-Null }

# Sincronizar assets HTML5 de widgets de escritorio
$webWidgetsSrc = Join-Path $PSScriptRoot "src\Opalo\Opalo\assets\web_widgets"
$webWidgetsDest = Join-Path $coreDir "assets\web_widgets"
if (Test-Path $webWidgetsSrc) {
    if (!(Test-Path $webWidgetsDest)) { New-Item -ItemType Directory -Path $webWidgetsDest -Force | Out-Null }
    # Copy the contents, not the folder: copying the folder onto an existing one nests web_widgets\web_widgets.
    Copy-Item "$webWidgetsSrc\*" "$webWidgetsDest" -Recurse -Force
}

# 1. UI WinUI
$uiDir = (Resolve-Path (Join-Path $PSScriptRoot "src\Opalo\Opalo.UI.WinUI\bin\$Platform\$Configuration\net9.0-windows10.0.22621.0")).Path
$pluginUiDir = Join-Path $pluginsDir "UI"
if (!(Test-Path $pluginUiDir)) {
    New-Item -ItemType Junction -Path $pluginUiDir -Target $uiDir | Out-Null
}

# 2. MPV Video Player
$mpvExtra = Join-Path $PSScriptRoot "plugins_extra\mpv"
$pluginMpvDir = Join-Path $pluginsDir "mpv"
if ((Test-Path $mpvExtra) -and !(Test-Path $pluginMpvDir)) {
    Copy-Item "$mpvExtra" "$pluginMpvDir" -Recurse -Force
}

# 3. WebView2 Web Player
$wv2Dir = Join-Path $PSScriptRoot "src\Opalo\Opalo.Player.WebView2\bin\$Platform\$Configuration\net472"
if (Test-Path $wv2Dir) {
    $wv2Full = (Resolve-Path $wv2Dir).Path
    $pluginWv2 = Join-Path $pluginsDir "webview2"
    if (!(Test-Path $pluginWv2)) {
        New-Item -ItemType Junction -Path $pluginWv2 -Target $wv2Full | Out-Null
    }
}

# 4. WMF Media Foundation Player
$wmfDir = Join-Path $PSScriptRoot "src\Opalo\Opalo.Player.Wmf\bin\$Configuration\net472"
if (Test-Path $wmfDir) {
    $pluginWmf = Join-Path $pluginsDir "wmf"
    if (!(Test-Path $pluginWmf)) {
        New-Item -ItemType Directory -Path $pluginWmf -Force | Out-Null
        Copy-Item "$wmfDir\*" "$pluginWmf" -Recurse -Force
        if (Test-Path (Join-Path $pluginWmf "Opalo.Player.Wmf.exe")) {
            Copy-Item (Join-Path $pluginWmf "Opalo.Player.Wmf.exe") (Join-Path $pluginWmf "Opalo.PlayerWmf.exe") -Force
        }
    }
}

# 5. Watchdog Utility
$watchdogDir = Join-Path $PSScriptRoot "src\Opalo\Opalo.Utility.Watchdog\bin\Debug\net472"
if (Test-Path $watchdogDir) {
    $pluginWatchdog = Join-Path $pluginsDir "Watchdog"
    if (!(Test-Path $pluginWatchdog)) {
        New-Item -ItemType Directory -Path $pluginWatchdog -Force | Out-Null
    }
    Copy-Item "$watchdogDir\*" "$pluginWatchdog" -Recurse -Force
    if (Test-Path (Join-Path $pluginWatchdog "Opalo.Utility.Watchdog.exe")) {
        Copy-Item (Join-Path $pluginWatchdog "Opalo.Utility.Watchdog.exe") (Join-Path $pluginWatchdog "Opalo.Watchdog.exe") -Force
    }
}

Write-Host "`n[OK] Compilacion y plugins configurados con exito!" -ForegroundColor Green
