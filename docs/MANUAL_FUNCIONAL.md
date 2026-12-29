# Manual Funcional del Usuario

**Sistema de Gestión Departamento Mantención** — Cambiaso Hnos. S.A.C. (`v2026.4.0` · Windows 64 bits · `.NET 11`)

---

## 1. Acceso e Interfaz Principal

1. **Inicio de Sesión y Configuración SQL:** Ingrese su usuario y contraseña corporativos en **Inicio de Sesión** (el cambio de servidor o base de datos se realiza externamente mediante el utilitario independiente **`Configurar Servidor SQL.exe`** en la carpeta de instalación/portable y Menú Inicio con soporte gráfico o CLI `--produccion`, `--pruebas`, `--original`, o dentro del sistema por un **Administrador** en **Mantenedores**).
2. **Menú Superior:** Organiza los módulos habilitados para su perfil:
   - **Órdenes de Trabajo:** Ingreso, edición, cierre y anulación de OT.
   - **Mant. Preventiva:** Gestión de pautas preventivas, ciclos y planificación masiva.
   - **Informes:** Consultas de OT, resúmenes estadísticos, mantenciones preventivas (individual y varias máquinas) y Carta Gantt.
   - **Mantenedores:** Administración de activos/nodos, tareas por máquina, fichas técnicas, plantas, secciones, cargos, personal, turnos y usuarios.
   - **Control de Eventos:** Auditoría operativa con estadísticas y filtros.
   - **Acerca de:** Muestra versión instalada (`v2026.4.0`), compilación `.NET 11`, modo de ejecución (instalado o portable), día y hora exacta de instalación y ruta de ejecución.
   - **Salir:** Permite cerrar sesión (cambiando de usuario) o salir de la aplicación (`Ctrl+Q`).
3. **Barra Inferior de Estado:**
   - **Izquierda:** Usuario en sesión e indicador luminoso del estado de conexión al servidor.
   - **Esquina Inferior Derecha:** Versión activa (por ejemplo `v2026.4.0`); al hacer clic abre directamente la ventana **Acerca de**.

---

## 2. Órdenes de Trabajo (OT)

- **Navegación por Activos:** Use el buscador superior del árbol jerárquico para localizar rápidamente planta, sección, máquina o componente.
- **Registro y Edición:** Permite registrar fecha/hora de recepción e inicio, síntoma, modo de falla, detención, tipo de trabajo, descripción breve/técnica, personal asignado, insumos/repuestos y OT externas.
- **Cierre y Anulación:** El cierre y la anulación están controlados por los permisos asignados a su perfil.
- **Acceso Directo desde Informes de OT:** Al generar o consultar el **Informe de Órdenes de Trabajo** (y los listados de detalle de OT desde Resúmenes Estadísticos), haga **doble clic** para visualizar la ficha de detalle o **clic derecho** sobre cualquier fila para abrir el menú contextual (**Visualizar OT**, **Editar OT** según permisos, y **Copiar N° OT**). Desde la ficha **Detalle Orden de Trabajo** también dispone del botón **Editar OT** para abrir directamente la orden en edición.

---

## 3. Mantención Preventiva y Planificación de Ciclos

- **Gestión de MP:** Cree o actualice planes preventivos indicando frecuencia (horas), tiempo de aviso previo, tipo (mecánica, eléctrica, etc.) y estado.
- **Ciclos y Tareas:** Administre cada ciclo programado, sus fechas/horas de inicio y término, tareas realizadas/pendientes, personal e insumos.
- **Planificar Ciclos:** Genere múltiples ciclos futuros automáticamente a partir de la frecuencia y duración del último ciclo con vista previa antes de confirmar.

---

## 4. Informes y Rangos de Fecha por Defecto

- **Rango Inicial Automático:** Todos los formularios con filtro por rango de fechas (Informe OT, Resúmenes Estadísticos, Informe de Mantención Preventiva, Ciclos Varias Máquinas, Auditoría y Calendario de Turnos) se inician por defecto con:
  - **Fecha Inicio:** un día antes de hoy (`Ayer`).
  - **Fecha Término:** día actual (`Hoy`).
- Al presionar **Limpiar**, los filtros restablecen el mismo rango predeterminado `[Ayer .. Hoy]`.
- **Exportación Integrada:** Cada informe dispone de exportación nativa **`.xlsx` (`ClosedXML`)** y **PDF A4 estandarizado** listo para impresión sin requerir Microsoft Office.

---

## 8. Dashboard Ejecutivo KPI y Fusión Inteligente de Personal

- **Dashboard Estadístico (`Informes → Resumen Orden de Trabajo`):** Dispone de **8 KPIs ejecutivos clicables**, filtros globales (`Planta`, `Sección`, `Máquina`, `Técnico`, `Estado`, `Tipo`), comparativa contra el período anterior, **6 gráficos vectoriales planos** y acceso **Drill-Down** (`FrmDrillDownDashboard`) hacia los registros originales con exportación `.xlsx`/PDF.
- **Fusión Inteligente de Personal (`Mantenedores → Personal → Fusionar Personal`):** Requiere permiso administrativo y permite consolidar múltiples registros de personal duplicados sobre un registro principal conservando historial OT, equivalencias y reversión por lote.

---

## 5. Carta Gantt Interactiva y Exportación

- **Selección Flexible de Ciclos:** En los informes preventivos puede:
  - Marcar **uno o múltiples ciclos** mediante las casillas de selección (`Sel.`) antes de abrir la Carta Gantt.
  - Activar **Solo ciclo seleccionado** para enfocar únicamente el ciclo activo.
  - Filtrar dentro de la propia Carta Gantt por **N° MP**, **ID Ciclo**, búsqueda rápida, **Estado**, escala temporal o botón **Solo Marcados**.
- **Visualización Limpia:** Las barras de calendario se muestran en color sólido puro según su estado (pendiente, terminado o vencido), sin texto superpuesto sobre las celdas de color; al pasar el cursor sobre una barra se despliega el resumen emergente y en el panel inferior se muestran las tareas detalladas del ciclo seleccionado.
- **Exportación Excel y PDF:** Respeta los ciclos visibles o marcados, organiza resumen general, calendario individual o multi-máquina con cabeceras completas y aplica colores puros en el calendario.

---

## 6. Gestión Integral de Personal (CRUD Completo y Gestión por Lotes)

Desde **Mantenedores → Personal** puede administrar de forma completa todo el padrón de trabajadores (activos e inactivos) sin salir de la pantalla:

- **Padrón Completo y Filtros en Vivo:** Visualice todos los trabajadores en una grilla integrada con búsqueda instantánea por RUT, nombres, apellidos, alias, código interno, correo, planta, sección o cargo, combinable con filtros por **Estado** (`Todos` / `Activos` / `Inactivos`), **Planta**, **Sección** y **Cargo**.
- **CRUD Completo en una sola vista:**
  - **Ingresar:** Complete los datos personales y laborales (RUT con validación de dígito verificador, incluyendo `K`) y presione **Ingresar**.
  - **Editar / Actualizar:** Haga clic sobre cualquier fila del padrón (o use el buscador por RUT/nombre) para cargar automáticamente el trabajador en modo edición, modifique los campos deseados y presione **Actualizar**.
  - **Eliminar:** Elimina de forma segura trabajadores sin historial asociado; si el trabajador posee órdenes de trabajo, mantenciones preventivas o cuenta de usuario vinculadas, el sistema protege la integridad histórica y sugiere marcarlo como **Inactivo**.
  - **Nuevo / Limpiar** y **Crear Usuario:** Restablece el formulario a modo creación o abre directamente la creación de cuenta de usuario prellenada con el trabajador seleccionado.
- **Gestión por Lotes con Checkboxes:**
  - Marque uno o múltiples trabajadores mediante la columna **`Sel.`** (con barra espaciadora, clic o casilla **Sel. visibles**). La selección se mantiene persistente incluso al cambiar los filtros de búsqueda.
  - **Activar Lote / Desactivar Lote:** Activa o desactiva masivamente todos los trabajadores marcados en una sola operación auditada.
  - **Reasignar Laboral:** Abre un diálogo para cambiar masivamente **Planta**, **Sección** y/o **Cargo** de todo el lote seleccionado (dejando *«— Sin cambios —»* en los campos que no desea modificar).
  - **Eliminar Lote:** Elimina masivamente los registros sin dependencias y, si alguno se omite por historial operativo, ofrece desactivarlo en un solo clic.
- **Exportación Excel y PDF:** Exporta automáticamente el lote marcado mediante checkboxes (o todo el listado filtrado si no hay filas marcadas).

---

## 7. Activos, Turnos, Seguridad y Auditoría

- **Activos y Datos Técnicos:** Gestione la estructura jerárquica de equipos, catálogo de atributos técnicos y fichas técnicas por máquina.
- **Turnos y Catálogos:** Administre cargos, plantas, secciones y calendario de programación de turnos.
- **Usuarios y Perfiles:** Cree o edite perfiles personalizados y asigne permisos individuales por módulo/operación.
- **Auditoría de Operaciones:** Consulte el historial de eventos por rango de fechas, sesión, operación, equipo o tabla, con indicadores KPI y exportación a Excel/PDF.
