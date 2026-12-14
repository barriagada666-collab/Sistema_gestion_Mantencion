# 📦 Distribución Oficial — v2026.3.6 (.NET 11 + Inno Setup 7)

Distribuciones oficiales para **Windows 10 / 11 (64 bits)**:

| Archivo | Modalidad | Formato | Tamaño | SHA-256 Oficial |
| :--- | :--- | :---: | :---: | :--- |
| `Sistema_Mantencion_v2026.3.6_SETUP_ZERO_DEPENDENCIES.exe` | **Instalador Windows Zero-Dependency (Inno Setup 7)** | `.exe` | `44.01 MB` | `40FEEBE3689C22767937A1FD4DB3F09CEEEB9FBFC61A489052E2BFB80331365A` |
| `Sistema_Mantencion_v2026.3.6_PORTABLE_ZERO_DEPENDENCIES.zip` | **Paquete Portable Zero-Dependency** | `.zip` | `59.09 MB` | `22CE1D0AD572A1E3377D6ADB44C131212AFFA7B131B16C6523297998F5B0EDCE` |
| `Sistema_Mantencion_v2026.3.6_DEBUG.zip` | **Compilación Debug con símbolos `.pdb` (Diagnóstico)** | `.zip` | `36.88 MB` | `B25740A420FC9C8EA18AE2E3383473AA3C4BDCA1EC445A4658C20329449EFEAD` |

## 🚀 Uso Rápido (Windows 64 bits)
- **Instalador Setup Zero-Dependency (`.exe`):** Ejecute `Sistema_Mantencion_v2026.3.6_SETUP_ZERO_DEPENDENCIES.exe` (soporta `/VERYSILENT /SUPPRESSMSGBOXES /NORESTART` para despliegue masivo y registra automáticamente la versión y fecha/hora exacta de instalación en **Acerca de**). Incluye `Configurar Servidor SQL.exe` en la carpeta de instalación y Menú Inicio, sin requerir `.NET` previo.
- **Paquete Portable Zero-Dependency (`.zip`):** Descomprima `Sistema_Mantencion_v2026.3.6_PORTABLE_ZERO_DEPENDENCIES.zip` en cualquier carpeta escribible y ejecute `Sistema de Gestion Mantencion.exe` (o `Configurar Servidor SQL.exe` para cambiar servidor/BD). No requiere instalación ni altera el registro del sistema.
- **Paquete Debug (`.zip`):** Contiene binarios Debug y símbolos `.pdb` para diagnóstico técnico (requiere `.NET 11` Desktop Runtime x64).
- **Conexión Corporativa:** Requiere acceso a la red de la organización; los ajustes de conectividad están reservados a usuarios administradores.

📄 Más información en el [README principal](../README.md), la [Guía de Despliegue](../docs/GUIA_DESPLIEGUE.md), las [Notas de Versión](../RELEASE_NOTES.md), el [Historial de Cambios](../CHANGELOG.md) y los [Releases Oficiales](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases).
