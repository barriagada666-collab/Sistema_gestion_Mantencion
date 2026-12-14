# Release Notes — v2026.3.6 (.NET 11 + Inno Setup 7)

**Sistema de Gestión Departamento Mantención — Cambiaso Hnos. S.A.C.**  
Fecha de publicación: **2026-12-14**  
Rama oficial: `main`

---

## Resumen Ejecutivo

La versión **`v2026.3.6`** consolida toda la plataforma **.NET 11 + Inno Setup 7** en la rama principal **`main`**, corrigiendo integralmente la inversión de fechas en exportaciones Excel/PDF, normalizando las **7 plantillas Excel (`.xls`)**, resolviendo la vulnerabilidad de dependencia `NU1903` y superando el **100 % de las pruebas automatizadas (`13/13`)** contra SQL Server real y Microsoft Excel COM bajo cultura `en-US` (`LCID 1033`) con **0 errores y 0 advertencias de compilación** (`-p:NoWarn=""`).

---

## Principales Mejoras y Correcciones (`v2026.3.6`)

### 1. Integridad Total de Fechas en Exportaciones (Excel COM, SpreadsheetML y PDF)
- **Centralización Invariante (`Utilitarios.vb`):** Incorporación de `TryParseFechaParaExportExcel`, `TryParseHoraSegura`, `PrepararValorExcelCom`, `PrepararMatrizExcelCom`, `AplicarFormatoFechasColsEnRangoExcel`, `EscribirFechaExcelCom`, `AsignarCeldaTextoOFechaExcelCom`, `FormatearValorParaPdfOTexto`, `AplicarFormatoFechasEnGrilla` y `ConfigurarPageSetupHorizontalExcel`.
- **Cero Inversión Regional (`dd-MM-yyyy` vs `MM-dd-yyyy`):** Todas las fechas hacia Excel COM se escriben como número serial `ToOADate()` con `NumberFormat` explícito (`dd-mm-yyyy` / `dd-mm-yyyy hh:mm`) sin conversión ambigua bajo Excel inglés `en-US`; las fechas a medianoche (`"11-12-2026 0:00:00"`) mantienen formato de fecha limpia salvo en columnas horarias.
- **Módulos Actualizados:** `OT.vb` (respetando exactamente anchos `A=9..F=12..H=60..O=18`, alto de filas `>= 33 pt`, `Arial 12`, centrado horizontal/vertical, márgenes y `PrintArea` dinámica sin minimizar sobre `inf_ot.xls` azul), `InfOt.vb`, `Informes.vb` (con inserción optimizada por lotes y tipado estricto vía `Utilitarios.ExcelColumna` eliminando 8 advertencias `BC42017`), `MantPreventiva.vb` y **9 formularios** sin `DateTime.TryParse` ambiguo (`FrmAdminAuditoria`, `FrmBuscarCiclo`, `FrmDetalleOt`, `FrmInfMantPrevCiclosMaq`, `FrmInfOT`, `FrmPersonal`, `FrmPlanificarCiclos`, `FrmResumenes`, `frm_OT`).

### 2. Reparación de las 7 Plantillas Excel (`mantencion/plantillas/*.xls`)
- Restauración exacta en `inf_ot.xls` (diseño azul `#025E87`) de anchos (`A=9, B=30, C=30, D=20, E=20, F=12, G=12, H=60, I..O=18`), alturas (`R9=31.5`, `R10=33`), `Arial 12`, centrado horizontal/vertical, `PrintTitleRows=$1:$9`, `FitToPagesWide=1`, `FitToPagesTall=False` y márgenes de la plantilla original.
- Limpieza de `PrintArea` fijos que truncaban exportaciones PDF (`inf_auditoria.xls`, `inf_datos_tecnicos.xls`, `inf_estadistico.xls`, `inf_listado_ciclo_mp.xls`, `inf_MP.xls`), reemplazo de `dd-mm-yy;@` en `InfGantt.xls` y normalización de `NumberFormat` (`dd-mm-yyyy`, `dd-mm-yyyy hh:mm`, `@`) evitando `###`.

### 3. Seguridad de Dependencias y Pruebas de Regresión (`13/13` Correctas)
- Fijación explícita de **`Microsoft.Bcl.Cryptography` `10.0.16`** en `mantencion.vbproj` y `ConfigurarServidor.csproj` (**0 paquetes vulnerables** en toda la solución).
- Nueva suite de regresión **`ExportDateIntegrityTests.cs`** (`mantencion.Tests`) que valida en vivo contra `SrvMagicInfo` y Microsoft Excel COM bajo cultura `en-US` todos los informes (`InfOT`, `Auditoria`, `Estadístico`, `Listado Ciclos MP`, `MantPreventiva`, `Carta Gantt`, `Personal`), PDFs y las 7 plantillas `.xls`.

### 4. Consolidación en Rama Principal (`main`)
- Unificación integral desde `migracion-net11` hacia **`main`**, incorporando la plataforma `.NET 11`, la auditoría multiagente `v2026.3.x`, las mejoras de usabilidad (`Configurar Servidor SQL.exe`, clic derecho Ver/Editar OT) y todas las correcciones de `v2026.3.6`.

---

## Distribuciones Oficiales (`v2026.3.6`) & Verificación SHA-256

| Modalidad | Archivo | Tamaño | SHA-256 | Requisitos |
| :--- | :--- | :---: | :--- | :--- |
| **Instalador Windows Zero-Dependency** | `Sistema_Mantencion_v2026.3.6_SETUP_ZERO_DEPENDENCIES.exe` | `44.01 MB` (`46,148,893 bytes`) | `1908DFCFA79A69237368D3253D58D2D0B8A431E46CF1FDBD8CC42AB6CDBA4524` | Ninguno (`.NET 11` embebido) |
| **Paquete Portable Zero-Dependency** | `Sistema_Mantencion_v2026.3.6_PORTABLE_ZERO_DEPENDENCIES.zip` | `59.09 MB` (`61,962,522 bytes`) | `54A4EB14A6D018AA677CE3ED67A180490ADB5C85A3C1D6FA7C47E542AB7C205D` | Ninguno (`.NET 11` embebido) |
| **Compilación Debug (Símbolos PDB)** | `Sistema_Mantencion_v2026.3.6_DEBUG.zip` | `36.88 MB` (`38,668,019 bytes`) | `15E73D6858EA91E2A46EB2D3F928B500F9AD94A7F5AA2242711BF9EF1BEBF313` | `.NET 11` Desktop Runtime x64 |

Verificación rápida en PowerShell:
```powershell
Get-FileHash .\Sistema_Mantencion_v2026.3.6_*.zip, .\Sistema_Mantencion_v2026.3.6_*.exe -Algorithm SHA256
```
