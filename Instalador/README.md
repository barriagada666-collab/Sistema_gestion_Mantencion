# 📦 Distribución Oficial — v2026.4.0 (.NET 11 + Inno Setup 7)

Distribuciones oficiales para **Windows 10 / 11 (64 bits)**:

| Archivo | Modalidad | Formato | Tamaño | SHA-256 Oficial |
| :--- | :--- | :---: | :---: | :--- |
| `Sistema_Mantencion_v2026.4.0_SETUP_ZERO_DEPENDENCIES.exe` | **Instalador Windows Zero-Dependency (Inno Setup 7)** | `.exe` | `45.42 MB` | `727CC875526C8BF592739ACBA47F5114A3B6FB8944176B475B468F3CBC9282CB` |
| `Sistema_Mantencion_v2026.4.0_PORTABLE_ZERO_DEPENDENCIES.zip` | **Paquete Portable Zero-Dependency** | `.zip` | `61.18 MB` | `22E771584CD44999791F7C436639AC2CBC945DE3CBCCCF1229FF686F3F995023` |
| `Sistema_Mantencion_v2026.4.0_DEBUG.zip` | **Compilación Debug con símbolos `.pdb` (Diagnóstico)** | `.zip` | `39.01 MB` | `38D559496EA25B20EC24C7C2F3F5237D8E8AAF517DC96647733EC8F899C78D52` |

## 🚀 Uso Rápido (Windows 64 bits)
- **Instalador Setup Zero-Dependency (`.exe`):** Ejecute `Sistema_Mantencion_v2026.4.0_SETUP_ZERO_DEPENDENCIES.exe` (soporta `/VERYSILENT /SUPPRESSMSGBOXES /NORESTART` y registra versión + fecha/hora exacta de instalación en **Acerca de**). Incluye `Configurar Servidor SQL.exe`, runtime `.NET 11` embebido y motor `.xlsx`/PDF nativo sin requerir Microsoft Office.
- **Paquete Portable Zero-Dependency (`.zip`):** Descomprima `Sistema_Mantencion_v2026.4.0_PORTABLE_ZERO_DEPENDENCIES.zip` en cualquier carpeta escribible y ejecute `Sistema de Gestion Mantencion.exe` (o `Configurar Servidor SQL.exe` para cambiar servidor/BD).
- **Paquete Debug (`.zip`):** Binarios Debug y símbolos `.pdb` para diagnóstico técnico (requiere `.NET 11` Desktop Runtime x64).

📄 Más información en el [README principal](../README.md), la [Guía de Despliegue](../docs/GUIA_DESPLIEGUE.md), las [Notas de Versión](../RELEASE_NOTES.md), el [Historial de Cambios](../CHANGELOG.md) y los [Releases Oficiales](https://github.com/barriagada666-collab/Sistema_gestion_Mantencion/releases).
