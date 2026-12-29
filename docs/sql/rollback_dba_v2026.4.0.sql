/* ============================================================================
   Rollback DBA v2026.4.0 — Sistema de Gestión de Mantención (Cambiaso Hnos.)
   Revierte de forma controlada las estructuras nuevas agregadas por v2026.4.0
   preservando todas las tablas e información histórica original.
   ============================================================================ */

SET NOCOUNT ON;
GO

/* Eliminar procedimientos exclusivos agregados en v2026.4.0 */
IF OBJECT_ID('dbo.CRG_PLANTAS', 'P') IS NOT NULL DROP PROCEDURE dbo.CRG_PLANTAS;
IF OBJECT_ID('dbo.SEL_USUARIO_AUTH', 'P') IS NOT NULL DROP PROCEDURE dbo.SEL_USUARIO_AUTH;
IF OBJECT_ID('dbo.UPD_USUARIO_CLAVE_HASH', 'P') IS NOT NULL DROP PROCEDURE dbo.UPD_USUARIO_CLAVE_HASH;
GO

/* Eliminar índices de rendimiento agregados en v2026.4.0 */
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.nodo') AND name = 'IX_nodo_codigo_sap')
    DROP INDEX IX_nodo_codigo_sap ON dbo.nodo;
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.nodo') AND name = 'IX_nodo_cod_rmes')
    DROP INDEX IX_nodo_cod_rmes ON dbo.nodo;
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.detencion_rmes') AND name = 'IX_detencion_rmes_idot')
    DROP INDEX IX_detencion_rmes_idot ON dbo.detencion_rmes;
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.orden_trabajo') AND name = 'IX_orden_trabajo_estado_fecha')
    DROP INDEX IX_orden_trabajo_estado_fecha ON dbo.orden_trabajo;
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.ciclo_mp_personal') AND name = 'IX_ciclo_mp_personal_rut')
    DROP INDEX IX_ciclo_mp_personal_rut ON dbo.ciclo_mp_personal;
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.personal_ot_historico') AND name = 'IX_personal_ot_hist_rut')
    DROP INDEX IX_personal_ot_hist_rut ON dbo.personal_ot_historico;
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.personal_ot') AND name = 'IX_personal_ot_rut')
    DROP INDEX IX_personal_ot_rut ON dbo.personal_ot;
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.personal') AND name = 'IX_personal_fusionado')
    DROP INDEX IX_personal_fusionado ON dbo.personal;
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.seccion') AND name = 'IX_seccion_idcentro')
    DROP INDEX IX_seccion_idcentro ON dbo.seccion;
GO

/* Eliminar tablas nuevas agregadas en v2026.4.0 (descomentar solo si se desea purgar auditoría/datos nuevos) */
-- DROP TABLE IF EXISTS dbo.personal_fusion_detalle;
-- DROP TABLE IF EXISTS dbo.personal_fusion_equivalencias;
-- DROP TABLE IF EXISTS dbo.personal_fusion_lotes;
-- DROP TABLE IF EXISTS dbo.calendario_asignaciones_turno;
-- DROP TABLE IF EXISTS dbo.ot_detenciones;
-- DROP TABLE IF EXISTS dbo.ot_nodos;
GO

/* Nota: Las columnas aditivas (activo, fecha_creacion, idcentro, fusionado, rut_fusion_principal)
   son no-destructivas; restaurar snapshot de SPs originales desde mantencion_modules_ddl.sql si se revierte app. */
