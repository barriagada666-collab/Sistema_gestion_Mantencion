<div align="center">

# Sistema de Gestión Departamento Mantención
### Cambiaso Hnos. S.A.C. — División de Mantención Industrial

**Versión estable LTS: `v2026.2.3` · .NET 8 LTS · Windows 10/11 (64 bits)**

[![Versión LTS](https://img.shields.io/badge/Versi%C3%B3n-v2026.2.3%20LTS-025E87.svg)](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/tag/v2026.2.3)
[![Plataforma](https://img.shields.io/badge/Plataforma-Windows%2010%20%2F%2011%20(x64)-0191B3.svg)](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/tag/v2026.2.3)
[![.NET 8 LTS](https://img.shields.io/badge/.NET-8%20LTS-512BD4.svg)](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core)

[⬇️ Descargar instalador v2026.2.3](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/download/v2026.2.3/Instalador_Sistema_Mantencion_v2026.2.3.exe) · [Ver release y todos sus archivos](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/tag/v2026.2.3)

</div>

---

## Descripción

Aplicación corporativa de escritorio para administrar las operaciones de mantención industrial de Cambiaso Hnos. S.A.C. Esta rama `main` conserva la línea estable **LTS basada en .NET 8**. Incluye herramientas para órdenes de trabajo, mantención preventiva, planificación Carta Gantt, activos, personal, turnos y auditoría.

## Release estable

### `v2026.2.3 LTS`

- **Plataforma:** Windows 10/11 de 64 bits.
- **Runtime:** .NET 8 LTS; distribución autocontenida, sin requerir instalar el runtime por separado.
- **Instalador:** Inno Setup 6.
- **Requisito de operación:** acceso a la red corporativa para conectarse al servicio de datos.

| Archivo | Tamaño | SHA-256 | Descarga |
| :--- | :---: | :--- | :--- |
| `Instalador_Sistema_Mantencion_v2026.2.3.exe` | 41.47 MB | `64A25499BA2C14A0DA1E286647A920698BB925322B7F8ABCB856A499798FAD2A` | [Descargar instalador](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/download/v2026.2.3/Instalador_Sistema_Mantencion_v2026.2.3.exe) |
| `Sistema.Gestion.Mantencion.2026.2.3.nupkg` | 2.24 MB | `9A4B431BC4346F2151C547999B2F6EF2B18C710E675C397C9B256E84DE8C1B0A` | [Descargar paquete NuGet](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/download/v2026.2.3/Sistema.Gestion.Mantencion.2026.2.3.nupkg) |

Los hashes SHA-256 permiten verificar la integridad de los archivos descargados. También están publicados en el [release oficial](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases/tag/v2026.2.3) (`checksums_sha256.txt`).

## Instalación

1. Descargue `Instalador_Sistema_Mantencion_v2026.2.3.exe` desde el release oficial.
2. Ejecute el instalador y siga las instrucciones en español. Para despliegue desatendido puede usar `/VERYSILENT /SUPPRESSMSGBOXES /NORESTART`.
3. Conéctese a la red corporativa e inicie sesión con sus credenciales habilitadas.

La aplicación registra la versión instalada y la fecha/hora de instalación, visibles desde **Acerca de**. La configuración de conectividad está reservada a usuarios administradores.

## Funcionalidades

- Gestión de órdenes de trabajo y seguimiento de su ejecución.
- Mantención preventiva, planificación de ciclos y Carta Gantt.
- Administración de activos y fichas técnicas.
- Gestión de personal, cargos, secciones y turnos.
- Informes y auditoría de operaciones.

## Documentación

- [Manual funcional del usuario](docs/MANUAL_FUNCIONAL.md)
- [Guía de despliegue e instalación](docs/GUIA_DESPLIEGUE.md)
- [Guía de compilación](docs/GUIA_COMPILACION.md)
- [Historial de cambios](CHANGELOG.md)
- [Instaladores oficiales](Instalador/README.md)

## Rama LTS

Este README corresponde a [`main`](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/tree/main), la línea LTS `v2026.2.3` sobre .NET 8. La línea de desarrollo más reciente se encuentra en [`migracion-net11`](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/tree/migracion-net11).

---

<div align="center">

**Cambiaso Hnos. S.A.C. — División de Mantención Industrial**  
Desarrollado y mantenido por **Boris Arriagada**

</div>
