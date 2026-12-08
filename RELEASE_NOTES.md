# Release Notes — v2026.3.5 (.NET 11 + Inno Setup 7)

**Sistema de Gestión Departamento Mantención — Cambiaso Hnos. S.A.C.**  
Fecha de publicación: **2026-12-08**  
Rama oficial: `migracion-net11`

---

## Resumen Ejecutivo

La versión **`v2026.3.5`** consolida el resultado de la **Auditoría Integral Multiagente, Reingeniería de Seguridad, Optimización de Base de Datos/Rendimiento, Suite de Pruebas Automatizadas (`xUnit`) y Empaquetado Triple Zero-Dependency**.

El proyecto compila en **Debug y Release sin errores ni advertencias de código** (incluyendo `-p:NoWarn=""`), incorpora una compuerta de pruebas automatizadas en **GitHub Actions CI/CD** que bloquea la generación de releases si falla cualquier prueba o compilación, y entrega tres distribuciones oficiales validadas en entornos limpios.

---

## Principales Mejoras y Correcciones

### 1. Seguridad, Autorización Fail-Closed y DPAPI
- **Cifrado Windows DPAPI Aislado:** Configuración SQL persistida en `conexion_servidor.dpapi.cfg` con `ProtectedData` (`CurrentUser`) y preservación estricta de TLS (`Encrypt` / `TrustServerCertificate`).
- **Control de Acceso Fail-Closed:** Validación centralizada `Usuario.TienePermisoModulo` en formularios y guardas fail-closed en **todas** las capas de escritura (`Usuario`, `Personal` CRUD y lotes, `OT`, `MantPreventiva`, `Planta`, `Cargo`, `Seccion`, `DatosTecnicos` y `Nodo`), bloqueando ejecución directa sin sesión o escalamiento de privilegios (perfil `100` Administrador).
- **Neutralización de Inyecciones Excel / XML:** Sanitización DDE/fórmulas en celdas (`=`, `+`, `-`, `@`, espacios y tabuladores) y escape XML seguro de caracteres de control.
- **Acceso Directo desde Informes de OT + Login Simplificado:** Inicio de sesión limpio sin selector de servidor; menú contextual por clic derecho (**Visualizar OT**, **Editar OT** según permisos y **Copiar N° OT**) y botón directo **Editar OT** en `FrmDetalleOt`.

### 2. Base de Datos y Optimización de Rendimiento (`SrvMagicInfo`)
- **Respaldo Preventivo Verificado:** Copias `COPY_ONLY` + `CHECKSUM` en `E:\SQLBackup\` previas a la migración para `mantencion_debug` (`221,85 MB`) y `mantencion` (`221,66 MB`).
- **Migración Idempotente (`docs/sql/migracion_dba_v2026.3.5.sql` + `rollback_dba_v2026.3.5.sql`):** Paridad total de esquema y procedimientos almacenados entre `mantencion_debug` y `mantencion` (`0` tablas sin PK, `8` índices no agrupados incluyendo `IX_nodo_nodo_padre`).
- **Árbol de Activos Lazy Loading (`Nodo.vb`):** Carga inicial ágil (`150 ms`), caché compartida e instantánea para búsquedas completas (`AMUTEC`) y `CRG_NODOS_DST` en `~17,1 ms/iter`.

### 3. Calidad de Código, Limpieza y Cero Advertencias
- Eliminación de **70 advertencias ocultas `BC41999`** al tipar genéricamente `Utilitarios.LiberarObjetoCom(Of T As Class)`.
- Eliminación de **27+ métodos muertos heredados** sin referencias activas (`OT`, `MantPreventiva`, `Nodo`, `Utilitarios`, `Informes`).
- Unificación de los 6 formularios `FrmDetalleOt*` en `OT.CargarDetalleResumenEnGrilla` (eliminando duplicación y fugas de `DataSet`), caché centralizada de fuentes (`Utilitarios.ObtenerFuenteCache`) y liberación determinista de recursos en `InfOt`, `FrmAdminNodos`, `FrmAdminTareasNodo` y `FrmDatosTecnicosNodo`.

### 4. Suite Formal de Pruebas (`mantencion.Tests`) y Compuerta CI/CD
- Nuevo proyecto **`mantencion.Tests`** (`net11.0-windows` + `xUnit 2.9.3`) integrado en `mantencion.sln`:
  - **Pruebas Offline (CI Gate):** Parsing invariante a cultura (`es-CL` / `en-US`), DPAPI round-trip, sanitización Excel/XML, guardas de autorización fail-closed, CLI `Configurar Servidor SQL.exe`, auditoría UI/UX de los **40 formularios y 148 botones** (`0` traslapes ni recortes) y Carta Gantt + PDF `iTextSharp`.
  - **Pruebas de Integración SQL (`RequiresSqlServer`):** CRUD completo de `Personal` (incluyendo `DV='K'`, desbordamiento Int32, operaciones por lotes y rollback), árbol perezoso, paridad `MP #1351 Ciclo #1` (`33` filas en ambas BD), menú contextual `Ver/Editar OT` y delta **`+0 bytes`** en logs de error.

---

## Distribuciones Oficiales (`v2026.3.5`) & Verificación SHA-256

| Modalidad | Archivo | Tamaño | SHA-256 | Requisitos |
| :--- | :--- | :---: | :--- | :--- |
| **Instalador Windows Zero-Dependency** | `Sistema_Mantencion_v2026.3.5_SETUP_ZERO_DEPENDENCIES.exe` | `43.91 MB` (`46,040,916 bytes`) | `F4E37D2EE0A86F33C1B7108C72DA57B48251AEAF5047C222B9DEB1AE7BAE9B6C` | Ninguno (`.NET 11` embebido) |
| **Paquete Portable Zero-Dependency** | `Sistema_Mantencion_v2026.3.5_PORTABLE_ZERO_DEPENDENCIES.zip` | `58.97 MB` (`61,830,800 bytes`) | `BE0BE86D70B006980A8123CA258204CB13C9F07572B79A83C0F1673B0644EA84` | Ninguno (`.NET 11` embebido) |
| **Compilación Debug (Símbolos PDB)** | `Sistema_Mantencion_v2026.3.5_DEBUG.zip` | `36.87 MB` (`38,660,409 bytes`) | `2D1E7A36919677AE656874781FFDA928571C0B2BF87B7D4F1366566E7A6EBBD9` | `.NET 11` Desktop Runtime x64 |

Verificación rápida en PowerShell:
```powershell
Get-FileHash .\Sistema_Mantencion_v2026.3.5_*.zip, .\Sistema_Mantencion_v2026.3.5_*.exe -Algorithm SHA256
```
