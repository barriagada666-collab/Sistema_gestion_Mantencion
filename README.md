<div align="center">

<p align="center">
  <img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/mantencion/installer_art/cambiaso_logo_nuevo.png" alt="Cambiaso Hnos. S.A.C." width="260" />
</p>

# Sistema de Gestión Departamento Mantención
### Cambiaso Hnos. S.A.C. — División de Mantención Industrial
**Aplicación corporativa de escritorio para Windows (64 bits) sobre .NET 11 e Inno Setup 7 — Órdenes de Trabajo, Mantención Preventiva, Carta Gantt, Activos y Personal**

[![CI/CD (.NET 11)](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/actions/workflows/build-and-package.yml/badge.svg?branch=migracion-net11)](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/actions/workflows/build-and-package.yml)
[![Último Release](https://img.shields.io/badge/Release-v2026.3.4%20(.NET%2011)-025E87.svg)](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/tag/v2026.3.4)
[![Runtime](https://img.shields.io/badge/.NET-11.0%20Zero--Dependency-512BD4.svg)](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/tag/v2026.3.4)
[![Plataforma](https://img.shields.io/badge/Plataforma-Windows%2010%20%2F%2011%20(64%20bits)-0191B3.svg)](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases)

<p align="center">
  <a href="https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/download/v2026.3.4/Instalador_Sistema_Mantencion_v2026.3.4.exe"><img src="https://img.shields.io/badge/%E2%AC%87%EF%B8%8F_INSTALADOR_WINDOWS-v2026.3.4-025E87?style=for-the-badge&logo=windows&logoColor=white" alt="Descargar Instalador Windows v2026.3.4" /></a>&nbsp;
  <a href="https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/download/v2026.3.4/Sistema_Mantencion_v2026.3.4_Portable_x64.zip"><img src="https://img.shields.io/badge/%F0%9F%93%A6_PAQUETE_PORTABLE_ZIP-v2026.3.4-0191B3?style=for-the-badge&logo=files&logoColor=white" alt="Descargar Paquete Portable v2026.3.4" /></a>
</p>

</div>

---

## 📌 Descripción General y Ramas del Repositorio

El **Sistema de Gestión Departamento Mantención** es una aplicación corporativa de escritorio para **Windows 10 y Windows 11 (64 bits)** diseñada para planificar, registrar, ejecutar y controlar las operaciones de mantenimiento correctivo y preventivo, Carta Gantt, inventario jerárquico de equipos y gestión de personal técnico de **Cambiaso Hnos. S.A.C.**

- 🚀 **Línea Principal Activa ([`migracion-net11`](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/tree/migracion-net11)) — `v2026.3.4`:** Migración completa a **Microsoft .NET 11 + Inno Setup 7** (`Zero-Dependency`), paquete portable (`portable.mode`), utilidad independiente **`Configurar Servidor SQL.exe`** en la carpeta de instalación/portable, **menú contextual por clic derecho en Informe y Detalles de OT** (Visualizar, Editar y Copiar N° OT) y aislamiento DPAPI `.dpapi.cfg`.
- 🏛️ **Código Histórico en `main` (`.NET 8 LTS`):** Esta rama `main` conserva el código fuente de referencia **`.NET 8 LTS` (`v2026.2.3`)**; los instaladores y paquetes portables oficiales actuales se generan directamente desde [`migracion-net11`](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/tree/migracion-net11).

---

## 📦 Descarga Oficial Vigente (`v2026.3.4` · `.NET 11` + `Inno Setup 7`)

> **100% Zero-Dependency:** Incluye el runtime `.NET 11` completo. No requiere instalar previamente .NET Runtime, Crystal Reports ni Microsoft Office.

| Modalidad | Archivo | Tamaño | Descarga |
| :--- | :--- | :---: | :--- |
| 🪟 **Instalador Windows (`64 bits`)** | `Instalador_Sistema_Mantencion_v2026.3.4.exe` | `44.00 MB` | [⬇️ **Descargar Instalador (.exe)**](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/download/v2026.3.4/Instalador_Sistema_Mantencion_v2026.3.4.exe) |
| 📦 **Paquete Portable (`64 bits`)** | `Sistema_Mantencion_v2026.3.4_Portable_x64.zip` | `59.06 MB` | [⬇️ **Descargar Portable (.zip)**](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/download/v2026.3.4/Sistema_Mantencion_v2026.3.4_Portable_x64.zip) |

<details>
<summary>🔐 Verificación de Integridad Oficial (SHA-256 · v2026.3.4)</summary>

| Archivo | Tamaño exacto | SHA-256 |
| :--- | :---: | :--- |
| `Instalador_Sistema_Mantencion_v2026.3.4.exe` | `46,138,772 bytes` | `A73F92EA7A551ABD21EABDB28484BA684DB58A927005A9F533830D2B4A96770C` |
| `Sistema_Mantencion_v2026.3.4_Portable_x64.zip` | `61,931,563 bytes` | `04E2B8E1621E2B2C7243271F471BA096E562204A28E29FD7D02FCD45E0CF3523` |

También disponible en [`Instalador/checksums_sha256.txt`](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/blob/migracion-net11/Instalador/checksums_sha256.txt) y en el [Release `v2026.3.4`](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/tag/v2026.3.4).

</details>

---

## ⚙️ Novedades y Capacidades (`v2026.3.4`)

- **Utilidad Independiente `Configurar Servidor SQL.exe`:** Incluida directamente en la carpeta de instalación y paquete portable (con acceso directo en Menú Inicio) compartiendo el runtime `.NET 11`; permite probar y cambiar la conexión corporativa por GUI o CLI (`--produccion`, `--pruebas`, `--original`) sincronizada mediante cifrado **Windows DPAPI** (`.dpapi.cfg`).
- **Informe de OT Interactivo con Clic Derecho:** Desde **Informes → Órdenes de Trabajo** y los listados de detalle de OT, el clic derecho ofrece **Visualizar OT**, **Editar OT** (con apertura directa del editor sujeta a permisos) y **Copiar N° OT**; además **Detalle Orden de Trabajo** incluye botón directo **Editar OT**.
- **Módulos Operativos Completos:** Órdenes de Trabajo (OT), Mantención Preventiva, Planificador Masivo de Ciclos, Carta Gantt multi-año, Gestión Integral de Personal (CRUD completo y acciones por lotes), Árbol de Activos/Fichas Técnicas, Calendario de Turnos, Informes KPI con exportación a **Excel** y **PDF**, Auditoría y Seguridad fail-closed con 21 permisos granulares.

---

## 🖼️ Vista Previa del Sistema (`.NET 11`)

<p align="center">
  <img src="https://raw.githubusercontent.com/barriagada666-collab/Sistema_gestion_Mantencion/migracion-net11/docs/screenshots/carrusel_mockups.gif" alt="Vista general de módulos del Sistema de Gestión Mantención v2026.3.4 (.NET 11)" width="880" />
</p>

> 📸 Consulte las 40 capturas completas en el [README de la rama `migracion-net11`](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/blob/migracion-net11/README.md).

---

## 💻 Instalación Rápida en Windows (`64 bits`)

- **Instalador Estándar (`Inno Setup 7`):** Ejecute `Instalador_Sistema_Mantencion_v2026.3.4.exe` (soporta instalación desatendida `/VERYSILENT /SUPPRESSMSGBOXES /NORESTART` e incluye `Configurar Servidor SQL.exe`).
- **Paquete Portable (`portable.mode`):** Descomprima `Sistema_Mantencion_v2026.3.4_Portable_x64.zip` en una carpeta escribible y ejecute `Sistema de Gestion Mantencion.exe` o `Configurar Servidor SQL.exe`.

---

## 📚 Documentación (Rama `migracion-net11`)

- 🏗️ [Documentación Técnica y Arquitectura](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/blob/migracion-net11/docs/ARQUITECTURA_TECNICA.md)
- 📘 [Manual Funcional del Usuario](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/blob/migracion-net11/docs/MANUAL_FUNCIONAL.md)
- 🛠️ [Guía de Compilación, Versionado y Pruebas](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/blob/migracion-net11/docs/GUIA_COMPILACION.md)
- 🚀 [Guía de Despliegue e Instalación](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/blob/migracion-net11/docs/GUIA_DESPLIEGUE.md)
- 📜 [Historial de Cambios (`CHANGELOG.md`)](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/blob/migracion-net11/CHANGELOG.md)
- 📦 [Paquetes Oficiales (`Instalador/README.md`)](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/blob/migracion-net11/Instalador/README.md)

---

<div align="center">

## 👷 Créditos

**Cambiaso Hnos. S.A.C.** — *División de Mantención Industrial*  
Desarrollado y mantenido por **Boris Arriagada**

</div>
