# 📦 Distribución Oficial — v2026.3.6 (.NET 11 + Inno Setup 7)

Distribuciones oficiales para **Windows 10 / 11 (64 bits)**:

| Archivo | Modalidad | Formato | Tamaño | SHA-256 Oficial |
| :--- | :--- | :---: | :---: | :--- |
| `Sistema_Mantencion_v2026.3.6_SETUP_ZERO_DEPENDENCIES.exe` | **Instalador Windows Zero-Dependency (Inno Setup 7)** | `.exe` | `44.01 MB` | `1908DFCFA79A69237368D3253D58D2D0B8A431E46CF1FDBD8CC42AB6CDBA4524` |
| `Sistema_Mantencion_v2026.3.6_PORTABLE_ZERO_DEPENDENCIES.zip` | **Paquete Portable Zero-Dependency** | `.zip` | `59.09 MB` | `54A4EB14A6D018AA677CE3ED67A180490ADB5C85A3C1D6FA7C47E542AB7C205D` |
| `Sistema_Mantencion_v2026.3.6_DEBUG.zip` | **Compilación Debug con símbolos `.pdb` (Diagnóstico)** | `.zip` | `36.88 MB` | `15E73D6858EA91E2A46EB2D3F928B500F9AD94A7F5AA2242711BF9EF1BEBF313` |

## 🚀 Uso Rápido (Windows 64 bits)
- **Instalador Setup Zero-Dependency (`.exe`):** Ejecute `Sistema_Mantencion_v2026.3.6_SETUP_ZERO_DEPENDENCIES.exe` (soporta `/VERYSILENT /SUPPRESSMSGBOXES /NORESTART` para despliegue masivo y registra automáticamente la versión y fecha/hora exacta de instalación en **Acerca de**). Incluye `Configurar Servidor SQL.exe` en la carpeta de instalación y Menú Inicio, sin requerir `.NET` previo.
- **Paquete Portable Zero-Dependency (`.zip`):** Descomprima `Sistema_Mantencion_v2026.3.6_PORTABLE_ZERO_DEPENDENCIES.zip` en cualquier carpeta escribible y ejecute `Sistema de Gestion Mantencion.exe` (o `Configurar Servidor SQL.exe` para cambiar servidor/BD). No requiere instalación ni altera el registro del sistema.
- **Paquete Debug (`.zip`):** Contiene binarios Debug y símbolos `.pdb` para diagnóstico técnico (requiere `.NET 11` Desktop Runtime x64).
- **Conexión Corporativa:** Requiere acceso a la red de la organización; los ajustes de conectividad están reservados a usuarios administradores.

📄 Más información en el [README principal](../README.md), la [Guía de Despliegue](../docs/GUIA_DESPLIEGUE.md), las [Notas de Versión](../RELEASE_NOTES.md), el [Historial de Cambios](../CHANGELOG.md) y los [Releases Oficiales](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases).
