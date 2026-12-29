# Historial de Cambios (Changelog)

Todas las actualizaciones relevantes de **Sistema de Gestión Departamento Mantención** se documentan en este archivo bajo versionado corporativo (`YYYY.M.P`) para entornos **Windows 10 / 11 (64 bits)**.

---

## [2026.4.0] — 2026-12-29

### Auditoría Integral, Migración Nativa a `.XLSX` (`ClosedXML`), Dashboard Ejecutivo de 8 KPIs, Fusión Inteligente de Personal y Modernización UI
- **Migración Completa a Excel `.XLSX` Nativo sin Office COM (`ExportadorXlsxCorporativo.vb`):** Eliminación definitiva de las dependencias `Microsoft.Office.Interop.Excel` y `MicrosoftOfficeCore` (`NoWarn="NU1701"` retirado). Todos los informes (`InfOT` conservando anchos exactos `A=9..H=60..O=18`, `Arial 12` y altura `>= 33 pt`, `Estadísticas`, `MantPreventiva`, `Listado Ciclos MP` con sus 11 columnas de negocio, `Carta Gantt`, `Datos Técnicos`, `Auditoría`, `Calendario Turnos`, `Personal` y `Fusión`) generan libros OpenXML `.xlsx` nativos mediante **ClosedXML 0.105.1**, con encabezados corporativos, autofiltro, filas congeladas, fechas tipadas inmunes a configuración regional `en-US`, fórmulas verificadas (`=SUM`, `=COUNTA`, `=AVERAGE`), sanitización DDE y configuración A4 lista para impresión.
- **Estandarización Total de Informes PDF A4 (`ExportadorPdfCorporativo.vb`):** Unificación corporativa A4 con encabezado y logotipo repetidos en cada página, pie `"Página X de Y"`, franja KPI resumen, saltos de sección protegidos y coherencia `1:1` con los datos, filtros y cálculos de Excel `.xlsx`. Incorporación de botones PDF faltantes en `FrmDatosTecnicosNodo`, `FrmVerDatosTecnicos` y `FrmCalendarioTurno`.
- **Dashboard Ejecutivo Modernizado (`FrmResumenes.vb`, `EstadisticasService.vb`, `PanelGraficosGdi.vb`, `FrmDrillDownDashboard.vb`):**
  - Reemplazo del tablero básico por **8 tarjetas KPI clicables** (Órdenes de Trabajo, Cumplimiento OT, OT Atrasadas `> 7 días`, Mantención Preventiva, Detenciones Netas sin solapamiento por algoritmo *Sweep-Line*, Rendimiento de Máquinas, Distribución por Sección y Carga de Trabajo Técnicos).
  - Incorporación de filtros globales sincronizados (`Desde`, `Hasta`, `Planta`, `Sección`, `Máquina`, `Técnico`, `Estado`, `Tipo Mantenimiento` y `Comparar período anterior`), botón `Limpiar` e invalidador unificado de caché jerárquico.
  - **6 gráficos vectoriales GDI+ limpios** sin efectos 3D (`OT por Estado`, `Evolución Mensual`, `Detenciones por Máquina`, `Cumplimiento Preventivo`, `OT por Sección`, `Principales Causas de Falla`) y visor **Drill-Down** (`FrmDrillDownDashboard`) con búsqueda, menú contextual de OT por clic derecho y exportación `.xlsx`/PDF.
- **Módulo de Fusión Inteligente de Personal y Usuarios (`FusionPersonalService.vb`, `FrmFusionPersonal.vb`):** Consolidación transaccional multi-registro con checkboxes y radio button principal, validación RUT Módulo 11, detección de duplicados, asistente de 5 etapas (Datos Personales, OT, Datos Asociados Cruzados, Conflictos/Cuentas y Resumen), preservación de identidades históricas en `personal_fusion_lotes` y `personal_fusion_equivalencias`, y reversión segura por lote sin duplicar KPIs ni mezclar contraseñas. Corrección SQL en análisis de duplicados `ciclo_mp_personal` (reemplazo de `SUM(CASE WHEN EXISTS ...)` por `LEFT JOIN`).
- **CRUD Integral de Plantas, Secciones, Nodos, OT Multi-Máquina y Detenciones:** Soporte completo de alta, edición, activación, desactivación y relaciones cruzadas (`ot_nodos`, `ot_detenciones`), recálculo CTE de niveles en `Nodo.vb`, invalidación automática de caché jerárquico en `Planta.vb` y `Seccion.vb`.
- **Seguridad y Observabilidad (`SeguridadHelper.vb`, `RegistroErrores.vb`, `Usuario.vb`):** Hashing `PBKDF2-SHA256`, nueva facultad `PermisoFusionPersonal = 22`, autorización `fail-closed` en módulos y servicios, rotación automática de logs a `5 MB`, identificador de correlación y redacción automática de secretos.
- **Base de Datos (`migracion_dba_v2026.4.0.sql` / `rollback_dba_v2026.4.0.sql`) y Compatibilidad Dual:** Respaldo previo verificado y aplicación idempotente en `mantencion_debug`, más detección adaptativa en tiempo de ejecución en `EstadisticasService`, `DatosTecnicos` (`BUSCAR_DATO_TECNICO_NODO`), `CalendarioPersonal`, `FrmCalendarioTurno`, `Usuario`, `Planta`, `Nodo`, `OT` y `FusionPersonalService` para operar sin errores ni modificaciones sobre la BD actual `mantencion`.
- **Árbol Jerárquico Modernizado (`TreeViewModernoRenderer.vb` — Opción 1 sin badge):** Renderizado GDI+ nativo con doble búfer (`TVS_EX_DOUBLEBUFFER`), eliminación de líneas punteadas heredadas, tamaños y colores escalonados por nivel (`10.5 pt` Empresa → `9.75 pt` Planta → `9.0 pt` Sección → `8.5 pt` Máquina → `8.0 pt` Componente), filas espaciadas (`26 px`, sangría `15 px`), resaltado corporativo azul (`#025E87`) al seleccionar y fondo turquesa suave (`#E3F5F8`) + casilla redondeada `#0191B3` al marcar check.
- **Estética Unificada, Estandarización de Botones y Correcciones UI (`UiLayoutHelper.vb`):** Auditoría integral y homogeneización de **169 botones** y espaciados (`AltoBotonEstandar = 30`, etiquetas descriptivas e iconos escalados `16×16`) eliminando desbordes y solapamientos en los **42 formularios** tanto en modo MDI maximizado como standalone (`FrmPlantas`, `FrmSeccion`, `FrmCargo`, `FrmAdminNodos`, `FrmAdminTareasNodo`, `FrmAdminUsuarios`, `FrmCalendarioTurno`, `FrmDatosTecnicos`, `FrmDatosTecnicosNodo`, `FrmInfMantPrev`, `FrmInfMantPrevCiclosMaq`, `FrmInfOT`, `FrmBuscarPlanta`, `FrmBuscarSeccion`, `FrmFusionPersonal`, `FrmDrillDownDashboard`, `FrmCartaGantt`, `FrmMp`, `FrmBuscarPersonal` y `frm_OT`). Eliminación del bloqueo modal en `FrmBuscarMp_Load` (validación previa en `FrmMp.btnBuscarMp_Click`), ejecución aislada fuera de pantalla (`TestHelpers.PrepareOffscreen`), atajos `F5`/`Esc` en `FrmAdminAuditoria` y `FrmResumenes`, y ampliación de cobertura de **`mantencion.Tests`** a **`21/21` correctas en Debug y Release** (`15/15` offline, validación de los **42 formularios**, HitTest/render del TreeView y paridad en vivo contra `mantencion` [solo lectura] y `mantencion_debug`).

---

## [2026.3.6] — 2026-12-14

### Integridad Total de Fechas en Excel/PDF, Reparación de las 7 Plantillas `.xls`, Cero Advertencias y Consolidación en `main`
- **Centralización Invariante de Fechas y Formateo Excel COM / SpreadsheetML / PDF (`Utilitarios.vb`):** Incorporación de `TryParseFechaParaExportExcel`, `TryParseHoraSegura`, `PrepararValorExcelCom`, `PrepararMatrizExcelCom`, `AplicarFormatoFechasColsEnRangoExcel`, `EscribirFechaExcelCom`, `AsignarCeldaTextoOFechaExcelCom`, `FormatearValorParaPdfOTexto`, `AplicarFormatoFechasEnGrilla` (enlazado a `AjustarColumnasGrilla`) y `ConfigurarPageSetupHorizontalExcel`. Todas las fechas exportadas hacia Excel COM se escriben como número serial `ToOADate()` con `NumberFormat` explícito (`dd-mm-yyyy` o `dd-mm-yyyy hh:mm`) sin conversión ambigua bajo configuraciones regionales `en-US` (`LCID 1033`), preservando fechas a medianoche `"dd-MM-yyyy 0:00:00"` sin hora redundante salvo columnas horarias.
- **Exportaciones Corregidas y Optimizadas en Informes y Formularios:**
  - `OT.vb`, `InfOt.vb` & `Utilitarios.vb`: Matriz tipada en `LlenarHojaInfOt` respetando exactamente la configuración de ancho de columna (`A=9..F=12..H=60..O=18`), alto de fila (`R9=31.5`, filas de datos `>= 33 pt`), centrado horizontal/vertical, fuente `Arial 12`, márgenes y `PrintArea` dinámica `$A$1:$O${filaFin}` con `$1:$9` repetido sin minimizar (`respetarFitExistente:=True` en PDF) sobre la paleta azul corporativa de `inf_ot.xls`.
  - `Informes.vb`: Correcciones en `ConvertirTablaARegistrosGantt`, `ExportarInfGanttInterno`, `expInfAuditoria`, `ConstruirHojaEstadisticasAuditoria`, `expInfEstadistica`, `expInfDatosTecnicos` y `expInfListadoCiclo`; inserción por lotes en rangos Excel, anchos mínimos de columnas fecha (`E >= 16` en estadístico, `I = 34` en Gantt) y tipado estricto mediante `Utilitarios.ExcelColumna` eliminando 8 advertencias `BC42017`.
  - `MantPreventiva.vb` & **9 formularios**: Deduplicación en `LlenarCabeceraCicloInfMp`, `EscribirFechaExcelCom` en cabecera/ciclos MP, eliminación de fila sobrante y sustitución de `DateTime.TryParse` dependientes de cultura en `FrmAdminAuditoria`, `FrmBuscarCiclo`, `FrmDetalleOt`, `FrmInfMantPrevCiclosMaq`, `FrmInfOT`, `FrmPersonal`, `FrmPlanificarCiclos`, `FrmResumenes` y `frm_OT`.
- **Auditoría y Corrección de las 7 Plantillas Excel (`mantencion/plantillas/*.xls`):** Limpieza de `PrintArea` fijos que truncaban PDFs (`inf_ot.xls`, `inf_auditoria.xls`, `inf_datos_tecnicos.xls`, `inf_estadistico.xls`, `inf_listado_ciclo_mp.xls`, `inf_MP.xls`), eliminación de formatos corruptos (`dd-mm-yy;@` en `InfGantt.xls`), normalización de `NumberFormat` (`dd-mm-yyyy` / `dd-mm-yyyy hh:mm` / `@`), preservación fiel de medidas/márgenes/fuente `Arial 12` de la plantilla original en `inf_ot.xls` y ampliación de columnas estrechas en estadístico/Gantt evitando `###`.
- **Seguridad de Dependencias (`NU1903`):** Fijación de `Microsoft.Bcl.Cryptography` versión `10.0.16` en `mantencion.vbproj` y `ConfigurarServidor.csproj` (`0` paquetes vulnerables en toda la solución).
- **Suite de Regresión `ExportDateIntegrityTests.cs` (`13/13` Pruebas Correctas):** Validación automatizada offline y en vivo (SQL Server `SrvMagicInfo` + Microsoft Excel COM bajo cultura `en-US`) de todos los informes, exportaciones nativas SpreadsheetML/PDF y plantillas `.xls`.
- **Unificación en Rama Principal `main`:** Consolidación de la migración `.NET 11`, auditoría integral y distribución triple oficial desde `migracion-net11` hacia `main`.

---

## [2026.3.5] — 2026-12-08

### Auditoría Integral Multiagente, Calidad de Código, Pruebas xUnit y Empaquetado Triple
- **Seguridad DPAPI y Autorización en Capa de Datos y Formularios (`fail-closed`):** El cifrado DPAPI ya no degrada a texto plano ante errores de criptografía ni elimina archivos legados antes de validar el guardado; se implementó autorización fail-closed `Usuario.TienePermisoModulo` eliminando dependencias de estado visual `ToolStripMenuItem.Enabled` en los formularios, más guardas de servicio en `Personal` (`IngPersonal`, `UpdPersonal`, `DelPersonal`, `ActualizarEstadoLote`, `ReasignarLaboralLote`, `EliminarPersonalLote`), `OT`, `MantPreventiva`, `Planta`, `Cargo`, `Seccion`, `DatosTecnicos`, `Nodo` y `Usuario` bloqueando operaciones no autorizadas, escalamiento de perfiles y autoedición de permisos.
- **Cero Advertencias Reales, Limpieza de Código Muerto y Unificación UI:** Se tipó genéricamente `Utilitarios.LiberarObjetoCom(Of T As Class)` eliminando **70 advertencias ocultas `BC41999`** (compilación Debug y Release con `-p:NoWarn=""` logrando `0 errores, 0 advertencias`); se eliminaron **27 métodos muertos heredados** sin referencias activas (`OT.AnularOt` y escrituras simples legadas, métodos simples de `MantPreventiva`, `Nodo.CRG_NODO`, `Utilitarios.InicializarRangoMesActual`, `Informes.ConvertirGrillasARegistrosGantt`); se unificaron los 6 formularios `FrmDetalleOt*` en `OT.CargarDetalleResumenEnGrilla` (eliminando duplicación y fugas de `DataSet`), se centralizó el caché de fuentes en `Utilitarios.ObtenerFuenteCache` y se garantizó disposición determinista en `InfOt`, `FrmAdminNodos`, `FrmAdminTareasNodo` y `FrmDatosTecnicosNodo`.
- **Transaccionalidad Atómica (`SqlTransaction`) y Reglas de Negocio:** Consolidación transaccional para guardado completo de OT (`OT.GuardarOtCompleta`), alta/actualización/planificación de ciclos MP (`IngMantPreventivaCompleta`, `GuardarCicloMpCompleto`, `PlanificarCiclosCompleto`) con rollbacks ante errores parciales; desvinculación del estado estático compartido en `FrmVerDatosTecnicos`; sincronización de ordenamiento con `.Tag` en `FrmCartaGantt`; y eliminación de filas `nula` inflando `OTs Abiertas` en `FrmResumenes`.
- **Resiliencia COM/Excel/PDF y Cultura `es-CL`:** Sanitización reforzada de fórmulas DDE (`=`, `+`, `-`, `@`, espacios, tabuladores) y caracteres de control en `Utilitarios.SanitizarValorExcel`, escrituras PDF atómicas con respaldo nativo `iTextSharp`, liberación determinista de objetos COM y corrección de `TrySafeInt("1.000")`, `SafeSqlDateEnd` (`.997`) y `_imagenesOriginales` en botones primarios.
- **Optimización SQL y Árboles Diferidos (*Lazy TreeView*):** Vía rápida sin CTE recursiva para consultas raíz (`id <= 1`) en `CrgDatosGanttDetallado` (`1.253 ms → 13 ms`) y `InfCiclosMaquinasMp` (`919 ms → 20 ms`); materialización bajo demanda (`BeforeExpand` + búsqueda en caché completa) reduciendo nodos HWND iniciales (`150 ms`), y `CRG_NODOS_DST` en `~17,1 ms/iter`.
- **Respaldo y Migración DBA en `SrvMagicInfo` (`mantencion_debug` y `mantencion`):** Previos respaldos `COPY_ONLY` verificados con `CHECKSUM`, se aplicó la migración idempotente [migracion_dba_v2026.3.5.sql](docs/sql/migracion_dba_v2026.3.5.sql) (con reversión documentada en [rollback_dba_v2026.3.5.sql](docs/sql/rollback_dba_v2026.3.5.sql)) ampliando `dbo.usuario.clave` y los SPs asociados a `NVARCHAR(255)`, creando índices no agrupados de alto impacto (`IX_nodo_nodo_padre`, `IX_orden_trabajo_fecha_inicio`, `IX_orden_trabajo_hist_fecha_inicio`, `IX_auditoria_fecha_op`), añadiendo claves primarias en las 4 tablas faltantes (`detalle_pedido`, `personal_sta`, `turnos_personal`, `valor_moneda`) y reconciliando `idnodo = 135`.
- **Suite Formal `mantencion.Tests` (xUnit) y Empaquetado Triple:** Creación de proyecto de pruebas unitarias, seguridad, UI/UX (40 formularios y 148 botones), CLI e integración SQL integrado en `mantencion.sln` como compuerta bloqueante en CI (`build-and-package.yml`), generando las 3 distribuciones oficiales (`DEBUG.zip`, `PORTABLE_ZERO_DEPENDENCIES.zip`, `SETUP_ZERO_DEPENDENCIES.exe`) con `checksums_sha256.txt` y `RELEASE_NOTES.md`.

---

## [2026.3.4] — 2026-12-07

### Inicio de Sesión Simplificado y Menú Contextual Ver/Editar OT en Informes
- **Inicio de Sesión Limpio:** Se retiró el selector de servidor/base de datos y el botón de configuración de red de la ventana de **Inicio de Sesión** (`Login`), dejando la pantalla compacta y canalizando el ajuste externo hacia **`Configurar Servidor SQL.exe`** (y la administración interna hacia **Mantenedores → Configurar Servidor BD**).
- **Menú Contextual con Clic Derecho en Informe y Detalles de OT:** Implementación centralizada en `OT.ConfigurarMenuContextualOt` sobre `FrmInfOT` y los 6 formularios de detalle de resumen (`FrmDetalleOTDia`, `FrmDetalleOtEstado`, `FrmDetalleOtPendientes`, `FrmDetalleOTPorTecnico`, `FrmDetalleOtTipoFalla`, `FrmDetalleOtTurno`), permitiendo seleccionar automáticamente la fila bajo el cursor y elegir **Visualizar OT**, **Editar OT** (con control de permiso `PermisoModificarOt`) o **Copiar N° OT**.
- **Edición Directa desde Carga y Ficha de Detalle (`FrmDetalleOt`):** Refactorización de `frm_OT.CargarOrdenTrabajoExistente` para abrir directamente cualquier OT seleccionada desde informes (sin confirmación redundante) y adición de los botones **Editar OT** y **Cerrar** en `FrmDetalleOt` (corrigiendo además la precedencia del `num_ot` pasado explícitamente sobre la fila previa de `FrmInfOT`).

---

## [2026.3.3] — 2026-12-07

### Base por Defecto Configurada y Utilidad Independiente `Configurar Servidor SQL.exe`
- **Conexión Predeterminada al Entorno Objetivo:** Configuración predeterminada de fábrica en código y archivo `.config` apuntando a la instancia operativa solicitada con normalización explícita de parámetros TLS (`Trust Server Certificate` y `Encrypt=Optional`).
- **Utilidad Independiente Ligera (`Configurar Servidor SQL.exe`):** Nuevo ejecutable compacto (`~111 KB` compartiendo el runtime `.NET 11` en la misma carpeta de instalación y paquete portable, con acceso directo en Menú Inicio), compatible con interfaz gráfica y parámetros silenciosos (`--produccion`, `--pruebas`, `--original`), sincronizado directamente con el mismo archivo cifrado **Windows DPAPI** (`conexion_servidor.dpapi.cfg`).
- **Depuración Unificada `.deps.json`:** Extensión de `depurar_publicacion.py` para limpiar todos los manifiestos `*.deps.json` de la carpeta publicada (incluyendo `Configurar Servidor SQL.deps.json`) manteniendo compatibilidad limpia en arranque dual.

---

## [2026.3.2] — 2026-12-03

### Selector Directo de Conexión en Inicio de Sesión y Aislamiento DPAPI
- **Elección Directa de Conexión desde Login:** Se incorporó el selector **`Conectarse a:`** y botón de configuración avanzada directamente en **Inicio de Sesión** junto a botones rápidos de entorno (**Producción** / **Pruebas**) en **Configuración de Servidor BD**, permitiendo elegir la base de datos o servidor SQL antes de autenticarse sin reiniciar innecesariamente la ventana de acceso.
- **Aislamiento de Configuración Cifrada (`.dpapi.cfg`):** La configuración protegida mediante Windows DPAPI pasa a guardarse en archivo dedicado (`conexion_servidor.dpapi.cfg`), evitando conflictos de lectura con instalaciones anteriores y reseteando con seguridad ante cadenas dañadas o inválidas (`EsErrorDeConexionSql` reconoce también `ArgumentException`/`FormatException` de cadena inicial).

---

## [2026.3.1] — 2026-12-03

### Endurecimiento de Seguridad, Estabilización de Formularios y Limpieza Integral (.NET 11)
- **Seguridad y Protección de Credenciales (DPAPI + Fail-Closed):** Cifrado mediante Windows DPAPI (`ProtectedData` por usuario actual) para configuraciones de conexión personalizadas, preservación estricta de opciones TLS en cadena de conexión, protección fail-closed y bloqueo anti-escalamiento de privilegios en administración de usuarios, personal, auditoría y configuración de servidor.
- **Integridad de Datos y Backend:** Conversión integral de conexiones manuales a bloques deterministas `Using SqlConnection` en `Conexion`, `Nodo`, `OT`, `MantPreventiva` y `FrmResumenes`; análisis invariante a cultura regional (`InvariantCulture`) para decimales/fechas y sanitización de fórmulas Excel y XML.
- **Auditoría Completa UI/UX y Depuración (`40` Formularios Activos):** Eliminación del visor legado de reportes sin uso, corrección de solapamientos de controles y encabezados, adición de iconos, `ToolTip`s descriptivos, atajos `Esc`/`Enter` y validaciones de permisos de escritura en mantenedores y buscadores; incorporación de temporizadores *debounce* en consultas jerárquicas y de Carta Gantt.
- **Documentación, Capturas y Empaquetado Zero-Dependency:** Actualización de los 4 gráficos HiDPI del instalador, unificación de las 40 capturas visuales y carrusel animado (`carrusel_mockups.gif`) exclusivamente bajo estética **Windows 10/11**, y compilación limpia en **Debug**, **Release** (`.NET 11`) e **Inno Setup 7** (`0` errores, `0` advertencias, `0` logs de error).

---

## [2026.3.0] — 2026-12-01

### Migración Completa a .NET 11 e Inno Setup 7 (Zero-Dependency + Paquete Portable)
- **Migración a Microsoft .NET 11 (`net11.0-windows`):** Actualización completa del proyecto, ensamblado y runtime a `.NET 11.0` (`64 bits`) con **0 errores y 0 advertencias reales** en **Debug** y **Release** (cumpliendo todos los analizadores WinForms de `.NET 11`: `WFO1000`, `WFO2000`, `WFO3002` y eliminando la dependencia redundante `NU1510`).
- **Dependencias modernas sin `BinaryFormatter`:** Eliminación definitiva de `EnableUnsafeBinaryFormatterSerialization`, reemplazo del driver heredado de datos por **`Microsoft.Data.SqlClient 8.0.0`** (con normalización segura TLS/LAN) y actualización del motor PDF nativo a **`iTextSharp.LGPLv2.Core 3.8.8`**.
- **Migración a Inno Setup 7 (`7.1+`) con `0` advertencias:** Asistente moderno adaptable al tema claro/oscuro de Windows (`WizardStyle=modern dynamic`), motor nativo 64 bits con compresión LZMA2 Ultra64, descripciones genéricas simplificadas y eliminación de directivas obsoletas.
- **Distribución simplificada Zero-Dependency (Instalador + Paquete Portable):** Generación exclusiva del **Instalador Windows (`.exe`)** y del **Paquete Portable (`.zip`)** con soporte nativo de modo portable (`portable.mode`: configuración y logs contenidos en la propia carpeta portable e identificación dedicada en **Acerca de**).
- **Gráficas y capturas renovadas:** Regeneración automatizada de las 4 gráficas HiDPI del instalador (`wizard_banner` 1x/2x y `wizard_small` 1x/2x) junto a nuevas capturas `.NET 11` (`01_Inicio.png`, `41_FrmAcercaDe.png`) y carrusel animado actualizado.
- **Limpieza, seguridad y pruebas nativas `.NET 11`:** Eliminación de recursos sin uso, endurecimiento de lanzadores `.bat`/`.vbs` (reemplazando evaluación dinámica por ejecución segura `-File`), actualización de scripts de diagnóstico/pruebas a `.NET 11` y validación integral del instalador, paquete portable, 41 formularios y 144 botones con `0` errores en log.

---

## [2026.2.3 LTS] — 2026-11-24

### Edición Exclusiva Windows (`64 bits`), Gráficas del Instalador y Limpieza CI/CD
- **Eliminación completa de componentes heredados multiplataforma:** Remoción íntegra de scripts, lanzadores, recursos y artefactos ajenos a Windows en el código fuente, instaladores, documentación y flujo CI/CD.
- **Gráficas del instalador automatizadas:** Regeneración automática de banners corporativos sincronizados con `VERSION.txt` y descripciones simplificadas.
- **Seguridad en publicación:** Manejo seguro de credenciales en memoria en scripts de sincronización GitHub.

---

## [2026.2.2 LTS] — 2026-11-24

### Gestión Integral de Personal (CRUD Completo y Lotes)
- **Padrón completo integrado en `Mantenedores → Personal`:** Carga unificada de todo el personal (activos e inactivos) con búsqueda en vivo, filtros combinables por **Estado**, **Planta**, **Sección** y **Cargo**, y contador resumen en tiempo real.
- **CRUD completo y compatibilidad con RUT dígito verificador `K`:** Operación completa en pantalla única con actualización transaccional auditada y protección de registros con historial operativo.
- **Gestión por lotes con checkboxes (`Sel.`):** Activar, desactivar, reasignar Planta/Sección/Cargo y eliminar masivamente con exportación selectiva a Excel y PDF.
- **Compilación estricta (`0` errores, `0` advertencias):** Eliminación de supresiones globales tras corregir 236 advertencias implícitas y de enlace tardío COM.

---

## [2026.2.1 LTS] — 2026-11-23

### Auditoría, Seguridad, Limpieza y Estabilidad
- Limpieza de código muerto, invalidación integral de cachés en caliente, refuerzo de permisos de Administrador y normalización ortográfica de interfaz.
- Incorporación de guías técnicas, funcionales, de compilación y de despliegue en `/docs`.

---

## [2026.2.0 LTS] — 2026-11-20

### Versionado, Identificación y Mejoras Funcionales
- **Control centralizado de versiones (`VERSION.txt`)**, ventana **Acerca de** con fecha y hora exacta de instalación e indicador permanente de versión en esquina inferior derecha.
- **Rangos de fecha por defecto `[Ayer .. Hoy]`** en todos los formularios de informes, auditoría y turnos.
- **Carta Gantt en color sólido puro:** Eliminación de textos superpuestos en celdas coloreadas tanto en vista interactiva como en exportación Excel y PDF.

---

## [2026.1 LTS] — 2026-11-19

### Novedades y Estabilización
- Carta Gantt con selección múltiple (`Solo Marcados`), búsqueda directa por `N° MP` / `ID Ciclo` y soporte multi-año (`>1000` columnas diarias).
- Informes de Mantención Preventiva (individual y varias máquinas), exportación horizontal completa a Excel y PDF sin dependencias externas, y administración granular de usuarios y 21 permisos.
