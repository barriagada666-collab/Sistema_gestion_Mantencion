<div align="center">

<p align="center">
  <img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/mantencion/installer_art/cambiaso_logo_nuevo.png" alt="Cambiaso Hnos. S.A.C." width="260" />
</p>

# Sistema de Gestión Departamento Mantención
### Cambiaso Hnos. S.A.C. — División de Mantención Industrial
**Aplicación corporativa de escritorio para Windows (64 bits) sobre .NET 11 e Inno Setup 7 — Órdenes de Trabajo, Mantención Preventiva, Carta Gantt, Activos y Personal**

[![CI/CD (.NET 11)](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/actions/workflows/build-and-package.yml/badge.svg?branch=migracion-net11)](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/actions/workflows/build-and-package.yml)
[![Última Versión](https://img.shields.io/badge/Versi%C3%B3n-2026.3.1%20(.NET%2011)-025E87.svg)](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/tag/v2026.3.1)
[![Empaquetado](https://img.shields.io/badge/Instalador-Inno%20Setup%207%20Zero--Dependency-512BD4.svg)](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/tag/v2026.3.1)
[![Plataforma](https://img.shields.io/badge/Plataforma-Windows%2010%20%2F%2011%20(64%20bits)-0191B3.svg)](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases)

<p align="center">
  <a href="https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/download/v2026.3.1/Instalador_Sistema_Mantencion_v2026.3.1.exe"><img src="https://img.shields.io/badge/%E2%AC%87%EF%B8%8F_INSTALADOR_WINDOWS-v2026.3.1-025E87?style=for-the-badge&logo=windows&logoColor=white" alt="Descargar Instalador Windows" /></a>&nbsp;
  <a href="https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/download/v2026.3.1/Sistema_Mantencion_v2026.3.1_Portable_x64.zip"><img src="https://img.shields.io/badge/%F0%9F%93%A6_PAQUETE_PORTABLE_ZIP-v2026.3.1-0191B3?style=for-the-badge&logo=files&logoColor=white" alt="Descargar Paquete Portable" /></a>
</p>

</div>

---

## 📌 Descripción del Proyecto

El **Sistema de Gestión Departamento Mantención** es una aplicación corporativa de escritorio para **Windows 10 y Windows 11 (64 bits)** desarrollada sobre **Microsoft .NET 11** y empaquetada con **Inno Setup 7**, diseñada para planificar, registrar, ejecutar y controlar integralmente las operaciones de mantenimiento correctivo y preventivo, la programación Carta Gantt, el inventario jerárquico de equipos y la gestión del personal técnico de **Cambiaso Hnos. S.A.C.**

### 🌿 Ramas Activas del Repositorio

| Rama | Versión | Plataforma | Distribución |
| :--- | :---: | :---: | :--- |
| [`migracion-net11`](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/tree/migracion-net11) **(Actual)** | **`v2026.3.1`** | **`.NET 11` + `Inno Setup 7`** | Instalador `.exe` + Paquete Portable `.zip` (**100% Zero-Dependency**) |
| [`main`](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/tree/main) *(Base LTS preservada)* | `v2026.2.3 LTS` | `.NET 8 LTS` | Línea LTS histórica anterior |

---

## ⚙️ Características Principales (`v2026.3.1`)

- **Plataforma Moderna `.NET 11` + `Inno Setup 7` (Zero-Dependency):** Ejecutable autocontenido de alto rendimiento sin dependencias previas de runtime, con motor de datos moderno (`Microsoft.Data.SqlClient 8`), motor PDF nativo actualizado (`iTextSharp 3.8`), asistente adaptable al tema claro/oscuro de Windows y **modo portable real** (`portable.mode`).
- **Órdenes de Trabajo (OT):** Creación, edición, asignación de técnicos, tiempos de detención, insumos/repuestos, OT externas y cierre o anulación controlada por permisos.
- **Mantención Preventiva y Carta Gantt:** Pautas periódicas, planificación masiva de ciclos, selección múltiple por casillas (`Solo Marcados`), búsqueda directa por **N° de Mantención (`N° MP`)**, **ID de Ciclo**, máquina, estado o fecha de inicio, vista multi-año en color sólido puro y panel detallado de tareas.
- **Gestión Integral de Personal (CRUD Completo y Lotes):** Padrón completo (activos e inactivos) en pantalla única con búsqueda en vivo, filtros combinables por **Estado**, **Planta**, **Sección** y **Cargo**, CRUD completo (compatible con dígito verificador `K`), **gestión masiva por lotes con checkboxes (`Sel.`)** y exportación selectiva a **Excel** y **PDF**.
- **Activos, Fichas Técnicas y Turnos:** Árbol jerárquico acelerado en un recorrido, especificaciones técnicas, catálogos operativos y calendario de turnos.
- **Informes y Exportación Nativa:** Selectores inicializados por defecto al rango **ayer – hoy**, reportes de OT, resúmenes KPI e informes preventivos con exportación directa a **Excel** y **PDF horizontal completo**.
- **Seguridad, Trazabilidad y Control de Versiones:** Protección de configuración mediante cifrado **Windows DPAPI**, control granular **fail-closed** de **21 permisos** por perfil, bitácora de auditoría operativa, configuración de red restringida a administradores, ventana **Acerca de** con fecha/hora exacta de instalación y compilación estricta (`0 errores, 0 advertencias`).

---

## 🖼️ Capturas del Sistema

<p align="center">
  <img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/carrusel_mockups.gif" alt="Vista general de módulos del Sistema de Gestión Mantención v2026.3.1 (.NET 11)" width="880" />
</p>

<details>
<summary>📸 <strong>Ver las 40 capturas individuales (incluyendo Arranque .NET 11, Gestión de Personal y Acerca de)</strong></summary>

<br/>

| Vista (Impar) | Vista (Par) |
| :---: | :---: |
| **01.** Pantalla de Arranque Corporativa (`.NET 11`)<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/01_Inicio.png" width="400" alt="01"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/01_Inicio.png) | **02.** Inicio de Sesión Corporativo<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/02_Login.png" width="400" alt="02"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/02_Login.png) |
| **03.** Escritorio Principal MDI<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/03_principal.png" width="400" alt="03"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/03_principal.png) | **04.** Configuración de Conexión Corporativa<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/04_FrmConfiguracionServidor.png" width="400" alt="04"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/04_FrmConfiguracionServidor.png) |
| **05.** Gestión de Órdenes de Trabajo<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/05_frm_OT.png" width="400" alt="05"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/05_frm_OT.png) | **06.** Detalle Completo de OT<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/06_FrmDetalleOt.png" width="400" alt="06"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/06_FrmDetalleOt.png) |
| **07.** Gestión de Mantención Preventiva<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/07_FrmMp.png" width="400" alt="07"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/07_FrmMp.png) | **08.** Tareas Preventivas por Máquina<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/08_FrmAdminTareasNodo.png" width="400" alt="08"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/08_FrmAdminTareasNodo.png) |
| **09.** Planificador Masivo de Ciclos<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/09_FrmPlanificarCiclos.png" width="400" alt="09"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/09_FrmPlanificarCiclos.png) | **10.** Informe de Órdenes de Trabajo<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/10_FrmInfOT.png" width="400" alt="10"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/10_FrmInfOT.png) |
| **11.** Informe de Mantención Preventiva<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/12_FrmInfMantPrev.png" width="400" alt="11"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/12_FrmInfMantPrev.png) | **12.** Comparativo de Ciclos Multi-Máquina<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/13_FrmInfMantPrevCiclosMaq.png" width="400" alt="12"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/13_FrmInfMantPrevCiclosMaq.png) |
| **13.** Carta Gantt Preventiva<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/14_FrmCartaGantt.png" width="400" alt="13"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/14_FrmCartaGantt.png) | **14.** Resúmenes y KPIs Estadísticos<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/15_FrmResumenes.png" width="400" alt="14"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/15_FrmResumenes.png) |
| **15.** Detalle OT Por Día<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/16_FrmDetalleOTDia.png" width="400" alt="15"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/16_FrmDetalleOTDia.png) | **16.** Detalle OT Por Técnico<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/17_FrmDetalleOTPorTecnico.png" width="400" alt="16"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/17_FrmDetalleOTPorTecnico.png) |
| **17.** Detalle OT Por Estado<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/18_FrmDetalleOtEstado.png" width="400" alt="17"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/18_FrmDetalleOtEstado.png) | **18.** Detalle OTs Pendientes<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/19_FrmDetalleOtPendientes.png" width="400" alt="18"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/19_FrmDetalleOtPendientes.png) |
| **19.** Detalle OT Por Falla<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/20_FrmDetalleOtTipoFalla.png" width="400" alt="19"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/20_FrmDetalleOtTipoFalla.png) | **20.** Detalle OT Por Turno<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/21_FrmDetalleOtTurno.png" width="400" alt="20"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/21_FrmDetalleOtTurno.png) |
| **21.** Estructura Jerárquica de Activos<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/22_FrmAdminNodos.png" width="400" alt="21"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/22_FrmAdminNodos.png) | **22.** Catálogo de Datos Técnicos<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/23_FrmDatosTecnicos.png" width="400" alt="22"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/23_FrmDatosTecnicos.png) |
| **23.** Fichas Técnicas por Máquina<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/24_FrmDatosTecnicosNodo.png" width="400" alt="23"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/24_FrmDatosTecnicosNodo.png) | **24.** Consulta de Ficha Técnica<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/25_FrmVerDatosTecnicos.png" width="400" alt="24"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/25_FrmVerDatosTecnicos.png) |
| **25.** Gestión Integral de Personal (CRUD y Lotes)<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/26_FrmPersonal.png" width="400" alt="25"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/26_FrmPersonal.png) | **26.** Calendario de Turnos<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/27_FrmCalendarioTurno.png" width="400" alt="26"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/27_FrmCalendarioTurno.png) |
| **27.** Administración de Cargos<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/28_FrmCargo.png" width="400" alt="27"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/28_FrmCargo.png) | **28.** Mantenedor de Plantas<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/29_FrmPlantas.png" width="400" alt="28"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/29_FrmPlantas.png) |
| **29.** Mantenedor de Secciones<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/30_FrmSeccion.png" width="400" alt="29"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/30_FrmSeccion.png) | **30.** Usuarios, Perfiles y Permisos<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/31_FrmAdminUsuarios.png" width="400" alt="30"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/31_FrmAdminUsuarios.png) |
| **31.** Auditoría de Operaciones<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/32_FrmAdminAuditoria.png" width="400" alt="31"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/32_FrmAdminAuditoria.png) | **32.** Selector de Mantención Preventiva<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/33_FrmBuscarMp.png" width="400" alt="32"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/33_FrmBuscarMp.png) |
| **33.** Selector de Ciclos MP<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/34_FrmBuscarCiclo.png" width="400" alt="33"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/34_FrmBuscarCiclo.png) | **34.** Selector de Tareas Preventivas<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/35_FrmBuscarTareasMp.png" width="400" alt="34"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/35_FrmBuscarTareasMp.png) |
| **35.** Selector de Personal<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/36_FrmBuscarPersonal.png" width="400" alt="35"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/36_FrmBuscarPersonal.png) | **36.** Búsqueda de Insumos y Repuestos<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/37_FrmBuscarInsumo.png" width="400" alt="36"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/37_FrmBuscarInsumo.png) |
| **37.** Selector de Datos Técnicos<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/38_FrmBuscarDatosTecnicos.png" width="400" alt="37"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/38_FrmBuscarDatosTecnicos.png) | **38.** Selector de Plantas<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/39_FrmBuscarPlanta.png" width="400" alt="38"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/39_FrmBuscarPlanta.png) |
| **39.** Selector de Secciones<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/40_FrmBuscarSeccion.png" width="400" alt="39"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/40_FrmBuscarSeccion.png) | **40.** Acerca de (Versión, `.NET 11` y Fecha de Instalación)<br/>[<img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/41_FrmAcercaDe.png" width="400" alt="40"/>](https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/41_FrmAcercaDe.png) |

</details>

---

## 📦 Descarga Oficial (`v2026.3.1` · `.NET 11` + `Inno Setup 7`)

> **100% Zero-Dependency:** Incluye el runtime `.NET 11` completo. No requiere instalar previamente .NET Runtime, Crystal Reports ni Microsoft Office.

| Modalidad | Archivo | Tamaño | Descarga |
| :--- | :--- | :---: | :--- |
| 🪟 **Instalador Windows (`64 bits`)** | `Instalador_Sistema_Mantencion_v2026.3.1.exe` | `43.99 MB` | [⬇️ **Descargar Instalador (.exe)**](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/download/v2026.3.1/Instalador_Sistema_Mantencion_v2026.3.1.exe) |
| 📦 **Paquete Portable (`64 bits`)** | `Sistema_Mantencion_v2026.3.1_Portable_x64.zip` | `58.93 MB` | [⬇️ **Descargar Portable (.zip)**](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/download/v2026.3.1/Sistema_Mantencion_v2026.3.1_Portable_x64.zip) |

<details>
<summary>🔐 Verificación de Integridad Oficial (SHA-256)</summary>

| Archivo | Tamaño exacto | SHA-256 |
| :--- | :---: | :--- |
| `Instalador_Sistema_Mantencion_v2026.3.1.exe` | `46,124,750 bytes` | `066CC6BFA1C1A20116DE19A4CF6B8187AFDEA2E95135A36140AFFE6A90BA91E1` |
| `Sistema_Mantencion_v2026.3.1_Portable_x64.zip` | `61,797,099 bytes` | `ECE1A548C1390F6B2C922B26C4C9AFBE34F0CE2C6D4FB9A519484AB5E664774A` |

También disponible en [`Instalador/checksums_sha256.txt` (`migracion-net11`)](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/blob/migracion-net11/Instalador/checksums_sha256.txt) y en el [Release `v2026.3.1`](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/tag/v2026.3.1).

</details>

---

## 💻 Requisitos e Instalación en Windows

### Requisitos
- **Sistema Operativo:** Windows 10 o Windows 11 (`64 bits`).
- **Red:** Acceso a la red corporativa para conectarse al servicio de datos de la organización.

### Instalación Estándar (Inno Setup 7)
1. Descargue y ejecute `Instalador_Sistema_Mantencion_v2026.3.1.exe`.
2. Siga el asistente en español (soporta instalación desatendida `/VERYSILENT /SUPPRESSMSGBOXES /NORESTART` y actualización in-place conservando la configuración del usuario).

### Uso del Paquete Portable (Sin Instalación)
1. Descargue y descomprima `Sistema_Mantencion_v2026.3.1_Portable_x64.zip` en una carpeta escribible.
2. Ejecute `Sistema de Gestion Mantencion.exe`. Toda la configuración y logs se almacenan en la carpeta portable.

---

## 🛠️ Uso Rápido

1. Inicie sesión con sus credenciales corporativas habilitadas.
2. Navegue por los módulos desde la barra superior (**Órdenes de Trabajo**, **Mant. Preventiva**, **Informes**, **Mantenedores**, **Control de Eventos**, **Acerca de**).
3. En **Mantenedores → Personal**, administre trabajadores individualmente o marque múltiples filas con checkboxes (`Sel.`) para operar por lotes y exportar a Excel/PDF.
4. En **Carta Gantt** e informes por fechas, los selectores inician automáticamente entre **ayer y hoy**, con exportación directa a **Excel** y **PDF**.
5. La barra inferior muestra el estado de conexión a la izquierda y la versión activa en la esquina inferior derecha (`v2026.3.1`, clic para abrir **Acerca de**). Los usuarios **Administrador** pueden ajustar la conectividad desde **Mantenedores**.

---

## 📚 Documentación Completa (`v2026.3.1`)

- 🏗️ [Documentación Técnica y Arquitectura](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/blob/migracion-net11/docs/ARQUITECTURA_TECNICA.md)
- 📘 [Manual Funcional del Usuario](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/blob/migracion-net11/docs/MANUAL_FUNCIONAL.md)
- 🛠️ [Guía de Compilación, Versionado y Pruebas](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/blob/migracion-net11/docs/GUIA_COMPILACION.md)
- 🚀 [Guía de Despliegue e Instalación](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/blob/migracion-net11/docs/GUIA_DESPLIEGUE.md)
- 📦 [Paquetes Oficiales (Instalador y Portable)](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/blob/migracion-net11/Instalador/README.md)

---

## 🏷️ Versionado e Historial de Cambios

El proyecto sigue el esquema corporativo `YYYY.M.P` (`v2026.3.1` sobre `.NET 11` + `Inno Setup 7`), gestionado centralmente desde `VERSION.txt`.  
Consulte el historial completo de versiones en [CHANGELOG.md (`migracion-net11`)](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/blob/migracion-net11/CHANGELOG.md).

---

<div align="center">

## 👷 Créditos

**Cambiaso Hnos. S.A.C. — División de Mantención Industrial**  
Desarrollado y mantenido por **Boris Arriagada**

</div>
