<div align="center">

<p align="center">
  <img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/mantencion/installer_art/cambiaso_logo_nuevo.png" alt="Cambiaso Hnos. S.A.C." width="260" />
</p>

# Sistema de Gestión Departamento Mantención
### Cambiaso Hnos. S.A.C. — División de Mantención Industrial
**Aplicación corporativa de escritorio para Windows (64 bits) sobre .NET 11 e Inno Setup 7 — Órdenes de Trabajo, Mantención Preventiva, Carta Gantt, Activos y Personal**

[![CI/CD](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/actions/workflows/build-and-package.yml/badge.svg?branch=migracion-net11)](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/actions/workflows/build-and-package.yml)
[![Versión](https://img.shields.io/badge/Versi%C3%B3n-2026.3.5-025E87.svg)](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/tag/v2026.3.5)
[![Runtime](https://img.shields.io/badge/.NET-11.0%20Zero--Dependency-512BD4.svg)](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/tag/v2026.3.5)
[![Plataforma](https://img.shields.io/badge/Plataforma-Windows%2010%20%2F%2011%20(64%20bits)-0191B3.svg)](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases)

<p align="center">
  <a href="https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/download/v2026.3.5/Sistema_Mantencion_v2026.3.5_SETUP_ZERO_DEPENDENCIES.exe"><img src="https://img.shields.io/badge/%E2%AC%87%EF%B8%8F_INSTALADOR_WINDOWS-v2026.3.5-025E87?style=for-the-badge&logo=windows&logoColor=white" alt="Descargar Instalador Windows" /></a>&nbsp;
  <a href="https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/download/v2026.3.5/Sistema_Mantencion_v2026.3.5_PORTABLE_ZERO_DEPENDENCIES.zip"><img src="https://img.shields.io/badge/%F0%9F%93%A6_PAQUETE_PORTABLE_ZIP-v2026.3.5-0191B3?style=for-the-badge&logo=files&logoColor=white" alt="Descargar Paquete Portable" /></a>&nbsp;
  <a href="https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/download/v2026.3.5/Sistema_Mantencion_v2026.3.5_DEBUG.zip"><img src="https://img.shields.io/badge/%F0%9F%9B%A0%EF%B8%8F_PAQUETE_DEBUG_ZIP-v2026.3.5-334155?style=for-the-badge&logo=windows&logoColor=white" alt="Descargar Paquete Debug" /></a>
</p>

</div>

---

## 📌 Descripción del Proyecto

El **Sistema de Gestión Departamento Mantención** es una aplicación corporativa de escritorio para **Windows 10 y Windows 11 (64 bits)** desarrollada sobre **Microsoft .NET 11** y empaquetada con **Inno Setup 7**, diseñada para planificar, registrar, ejecutar y controlar integralmente las operaciones de mantenimiento correctivo y preventivo, la programación Carta Gantt, el inventario jerárquico de equipos y la gestión del personal técnico de **Cambiaso Hnos. S.A.C.**

---

## ⚙️ Características Principales

- **Plataforma Moderna `.NET 11` + `Inno Setup 7` (Zero-Dependency):** Ejecutable autocontenido de alto rendimiento sin dependencias previas de runtime, con motor de datos moderno (`Microsoft.Data.SqlClient 8`), motor PDF nativo actualizado (`iTextSharp 3.8`), herramienta independiente **`Configurar Servidor SQL.exe`** en la carpeta de instalación/portable, asistente adaptable al tema claro/oscuro de Windows y **modo portable real** (`portable.mode`).
- **Órdenes de Trabajo (OT) e Informes Interactivos:** Creación, edición, asignación de técnicos, tiempos de detención, insumos/repuestos, OT externas y cierre o anulación controlada por permisos; con **menú contextual por clic derecho** en el **Informe de Órdenes de Trabajo** y reportes de detalle OT para **Visualizar OT**, **Editar OT** (con apertura directa del editor) o **Copiar N° OT**.
- **Mantención Preventiva y Carta Gantt:** Pautas periódicas, planificación masiva de ciclos, selección múltiple por casillas (`Solo Marcados`), búsqueda directa por **N° de Mantención (`N° MP`)**, **ID de Ciclo**, máquina, estado o fecha de inicio, vista multi-año en color sólido puro y panel detallado de tareas.
- **Gestión Integral de Personal (CRUD Completo y Lotes):** Padrón completo (activos e inactivos) en pantalla única con búsqueda en vivo, filtros combinables por **Estado**, **Planta**, **Sección** y **Cargo**, CRUD completo (compatible con dígito verificador `K`), **gestión masiva por lotes con checkboxes (`Sel.`)** y exportación selectiva a **Excel** y **PDF**.
- **Activos, Fichas Técnicas y Turnos:** Árbol jerárquico acelerado en un recorrido, especificaciones técnicas, catálogos operativos y calendario de turnos.
- **Informes y Exportación Nativa:** Selectores inicializados por defecto al rango **ayer – hoy**, reportes de OT, resúmenes KPI e informes preventivos con exportación directa a **Excel** y **PDF horizontal completo**.
- **Seguridad, Trazabilidad y Calidad Verificada:** Protección aislada de conexión mediante cifrado **Windows DPAPI** (`.dpapi.cfg`), control granular **fail-closed** centralizado (`Usuario.TienePermisoModulo`) en las **21** facultades por perfil y en la capa de servicios (`Personal`, `OT`, `MantPreventiva`, catálogos, usuarios), bitácora de auditoría operativa, compilación estricta (`0 errores, 0 advertencias` con `-p:NoWarn=""`), suite de pruebas automatizadas **`mantencion.Tests`** (`xUnit`) integrada en CI/CD y ventana **Acerca de** con fecha/hora exacta de instalación.

---

## 🖼️ Capturas del Sistema

<p align="center">
  <img src="docs/screenshots/carrusel_mockups.gif" alt="Vista general de módulos del Sistema de Gestión Mantención v2026.3.5 (.NET 11)" width="880" />
</p>

<details>
<summary>📸 <strong>Ver las 40 capturas individuales (incluyendo Arranque .NET 11, Gestión de Personal y Acerca de)</strong></summary>

<br/>

| Vista (Impar) | Vista (Par) |
| :---: | :---: |
| **01.** Pantalla de Arranque Corporativa (`.NET 11`)<br/>[<img src="docs/screenshots/01_Inicio.png" width="400" alt="01"/>](docs/screenshots/01_Inicio.png) | **02.** Inicio de Sesión Corporativo<br/>[<img src="docs/screenshots/02_Login.png" width="400" alt="02"/>](docs/screenshots/02_Login.png) |
| **03.** Escritorio Principal MDI<br/>[<img src="docs/screenshots/03_principal.png" width="400" alt="03"/>](docs/screenshots/03_principal.png) | **04.** Configuración de Conexión Corporativa<br/>[<img src="docs/screenshots/04_FrmConfiguracionServidor.png" width="400" alt="04"/>](docs/screenshots/04_FrmConfiguracionServidor.png) |
| **05.** Gestión de Órdenes de Trabajo<br/>[<img src="docs/screenshots/05_frm_OT.png" width="400" alt="05"/>](docs/screenshots/05_frm_OT.png) | **06.** Detalle Completo de OT<br/>[<img src="docs/screenshots/06_FrmDetalleOt.png" width="400" alt="06"/>](docs/screenshots/06_FrmDetalleOt.png) |
| **07.** Gestión de Mantención Preventiva<br/>[<img src="docs/screenshots/07_FrmMp.png" width="400" alt="07"/>](docs/screenshots/07_FrmMp.png) | **08.** Tareas Preventivas por Máquina<br/>[<img src="docs/screenshots/08_FrmAdminTareasNodo.png" width="400" alt="08"/>](docs/screenshots/08_FrmAdminTareasNodo.png) |
| **09.** Planificador Masivo de Ciclos<br/>[<img src="docs/screenshots/09_FrmPlanificarCiclos.png" width="400" alt="09"/>](docs/screenshots/09_FrmPlanificarCiclos.png) | **10.** Informe de Órdenes de Trabajo<br/>[<img src="docs/screenshots/10_FrmInfOT.png" width="400" alt="10"/>](docs/screenshots/10_FrmInfOT.png) |
| **11.** Informe de Mantención Preventiva<br/>[<img src="docs/screenshots/12_FrmInfMantPrev.png" width="400" alt="11"/>](docs/screenshots/12_FrmInfMantPrev.png) | **12.** Comparativo de Ciclos Multi-Máquina<br/>[<img src="docs/screenshots/13_FrmInfMantPrevCiclosMaq.png" width="400" alt="12"/>](docs/screenshots/13_FrmInfMantPrevCiclosMaq.png) |
| **13.** Carta Gantt Preventiva<br/>[<img src="docs/screenshots/14_FrmCartaGantt.png" width="400" alt="13"/>](docs/screenshots/14_FrmCartaGantt.png) | **14.** Resúmenes y KPIs Estadísticos<br/>[<img src="docs/screenshots/15_FrmResumenes.png" width="400" alt="14"/>](docs/screenshots/15_FrmResumenes.png) |
| **15.** Detalle OT Por Día<br/>[<img src="docs/screenshots/16_FrmDetalleOTDia.png" width="400" alt="15"/>](docs/screenshots/16_FrmDetalleOTDia.png) | **16.** Detalle OT Por Técnico<br/>[<img src="docs/screenshots/17_FrmDetalleOTPorTecnico.png" width="400" alt="16"/>](docs/screenshots/17_FrmDetalleOTPorTecnico.png) |
| **17.** Detalle OT Por Estado<br/>[<img src="docs/screenshots/18_FrmDetalleOtEstado.png" width="400" alt="17"/>](docs/screenshots/18_FrmDetalleOtEstado.png) | **18.** Detalle OTs Pendientes<br/>[<img src="docs/screenshots/19_FrmDetalleOtPendientes.png" width="400" alt="18"/>](docs/screenshots/19_FrmDetalleOtPendientes.png) |
| **19.** Detalle OT Por Falla<br/>[<img src="docs/screenshots/20_FrmDetalleOtTipoFalla.png" width="400" alt="19"/>](docs/screenshots/20_FrmDetalleOtTipoFalla.png) | **20.** Detalle OT Por Turno<br/>[<img src="docs/screenshots/21_FrmDetalleOtTurno.png" width="400" alt="20"/>](docs/screenshots/21_FrmDetalleOtTurno.png) |
| **21.** Estructura Jerárquica de Activos<br/>[<img src="docs/screenshots/22_FrmAdminNodos.png" width="400" alt="21"/>](docs/screenshots/22_FrmAdminNodos.png) | **22.** Catálogo de Datos Técnicos<br/>[<img src="docs/screenshots/23_FrmDatosTecnicos.png" width="400" alt="22"/>](docs/screenshots/23_FrmDatosTecnicos.png) |
| **23.** Fichas Técnicas por Máquina<br/>[<img src="docs/screenshots/24_FrmDatosTecnicosNodo.png" width="400" alt="23"/>](docs/screenshots/24_FrmDatosTecnicosNodo.png) | **24.** Consulta de Ficha Técnica<br/>[<img src="docs/screenshots/25_FrmVerDatosTecnicos.png" width="400" alt="24"/>](docs/screenshots/25_FrmVerDatosTecnicos.png) |
| **25.** Gestión Integral de Personal (CRUD y Lotes)<br/>[<img src="docs/screenshots/26_FrmPersonal.png" width="400" alt="25"/>](docs/screenshots/26_FrmPersonal.png) | **26.** Calendario de Turnos<br/>[<img src="docs/screenshots/27_FrmCalendarioTurno.png" width="400" alt="26"/>](docs/screenshots/27_FrmCalendarioTurno.png) |
| **27.** Administración de Cargos<br/>[<img src="docs/screenshots/28_FrmCargo.png" width="400" alt="27"/>](docs/screenshots/28_FrmCargo.png) | **28.** Mantenedor de Plantas<br/>[<img src="docs/screenshots/29_FrmPlantas.png" width="400" alt="28"/>](docs/screenshots/29_FrmPlantas.png) |
| **29.** Mantenedor de Secciones<br/>[<img src="docs/screenshots/30_FrmSeccion.png" width="400" alt="29"/>](docs/screenshots/30_FrmSeccion.png) | **30.** Usuarios, Perfiles y Permisos<br/>[<img src="docs/screenshots/31_FrmAdminUsuarios.png" width="400" alt="30"/>](docs/screenshots/31_FrmAdminUsuarios.png) |
| **31.** Auditoría de Operaciones<br/>[<img src="docs/screenshots/32_FrmAdminAuditoria.png" width="400" alt="31"/>](docs/screenshots/32_FrmAdminAuditoria.png) | **32.** Selector de Mantención Preventiva<br/>[<img src="docs/screenshots/33_FrmBuscarMp.png" width="400" alt="32"/>](docs/screenshots/33_FrmBuscarMp.png) |
| **33.** Selector de Ciclos MP<br/>[<img src="docs/screenshots/34_FrmBuscarCiclo.png" width="400" alt="33"/>](docs/screenshots/34_FrmBuscarCiclo.png) | **34.** Selector de Tareas Preventivas<br/>[<img src="docs/screenshots/35_FrmBuscarTareasMp.png" width="400" alt="34"/>](docs/screenshots/35_FrmBuscarTareasMp.png) |
| **35.** Selector de Personal<br/>[<img src="docs/screenshots/36_FrmBuscarPersonal.png" width="400" alt="35"/>](docs/screenshots/36_FrmBuscarPersonal.png) | **36.** Búsqueda de Insumos y Repuestos<br/>[<img src="docs/screenshots/37_FrmBuscarInsumo.png" width="400" alt="36"/>](docs/screenshots/37_FrmBuscarInsumo.png) |
| **37.** Selector de Datos Técnicos<br/>[<img src="docs/screenshots/38_FrmBuscarDatosTecnicos.png" width="400" alt="37"/>](docs/screenshots/38_FrmBuscarDatosTecnicos.png) | **38.** Selector de Plantas<br/>[<img src="docs/screenshots/39_FrmBuscarPlanta.png" width="400" alt="38"/>](docs/screenshots/39_FrmBuscarPlanta.png) |
| **39.** Selector de Secciones<br/>[<img src="docs/screenshots/40_FrmBuscarSeccion.png" width="400" alt="39"/>](docs/screenshots/40_FrmBuscarSeccion.png) | **40.** Acerca de (Versión, `.NET 11` y Fecha de Instalación)<br/>[<img src="docs/screenshots/41_FrmAcercaDe.png" width="400" alt="40"/>](docs/screenshots/41_FrmAcercaDe.png) |

</details>

---

## 📦 Descarga Oficial (`v2026.3.5` · `.NET 11` + `Inno Setup 7`)

> **100% Zero-Dependency (Setup y Portable):** Incluyen el runtime `.NET 11` completo. No requieren instalar previamente .NET Runtime, Crystal Reports ni Microsoft Office. Se incluye además un paquete **DEBUG** con símbolos `.pdb` para diagnóstico técnico.

| Modalidad | Archivo | Tamaño | Descarga |
| :--- | :--- | :---: | :--- |
| 🪟 **Instalador Setup Zero-Dep (`64 bits`)** | `Sistema_Mantencion_v2026.3.5_SETUP_ZERO_DEPENDENCIES.exe` | `43.89 MB` | [⬇️ **Descargar Setup (.exe)**](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/download/v2026.3.5/Sistema_Mantencion_v2026.3.5_SETUP_ZERO_DEPENDENCIES.exe) |
| 📦 **Paquete Portable Zero-Dep (`64 bits`)** | `Sistema_Mantencion_v2026.3.5_PORTABLE_ZERO_DEPENDENCIES.zip` | `58.97 MB` | [⬇️ **Descargar Portable (.zip)**](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/download/v2026.3.5/Sistema_Mantencion_v2026.3.5_PORTABLE_ZERO_DEPENDENCIES.zip) |
| 🛠️ **Compilación Debug (Símbolos `.pdb`)** | `Sistema_Mantencion_v2026.3.5_DEBUG.zip` | `36.87 MB` | [⬇️ **Descargar Debug (.zip)**](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/download/v2026.3.5/Sistema_Mantencion_v2026.3.5_DEBUG.zip) |

<details>
<summary>🔐 Verificación de Integridad Oficial (SHA-256)</summary>

| Archivo | Tamaño exacto | SHA-256 |
| :--- | :---: | :--- |
| `Sistema_Mantencion_v2026.3.5_SETUP_ZERO_DEPENDENCIES.exe` | `46,022,877 bytes` | `85D62DB821AEA302799933213FCAB1DE524AD53F26C081EBE810F25E208FDB51` |
| `Sistema_Mantencion_v2026.3.5_PORTABLE_ZERO_DEPENDENCIES.zip` | `61,830,886 bytes` | `6FC5AD99F03D91BF1DF042B767AE090B68462F32E7FCE531527E7F069050EBA6` |
| `Sistema_Mantencion_v2026.3.5_DEBUG.zip` | `38,660,688 bytes` | `BABF7367FCDAA571BB6C576DE7F084AD1FEE07D68E2F11C0DE7A6AA7EE6B4DCE` |

También disponible en [`Instalador/checksums_sha256.txt`](Instalador/checksums_sha256.txt), en [RELEASE_NOTES.md](RELEASE_NOTES.md) y en el [Release `v2026.3.5`](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/tag/v2026.3.5).

</details>

---

## 💻 Requisitos e Instalación en Windows

### Requisitos
- **Sistema Operativo:** Windows 10 o Windows 11 (`64 bits`).
- **Red:** Acceso a la red corporativa para conectarse al servicio de datos de la organización.

### Instalación Estándar (Inno Setup 7)
1. Descargue y ejecute `Sistema_Mantencion_v2026.3.5_SETUP_ZERO_DEPENDENCIES.exe`.
2. Siga el asistente en español (soporta instalación desatendida `/VERYSILENT /SUPPRESSMSGBOXES /NORESTART` e incluye `Configurar Servidor SQL.exe` en la carpeta de instalación y Menú Inicio).

### Uso del Paquete Portable (Sin Instalación)
1. Descargue y descomprima `Sistema_Mantencion_v2026.3.5_PORTABLE_ZERO_DEPENDENCIES.zip` en una carpeta escribible.
2. Ejecute `Sistema de Gestion Mantencion.exe` (o `Configurar Servidor SQL.exe` para cambiar el servidor/BD; acepta también `--produccion`, `--pruebas` u `--original`). Toda la configuración y logs se almacenan en la carpeta portable.

---

## 🛠️ Configuración y Uso

1. Inicie la aplicación e ingrese sus credenciales corporativas en **Inicio de Sesión** (si necesita apuntar a otro servidor/BD fuera de sesión, utilice `Configurar Servidor SQL.exe` en la carpeta de instalación o Menú Inicio).
2. Navegue por los módulos desde la barra superior (**Órdenes de Trabajo**, **Mant. Preventiva**, **Informes**, **Mantenedores**, **Control de Eventos**, **Acerca de**).
3. En **Informes → Órdenes de Trabajo** (y en las vistas de detalle de OT desde Resúmenes), haga **doble clic** para visualizar el detalle de una OT o **clic derecho** sobre cualquier fila para **Visualizar OT**, **Editar OT** o **Copiar N° OT**.
4. En **Mantenedores → Personal**, administre trabajadores individualmente o marque múltiples filas con checkboxes (`Sel.`) para operar por lotes y exportar a Excel/PDF.
5. En **Carta Gantt** e informes por fechas, los selectores inician automáticamente entre **ayer y hoy**, con exportación directa a **Excel** y **PDF**.
6. La barra inferior muestra el estado de conexión a la izquierda y la versión activa en la esquina inferior derecha (`v2026.3.5`, clic para abrir **Acerca de**). Los usuarios **Administrador** pueden ajustar la conectividad desde **Mantenedores**.

---

## 📚 Documentación Completa

- 🏗️ [Documentación Técnica y Arquitectura](docs/ARQUITECTURA_TECNICA.md)
- 📘 [Manual Funcional del Usuario](docs/MANUAL_FUNCIONAL.md)
- 🛠️ [Guía de Compilación, Versionado y Pruebas](docs/GUIA_COMPILACION.md)
- 🚀 [Guía de Despliegue e Instalación](docs/GUIA_DESPLIEGUE.md)
- 📦 [Paquetes Oficiales (Setup, Portable y Debug)](Instalador/README.md)
- 📋 [Notas de Versión (`v2026.3.5`)](RELEASE_NOTES.md)

---

## 🏷️ Versionado e Historial de Cambios

El proyecto sigue el esquema corporativo `YYYY.M.P` (`v2026.3.5` sobre `.NET 11` + `Inno Setup 7`), gestionado centralmente desde `VERSION.txt`.  
Consulte el historial completo de versiones en [CHANGELOG.md](CHANGELOG.md).

---

<div align="center">

## 👷 Créditos

**Cambiaso Hnos. S.A.C. — División de Mantención Industrial**  
Desarrollado y mantenido por **Boris Arriagada**

</div>
