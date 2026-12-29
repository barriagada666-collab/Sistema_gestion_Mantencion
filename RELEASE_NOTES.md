# Release Notes — v2026.4.0 (.NET 11 + Zero-Dependency `.XLSX` / PDF / Dashboard KPI)

**Sistema de Gestión Departamento Mantención — Cambiaso Hnos. S.A.C.**  
Fecha de publicación: **2026-12-29**  
Rama oficial: `main`

---

## Resumen Ejecutivo

La versión **`v2026.4.0`** culmina la auditoría técnica integral, modernización visual (incluyendo el nuevo **Árbol Jerárquico Ejecutivo** con tipografía escalonada por nivel, espaciado `26 px`, doble búfer nativo y colores diferenciados para selección y check, además de la estandarización uniforme de los **169 botones** y espaciados en los **42 formularios** mediante `UiLayoutHelper.vb`), refactorización de reportes sin dependencia de Microsoft Office COM, nuevo **Dashboard Ejecutivo de 8 KPIs** con gráficos vectoriales GDI+ y drill-down, **Fusión Inteligente de Personal y Usuarios** reversible, compatibilidad dual adaptativa en tiempo de ejecución para operar tanto sobre **`mantencion` (sin modificar su esquema ni datos actuales)** como sobre **`mantencion_debug`**, y suite automatizada **`21/21` pruebas aprobadas en Debug y Release** (`0 errores`, `0 advertencias` con `-p:NoWarn=""`, `0` vulnerabilidades de paquetes).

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

### 5. Árbol Jerárquico Modernizado, Base de Datos (`v2026.4.0`), Compatibilidad Dual y Calidad UI/UX
- **Árbol Jerárquico Ejecutivo (`TreeViewModernoRenderer.vb`):** Renderizado GDI+ nativo con `TVS_EX_DOUBLEBUFFER` sin líneas punteadas heredadas, tamaños y colores progresivos según jerarquía (`10.5 pt` Empresa → `9.75 pt` Planta → `9.0 pt` Sección → `8.5 pt` Máquina → `8.0 pt` Componente), filas cómodas (`26 px`, sangría `15 px`), resaltado de selección en azul corporativo (`#025E87`) y casilla marcada en turquesa (`#E3F5F8` + acento lateral `#0191B3`) sin badges.
- Migración incremental idempotente en [`docs/sql/migracion_dba_v2026.4.0.sql`](docs/sql/migracion_dba_v2026.4.0.sql) y reversión en [`docs/sql/rollback_dba_v2026.4.0.sql`](docs/sql/rollback_dba_v2026.4.0.sql) (`ot_nodos`, `ot_detenciones`, `calendario_asignaciones_turno`, `personal_fusion_*`, 9 índices, facultad `22`).
- **Compatibilidad Dual Adaptativa (`mantencion` + `mantencion_debug`):** Detección en caliente de tablas/columnas/SPs (`ot_nodos`, `ot_detenciones`, `personal.fusionado`, `seccion.idcentro`/`activo`, `calendario_asignaciones_turno`, `BUSCAR_DATO_TECNICO_NODO`, `DEL_NODO`, `CRG_PLANTAS` y guardado/login no mutante), permitiendo usar `v2026.4.0` en la BD actual `mantencion` sin exigir ni ejecutar alteraciones en producción.
- Seguridad `PBKDF2-SHA256` (`SeguridadHelper.vb`), cifrado DPAPI de conexión, autorización fail-closed y bitácora rotativa (`RegistroErrores.vb`).
- Estandarización integral de botones (`30 px` de alto, textos descriptivos e iconos escalados `16×16`), márgenes responsivos y eliminación de solapamientos mediante `UiLayoutHelper.vb` en los **42 formularios** (incluyendo ajuste responsivo de `FrmCartaGantt` y carga no bloqueante en `FrmBuscarMp`), con pulido UI en `FrmAcercaDe`, `Inicio`, `FrmAdminUsuarios`, `FrmAdminAuditoria` y `FrmResumenes`; cobertura ampliada en **`mantencion.Tests`** (`21/21` en Debug y Release, `15/15` offline, **42 formularios** y **169 botones** validados en modo MDI + standalone fuera de pantalla, con `0` errores registrados en bitácora en ambas bases).

---

## Distribuciones Oficiales (`v2026.4.0`) & Checksums SHA-256

| Modalidad | Archivo | Tamaño exacto | SHA-256 | Requisitos |
| :--- | :--- | :---: | :--- | :--- |
| **Instalador Windows Zero-Dependency** | `Sistema_Mantencion_v2026.4.0_SETUP_ZERO_DEPENDENCIES.exe` | `45.42 MB` (`47,624,600 bytes`) | `727CC875526C8BF592739ACBA47F5114A3B6FB8944176B475B468F3CBC9282CB` | Windows 10/11 x64 |
| **Paquete Portable Zero-Dependency** | `Sistema_Mantencion_v2026.4.0_PORTABLE_ZERO_DEPENDENCIES.zip` | `61.18 MB` (`64,156,242 bytes`) | `22E771584CD44999791F7C436639AC2CBC945DE3CBCCCF1229FF686F3F995023` | Windows 10/11 x64 |
| **Compilación Debug (`.pdb`)** | `Sistema_Mantencion_v2026.4.0_DEBUG.zip` | `39.01 MB` (`40,904,394 bytes`) | `38D559496EA25B20EC24C7C2F3F5237D8E8AAF517DC96647733EC8F899C78D52` | `.NET 11` Desktop Runtime x64 |

Verificación rápida en PowerShell:
```powershell
Get-FileHash .\Sistema_Mantencion_v2026.4.0_* -Algorithm SHA256
```
