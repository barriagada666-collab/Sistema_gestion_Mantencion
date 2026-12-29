# Release Notes — v2026.4.0 (.NET 11 + Zero-Dependency `.XLSX` / PDF / Dashboard KPI)

**Sistema de Gestión Departamento Mantención — Cambiaso Hnos. S.A.C.**  
Fecha de publicación: **2026-12-29**  
Rama oficial: `main`

---

## Resumen Ejecutivo

La versión **`v2026.4.0`** culmina la auditoría técnica integral, modernización visual, refactorización de reportes sin dependencia de Microsoft Office COM, nuevo **Dashboard Ejecutivo de 8 KPIs** con gráficos vectoriales GDI+ y drill-down, **Fusión Inteligente de Personal y Usuarios** reversible, compatibilidad dual adaptativa en tiempo de ejecución para operar tanto sobre **`mantencion` (sin modificar su esquema ni datos actuales)** como sobre **`mantencion_debug`**, y suite automatizada **`19/19` pruebas aprobadas en Debug y Release** (`0 errores`, `0 advertencias` con `-p:NoWarn=""`, `0` vulnerabilidades de paquetes).

---

## Novedades y Cambios Principales

### 1. Migración Completa Excel `.XLSX` (`ClosedXML 0.105.1`) sin Microsoft Office COM
- Eliminación total de `Microsoft.Office.Interop.Excel`, `MicrosoftOfficeCore` y la supresión `NoWarn="NU1701"`.
- Creación de **`ExportadorXlsxCorporativo.vb`** generando archivos `.xlsx` OpenXML válidos en **todas** las exportaciones del sistema (`InfOT`, `Estadísticas`, `MantPreventiva`, `Listado Ciclos MP` con sus **11 columnas**, `Carta Gantt`, `Datos Técnicos`, `Auditoría`, `Calendario Turnos`, `Personal` y `Fusión`).
- Preservación exacta de la geometría original solicitada para **`InfOT`** (anchos `A=9..H=60..O=18`, `Arial 12`, alto `>= 33 pt`, centrado horizontal/vertical, `A4` apaisado, filas repetidas `$1:$9` y área de impresión limpia) junto a fechas tipadas inmunes a cultura `en-US` y fórmulas verificadas (`=SUM`, `=COUNTA`, `=AVERAGE`).

### 2. Estandarización Corporativa de Informes PDF (`ExportadorPdfCorporativo.vb`)
- Todos los informes PDF comparten plantilla corporativa A4 con logotipo, encabezado repetido, paginación `"Página X de Y"`, franja resumen de KPIs y datos/filtros sincronizados `1:1` con `.xlsx`.
- Adición de exportación PDF nativa en `FrmDatosTecnicosNodo`, `FrmVerDatosTecnicos`, `FrmCalendarioTurno` y `FrmResumenes`.

### 3. Dashboard Ejecutivo Modernizado (`FrmResumenes`, `EstadisticasService`, `PanelGraficosGdi`, `FrmDrillDownDashboard`)
- **8 KPIs Oficiales Clicables:** Órdenes de Trabajo, Cumplimiento OT (`%`), OT Atrasadas (`> 7 días`), Mantención Preventiva (`%`), Detenciones Netas sin solapamiento (*algoritmo Sweep-Line*), Rendimiento de Máquinas, Distribución por Sección y Carga de Trabajo Técnicos.
- **Filtros Globales y Comparativa:** Fecha Desde/Hasta, Planta, Sección, Máquina, Técnico, Estado, Tipo de Mantenimiento, **Comparar período anterior**, botón **Limpiar** y sincronización completa entre KPIs, 6 gráficos vectoriales GDI+ limpios, grillas y reportes.
- **Drill-Down Verificable:** Acceso directo desde cada KPI, gráfico o fila hacia los registros originales (`FrmDrillDownDashboard`) con búsqueda instantánea, menú contextual clic derecho de OT y exportación `.xlsx`/PDF.

### 4. Módulo de Fusión Inteligente de Personal y Usuarios (`FusionPersonalService`, `FrmFusionPersonal`)
- Grilla filtrable con selección múltiple por checkbox, validación **RUT Módulo 11** y detección de posibles duplicados.
- Elección explícita de registro principal mediante radio button y asistente transaccional de 5 etapas (Datos Personales, Órdenes de Trabajo, Datos Asociados Cruzados, Conflictos/Cuentas y Resumen) con equivalencias históricas (`personal_fusion_lotes` / `personal_fusion_equivalencias`) y reversión controlada por lote sin alterar estadísticas ni mezclar contraseñas.

### 5. Base de Datos (`v2026.4.0`), Compatibilidad Dual, Seguridad y Calidad UI/UX
- Migración incremental idempotente en [`docs/sql/migracion_dba_v2026.4.0.sql`](docs/sql/migracion_dba_v2026.4.0.sql) y reversión en [`docs/sql/rollback_dba_v2026.4.0.sql`](docs/sql/rollback_dba_v2026.4.0.sql) (`ot_nodos`, `ot_detenciones`, `calendario_asignaciones_turno`, `personal_fusion_*`, 9 índices, facultad `22`).
- **Compatibilidad Dual Adaptativa (`mantencion` + `mantencion_debug`):** Detección en caliente de tablas/columnas/SPs (`ot_nodos`, `ot_detenciones`, `personal.fusionado`, `seccion.idcentro`/`activo`, `calendario_asignaciones_turno`, `BUSCAR_DATO_TECNICO_NODO`, `DEL_NODO`, `CRG_PLANTAS` y guardado/login no mutante), permitiendo usar `v2026.4.0` en la BD actual `mantencion` sin exigir ni ejecutar alteraciones en producción.
- Seguridad `PBKDF2-SHA256` (`SeguridadHelper.vb`), cifrado DPAPI de conexión, autorización fail-closed y bitácora rotativa (`RegistroErrores.vb`).
- Pulido UI en `FrmAcercaDe`, `Inicio`, `FrmAdminUsuarios`, `FrmAdminAuditoria` y `FrmResumenes`; cobertura ampliada en **`mantencion.Tests`** (`19/19` en Debug y Release, `14/14` offline, **42 formularios** validados y `0` errores registrados en bitácora en ambas bases).

---

## Distribuciones Oficiales (`v2026.4.0`) & Checksums SHA-256

| Modalidad | Archivo | Tamaño exacto | SHA-256 | Requisitos |
| :--- | :--- | :---: | :--- | :--- |
| **Instalador Windows Zero-Dependency** | `Sistema_Mantencion_v2026.4.0_SETUP_ZERO_DEPENDENCIES.exe` | `45.43 MB` (`47,631,862 bytes`) | `683262272E77B8E180EAABAAB26E0C78CF678698FB34F3179442DF0AB71DEE12` | Windows 10/11 x64 |
| **Paquete Portable Zero-Dependency** | `Sistema_Mantencion_v2026.4.0_PORTABLE_ZERO_DEPENDENCIES.zip` | `61.17 MB` (`64,142,165 bytes`) | `4ABDAEF70E846BE56E656F0B90A2405ABF00256CBF57C5E78FBE4E7B157347A1` | Windows 10/11 x64 |
| **Compilación Debug (`.pdb`)** | `Sistema_Mantencion_v2026.4.0_DEBUG.zip` | `38.99 MB` (`40,885,222 bytes`) | `D22E36D46B07DC0B7EA616D3E58290564720163EB67F7AAD3A95F5566209B197` | `.NET 11` Desktop Runtime x64 |

Verificación rápida en PowerShell:
```powershell
Get-FileHash .\Sistema_Mantencion_v2026.4.0_* -Algorithm SHA256
```
