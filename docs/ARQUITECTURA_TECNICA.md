# Arquitectura y Documentación Técnica

**Sistema de Gestión Departamento Mantención** — Cambiaso Hnos. S.A.C. (División de Mantención Industrial)  
**Plataforma:** Microsoft **.NET 11** (Windows Desktop WinForms, distribución autocontenida `x64` Zero-Dependency para Windows 10 y Windows 11) + **Inno Setup 7** + **Paquete Portable Zero-Dependency (`.zip`)** + **Compilación Debug con `.pdb` (`.zip`)**.

---

## 1. Visión Arquitectónica

La aplicación está organizada bajo una arquitectura modular de escritorio (MDI) sobre **.NET 11** con separación clara entre:

- **Capa de Presentación (`42` Formularios WinForms):** Ventana contenedora MDI principal con renderizado profesional de menús y barra de estado, soporte DPI escalable (`AutoScaleMode.Dpi`), doble búfer para evitar parpadeos, cumplimiento estricto de los analizadores WinForms de `.NET 11` (`WFO1000`, `WFO2000`, `WFO3002`), gráficos vectoriales GDI+ (`PanelGraficosGdi`), asistente de Fusión de Personal (`FrmFusionPersonal`), visor Drill-Down (`FrmDrillDownDashboard`) y paleta corporativa unificada (`#025E87`, `#0191B3`, `#66C9D3`, `#0F2D44`).
- **Capa de Servicios y Dominio:** Servicios especializados por dominio operativo (`EstadisticasService`, `FusionPersonalService`, `SeguridadHelper`, `RegistroErrores`, `ExportadorXlsxCorporativo`, `ExportadorPdfCorporativo`, órdenes de trabajo multi-nodo y detenciones, mantención preventiva, activos jerárquicos, fichas técnicas, personal, calendario de turnos, plantas, secciones, cargos y usuarios).
- **Capa de Datos (`Microsoft.Data.SqlClient 8.0`):** Acceso moderno a SQL Server corporativo mediante procedimientos almacenados y consultas parametrizadas transaccionales (`SqlTransaction`), normalización TLS/LAN segura, pool de conexiones reutilizable y migración DBA incremental (`docs/sql/migracion_dba_v2026.4.0.sql`).
- **Motor Nativo de Reportes y Exportación (`Zero Office COM`):** Generación directa de libros **`.xlsx`** reales con **`ClosedXML 0.105.1`** (autofiltro, congelado de paneles, fechas tipadas, fórmulas verificadas, área de impresión A4) y **PDF A4 corporativo** mediante **`iTextSharp.LGPLv2.Core 3.8.8`**, sin depender de Microsoft Office Interop ni componentes COM.

```mermaid
flowchart TD
    UI["Interfaz MDI Corporativa (.NET 11 · 42 Formularios + GDI+)"] --> SVC["Servicios de Dominio (OT, MP, Estadísticas, Fusión, Activos, Seguridad)"]
    SVC --> CACHE["Caché en Memoria (Catálogos, Árbol de Activos, Jerarquía)"]
    SVC --> DATA["Capa de Datos Microsoft.Data.SqlClient 8 (Pool + Transacciones)"]
    SVC --> EXP["Exportación Nativa Zero-COM (ClosedXML .xlsx + iTextSharp PDF A4)"]
    UI --> THEME["Tema Visual Corporativo, Modo Portable y RegistroErrores Rotativo"]
```

---

## 2. Capacidades Técnicas Clave

### 2.1 Rendimiento y Caché Inteligente
- **Carga de Árbol de Activos en un Recorrido:** El árbol jerárquico de plantas, secciones, máquinas y componentes se construye en memoria en una única consulta y se reutiliza mediante caché compartida, eliminando viajes recursivos repetidos al servidor.
- **Caché de Catálogos y Autocompletado:** Catálogos operativos se mantienen en memoria y se invalidan automáticamente al editar registros, cerrar sesión o cambiar la configuración de servidor.
- **Optimización de Grillas y Carta Gantt:** Uso de doble búfer, suspensión de diseño durante la carga, validación automática de `FillWeight` para calendarios multi-año (evitando el límite de `65535` de WinForms) y operaciones por bloques en exportaciones extensas.

### 2.2 Seguridad, Perfiles y Control de Accesos
- **Autenticación y Sesión:** Validación de credenciales corporativas y registro de estado de sesión en memoria, limpiado por completo al cerrar sesión.
- **Protección de Credenciales (DPAPI Aislado y TLS):** Las configuraciones de conexión personalizadas se almacenan cifradas mediante **Windows DPAPI** (`ProtectedData`, alcance por usuario actual) en archivo dedicado (`conexion_servidor.dpapi.cfg`) para evitar conflictos con ejecuciones heredadas, preservando explícitamente los parámetros TLS sin degradación silenciosa.
- **Permisos Granulares (`22` permisos) y Seguridad PBKDF2 + DPAPI + Fail-Closed:** Hashing de credenciales `PBKDF2-SHA256` (`SeguridadHelper.vb`), protección de conexión en `conexion_servidor.dpapi.cfg`, validación RUT Módulo 11, nueva facultad `PermisoFusionPersonal = 22` y guardas fail-closed en formularios y servicios.
- **Compilación Estricta sin Supresiones y Pruebas `xUnit` (`mantencion.Tests`):** La solución compila íntegramente en **Debug** y **Release** sobre **.NET 11** con `-p:NoWarn=""` logrando **0 errores y 0 advertencias** (sin referencias COM ni supresiones heredadas). **`mantencion.Tests`** ejecuta **`21/21` pruebas** en Debug y Release (offline, TreeView GDI+ moderno, auditoría visual/layout MDI + standalone de **42 formularios** y **169 botones** vía `UiLayoutHelper`, e integración dual en vivo sobre `mantencion` en solo lectura y `mantencion_debug`) y **`15/15` offline** para compuerta CI.

### 2.3 Control Centralizado de Versionado y Modo Portable
- El número de versión corporativo (`YYYY.M.P`) se mantiene en una única fuente (`VERSION.txt` en la raíz del repositorio).
- Durante la compilación, el proyecto `.NET 11` lee automáticamente `VERSION.txt` para poblar `Version`, `AssemblyVersion`, `FileVersion` e `InformationalVersion`.
- Los scripts de empaquetado sincronizan automáticamente la versión hacia el instalador **Inno Setup 7**, sus 4 gráficas HiDPI (`wizard_banner` 1x/2x y `wizard_small` 1x/2x), la reseña `InfoSoftware.rtf`, el paquete portable `.zip` y el flujo CI/CD de GitHub Actions.
- **Detección Automática de Modo Portable y Configurador Compartido:** Cuando se ejecuta desde el **Paquete Portable** (`portable.mode`), tanto la aplicación principal como el utilitario ligero `Configurar Servidor SQL.exe` almacenan su configuración cifrada (`conexion_servidor.dpapi.cfg`) y registros dentro de la propia carpeta portable sin alterar el equipo anfitrión.

### 2.4 Diagnóstico y Registro de Errores
- Captura centralizada de excepciones controladas y no controladas en registros diarios (en `%LOCALAPPDATA%\SistemaMantencion\logs\` en modo instalado o `logs\` local en modo portable), incluyendo contexto del módulo, arquitectura y versión de runtime sin exponer secretos.
