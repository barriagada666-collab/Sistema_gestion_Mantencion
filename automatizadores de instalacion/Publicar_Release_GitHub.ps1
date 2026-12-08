<#
.SYNOPSIS
    Script automatizado para publicar o actualizar el Instalador Windows (.exe) y
    el Paquete Portable (.zip) en GitHub Releases (.NET 11 + Inno Setup 7).
    Sistema de Gestión Departamento Mantención — Cambiaso Hnos. S.A.C.
#>

[CmdletBinding()]
param(
    [string]$Token = $env:GITHUB_TOKEN,
    [string]$TagName,
    [string]$ReleaseName,
    [string]$TargetBranch,
    [string]$Repo = "barriagada666-collab/Sistema_gestion_Mantencion"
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

$versionFile = Join-Path $rootDir "VERSION.txt"
$appVersion = if (Test-Path $versionFile) { (Get-Content -Path $versionFile -Raw).Trim().TrimStart('v', 'V') } else { "2026.3.0" }
if ([string]::IsNullOrWhiteSpace($TagName)) { $TagName = "v$appVersion" }
if ([string]::IsNullOrWhiteSpace($ReleaseName)) { $ReleaseName = "Sistema de Gestión Mantención $TagName (.NET 11)" }
if ([string]::IsNullOrWhiteSpace($TargetBranch)) {
    $TargetBranch = (& git -C $rootDir branch --show-current 2>$null).Trim()
    if ([string]::IsNullOrWhiteSpace($TargetBranch)) { $TargetBranch = "migracion-net11" }
}

if ([string]::IsNullOrWhiteSpace($Token)) {
    $tokenFile = Join-Path $rootDir ".github_token"
    if (Test-Path $tokenFile) {
        $Token = (Get-Content -Path $tokenFile -Raw).Trim()
    }
}

if ([string]::IsNullOrWhiteSpace($Token)) {
    Write-Host "[ERROR] Se requiere un token de acceso de GitHub (PAT) con permisos de 'repo'." -ForegroundColor Red
    Write-Host "        Configúralo mediante `$env:GITHUB_TOKEN o en el archivo .github_token" -ForegroundColor Yellow
    exit 1
}

$debugPath = Join-Path $rootDir "Instalador\Sistema_Mantencion_${TagName}_DEBUG.zip"
$installerPath = Join-Path $rootDir "Instalador\Sistema_Mantencion_${TagName}_SETUP_ZERO_DEPENDENCIES.exe"
$portablePath = Join-Path $rootDir "Instalador\Sistema_Mantencion_${TagName}_PORTABLE_ZERO_DEPENDENCIES.zip"
if (-not (Test-Path $debugPath) -or -not (Test-Path $installerPath) -or -not (Test-Path $portablePath)) {
    Write-Host "[INFO] Generando las 3 distribuciones oficiales primero (incluye compuerta de pruebas)..." -ForegroundColor Yellow
    & pwsh -NoProfile -ExecutionPolicy Bypass -File (Join-Path $scriptDir "Compilar_Instalador.ps1")
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
} else {
    Write-Host "[INFO] Ejecutando compuerta obligatoria de pruebas automatizadas antes de publicar..." -ForegroundColor Yellow
    $dotnetCmd = Join-Path $env:LOCALAPPDATA "Microsoft\dotnet\dotnet.exe"
    if (-not (Test-Path $dotnetCmd)) { $dotnetCmd = "dotnet" }
    & $dotnetCmd test (Join-Path $rootDir "mantencion.sln") -c Release --filter "Category!=RequiresSqlServer" --nologo
    if ($LASTEXITCODE -ne 0) {
        Write-Host "[ERROR] Compuerta de pruebas falló (código $LASTEXITCODE). Publicación abortada." -ForegroundColor Red
        exit $LASTEXITCODE
    }
}

$dbgItem = Get-Item $debugPath
$dbgHash = (Get-FileHash $debugPath -Algorithm SHA256).Hash
$dbgSizeMb = [Math]::Round($dbgItem.Length / 1MB, 2)

$exeItem = Get-Item $installerPath
$exeHash = (Get-FileHash $installerPath -Algorithm SHA256).Hash
$exeSizeMb = [Math]::Round($exeItem.Length / 1MB, 2)

$zipItem = Get-Item $portablePath
$zipHash = (Get-FileHash $portablePath -Algorithm SHA256).Hash
$zipSizeMb = [Math]::Round($zipItem.Length / 1MB, 2)

$checksumsPath = Join-Path $rootDir "Instalador\checksums_sha256.txt"
$checksumInfo = @"
Versión: $appVersion
Fecha Generación: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')
Plataforma: Microsoft .NET 11 (Windows 10/11 x64 — Zero-Dependency · Inno Setup 7)
Algoritmo: SHA-256

[Compilación Debug]
Archivo: $($dbgItem.Name)
Tamaño: $dbgSizeMb MB ($($dbgItem.Length) bytes)
Hash: $dbgHash

[Paquete Portable Zero-Dependency]
Archivo: $($zipItem.Name)
Tamaño: $zipSizeMb MB ($($zipItem.Length) bytes)
Hash: $zipHash

[Instalador Windows Zero-Dependency]
Archivo: $($exeItem.Name)
Tamaño: $exeSizeMb MB ($($exeItem.Length) bytes)
Hash: $exeHash
"@
Set-Content -Path $checksumsPath -Value $checksumInfo -Encoding UTF8

$headers = @{
    "Authorization" = "Bearer $Token"
    "Accept" = "application/vnd.github+json"
    "User-Agent" = "PowerShell-GitHub-Release-Publisher"
}

$release = $null
try {
    $release = Invoke-RestMethod -Uri "https://api.github.com/repos/$Repo/releases/tags/$TagName" -Headers $headers -Method Get
} catch {
}

$releaseBody = @"
## Sistema de Gestión Departamento Mantención — $TagName (.NET 11)
**Cambiaso Hnos. S.A.C. — División de Mantención Industrial**

---

### Características Principales
- **Plataforma .NET 11 + Inno Setup 7:** Ejecutable nativo para Windows 10 y Windows 11 (`64 bits`), 100% autocontenido (Zero-Dependency).
- **Operación Integral:** Módulos de Órdenes de Trabajo, Mantención Preventiva, Carta Gantt, Activos, Personal (CRUD completo y gestión por lotes), Estadísticas y Auditoría.
- **Reportes Integrados:** Exportación directa a Excel y PDF en formato apaisado sin software adicional.
- **Modo Instalado y Modo Portable:** Instalador estándar con registro de versión/fecha de instalación y paquete portable descomprimible en cualquier carpeta.

---

### Descarga Oficial (Windows 64 bits) & Verificación SHA-256
| Formato | Archivo | Tamaño | SHA-256 |
| :--- | :--- | :---: | :--- |
| **Compilación Debug (PDB)** | ``$($dbgItem.Name)`` | $dbgSizeMb MB | ``$dbgHash`` |
| **Paquete Portable Zero-Dep (`x64`)** | ``$($zipItem.Name)`` | $zipSizeMb MB | ``$zipHash`` |
| **Instalador Setup Zero-Dep (`x64`)** | ``$($exeItem.Name)`` | $exeSizeMb MB | ``$exeHash`` |
"@

$notesPath = Join-Path $rootDir "RELEASE_NOTES.md"
if (Test-Path $notesPath) {
    $releaseBody = (Get-Content -Path $notesPath -Raw) + "`r`n`r`n---`r`n" + $releaseBody
}

if ($null -eq $release) {
    $createData = @{
        tag_name = $TagName
        target_commitish = $TargetBranch
        name = $ReleaseName
        body = $releaseBody
        draft = $false
        prerelease = $false
    } | ConvertTo-Json -Depth 5
    $bodyBytes = [System.Text.Encoding]::UTF8.GetBytes($createData)
    $release = Invoke-RestMethod -Uri "https://api.github.com/repos/$Repo/releases" -Headers $headers -Method Post -Body $bodyBytes -ContentType "application/json; charset=utf-8"
} else {
    $updateData = @{
        name = $ReleaseName
        body = $releaseBody
    } | ConvertTo-Json -Depth 5
    $bodyBytes = [System.Text.Encoding]::UTF8.GetBytes($updateData)
    $release = Invoke-RestMethod -Uri "https://api.github.com/repos/$Repo/releases/$($release.id)" -Headers $headers -Method Patch -Body $bodyBytes -ContentType "application/json; charset=utf-8"
}

$assetNames = @($dbgItem.Name, $exeItem.Name, $zipItem.Name, "checksums_sha256.txt", "RELEASE_NOTES.md")
if ($release.assets) {
    foreach ($asset in $release.assets) {
        if ($assetNames -contains $asset.name) {
            Invoke-RestMethod -Uri $asset.url -Headers $headers -Method Delete | Out-Null
        }
    }
}

$uploads = @(
    @{ Path = $debugPath; Name = $dbgItem.Name; Type = "application/zip" },
    @{ Path = $portablePath; Name = $zipItem.Name; Type = "application/zip" },
    @{ Path = $installerPath; Name = $exeItem.Name; Type = "application/octet-stream" },
    @{ Path = $checksumsPath; Name = "checksums_sha256.txt"; Type = "text/plain" }
)
if (Test-Path $notesPath) {
    $uploads += @{ Path = $notesPath; Name = "RELEASE_NOTES.md"; Type = "text/markdown" }
}
foreach ($uploadSpec in $uploads) {
    $uUri = "https://uploads.github.com/repos/$Repo/releases/$($release.id)/assets?name=$($uploadSpec.Name)"
    $uHdr = @{
        "Authorization" = "Bearer $Token"
        "Accept" = "application/vnd.github+json"
        "Content-Type" = $uploadSpec.Type
        "User-Agent" = "PowerShell-GitHub-Release-Publisher"
    }
    Invoke-RestMethod -Uri $uUri -Headers $uHdr -Method Post -InFile $uploadSpec.Path -TimeoutSec 1200 | Out-Null
}

Write-Host "[OK] Publicación exitosa en: $($release.html_url)" -ForegroundColor Green
