# 📦 Distribución Oficial — v2026.3.6 (.NET 11 + Inno Setup 7)

Distribuciones oficiales para **Windows 10 / 11 (64 bits)**:

| Archivo | Modalidad | Formato | Tamaño | SHA-256 Oficial |
| :--- | :--- | :---: | :---: | :--- |
| `Sistema_Mantencion_v2026.3.6_SETUP_ZERO_DEPENDENCIES.exe` | **Instalador Windows Zero-Dependency (Inno Setup 7)** | `.exe` | `44.00 MB` | `AAF4396DB80A5B9F20A243EC7960F2FD3A8ED3D354D4B4BF8DC55CBA13039D26` |
| `Sistema_Mantencion_v2026.3.6_PORTABLE_ZERO_DEPENDENCIES.zip` | **Paquete Portable Zero-Dependency** | `.zip` | `59.09 MB` | `687A56898CEE8D14E74E3B06CA1B8873ECCFF2432A156D8F1CC631CF3B858C48` |
| `Sistema_Mantencion_v2026.3.6_DEBUG.zip` | **Compilación Debug con símbolos `.pdb` (Diagnóstico)** | `.zip` | `36.88 MB` | `E8BA091E72C69C461B39383CA1EB79B8EF0322301BB7CE539F3491A033D08D54` |

## 🚀 Uso Rápido (Windows 64 bits)
- **Instalador Setup Zero-Dependency (`.exe`):** Ejecute `Sistema_Mantencion_v2026.3.6_SETUP_ZERO_DEPENDENCIES.exe` (soporta `/VERYSILENT /SUPPRESSMSGBOXES /NORESTART` para despliegue masivo y registra automáticamente la versión y fecha/hora exacta de instalación en **Acerca de**). Incluye `Configurar Servidor SQL.exe` en la carpeta de instalación y Menú Inicio, sin requerir `.NET` previo.
- **Paquete Portable Zero-Dependency (`.zip`):** Descomprima `Sistema_Mantencion_v2026.3.6_PORTABLE_ZERO_DEPENDENCIES.zip` en cualquier carpeta escribible y ejecute `Sistema de Gestion Mantencion.exe` (o `Configurar Servidor SQL.exe` para cambiar servidor/BD). No requiere instalación ni altera el registro del sistema.
- **Paquete Debug (`.zip`):** Contiene binarios Debug y símbolos `.pdb` para diagnóstico técnico (requiere `.NET 11` Desktop Runtime x64).
- **Conexión Corporativa:** Requiere acceso a la red de la organización; los ajustes de conectividad están reservados a usuarios administradores.

📄 Más información en el [README principal](../README.md), la [Guía de Despliegue](../docs/GUIA_DESPLIEGUE.md), las [Notas de Versión](../RELEASE_NOTES.md), el [Historial de Cambios](../CHANGELOG.md) y los [Releases Oficiales](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases).
