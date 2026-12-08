# Guía de Compilación, Versionado y Pruebas

**Sistema de Gestión Departamento Mantención** — Entorno de Desarrollo **.NET 11** + **Inno Setup 7** (Windows `x64`)

---

## 1. Requisitos del Entorno de Desarrollo

- **Sistema Operativo:** Windows 10 u 11 (`64 bits`).
- **SDK:** Microsoft **.NET 11 SDK** (`11.0.x`).
- **Empaquetador Windows:** **Inno Setup 7** (`7.1+`, motor nativo 64 bits `ISCC.exe`).
- **Python 3:** Utilizado por el optimizador de publicación autocontenida para depurar ensamblados WPF, símbolos e idiomas extranjeros no utilizados.

---

## 2. Control Centralizado de Versionado y Gráficas

La versión del sistema se administra desde una única fuente en `VERSION.txt` (formato `YYYY.M.P`).

### Actualizar versión y gráficas antes de compilar
Utilice el script de versionamiento en la carpeta de automatizadores:

```powershell
# Incrementar parche (ej. 2026.3.0 -> 2026.3.1)
.\automatizadores de instalacion\Actualizar_Version.ps1 -IncrementarPatch

# Incrementar versión menor (ej. 2026.2.3 -> 2026.3.0)
.\automatizadores de instalacion\Actualizar_Version.ps1 -IncrementarMinor

# Establecer una versión específica
.\automatizadores de instalacion\Actualizar_Version.ps1 -NuevaVersion 2026.3.5
```

Este comando sincroniza automáticamente:
- `VERSION.txt` y `version.iss` (Inno Setup 7)
- Metadatos de respaldo en el archivo de proyecto `.NET 11`
- Reseña del asistente de instalación (`InfoSoftware.rtf`)
- Las 4 gráficas corporativas HiDPI del asistente (`wizard_banner.bmp`, `wizard_banner_2x.bmp`, `wizard_small.bmp` y `wizard_small_2x.bmp`)

---

## 3. Compilación de la Solución (Debug y Release)

```powershell
# Restaurar dependencias
dotnet restore mantencion.sln --nologo

# Compilar Debug sin compilación incremental ni supresiones (objetivo: 0 errores, 0 advertencias)
dotnet build mantencion.sln -c Debug --no-restore --no-incremental --nologo -p:NoWarn=""

# Compilar Release sin compilación incremental ni supresiones (objetivo: 0 errores, 0 advertencias)
dotnet build mantencion.sln -c Release --no-restore --no-incremental --nologo -p:NoWarn=""

# Ejecutar compuerta de pruebas offline (equivalente a GitHub Actions CI)
dotnet test mantencion.sln -c Release --no-build --filter "Category!=RequiresSqlServer" --nologo

# Ejecutar suite completa incluyendo integración SQL Server corporativa
dotnet test mantencion.sln -c Release --no-build --nologo
```

La compilación lee automáticamente `VERSION.txt` y estampa `ProductVersion` y `FileVersion` en el binario resultante sin supresiones de advertencias ni dependencias heredadas.

---

## 4. Generación de Instalador Inno Setup 7 y Paquete Portable (`.zip`)

```powershell
.\automatizadores de instalacion\Compilar_Instalador.ps1
```

El script ejecuta automáticamente:
1. Detección del SDK **.NET 11** y sincronización de versión + 4 gráficas HiDPI desde `VERSION.txt`.
2. Compilación limpia en **Debug** y **Release** con `-p:NoWarn=""` (`0` errores, `0` advertencias), incluyendo la aplicación principal, `Configurar Servidor SQL.exe` y `mantencion.Tests`.
3. Ejecución bloqueante de la suite **xUnit (`mantencion.Tests`)** (soporta `-RunLiveDbTests` para incluir integración SQL Server corporativa); aborta el empaquetado ante cualquier fallo.
4. Publicación autocontenida **Zero-Dependency `win-x64`** compartiendo runtime `.NET 11` y depuración de binarios/idiomas no requeridos en todos los manifiestos `*.deps.json`.
5. Compilación con **Inno Setup 7** (`0` advertencias) de `Instalador\Sistema_Mantencion_v<VERSION>_SETUP_ZERO_DEPENDENCIES.exe`.
6. Empaquetado del **Paquete Debug** (`Sistema_Mantencion_v<VERSION>_DEBUG.zip`) con símbolos `.pdb` y **Paquete Portable Zero-Dependency** (`Sistema_Mantencion_v<VERSION>_PORTABLE_ZERO_DEPENDENCIES.zip` con `portable.mode`, `LEEME_PORTABLE.txt` y las 7 plantillas Excel).
7. Generación del archivo de verificación `Instalador\checksums_sha256.txt` con hashes SHA-256 para las 3 distribuciones.

---

## 5. Pruebas de Validación (.NET 11)

Ejecute cada script en una sesión independiente de PowerShell (`pwsh -NoProfile -File`):
- `automatizadores de instalacion\diagnostico_entorno.ps1`: verifica runtime `.NET 11`, conectividad SQL Server vía `Microsoft.Data.SqlClient`, ausencia de librerías heredadas, interacción `TreeView` y exportación PDF nativa.
- `automatizadores de instalacion\test_forms.ps1`: valida el estado inicial (`WindowState = Normal`) de los 17 formularios MDI hijos sobre `.NET 11`.
- `automatizadores de instalacion\test_mdi_simulation.ps1`: valida el acoplamiento, tamaño y maximización de los 17 formularios hijos dentro del escritorio MDI sobre `.NET 11`.

---

## 6. Flujo Automático CI/CD (GitHub Actions)

Cada push a `migracion-net11` o `main` (con cambios de código, scripts o `VERSION.txt`) ejecuta automáticamente `.github/workflows/build-and-package.yml`:
1. Resuelve la versión oficial desde `VERSION.txt`.
2. Instala **.NET 11 SDK** e **Inno Setup 7** (`64 bits`), compila **Debug** y **Release** con `-p:NoWarn=""`, ejecuta las pruebas offline **`dotnet test --filter "Category!=RequiresSqlServer"`** como compuerta obligatoria, publica `win-x64` autocontenido, verifica arranque, genera las 3 distribuciones (`DEBUG.zip`, `PORTABLE_ZERO_DEPENDENCIES.zip` y `SETUP_ZERO_DEPENDENCIES.exe`) y valida el arranque portable.
3. Publica los 3 artefactos junto a `checksums_sha256.txt` y `RELEASE_NOTES.md` en GitHub Releases (`v<VERSION>`) y sincroniza la carpeta `/Instalador` junto al tag oficial.
