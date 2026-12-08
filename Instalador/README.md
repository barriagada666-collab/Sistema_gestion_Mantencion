# 📦 Distribución Oficial — v2026.3.5 (.NET 11 + Inno Setup 7)

Distribuciones oficiales para **Windows 10 / 11 (64 bits)**:

| Archivo | Modalidad | Formato | Tamaño | SHA-256 Oficial |
| :--- | :--- | :---: | :---: | :--- |
| `Sistema_Mantencion_v2026.3.5_SETUP_ZERO_DEPENDENCIES.exe` | **Instalador Windows Zero-Dependency (Inno Setup 7)** | `.exe` | `43.91 MB` | `F4E37D2EE0A86F33C1B7108C72DA57B48251AEAF5047C222B9DEB1AE7BAE9B6C` |
| `Sistema_Mantencion_v2026.3.5_PORTABLE_ZERO_DEPENDENCIES.zip` | **Paquete Portable Zero-Dependency** | `.zip` | `58.97 MB` | `BE0BE86D70B006980A8123CA258204CB13C9F07572B79A83C0F1673B0644EA84` |
| `Sistema_Mantencion_v2026.3.5_DEBUG.zip` | **Compilación Debug con símbolos `.pdb` (Diagnóstico)** | `.zip` | `36.87 MB` | `2D1E7A36919677AE656874781FFDA928571C0B2BF87B7D4F1366566E7A6EBBD9` |

## 🚀 Uso Rápido (Windows 64 bits)
- **Instalador Setup Zero-Dependency (`.exe`):** Ejecute `Sistema_Mantencion_v2026.3.5_SETUP_ZERO_DEPENDENCIES.exe` (soporta `/VERYSILENT /SUPPRESSMSGBOXES /NORESTART` para despliegue masivo y registra automáticamente la versión y fecha/hora exacta de instalación en **Acerca de**). Incluye `Configurar Servidor SQL.exe` en la carpeta de instalación y Menú Inicio, sin requerir `.NET` previo.
- **Paquete Portable Zero-Dependency (`.zip`):** Descomprima `Sistema_Mantencion_v2026.3.5_PORTABLE_ZERO_DEPENDENCIES.zip` en cualquier carpeta escribible y ejecute `Sistema de Gestion Mantencion.exe` (o `Configurar Servidor SQL.exe` para cambiar servidor/BD). No requiere instalación ni altera el registro del sistema.
- **Paquete Debug (`.zip`):** Contiene binarios Debug y símbolos `.pdb` para diagnóstico técnico (requiere `.NET 11 Desktop Runtime x64`).
- **Conexión Corporativa:** Requiere acceso a la red de la organización; los ajustes de conectividad están reservados a usuarios administradores.

📄 Más información en el [README principal](../README.md), la [Guía de Despliegue](../docs/GUIA_DESPLIEGUE.md), las [Notas de Versión](../RELEASE_NOTES.md), el [Historial de Cambios](../CHANGELOG.md) y los [Releases Oficiales](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases).
