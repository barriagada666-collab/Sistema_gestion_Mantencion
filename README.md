<div align="center">

<p align="center">
  <img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/main/mantencion/installer_art/cambiaso_logo_nuevo.png" alt="Cambiaso Hnos. S.A.C." width="260" />
</p>

# Sistema de Gestión Departamento Mantención
### Cambiaso Hnos. S.A.C. — División de Mantención Industrial
**Plataforma corporativa de escritorio Windows (`64 bits`) sobre Microsoft .NET 11, ClosedXML `.xlsx`, PDF A4, Dashboard Ejecutivo KPI y Fusión Inteligente de Personal**

[![Último Release](https://img.shields.io/badge/Release-v2026.4.0%20(.NET%2011)-025E87.svg?style=for-the-badge&labelColor=0F2D44&logoColor=white)](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/tag/v2026.4.0) [![CI/CD](https://img.shields.io/github/actions/workflow/status/barriagada666-collab/Sistema_gestion_Mantencion/build-and-package.yml?branch=main&style=for-the-badge&label=CI%2FCD&labelColor=0191B3)](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/actions/workflows/build-and-package.yml) [![Inno Setup 7](https://img.shields.io/badge/Inno%20Setup-Inno%20Setup%207.1-0191B3?style=for-the-badge&logoColor=white&labelColor=0F2D44)](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/tag/v2026.4.0) [![Plataforma](https://img.shields.io/badge/Plataforma-Windows%2010%20%2F%2011%20(64%20bits)-025E87.svg?style=for-the-badge&labelColor=0F2D44&logoColor=white)](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases)

</div>

---

## 1. Nombre y Descripción

**Sistema de Gestión Departamento Mantención** (`v2026.4.0`) es la aplicación corporativa de escritorio de **Cambiaso Hnos. S.A.C.** desarrollada en Visual Basic .NET / C# sobre **Microsoft .NET 11 (`net11.0-windows`)**, **Windows Forms**, **SQL Server** (`Microsoft.Data.SqlClient 8.0.0`) e **Inno Setup 7**.

Centraliza la operación completa del área de mantención industrial: Órdenes de Trabajo (OT), detenciones de máquinas, mantención preventiva, Carta Gantt multi-año, jerarquía Plantas/Secciones/Máquinas, personal técnico, fusión inteligente de identidades, Dashboard Ejecutivo KPI y reportería nativa `.xlsx` + `.pdf` **sin dependencia alguna de Microsoft Office COM**.

---

## 2. Objetivo

Entregar una plataforma industrial auditada, estable, segura y autónoma (*Zero-Dependency*), con integridad histórica verificable en base de datos, estadísticas confiables sin doble contabilización y exportación estandarizada **XLSX + PDF A4**.

---

## 3. Características Principales

- **Cero Dependencias de Office COM / Runtimes Externos:** Exportación genuina OpenXML **`.xlsx`** mediante **`ClosedXML 0.105.1`** y **PDF A4** estandarizado con **`iTextSharp.LGPLv2.Core 3.8.8`**, más distribución **Zero-Dependency** con `.NET 11` embebido.
- **Dashboard Ejecutivo Modernizado (8 KPIs + 6 Gráficos GDI+ + Drill-Down):** Tarjetas clicables con comparativa período vs período, filtros globales sincronizados (`Desde`, `Hasta`, `Planta`, `Sección`, `Máquina`, `Técnico`, `Estado`, `Tipo Mantenimiento`), algoritmo *Sweep-Line* sin solapamiento de detenciones y visor modal de detalle con clic derecho OT.
- **Fusión Inteligente de Personal y Usuarios:** Asistente transaccional de consolidación múltiple por checkboxes y radio button principal en 5 etapas (Datos Personales, Órdenes de Trabajo, Datos Asociados Cruzados, Conflictos y Resumen) con equivalencias históricas reversibles.
- **CRUD Integral de Activos, OT Multi-Máquina y Detenciones:** Administración completa de **Plantas** (`FrmPlantas`), **Secciones** (`FrmSeccion`), **Cargos** (`FrmCargo`), **Nodos/Máquinas** (`FrmAdminNodos`) con cascada CTE, **OT Multi-Nodo** (`dbo.ot_nodos`) y **Detenciones de Equipos** (`dbo.ot_detenciones`).
- **Seguridad Reforzada:** Hashing **PBKDF2-SHA256** (`SeguridadHelper.vb`) migrado progresivamente en el inicio de sesión (`NVARCHAR(255)`), cifrado de conexión **Windows DPAPI** (`conexion_servidor.dpapi.cfg`), validación **RUT Módulo 11**, redacción de secretos en bitácoras y autorización **fail-closed** (`PermisoFusionPersonal = 22`).
- **Observabilidad Centralizada:** `RegistroErrores.vb` con identificador de correlación, rotación automática a `5 MB`, redacción automática de secretos y lógica de reintento ante fallos SQL transitorios.

---

## 4. Módulos y Funcionalidades

| Módulo | Formularios Clave | Funcionalidades Principales |
| :--- | :--- | :--- |
| **Acceso y Shell** | `Inicio`, `Login`, `principal`, `FrmAcercaDe`, `FrmConfiguracionServidor`, `Configurar Servidor SQL.exe` | Arranque corporativo, sesión PBKDF2/DPAPI, shell MDI con barra de estado, configuración SQL por UI o CLI (`--produccion`, `--pruebas`, `--original`). |
| **Órdenes de Trabajo** | `frm_OT`, `FrmDetalleOt`, `FrmInfOT` | CRUD transaccional OT, asociación multi-máquina (`ot_nodos`), registro de detenciones (`ot_detenciones`), menú contextual clic derecho (Visualizar / Editar / Copiar N° OT) y exportación `InfOT.xlsx`/A4 PDF. |
| **Mantención Preventiva y Gantt** | `FrmMp`, `FrmPlanificarCiclos`, `FrmAdminTareasNodo`, `FrmInfMantPrev`, `FrmInfMantPrevCiclosMaq`, `FrmCartaGantt` | Pautas preventivas, ciclos, tareas, planificación por lotes, Carta Gantt multi-año interactiva en color sólido y exportación XLSX/PDF. |
| **Activos y Fichas Técnicas** | `FrmPlantas`, `FrmSeccion`, `FrmAdminNodos`, `FrmDatosTecnicos`, `FrmDatosTecnicosNodo`, `FrmVerDatosTecnicos` | Alta/edición/activación/desactivación de Plantas y Secciones, árbol diferido con recálculo CTE de niveles, fichas técnicas por máquina con exportación XLSX/PDF. |
| **Personal y Fusión** | `FrmPersonal`, `FrmCargo`, `FrmCalendarioTurno`, `FrmFusionPersonal`, `FrmBuscarPersonal` | Padrón integral CRUD + acciones por lotes + validación RUT `K` + calendario de turnos + **Fusión Inteligente de Personal** y reversión transaccional. |
| **Dashboard y Estadísticas** | `FrmResumenes`, `FrmDrillDownDashboard`, `EstadisticasService`, `PanelGraficosGdi` | **8 KPIs ejecutivos clicables**, filtros globales, comparación temporal, 6 gráficos vectoriales GDI+ planos, tablas consistentes y exportaciones XLSX/PDF 1:1. |
| **Seguridad y Auditoría** | `FrmAdminUsuarios`, `FrmAdminAuditoria` | Gestión de usuarios y perfiles (`22` facultades), auditoría operativa con KPIs, filtro en vivo y atajos (`F5`, `Esc`). |

---

## 5. Tecnologías y Arquitectura

- **Lenguaje y Framework:** Visual Basic .NET & C# sobre **Microsoft .NET 11.0 (`net11.0-windows`, x64)**.
- **Arquitectura:** Cliente Windows Forms MDI modular dividida en Capa de Presentación (**42 formularios**), Capa de Servicios (`EstadisticasService`, `FusionPersonalService`, `ExportadorXlsxCorporativo`, `ExportadorPdfCorporativo`, `SeguridadHelper`, `RegistroErrores`, `OT`, `MantPreventiva`, `Personal`, `Nodo`, `Planta`, `Seccion`, `Cargo`, `Usuario`) y Capa de Datos SQL Server (`Conexion.vb`).
- **Base de Datos:** Microsoft SQL Server con acceso parametrizado vía **`Microsoft.Data.SqlClient 8.0.0`**, transacciones explícitas `SqlTransaction`, tablas relacionales históricas y migración DBA incremental.

Ver detalle extendido en [docs/ARQUITECTURA_TECNICA.md](docs/ARQUITECTURA_TECNICA.md).

---

## 6. Requisitos y Dependencias

- **Sistema Operativo:** Windows 10 o Windows 11 (`64 bits`).
- **Red / Datos:** Acceso a SQL Server corporativo (`SrvMagicInfo`).
- **Dependencias NuGet (`0` vulnerabilidades conocidas `NU1903`):**
  - `Microsoft.Data.SqlClient` `8.0.0`
  - `Microsoft.Bcl.Cryptography` `10.0.16`
  - `ClosedXML` `0.105.1` *(generación OpenXML `.xlsx` nativa sin Office)*
  - `iTextSharp.LGPLv2.Core` `3.8.8` *(generación PDF A4 corporativa)*
  - Suite de pruebas: `xunit 2.9.3`, `xunit.runner.visualstudio 3.1.5`, `Microsoft.NET.Test.Sdk 17.14.1`.
- **Instalación y Portable Zero Dependencies:** No requieren instalar `.NET 11 Runtime` ni Microsoft Office por separado.

---

## 7. Instalación, Configuración y Uso Portable

### Instalación Estándar (`SETUP_ZERO_DEPENDENCIES.exe`)
1. Descargue `Sistema_Mantencion_v2026.4.0_SETUP_ZERO_DEPENDENCIES.exe`.
2. Ejecute el asistente Inno Setup 7 (soporta instalación silenciosa: `/VERYSILENT /SUPPRESSMSGBOXES /NORESTART` o `/DIR="C:\Ruta"`).
3. El instalador conserva configuraciones personalizadas y habilita desinstalación limpia (`unins000.exe`).

### Guía de Versión Portable (`PORTABLE_ZERO_DEPENDENCIES.zip`)
1. Descomprima `Sistema_Mantencion_v2026.4.0_PORTABLE_ZERO_DEPENDENCIES.zip` en cualquier carpeta escribible.
2. Ejecute `Sistema de Gestion Mantencion.exe`. Al detectar `portable.mode`, la configuración cifrada DPAPI (`conexion_servidor.dpapi.cfg`) y los logs (`logs\`) permanecen contenidos en la misma carpeta portable.
3. Para cambiar servidor/BD antes de entrar: ejecute `Configurar Servidor SQL.exe` (soporta interfaz gráfica y flags CLI `--produccion`, `--pruebas`, `--original`, `--help`).

Ver guía completa en [docs/GUIA_DESPLIEGUE.md](docs/GUIA_DESPLIEGUE.md) y [docs/MANUAL_FUNCIONAL.md](docs/MANUAL_FUNCIONAL.md).

---

## 8. Base de Datos, Respaldos y Migraciones

- **Esquema y Migración `v2026.4.0`:** Scripts idempotentes versionados en [`docs/sql/migracion_dba_v2026.4.0.sql`](docs/sql/migracion_dba_v2026.4.0.sql) y reversión documentada en [`docs/sql/rollback_dba_v2026.4.0.sql`](docs/sql/rollback_dba_v2026.4.0.sql).
- **Objetos incorporados/actualizados en `v2026.4.0`:**
  - `dbo.ot_nodos`, `dbo.ot_detenciones`, `dbo.calendario_asignaciones_turno`, `dbo.personal_fusion_lotes`, `dbo.personal_fusion_equivalencias`.
  - Columnas de trazabilidad y estado activo en `centro_trabajo`, `seccion`, `cargos`, `personal`, `usuario`.
  - 9 índices optimizados para consultas de Dashboard, detenciones y auditoría, más facultad `PermisoFusionPersonal = 22`.
- **Protección de Datos:** Respaldo obligatorio antes de cualquier cambio de esquema; pruebas automatizadas ejecutadas exclusivamente sobre la base aislada **`mantencion_debug`** preservando intacta la base productiva.

---

## 9. Dashboard Ejecutivo, Fusión de Personal y Reportes XLSX/PDF

### Dashboard Ejecutivo (`FrmResumenes`)
- **8 KPIs Oficiales:** (1) Órdenes de Trabajo, (2) Cumplimiento OT (`Terminadas / (Total - Anuladas)`), (3) OT Atrasadas (`> 7 días`), (4) Mantención Preventiva, (5) Detenciones Netas sin solapamiento (*Sweep-Line*), (6) Rendimiento de Máquinas, (7) Distribución por Sección, (8) Carga de Trabajo Técnicos.
- **6 Gráficos Vectoriales Limpios (`PanelGraficosGdi`):** Donut OT por Estado, Evolución Mensual, Detenciones Netas por Máquina, Donut Preventivo, OT por Sección y Causas de Falla — sin efectos 3D ni sobrecarga visual.
- **Drill-Down Verificable:** Cada KPI, gráfico o fila de grilla abre `FrmDrillDownDashboard` con búsqueda instantánea, exportación XLSX/PDF y menú contextual clic derecho para visualizar/editar la OT original.

### Fusión Inteligente de Personal (`FrmFusionPersonal`)
- Grilla filtrable con selección múltiple por checkbox, detección de duplicados por RUT Módulo 11, correo, alias y nombre; elección de **registro principal** por radio button; asistente de 5 etapas con revisión manual de conflictos y cuentas de usuario (sin copiar ni mezclar contraseñas); registro histórico y botón de reversión por lote.

### Exportaciones Corporativas `.xlsx` y PDF A4
- **Nombres estandarizados:** `Cambiaso_Mantencion_<TipoInforme>_YYYYMMDD_HHMM.xlsx` / `.pdf`.
- **XLSX Corporativo (`ClosedXML`):** Logotipo Cambiaso, paleta azul corporativa (`#025E87` / `#0191B3`), autofiltro, filas congeladas, fechas tipadas inmunes a cultura `en-US`, fórmulas verificadas (`=SUM`, `=COUNTA`, `=AVERAGE`), configuración A4 y fidelidad estructural exacta en `InfOT`.
- **PDF Corporativo (`iTextSharp`):** Encabezado repetido automático, franja ejecutiva KPI, orientación A4, tabla ajustada sin cortes y pie `"Página X de Y"`, compartiendo los mismos datos y filtros del libro Excel.

---

## 10. Seguridad, Diagnóstico y Pruebas

- **Seguridad:** Hashing `PBKDF2-SHA256` (`SeguridadHelper.vb`), cifrado DPAPI de conexión, autorización fail-closed en UI y capa de servicios, sanitización DDE (`'`), validación RUT Módulo 11 y ausencia total de credenciales en repositorio.
- **Diagnóstico (`RegistroErrores.vb`):** Trazas estructuradas con `CorrelationId`, rotación de archivos a `5 MB`, redacción automática de contraseñas y reintento controlado ante errores SQL transitorios.
- **Compilación y Calidad:**
  - `Debug` y `Release` compilados con `-p:NoWarn=""`: **0 errores, 0 advertencias**.
  - **Suite `mantencion.Tests` (xUnit):** **`21/21` pruebas aprobadas en Debug y `21/21` en Release** (unitarias, seguridad, auditoría visual y layout responsivo en los **42 formularios** y **169 botones** en modo MDI + standalone mediante [`UiLayoutHelper.vb`](mantencion/class/UiLayoutHelper.vb), alineación y renderizado jerárquico del **TreeView moderno (`Opción 1` sin badge)**, exportaciones `.xlsx`/PDF en culturas `en-US` y `es-CL`, paridad SQL del Dashboard, CRUD Plantas/Secciones, ciclo completo de Multi-Fusión + Reversión en `mantencion_debug` y **compatibilidad dual sin modificar `mantencion` ni `mantencion_debug`**), además de **`15/15` pruebas offline en Release**.

Ver detalle de compilación en [docs/GUIA_COMPILACION.md](docs/GUIA_COMPILACION.md).

---

## 11. Capturas Actualizadas (`v2026.4.0`)

<p align="center">
  <img src="docs/screenshots/15_FrmResumenes.png" alt="Dashboard Ejecutivo KPI v2026.4.0" width="440" />
  <img src="docs/screenshots/42_FrmFusionPersonal.png" alt="Fusión Inteligente de Personal v2026.4.0" width="440" />
</p>
<p align="center">
  <img src="docs/screenshots/43_FrmDrillDownDashboard.png" alt="Visor Drill-Down Verificable v2026.4.0" width="440" />
  <img src="docs/screenshots/41_FrmAcercaDe.png" alt="Ventana Acerca de v2026.4.0" width="440" />
</p>

<details>
<summary>📸 <strong>Galería de capturas anteriores por módulo</strong></summary>

Consulte las capturas completas en [`docs/screenshots/`](docs/screenshots) y el carrusel general en [`docs/screenshots/carrusel_mockups.gif`](docs/screenshots/carrusel_mockups.gif).

</details>

---

## 12. Descarga Oficial (`v2026.4.0`) y Checksums SHA-256

> **Descargas oficiales en GitHub Releases:** [https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/tag/v2026.4.0](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/tag/v2026.4.0)

| Modalidad | Archivo | Tamaño exacto | SHA-256 | Requisitos |
| :--- | :--- | :---: | :--- | :--- |
| 🪟 **Instalador Windows Zero-Dep** | `Sistema_Mantencion_v2026.4.0_SETUP_ZERO_DEPENDENCIES.exe` | `45.42 MB` (`47,624,600 bytes`) | `727CC875526C8BF592739ACBA47F5114A3B6FB8944176B475B468F3CBC9282CB` | Windows 10/11 x64 |
| 📦 **Portable Zero-Dep** | `Sistema_Mantencion_v2026.4.0_PORTABLE_ZERO_DEPENDENCIES.zip` | `61.18 MB` (`64,156,242 bytes`) | `22E771584CD44999791F7C436639AC2CBC945DE3CBCCCF1229FF686F3F995023` | Windows 10/11 x64 |
| 🛠️ **Compilación Debug (`.pdb`)** | `Sistema_Mantencion_v2026.4.0_DEBUG.zip` | `39.01 MB` (`40,904,394 bytes`) | `38D559496EA25B20EC24C7C2F3F5237D8E8AAF517DC96647733EC8F899C78D52` | `.NET 11` Desktop Runtime x64 |

Verificación rápida en PowerShell:
```powershell
Get-FileHash .\Instalador\Sistema_Mantencion_v2026.4.0_* -Algorithm SHA256
```

---

## 13. Solución de Problemas y Documentación Relacionada

| Problema común | Causa probable | Solución recomendada |
| :--- | :--- | :--- |
| Error de conexión SQL / Timeout | Servidor inaccesible o cadena previa corrupta | Ejecutar `Configurar Servidor SQL.exe --original` (o `--pruebas`) y revisar conectividad VPN/LAN hacia el servidor SQL. |
| Acceso restringido a módulos o Fusión | Perfil sin permiso asignado | Un **Administrador** debe habilitar la facultad correspondiente en **Mantenedores → Usuarios y Perfiles**. |
| Error al abrir archivo exportado | Bloqueo por visor abierto previamente | Cerrar el documento `.xlsx` o `.pdf` anterior o guardar con nuevo nombre. |
| Diagnóstico técnico | Excepción en operación SQL o exportación | Consultar los logs diarios rotativos en `%LOCALAPPDATA%\SistemaMantencion\logs\` (instalado) o `logs\` (portable). |

- Historial completo de versiones: [CHANGELOG.md](CHANGELOG.md)
- Notas oficiales de la versión: [RELEASE_NOTES.md](RELEASE_NOTES.md)
- Artefactos e integridad: [Instalador/README.md](Instalador/README.md) & [`Instalador/checksums_sha256.txt`](Instalador/checksums_sha256.txt)

---

<div align="center">

**Cambiaso Hnos. S.A.C.** — *División de Mantención Industrial*  
Desarrollado y mantenido por **Boris Arriagada**

</div>
