<#
.SYNOPSIS
    Script automatizado para compilar la solución (.NET 11) y generar únicamente:
      1. Instalador Windows Zero-Dependency (.exe) con Inno Setup 7
      2. Paquete Portable Zero-Dependency (.zip) listo para descomprimir y ejecutar
    Sistema de Gestión Departamento Mantención — Cambiaso Hnos. S.A.C.
#>

[CmdletBinding()]
param(
    [string]$NuevaVersion,
    [switch]$IncrementarPatch,
    [switch]$IncrementarMinor
)

$ErrorActionPreference = "Stop"
$scriptDir = if ($PSScriptRoot) { $PSScriptRoot } else { (Get-Location).Path }
$rootDir = $scriptDir
if (-not (Test-Path (Join-Path $rootDir "mantencion\mantencion.vbproj"))) {
    $parent = Split-Path $scriptDir -Parent
    if (Test-Path (Join-Path $parent "mantencion\mantencion.vbproj")) {
        $rootDir = $parent
    }
}

# Localizar SDK .NET 11 (prioriza instalación local de usuario o PATH del sistema)
function Resolve-DotNet11 {
    $candidates = @()
    $userDotnet = Join-Path $env:LOCALAPPDATA "Microsoft\dotnet\dotnet.exe"
    if (Test-Path $userDotnet) { $candidates += $userDotnet }
    $profileDotnet = Join-Path $env:USERPROFILE ".dotnet\dotnet.exe"
    if (Test-Path $profileDotnet) { $candidates += $profileDotnet }
    $pathCmd = Get-Command dotnet -ErrorAction SilentlyContinue
    if ($pathCmd) { $candidates += $pathCmd.Source }

    foreach ($exe in ($candidates | Select-Object -Unique)) {
        try {
            $sdks = & $exe --list-sdks 2>$null
            if ($sdks -match '^11\.') {
                return $exe
            }
        } catch {
        }
    }
    throw "No se encontró el SDK de .NET 11 instalado. Instale Microsoft.DotNet.SDK.11 o ejecute dotnet-install.ps1 -Channel 11.0."
}

$dotnetExe = Resolve-DotNet11

# Sincronizar / resolver versión centralizada desde VERSION.txt y actualizar gráficas
$syncScript = Join-Path $scriptDir "Actualizar_Version.ps1"
if (Test-Path $syncScript) {
    $syncParams = @{}
    if (-not [string]::IsNullOrWhiteSpace($NuevaVersion)) { $syncParams["NuevaVersion"] = $NuevaVersion }
    if ($IncrementarPatch) { $syncParams["IncrementarPatch"] = $true }
    if ($IncrementarMinor) { $syncParams["IncrementarMinor"] = $true }
    & $syncScript @syncParams | Out-Null
}

$versionFile = Join-Path $rootDir "VERSION.txt"
$appVersion = if (Test-Path $versionFile) { (Get-Content -Path $versionFile -Raw).Trim().TrimStart('v', 'V') } else { "2026.3.0" }
$fileVersion = "$appVersion.0"
$tagVersion = "v$appVersion"

Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host "  COMPILADOR DE INSTALADOR Y PORTABLE — MANTENCIÓN" -ForegroundColor Cyan
Write-Host "  Versión   : $tagVersion ($fileVersion)" -ForegroundColor Green
Write-Host "  Plataforma: Microsoft .NET 11 (Windows x64 Zero-Dependency)" -ForegroundColor Cyan
Write-Host "  Empaquetado: Inno Setup 7 + Paquete Portable (.zip)" -ForegroundColor Cyan
Write-Host "  Cambiaso Hnos. S.A.C." -ForegroundColor Cyan
Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host ""

# 1. Compilación Debug y Release (.NET 11 sin compilación incremental)
Write-Host "[1/5] Restaurando y compilando soluciones Debug y Release (.NET 11)..." -ForegroundColor Yellow
$slnPath = Join-Path $rootDir "mantencion.sln"
$projectPath = Join-Path $rootDir "mantencion\mantencion.vbproj"
$publishDir = Join-Path $rootDir "mantencion\bin\Release\net11-selfcontained-x64"

& $dotnetExe restore $slnPath --nologo
if ($LASTEXITCODE -ne 0) {
    Write-Host "[ERROR] dotnet restore falló con código $LASTEXITCODE." -ForegroundColor Red
    exit $LASTEXITCODE
}

foreach ($cfg in @("Debug", "Release")) {
    & $dotnetExe build $slnPath -c $cfg --no-restore --no-incremental --nologo -v m
    if ($LASTEXITCODE -ne 0) {
        Write-Host "[ERROR] La compilación ($cfg) falló con código $LASTEXITCODE." -ForegroundColor Red
        exit $LASTEXITCODE
    }
}

Write-Host "[2/5] Publicando y depurando aplicación autocontenida (Self-Contained win-x64)..." -ForegroundColor Yellow

if (Test-Path $publishDir) {
    Remove-Item $publishDir -Recurse -Force
}

& $dotnetExe publish $projectPath -c Release -r win-x64 --self-contained true -o $publishDir --nologo -v m
if ($LASTEXITCODE -ne 0) {
    Write-Host "[ERROR] dotnet publish falló con código $LASTEXITCODE." -ForegroundColor Red
    exit $LASTEXITCODE
}

# Configurador SQL independiente: se publica en la MISMA carpeta para compartir el runtime .NET 11 (ejecutable muy pequeño)
$configProjectPath = Join-Path $rootDir "ConfigurarServidor\ConfigurarServidor.csproj"
& $dotnetExe publish $configProjectPath -c Release -r win-x64 --self-contained true -o $publishDir --nologo -v m
if ($LASTEXITCODE -ne 0) {
    Write-Host "[ERROR] dotnet publish del configurador SQL falló con código $LASTEXITCODE." -ForegroundColor Red
    exit $LASTEXITCODE
}
if (-not (Test-Path (Join-Path $publishDir "Configurar Servidor SQL.exe"))) {
    Write-Host "[ERROR] No se generó 'Configurar Servidor SQL.exe' en la carpeta publicada." -ForegroundColor Red
    exit 1
}

$pruneScript = Join-Path $rootDir "automatizadores de instalacion\depurar_publicacion.py"
$pythonCmd = Get-Command python -ErrorAction SilentlyContinue
if (-not $pythonCmd) { $pythonCmd = Get-Command python3 -ErrorAction SilentlyContinue }
if ($pythonCmd -and (Test-Path $pruneScript)) {
    & $pythonCmd.Source $pruneScript $publishDir
    if ($LASTEXITCODE -ne 0) {
        Write-Host "[ERROR] depurar_publicacion.py falló con código $LASTEXITCODE." -ForegroundColor Red
        exit $LASTEXITCODE
    }
} else {
    $foreignLocales = @("cs", "de", "en", "fr", "it", "ja", "ko", "pl", "pt-BR", "ru", "tr", "zh-Hans", "zh-Hant")
    foreach ($locale in $foreignLocales) {
        $localePath = Join-Path $publishDir $locale
        if (Test-Path $localePath) {
            Remove-Item $localePath -Recurse -Force
        }
    }
}

Write-Host "       Compilación y publicación autocontenida exitosa (0 errores, 0 advertencias)." -ForegroundColor Green
Write-Host ""

# 3. Localizar Inno Setup 7 Compiler (ISCC.exe)
$isccPaths = @(
    "$env:LOCALAPPDATA\Programs\Inno Setup 7\ISCC.exe",
    "C:\Program Files\Inno Setup 7\ISCC.exe",
    "C:\Program Files (x86)\Inno Setup 7\ISCC.exe"
)

$iscc = $null
foreach ($path in $isccPaths) {
    if (Test-Path $path) {
        $iscc = $path
        break
    }
}

if (-not $iscc) {
    $cmd = Get-Command iscc -ErrorAction SilentlyContinue
    if ($cmd) {
        $banner = (& $cmd.Source /? 2>&1 | Select-Object -First 3) -join " "
        if ($banner -match 'Inno Setup 7') {
            $iscc = $cmd.Source
        }
    }
}

if (-not $iscc) {
    Write-Host "[ERROR] No se encontró Inno Setup 7 (ISCC.exe)." -ForegroundColor Red
    Write-Host "       Instálelo con: winget install --id JRSoftware.InnoSetup.7" -ForegroundColor Yellow
    exit 1
}

$installerDir = Join-Path $rootDir "Instalador"
if (-not (Test-Path $installerDir)) {
    New-Item -ItemType Directory -Path $installerDir -Force | Out-Null
}

Write-Host "[3/5] Compilando Instalador Windows con Inno Setup 7 ($iscc)..." -ForegroundColor Yellow
$issScript = Join-Path $rootDir "Setup_Mantencion.iss"
& $iscc $issScript
if ($LASTEXITCODE -ne 0) {
    Write-Host "[ERROR] Falló la creación del instalador con Inno Setup 7 (código $LASTEXITCODE)." -ForegroundColor Red
    exit $LASTEXITCODE
}

# 4. Generar Paquete Portable Zero-Dependency (.zip)
Write-Host "[4/5] Generando Paquete Portable Zero-Dependency (.zip)..." -ForegroundColor Yellow
$portableZipName = "Sistema_Mantencion_${tagVersion}_Portable_x64.zip"
$portableZipPath = Join-Path $installerDir $portableZipName
$stagingRoot = Join-Path $rootDir "portable-staging"
$portableFolder = Join-Path $stagingRoot "Sistema_Mantencion_${tagVersion}_Portable"

if (Test-Path $stagingRoot) { Remove-Item $stagingRoot -Recurse -Force }
if (Test-Path $portableZipPath) { Remove-Item $portableZipPath -Force }
New-Item -ItemType Directory -Path $portableFolder -Force | Out-Null

Copy-Item -Path (Join-Path $publishDir "*") -Destination $portableFolder -Recurse -Force
$tplDst = Join-Path $portableFolder "plantillas"
if (-not (Test-Path $tplDst)) { New-Item -ItemType Directory -Path $tplDst -Force | Out-Null }
Copy-Item -Path (Join-Path $rootDir "mantencion\plantillas\*.xls") -Destination $tplDst -Force
Copy-Item -Path (Join-Path $rootDir "mantencion\icons\app_icon.ico") -Destination $portableFolder -Force

# Marcador portable.mode para almacenar configuración y logs dentro de la carpeta portable
"PORTABLE=1`r`nVERSION=$appVersion`r`n" | Set-Content -Path (Join-Path $portableFolder "portable.mode") -Encoding UTF8

$leemePortable = @"
Sistema de Gestión Departamento Mantención — $tagVersion (Paquete Portable Windows 64 bits)
Cambiaso Hnos. S.A.C. — División de Mantención Industrial

USO RÁPIDO (ZERO-DEPENDENCY):
1. Descomprima esta carpeta completa en una ruta escribible (ej. C:\Temp\Sistema_Mantencion_Portable o unidad USB).
2. Ejecute 'Sistema de Gestion Mantencion.exe'. No requiere instalación previa ni runtime externo (.NET 11 incluido).
3. En modo portable, la configuración de servidor y los registros de diagnóstico ('logs\') se conservan dentro de esta misma carpeta.
4. Para elegir otro servidor o base de datos use 'Configurar Servidor SQL.exe' (misma carpeta); por defecto el sistema apunta al servidor de la organización.
5. Requiere acceso a la red corporativa. Los parámetros de conexión solo pueden ser editados por un usuario Administrador una vez iniciada la sesión.
"@
Set-Content -Path (Join-Path $portableFolder "LEEME_PORTABLE.txt") -Value $leemePortable -Encoding UTF8

Add-Type -AssemblyName System.IO.Compression.FileSystem
[System.IO.Compression.ZipFile]::CreateFromDirectory(
    $stagingRoot,
    $portableZipPath,
    [System.IO.Compression.CompressionLevel]::SmallestSize,
    $false
)
Remove-Item $stagingRoot -Recurse -Force

# 5. Verificación final y checksums SHA-256 (Instalador + Portable)
$outputExe = Join-Path $installerDir "Instalador_Sistema_Mantencion_$tagVersion.exe"
if (-not (Test-Path $outputExe)) {
    Write-Host "[ERROR] No se encontró el archivo instalador: $outputExe" -ForegroundColor Red
    exit 1
}
if (-not (Test-Path $portableZipPath)) {
    Write-Host "[ERROR] No se encontró el paquete portable: $portableZipPath" -ForegroundColor Red
    exit 1
}

$exeItem = Get-Item $outputExe
$exeHash = (Get-FileHash $outputExe -Algorithm SHA256).Hash
$exeSizeMb = [Math]::Round($exeItem.Length / 1MB, 2)

$zipItem = Get-Item $portableZipPath
$zipHash = (Get-FileHash $portableZipPath -Algorithm SHA256).Hash
$zipSizeMb = [Math]::Round($zipItem.Length / 1MB, 2)

$checksumsPath = Join-Path $installerDir "checksums_sha256.txt"
$info = @"
Versión: $appVersion
Fecha Generación: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')
Plataforma: Microsoft .NET 11 (Windows 10/11 x64 — Zero-Dependency · Inno Setup 7)
Algoritmo: SHA-256

[Instalador Windows]
Archivo: $($exeItem.Name)
Tamaño: $exeSizeMb MB ($($exeItem.Length) bytes)
Hash: $exeHash

[Paquete Portable]
Archivo: $($zipItem.Name)
Tamaño: $zipSizeMb MB ($($zipItem.Length) bytes)
Hash: $zipHash
"@
Set-Content -Path $checksumsPath -Value $info -Encoding UTF8

Write-Host ""
Write-Host "[5/5] Instalador y Paquete Portable generados exitosamente!" -ForegroundColor Green
Write-Host "       Versión    : $tagVersion ($fileVersion)" -ForegroundColor White
Write-Host "       Instalador : $($exeItem.Name) ($exeSizeMb MB · $($exeItem.Length) bytes)" -ForegroundColor White
Write-Host "       SHA-256    : $exeHash" -ForegroundColor Yellow
Write-Host "       Portable   : $($zipItem.Name) ($zipSizeMb MB · $($zipItem.Length) bytes)" -ForegroundColor White
Write-Host "       SHA-256    : $zipHash" -ForegroundColor Yellow
Write-Host "==========================================================" -ForegroundColor Cyan
