# Guía de Despliegue e Instalación

**Sistema de Gestión Departamento Mantención** — Cambiaso Hnos. S.A.C. (`v2026.3.5` · `.NET 11` + `Inno Setup 7`)

---

## 1. Requisitos del Equipo Cliente

| Componente | Requisito (Windows) |
| :--- | :--- |
| **Sistema Operativo** | Windows 10 o Windows 11 (`64 bits`) |
| **Dependencias Previas** | **Ninguna** — distribución 100% autocontenida (*Zero-Dependency* con `.NET 11` integrado) |
| **Microsoft Office** | Opcional (exportación Excel y PDF horizontal integrada sin software externo) |
| **Conectividad** | Acceso a la red corporativa para consultar y registrar datos de la organización |

---

## 2. Formatos Oficiales Disponibles

Se distribuyen tres paquetes oficiales para Windows 64 bits:

1. **Instalador Estándar Zero-Dependency (`Sistema_Mantencion_v<VERSION>_SETUP_ZERO_DEPENDENCIES.exe`):** Asistente en español compilado con **Inno Setup 7** (soporte automático de modo claro/oscuro de Windows, accesos directos e incluye `Configurar Servidor SQL.exe` en la carpeta de instalación y Menú Inicio, sin requerir runtime previo).
2. **Paquete Portable Zero-Dependency (`Sistema_Mantencion_v<VERSION>_PORTABLE_ZERO_DEPENDENCIES.zip`):** Carpeta autónoma lista para descomprimir y ejecutar sin privilegios ni instalación. Incluye `Configurar Servidor SQL.exe` y conserva su configuración DPAPI y registros de diagnóstico dentro de la propia carpeta portable.
3. **Paquete Debug con Símbolos PDB (`Sistema_Mantencion_v<VERSION>_DEBUG.zip`):** Compilación de diagnóstico para desarrollo/soporte técnico con binarios Debug y símbolos `.pdb` (requiere `.NET 11 Desktop Runtime x64`).

---

## 3. Verificación de Integridad (SHA-256)

Antes de desplegar en equipos productivos, valide la integridad del archivo descargado comparando su hash con la tabla del Release oficial o `Instalador/checksums_sha256.txt`:

```powershell
# Instalador Windows Zero-Dependency (.exe)
Get-FileHash .\Sistema_Mantencion_v2026.3.5_SETUP_ZERO_DEPENDENCIES.exe -Algorithm SHA256

# Paquete Portable Zero-Dependency (.zip)
Get-FileHash .\Sistema_Mantencion_v2026.3.5_PORTABLE_ZERO_DEPENDENCIES.zip -Algorithm SHA256

# Paquete Debug con Símbolos (.zip)
Get-FileHash .\Sistema_Mantencion_v2026.3.5_DEBUG.zip -Algorithm SHA256
```

---

## 4. Instalación y Actualización en Windows (`64 bits`)

### 4.1 Instalación Interactiva (Inno Setup 7)
1. Ejecute `Sistema_Mantencion_v<VERSION>_SETUP_ZERO_DEPENDENCIES.exe`.
2. Revise la información general del sistema y seleccione la carpeta de destino (por defecto una ruta escribible sin requerir privilegios de administrador).
3. Opcionalmente marque la creación de acceso directo en el Escritorio y finalice el asistente.

### 4.2 Instalación Desatendida / Despliegue Masivo
```powershell
.\Sistema_Mantencion_v<VERSION>_SETUP_ZERO_DEPENDENCIES.exe /VERYSILENT /SUPPRESSMSGBOXES /NORESTART
```
Para especificar un directorio personalizado:
```powershell
.\Sistema_Mantencion_v<VERSION>_SETUP_ZERO_DEPENDENCIES.exe /VERYSILENT /SUPPRESSMSGBOXES /NORESTART /DIR="C:\Ruta\Destino"
```

### 4.3 Actualización In-Place (Upgrade)
- Ejecute directamente el instalador de la nueva versión sobre el equipo cliente.
- La configuración personalizada del usuario (almacenada fuera de la carpeta de instalación) se conserva intacta.
- El instalador actualiza automáticamente la versión y registra la nueva **fecha y hora exacta de instalación** visibles desde **Acerca de**.

### 4.4 Desinstalación Limpia
- Desde **Aplicaciones instaladas** de Windows, Menú Inicio (*Desinstalar*) o mediante comando silencioso:
```powershell
"<RutaInstalacion>\unins000.exe" /VERYSILENT /SUPPRESSMSGBOXES /NORESTART
```
- La desinstalación elimina binarios, accesos directos y las claves de registro creadas por el instalador.

---

## 5. Despliegue del Paquete Portable (`.zip`)

1. Descomprima `Sistema_Mantencion_v<VERSION>_PORTABLE_ZERO_DEPENDENCIES.zip` en una carpeta escribible (por ejemplo `C:\Temp\Sistema_Mantencion_Portable` o unidad USB).
2. Ejecute `Sistema de Gestion Mantencion.exe`.
3. Al incluir el archivo marcador `portable.mode`, la aplicación mantiene su configuración de red y registros (`logs\`) dentro de la carpeta portable y muestra `Paquete Portable (.NET 11 x64)` en **Acerca de**.

---

## 6. Verificación Posterior y Diagnóstico

- **Verificación de Versión:** Confirme la versión en la esquina inferior derecha (`v2026.3.5`) y abra **Acerca de** para validar compilación `.NET 11.0`, origen y fecha/hora de instalación.
- **Ajuste de Conexión Corporativa:** Puede realizarse externamente desde el utilitario independiente `Configurar Servidor SQL.exe` (soporta `--produccion`, `--pruebas` u `--original`), o como perfil **Administrador** desde **Mantenedores**; la cadena personalizada se cifra automáticamente con **Windows DPAPI** (`ProtectedData`).
- **Registros de Diagnóstico:** Guardados por día en `%LOCALAPPDATA%\SistemaMantencion\logs\` (modo instalado) o en `logs\` junto al ejecutable (modo portable).
