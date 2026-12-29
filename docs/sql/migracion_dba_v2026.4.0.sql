/* ============================================================================
   Migración DBA v2026.4.0 — Sistema de Gestión de Mantención (Cambiaso Hnos.)
   Idempotente, aditiva y reversible sobre SQL Server 2022+.
   Protege 100% la data histórica existente.
   ============================================================================ */

SET NOCOUNT ON;
GO

/* ----------------------------------------------------------------------------
   1. Columnas aditivas en catálogos y personal (sin pérdida ni mutación de PKs)
   ---------------------------------------------------------------------------- */
IF COL_LENGTH('dbo.centro_trabajo', 'activo') IS NULL
BEGIN
    ALTER TABLE dbo.centro_trabajo
        ADD activo BIT NOT NULL CONSTRAINT DF_centro_trabajo_activo DEFAULT (1);
END
GO

IF COL_LENGTH('dbo.centro_trabajo', 'fecha_creacion') IS NULL
BEGIN
    ALTER TABLE dbo.centro_trabajo
        ADD fecha_creacion DATETIME NULL CONSTRAINT DF_centro_trabajo_fecha_creacion DEFAULT (GETDATE());
END
GO

IF COL_LENGTH('dbo.seccion', 'idcentro') IS NULL
BEGIN
    ALTER TABLE dbo.seccion
        ADD idcentro INT NULL;
END
GO

IF COL_LENGTH('dbo.seccion', 'activo') IS NULL
BEGIN
    ALTER TABLE dbo.seccion
        ADD activo BIT NOT NULL CONSTRAINT DF_seccion_activo DEFAULT (1);
END
GO

IF COL_LENGTH('dbo.seccion', 'fecha_creacion') IS NULL
BEGIN
    ALTER TABLE dbo.seccion
        ADD fecha_creacion DATETIME NULL CONSTRAINT DF_seccion_fecha_creacion DEFAULT (GETDATE());
END
GO

IF COL_LENGTH('dbo.personal', 'fusionado') IS NULL
BEGIN
    ALTER TABLE dbo.personal
        ADD fusionado BIT NOT NULL CONSTRAINT DF_personal_fusionado DEFAULT (0);
END
GO

IF COL_LENGTH('dbo.personal', 'rut_fusion_principal') IS NULL
BEGIN
    ALTER TABLE dbo.personal
        ADD rut_fusion_principal VARCHAR(20) NULL;
END
GO

/* ----------------------------------------------------------------------------
   2. Permiso del nuevo módulo administrativo "Fusionar Personal"
   ---------------------------------------------------------------------------- */
IF EXISTS (SELECT 1 FROM dbo.permisos) AND NOT EXISTS (SELECT 1 FROM dbo.permisos WHERE idpermiso = 22)
BEGIN
    INSERT INTO dbo.permisos (idpermiso, desc_permiso, grupo, estado)
    VALUES (22, 'Modulo Fusionar Personal', 'mantenedores', 0);
END
GO

IF EXISTS (SELECT 1 FROM dbo.permisos WHERE idpermiso = 22)
BEGIN
    INSERT INTO dbo.permisos_usuario (idpermiso, rut, estado)
    SELECT 22, u.rut, CASE WHEN u.idperfil = 1 THEN 1 ELSE 0 END
    FROM dbo.usuario u
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.permisos_usuario pu
        WHERE pu.idpermiso = 22 AND pu.rut = u.rut
    );
END
GO

/* ----------------------------------------------------------------------------
   3. Nuevas tablas operativas: multi-máquina OT, detenciones, turnos y fusión
   ---------------------------------------------------------------------------- */
IF OBJECT_ID('dbo.ot_nodos', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ot_nodos (
        num_ot         INT          NOT NULL,
        idnodo         INT          NOT NULL,
        es_principal   BIT          NOT NULL CONSTRAINT DF_ot_nodos_es_principal DEFAULT (0),
        observacion    VARCHAR(150) NULL,
        fecha_registro DATETIME     NOT NULL CONSTRAINT DF_ot_nodos_fecha_registro DEFAULT (GETDATE()),
        CONSTRAINT PK_ot_nodos PRIMARY KEY CLUSTERED (num_ot, idnodo)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.ot_nodos') AND name = 'IX_ot_nodos_idnodo')
BEGIN
    CREATE NONCLUSTERED INDEX IX_ot_nodos_idnodo ON dbo.ot_nodos (idnodo, num_ot) INCLUDE (es_principal);
END
GO

/* Backfill idempotente de relación principal num_ot -> idnodo */
INSERT INTO dbo.ot_nodos (num_ot, idnodo, es_principal, observacion)
SELECT ot.num_ot, ot.idnodo, 1, 'Máquina principal histórica'
FROM dbo.orden_trabajo ot
WHERE ot.idnodo IS NOT NULL
  AND NOT EXISTS (
      SELECT 1 FROM dbo.ot_nodos onod
      WHERE onod.num_ot = ot.num_ot AND onod.idnodo = ot.idnodo
  );
GO

IF OBJECT_ID('dbo.ot_detenciones', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ot_detenciones (
        iddetencion      INT           IDENTITY(1,1) NOT NULL,
        num_ot           INT           NOT NULL,
        idnodo           INT           NOT NULL,
        fecha_inicio     DATETIME      NOT NULL,
        fecha_fin        DATETIME      NULL,
        duracion_horas   DECIMAL(10,2) NOT NULL CONSTRAINT DF_ot_detenciones_duracion DEFAULT (0),
        motivo           VARCHAR(150)  NULL,
        usuario_registro VARCHAR(30)   NULL,
        fecha_registro   DATETIME      NOT NULL CONSTRAINT DF_ot_detenciones_fecha_registro DEFAULT (GETDATE()),
        CONSTRAINT PK_ot_detenciones PRIMARY KEY CLUSTERED (iddetencion)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.ot_detenciones') AND name = 'IX_ot_detenciones_num_ot')
BEGIN
    CREATE NONCLUSTERED INDEX IX_ot_detenciones_num_ot ON dbo.ot_detenciones (num_ot, idnodo, fecha_inicio);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.ot_detenciones') AND name = 'IX_ot_detenciones_idnodo_fecha')
BEGIN
    CREATE NONCLUSTERED INDEX IX_ot_detenciones_idnodo_fecha ON dbo.ot_detenciones (idnodo, fecha_inicio, fecha_fin) INCLUDE (num_ot, duracion_horas);
END
GO

IF OBJECT_ID('dbo.calendario_asignaciones_turno', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.calendario_asignaciones_turno (
        idasignacion     INT          IDENTITY(1,1) NOT NULL,
        rut              VARCHAR(20)  NULL,
        nombre_personal  VARCHAR(100) NOT NULL,
        fecha_desde      DATE         NOT NULL,
        fecha_hasta      DATE         NOT NULL,
        turno            VARCHAR(20)  NOT NULL,
        usuario_registro VARCHAR(30)  NULL,
        fecha_registro   DATETIME     NOT NULL CONSTRAINT DF_cal_asig_fecha DEFAULT (GETDATE()),
        activo           BIT          NOT NULL CONSTRAINT DF_cal_asig_activo DEFAULT (1),
        CONSTRAINT PK_calendario_asignaciones_turno PRIMARY KEY CLUSTERED (idasignacion)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.calendario_asignaciones_turno') AND name = 'IX_cal_asig_fechas')
BEGIN
    CREATE NONCLUSTERED INDEX IX_cal_asig_fechas ON dbo.calendario_asignaciones_turno (activo, fecha_desde, fecha_hasta) INCLUDE (rut, nombre_personal, turno);
END
GO

IF OBJECT_ID('dbo.personal_fusion_lotes', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.personal_fusion_lotes (
        idlote            INT           IDENTITY(1,1) NOT NULL,
        rut_principal     VARCHAR(20)   NOT NULL,
        usuario_ejecutor  VARCHAR(30)   NOT NULL,
        nombre_pc         VARCHAR(50)   NULL,
        motivo            VARCHAR(300)  NOT NULL,
        estado            VARCHAR(20)   NOT NULL CONSTRAINT DF_pf_lote_estado DEFAULT ('APLICADA'),
        fecha_fusion      DATETIME      NOT NULL CONSTRAINT DF_pf_lote_fecha DEFAULT (GETDATE()),
        fecha_reversion   DATETIME      NULL,
        usuario_reversion VARCHAR(30)   NULL,
        resumen_json      NVARCHAR(MAX) NULL,
        CONSTRAINT PK_personal_fusion_lotes PRIMARY KEY CLUSTERED (idlote)
    );
END
GO

IF OBJECT_ID('dbo.personal_fusion_equivalencias', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.personal_fusion_equivalencias (
        idequiv        INT         IDENTITY(1,1) NOT NULL,
        idlote         INT         NOT NULL,
        rut_origen     VARCHAR(20) NOT NULL,
        rut_destino    VARCHAR(20) NOT NULL,
        activa         BIT         NOT NULL CONSTRAINT DF_pf_eq_activa DEFAULT (1),
        fecha_registro DATETIME    NOT NULL CONSTRAINT DF_pf_eq_fecha DEFAULT (GETDATE()),
        CONSTRAINT PK_personal_fusion_equivalencias PRIMARY KEY CLUSTERED (idequiv)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.personal_fusion_equivalencias') AND name = 'IX_pf_eq_origen')
BEGIN
    CREATE NONCLUSTERED INDEX IX_pf_eq_origen ON dbo.personal_fusion_equivalencias (rut_origen, activa) INCLUDE (rut_destino, idlote);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.personal_fusion_equivalencias') AND name = 'IX_pf_eq_destino')
BEGIN
    CREATE NONCLUSTERED INDEX IX_pf_eq_destino ON dbo.personal_fusion_equivalencias (rut_destino, activa) INCLUDE (rut_origen, idlote);
END
GO

IF OBJECT_ID('dbo.personal_fusion_detalle', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.personal_fusion_detalle (
        iddetalle      INT           IDENTITY(1,1) NOT NULL,
        idlote         INT           NOT NULL,
        tabla          VARCHAR(60)   NOT NULL,
        clave_registro NVARCHAR(200) NOT NULL,
        accion         VARCHAR(30)   NOT NULL,
        rut_origen     VARCHAR(20)   NULL,
        rut_destino    VARCHAR(20)   NULL,
        valor_anterior NVARCHAR(MAX) NULL,
        valor_nuevo    NVARCHAR(MAX) NULL,
        CONSTRAINT PK_personal_fusion_detalle PRIMARY KEY CLUSTERED (iddetalle)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.personal_fusion_detalle') AND name = 'IX_pf_detalle_lote')
BEGIN
    CREATE NONCLUSTERED INDEX IX_pf_detalle_lote ON dbo.personal_fusion_detalle (idlote, tabla);
END
GO

/* ----------------------------------------------------------------------------
   4. Índices de rendimiento en tablas críticas (idempotentes)
   ---------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.seccion') AND name = 'IX_seccion_idcentro')
    CREATE NONCLUSTERED INDEX IX_seccion_idcentro ON dbo.seccion (idcentro, activo);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.personal') AND name = 'IX_personal_fusionado')
    CREATE NONCLUSTERED INDEX IX_personal_fusionado ON dbo.personal (fusionado, activo) INCLUDE (rut_fusion_principal, alias);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.personal_ot') AND name = 'IX_personal_ot_rut')
    CREATE NONCLUSTERED INDEX IX_personal_ot_rut ON dbo.personal_ot (rut) INCLUDE (num_ot);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.personal_ot_historico') AND name = 'IX_personal_ot_hist_rut')
    CREATE NONCLUSTERED INDEX IX_personal_ot_hist_rut ON dbo.personal_ot_historico (rut) INCLUDE (num_ot);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.ciclo_mp_personal') AND name = 'IX_ciclo_mp_personal_rut')
    CREATE NONCLUSTERED INDEX IX_ciclo_mp_personal_rut ON dbo.ciclo_mp_personal (rut) INCLUDE (idmant, idciclo);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.orden_trabajo') AND name = 'IX_orden_trabajo_estado_fecha')
    CREATE NONCLUSTERED INDEX IX_orden_trabajo_estado_fecha ON dbo.orden_trabajo (estado, fecha_inicio_ot) INCLUDE (idnodo, detencion, tiempo_detencion);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.detencion_rmes') AND name = 'IX_detencion_rmes_idot')
    CREATE NONCLUSTERED INDEX IX_detencion_rmes_idot ON dbo.detencion_rmes (idot) INCLUDE (fecha, hora, duracion, detencion, cod_equipo);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.nodo') AND name = 'IX_nodo_cod_rmes')
    CREATE NONCLUSTERED INDEX IX_nodo_cod_rmes ON dbo.nodo (cod_rmes) INCLUDE (desc_nodo, estado_nodo);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.nodo') AND name = 'IX_nodo_codigo_sap')
    CREATE NONCLUSTERED INDEX IX_nodo_codigo_sap ON dbo.nodo (codigo_sap) INCLUDE (desc_nodo, estado_nodo);
GO

/* ----------------------------------------------------------------------------
   5. Corrección de Procedimientos Almacenados (compatibles hacia atrás)
   ---------------------------------------------------------------------------- */

CREATE OR ALTER PROCEDURE [dbo].[ING_CENTRO_TRABAJO]
    @id_centro   INT,
    @desc_centro VARCHAR(30),
    @sesion      VARCHAR(15),
    @nombre_pc   VARCHAR(50),
    @activo      BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @descLimpia VARCHAR(30) = LTRIM(RTRIM(ISNULL(@desc_centro, '')));

    IF EXISTS (SELECT 1 FROM dbo.centro_trabajo WHERE idcentro = @id_centro)
    BEGIN
        SELECT 0 AS cod_error, 'El centro de trabajo ya existe en el sistema.' AS txtError;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.centro_trabajo WHERE UPPER(LTRIM(RTRIM(desc_centro))) = UPPER(@descLimpia))
    BEGIN
        SELECT 0 AS cod_error, 'Ya existe otra planta con el mismo nombre.' AS txtError;
        RETURN;
    END

    INSERT INTO dbo.centro_trabajo (idcentro, desc_centro, activo, fecha_creacion)
    VALUES (@id_centro, @descLimpia, ISNULL(@activo, 1), GETDATE());

    IF EXISTS (SELECT 1 FROM dbo.centro_trabajo WHERE idcentro = @id_centro)
    BEGIN
        EXEC dbo.ING_OPERACION @sesion, 'INSERCION', 'centro_trabajo', @id_centro, @nombre_pc;
        SELECT 1 AS cod_error, 'Registro Ingresado' AS txtError;
    END
    ELSE
    BEGIN
        SELECT 0 AS cod_error, 'Error al Ingresar el Centro de Trabajo' AS txtError;
    END
END
GO

CREATE OR ALTER PROCEDURE [dbo].[UPD_CENTRO_TRABAJO]
    @id_centro   INT,
    @desc_centro VARCHAR(30),
    @sesion      VARCHAR(15),
    @nombre_pc   VARCHAR(50),
    @activo      BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @descLimpia VARCHAR(30) = LTRIM(RTRIM(ISNULL(@desc_centro, '')));

    IF NOT EXISTS (SELECT 1 FROM dbo.centro_trabajo WHERE idcentro = @id_centro)
    BEGIN
        SELECT 0 AS cod_error, 'La planta especificada no existe.' AS txt_error;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.centro_trabajo WHERE idcentro <> @id_centro AND UPPER(LTRIM(RTRIM(desc_centro))) = UPPER(@descLimpia))
    BEGIN
        SELECT 0 AS cod_error, 'Ya existe otra planta con esa descripción.' AS txt_error;
        RETURN;
    END

    UPDATE dbo.centro_trabajo
    SET desc_centro = @descLimpia,
        activo      = COALESCE(@activo, activo)
    WHERE idcentro = @id_centro;

    EXEC dbo.ING_OPERACION @sesion, 'ACTUALIZACION', 'centro_trabajo', @id_centro, @nombre_pc;
    SELECT 1 AS cod_error, 'Registro Modificado' AS txt_error;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[DEL_CENTRO_TRABAJO]
    @id_centro INT,
    @sesion    VARCHAR(15),
    @nombre_pc VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @cntPersonal INT = 0, @cntSecciones INT = 0;

    IF NOT EXISTS (SELECT 1 FROM dbo.centro_trabajo WHERE idcentro = @id_centro)
    BEGIN
        SELECT 0 AS cod_error, 'El centro de trabajo no existe en el sistema.' AS txt_error;
        RETURN;
    END

    SELECT @cntPersonal = COUNT(*) FROM dbo.personal WHERE idcentro = @id_centro;
    SELECT @cntSecciones = COUNT(*) FROM dbo.seccion WHERE idcentro = @id_centro;

    IF @cntPersonal > 0 OR @cntSecciones > 0
    BEGIN
        SELECT 0 AS cod_error,
               CONCAT('No se puede eliminar la planta porque tiene ', @cntPersonal, ' trabajador(es) y ', @cntSecciones, ' sección(es) asociadas. Desactívela para conservar el historial.') AS txt_error;
        RETURN;
    END

    DELETE FROM dbo.centro_trabajo WHERE idcentro = @id_centro;
    EXEC dbo.ING_OPERACION @sesion, 'ELIMINAR', 'CENTRO_TRABAJO', @id_centro, @nombre_pc;
    SELECT 1 AS cod_error, 'El centro de trabajo ha sido eliminado' AS txt_error;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[CRG_CMB_PLANTA]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT idcentro AS 'CODIGO', desc_centro AS 'DESCRIPCION'
    FROM dbo.centro_trabajo
    WHERE ISNULL(activo, 1) = 1
    ORDER BY desc_centro;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[CRG_PLANTAS]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ct.idcentro AS 'Código',
           ct.desc_centro AS 'Descripción',
           CASE WHEN ISNULL(ct.activo, 1) = 1 THEN 'Activo' ELSE 'Inactivo' END AS 'Estado',
           (SELECT COUNT(*) FROM dbo.seccion s WHERE s.idcentro = ct.idcentro) AS 'Secciones',
           (SELECT COUNT(*) FROM dbo.personal p WHERE p.idcentro = ct.idcentro) AS 'Personal',
           ISNULL(ct.activo, 1) AS 'Activo'
    FROM dbo.centro_trabajo ct
    ORDER BY ct.desc_centro;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[ING_SECCION]
    @idseccion    INT,
    @desc_seccion VARCHAR(20),
    @sesion       VARCHAR(15),
    @nombre_pc    VARCHAR(50),
    @idcentro     INT = NULL,
    @activo       BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @descLimpia VARCHAR(20) = LTRIM(RTRIM(ISNULL(@desc_seccion, '')));

    IF EXISTS (SELECT 1 FROM dbo.seccion WHERE idseccion = @idseccion)
    BEGIN
        SELECT 0 AS cod_error, 'El código de sección ya existe en el sistema.' AS txt_error;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.seccion WHERE UPPER(LTRIM(RTRIM(desc_seccion))) = UPPER(@descLimpia))
    BEGIN
        SELECT 0 AS cod_error, 'Ya existe una sección con esa descripción.' AS txt_error;
        RETURN;
    END

    IF @idcentro IS NOT NULL AND @idcentro > 0 AND NOT EXISTS (SELECT 1 FROM dbo.centro_trabajo WHERE idcentro = @idcentro)
    BEGIN
        SELECT 0 AS cod_error, 'La planta asociada no existe en el sistema.' AS txt_error;
        RETURN;
    END

    INSERT INTO dbo.seccion (idseccion, desc_seccion, idcentro, activo, fecha_creacion)
    VALUES (@idseccion, @descLimpia, NULLIF(@idcentro, 0), ISNULL(@activo, 1), GETDATE());

    IF EXISTS (SELECT 1 FROM dbo.seccion WHERE idseccion = @idseccion AND desc_seccion = @descLimpia)
    BEGIN
        EXEC dbo.ING_OPERACION @sesion, 'INSERCION', 'seccion', @idseccion, @nombre_pc;
        SELECT 1 AS cod_error, 'Registro Ingresado' AS txt_error;
    END
    ELSE
    BEGIN
        SELECT 0 AS cod_error, 'Error al ingresar la sección' AS txt_error;
    END
END
GO

CREATE OR ALTER PROCEDURE [dbo].[UPD_SECCION]
    @id_seccion   INT,
    @desc_seccion VARCHAR(20),
    @sesion       VARCHAR(15),
    @nombre_pc    VARCHAR(50),
    @idcentro     INT = NULL,
    @activo       BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @descLimpia VARCHAR(20) = LTRIM(RTRIM(ISNULL(@desc_seccion, '')));

    IF NOT EXISTS (SELECT 1 FROM dbo.seccion WHERE idseccion = @id_seccion)
    BEGIN
        SELECT 0 AS cod_error, 'La sección especificada no existe.' AS txt_error;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.seccion WHERE idseccion <> @id_seccion AND UPPER(LTRIM(RTRIM(desc_seccion))) = UPPER(@descLimpia))
    BEGIN
        SELECT 0 AS cod_error, 'Ya existe otra sección con esa descripción.' AS txt_error;
        RETURN;
    END

    IF @idcentro IS NOT NULL AND @idcentro > 0 AND NOT EXISTS (SELECT 1 FROM dbo.centro_trabajo WHERE idcentro = @idcentro)
    BEGIN
        SELECT 0 AS cod_error, 'La planta asociada no existe en el sistema.' AS txt_error;
        RETURN;
    END

    UPDATE dbo.seccion
    SET desc_seccion = @descLimpia,
        idcentro     = CASE WHEN @idcentro IS NULL THEN idcentro ELSE NULLIF(@idcentro, 0) END,
        activo       = COALESCE(@activo, activo)
    WHERE idseccion = @id_seccion;

    EXEC dbo.ING_OPERACION @sesion, 'ACTUALIZACION', 'seccion', @id_seccion, @nombre_pc;
    SELECT 1 AS cod_error, 'La Sección ha sido modificada' AS txt_error;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[DEL_SECCION]
    @idseccion INT,
    @sesion    VARCHAR(15),
    @nombre_pc VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @cntPersonal INT = 0;

    IF NOT EXISTS (SELECT 1 FROM dbo.seccion WHERE idseccion = @idseccion)
    BEGIN
        SELECT 0 AS cod_error, 'La sección no existe en el sistema.' AS txt_error;
        RETURN;
    END

    SELECT @cntPersonal = COUNT(*) FROM dbo.personal WHERE idseccion = @idseccion;
    IF @cntPersonal > 0
    BEGIN
        SELECT 0 AS cod_error,
               CONCAT('No se puede eliminar la sección porque tiene ', @cntPersonal, ' trabajador(es) asociados. Desactívela para conservar el historial.') AS txt_error;
        RETURN;
    END

    DELETE FROM dbo.seccion WHERE idseccion = @idseccion;
    IF NOT EXISTS (SELECT 1 FROM dbo.seccion WHERE idseccion = @idseccion)
    BEGIN
        EXEC dbo.ING_OPERACION @sesion, 'ELIMINAR', 'SECCION', @idseccion, @nombre_pc;
        SELECT 1 AS cod_error, 'Registro Eliminado' AS txt_error;
    END
    ELSE
    BEGIN
        SELECT 0 AS cod_error, 'Error al eliminar el registro' AS txt_error;
    END
END
GO

CREATE OR ALTER PROCEDURE [dbo].[CRG_CMB_SECCION]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT idseccion AS CODIGO, desc_seccion AS DESCRIPCION
    FROM dbo.seccion
    WHERE ISNULL(activo, 1) = 1
    ORDER BY desc_seccion;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[CRG_SECCION]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT s.idseccion AS 'Código',
           s.desc_seccion AS 'Descripción',
           ISNULL(c.desc_centro, '(Sin asignar)') AS 'Planta',
           CASE WHEN ISNULL(s.activo, 1) = 1 THEN 'Activo' ELSE 'Inactivo' END AS 'Estado',
           (SELECT COUNT(*) FROM dbo.personal p WHERE p.idseccion = s.idseccion) AS 'Personal',
           ISNULL(s.idcentro, 0) AS 'IdCentro',
           ISNULL(s.activo, 1) AS 'Activo'
    FROM dbo.seccion s
    LEFT JOIN dbo.centro_trabajo c ON c.idcentro = s.idcentro
    ORDER BY s.desc_seccion;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[DEL_NODO]
    @id_nodo   INT,
    @nombre_pc VARCHAR(50),
    @sesion    VARCHAR(15) = 'SISTEMA'
AS
BEGIN
    SET NOCOUNT ON;

    IF @id_nodo = 1
    BEGIN
        SELECT 0 AS cod_error, 'No se puede eliminar el nodo raíz de la empresa.' AS txt_error;
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.nodo WHERE idnodo = @id_nodo)
    BEGIN
        SELECT 0 AS cod_error, 'El nodo especificado no existe.' AS txt_error;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.nodo WHERE nodo_padre = @id_nodo)
    BEGIN
        SELECT 0 AS cod_error, 'El nodo tiene subcomponentes o equipos hijos asociados. Desactívelo o reubique los hijos primero.' AS txt_error;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.orden_trabajo WHERE idnodo = @id_nodo)
       OR EXISTS (SELECT 1 FROM dbo.orden_trabajo_historico WHERE idnodo = @id_nodo)
       OR EXISTS (SELECT 1 FROM dbo.ot_nodos WHERE idnodo = @id_nodo)
       OR EXISTS (SELECT 1 FROM dbo.mant_preventiva WHERE idnodo = @id_nodo)
       OR EXISTS (SELECT 1 FROM dbo.componente WHERE id_nodo = @id_nodo)
       OR EXISTS (SELECT 1 FROM dbo.datos_tecnicos_nodo WHERE id_nodo = @id_nodo)
       OR EXISTS (SELECT 1 FROM dbo.tareas_nodo WHERE idnodo = @id_nodo)
       OR EXISTS (SELECT 1 FROM dbo.pedidos WHERE idnodo = @id_nodo)
    BEGIN
        SELECT 0 AS cod_error, 'El nodo tiene historial de órdenes, mantenciones o datos técnicos. Desactívelo (estado = Desactivado) para conservar la trazabilidad.' AS txt_error;
        RETURN;
    END

    DELETE FROM dbo.nodo WHERE idnodo = @id_nodo;
    EXEC dbo.ING_OPERACION @sesion, 'ELIMINAR', 'nodo', @id_nodo, @nombre_pc;
    SELECT 1 AS cod_error, 'Nodo eliminado correctamente.' AS txt_error;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[BUSCAR_NODO_LIKE]
    @nombre_nodo VARCHAR(50),
    @opcion      INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @opcion = 1
    BEGIN
        SELECT TOP 1 idnodo, desc_nodo
        FROM dbo.nodo
        WHERE desc_nodo LIKE @nombre_nodo OR cod_rmes LIKE @nombre_nodo OR codigo_sap LIKE @nombre_nodo;
    END
    ELSE IF @opcion = 2
    BEGIN
        SELECT TOP 1 idnodo, desc_nodo
        FROM dbo.nodo
        WHERE (desc_nodo LIKE @nombre_nodo OR cod_rmes LIKE @nombre_nodo OR codigo_sap LIKE @nombre_nodo)
          AND estado_nodo = 'True';
    END
    ELSE IF @opcion = 3
    BEGIN
        SELECT TOP 1 idnodo, desc_nodo
        FROM dbo.nodo
        WHERE (desc_nodo LIKE @nombre_nodo OR cod_rmes LIKE @nombre_nodo OR codigo_sap LIKE @nombre_nodo)
          AND estado_nodo = 'True' AND aplica_mantencion = 'True';
    END
END
GO

CREATE OR ALTER PROCEDURE [dbo].[ING_DET_RMES]
    @id_nodo        INT,
    @fecha          DATETIME,
    @hora           DATETIME,
    @duracion       DECIMAL(18,2),
    @tipo_detencion VARCHAR(6),
    @cod_falla      VARCHAR(8),
    @cod_sintoma    VARCHAR(10),
    @num_ot         INT,
    @detencion      NCHAR(2),
    @observacion    VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @cod_equipo_tmp VARCHAR(50),
            @gplan_tmp      NVARCHAR(1),
            @detencion_tmp  INT,
            @id_reg_tmp     INT;

    SELECT @cod_equipo_tmp = cod_rmes FROM dbo.nodo WHERE idnodo = @id_nodo;
    SELECT @gplan_tmp = gplan FROM dbo.tipo_falla WHERE id_tipo_falla = @tipo_detencion;

    SET @detencion_tmp = CASE WHEN UPPER(LTRIM(RTRIM(ISNULL(@detencion, '')))) = 'SI' THEN 0 ELSE 1 END;

    IF @cod_equipo_tmp IS NOT NULL
    BEGIN
        DECLARE @inicioTxLocally BIT = 0;
        IF @@TRANCOUNT = 0
        BEGIN
            BEGIN TRANSACTION;
            SET @inicioTxLocally = 1;
        END

        SELECT @id_reg_tmp = ISNULL(MAX(id_reg), 0) + 1
        FROM dbo.detencion_rmes WITH (UPDLOCK, HOLDLOCK);

        IF @tipo_detencion = 'MP'
        BEGIN
            SET @gplan_tmp = 'D';
            SET @num_ot = @id_reg_tmp;
        END

        INSERT INTO dbo.detencion_rmes (id_reg, fecha, hora, duracion, tipo_detencion, gplan, costo, cod_equipo, cod_falla, cod_componente, cod_sintoma, idot, impacto, detencion, obs_detencion)
        VALUES (@id_reg_tmp, @fecha, @hora, @duracion, @tipo_detencion, @gplan_tmp, 0, @cod_equipo_tmp, @cod_falla, NULL, @cod_sintoma, @num_ot, 1, @detencion_tmp, @observacion);

        IF @inicioTxLocally = 1
            COMMIT TRANSACTION;
    END
END
GO

CREATE OR ALTER PROCEDURE [dbo].[UPD_DET_RMES]
    @id_nodo        INT,
    @fecha          DATETIME,
    @hora           DATETIME,
    @duracion       DECIMAL(18,2),
    @tipo_detencion VARCHAR(6),
    @cod_falla      VARCHAR(8),
    @cod_sintoma    VARCHAR(10),
    @num_ot         INT,
    @detencion      NCHAR(2),
    @observacion    VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @cod_equipo_tmp VARCHAR(50),
            @gplan_tmp      NVARCHAR(1),
            @detencion_tmp  INT,
            @id_reg_tmp     INT;

    SELECT @cod_equipo_tmp = cod_rmes FROM dbo.nodo WHERE idnodo = @id_nodo;
    SELECT @gplan_tmp = gplan FROM dbo.tipo_falla WHERE id_tipo_falla = @tipo_detencion;
    SELECT @id_reg_tmp = id_reg FROM dbo.detencion_rmes WHERE idot = @num_ot;

    SET @detencion_tmp = CASE WHEN UPPER(LTRIM(RTRIM(ISNULL(@detencion, '')))) = 'SI' THEN 0 ELSE 1 END;

    IF @tipo_detencion = 'MP'
    BEGIN
        SET @gplan_tmp = 'D';
        SELECT @id_reg_tmp = id_reg
        FROM dbo.detencion_rmes
        WHERE fecha = @fecha AND hora = @hora AND duracion = @duracion AND cod_equipo = @cod_equipo_tmp;
    END

    IF @cod_equipo_tmp IS NOT NULL AND @id_reg_tmp IS NOT NULL
    BEGIN
        UPDATE dbo.detencion_rmes
        SET fecha         = @fecha,
            hora          = @hora,
            duracion      = @duracion,
            tipo_detencion = @tipo_detencion,
            gplan         = @gplan_tmp,
            cod_equipo    = @cod_equipo_tmp,
            cod_falla     = @cod_falla,
            cod_sintoma   = @cod_sintoma,
            detencion     = @detencion_tmp,
            obs_detencion = @observacion
        WHERE id_reg = @id_reg_tmp;
    END
END
GO

CREATE OR ALTER PROCEDURE [dbo].[ING_OT_ABIERTA]
    @n_ot          INT,
    @id_nodo       INT,
    @id_tipo       VARCHAR(8),
    @tipo_trabajo  VARCHAR(8),
    @id_sintoma    VARCHAR(8),
    @id_modo_falla VARCHAR(8),
    @fecha_recep   DATETIME,
    @hr_recep      DATETIME,
    @fecha_ini     DATETIME,
    @hr_ini        DATETIME,
    @detencion     NCHAR(2),
    @desc_breve    VARCHAR(300),
    @per_solicita  VARCHAR(20),
    @per_recepcion VARCHAR(20),
    @sesion        VARCHAR(15),
    @nombre_pc     VARCHAR(50),
    @desc_tecnica  VARCHAR(300),
    @mant_interna  BIT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.orden_trabajo WHERE num_ot = @n_ot)
    BEGIN
        SELECT 0 AS cod_error, 'La OT ya está creada en el sistema' AS txt_error;
        RETURN;
    END

    INSERT INTO dbo.orden_trabajo (
        num_ot, idnodo, idtipo, tipo_trabajo, id_sintoma, id_modo_falla,
        fecha_recepcion, hora_recepcion, fecha_inicio_ot, hora_inicio_ot,
        fecha_fin_ot, hora_fin_ot, fecha_entrega, hora_entrega,
        detencion, desc_breve, desc_tecnica, estado, tiempo_detencion,
        per_solicita, per_recepcion, per_cierre, mant_interna
    )
    VALUES (
        @n_ot, @id_nodo, @id_tipo, @tipo_trabajo, @id_sintoma, @id_modo_falla,
        @fecha_recep, @hr_recep, @fecha_ini, @hr_ini,
        NULL, NULL, NULL, NULL,
        @detencion, @desc_breve, @desc_tecnica, 'abierta', 0,
        @per_solicita, @per_recepcion, NULL, @mant_interna
    );

    IF EXISTS (SELECT 1 FROM dbo.orden_trabajo WHERE num_ot = @n_ot)
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.ot_nodos WHERE num_ot = @n_ot AND idnodo = @id_nodo)
            INSERT INTO dbo.ot_nodos (num_ot, idnodo, es_principal) VALUES (@n_ot, @id_nodo, 1);

        EXEC dbo.ING_OPERACION @sesion, 'INSERCION', 'orden_trabajo', @n_ot, @nombre_pc;
        SELECT 1 AS cod_error, 'OT ingresada !!!' AS txt_error;
    END
    ELSE
    BEGIN
        SELECT 0 AS cod_error, 'Error al ingresar el registro' AS txt_error;
    END
END
GO

CREATE OR ALTER PROCEDURE [dbo].[UPD_OT_ABIERTA]
    @n_ot          INT,
    @id_nodo       INT,
    @id_tipo       VARCHAR(8),
    @tipo_trabajo  VARCHAR(8),
    @id_sintoma    VARCHAR(8),
    @id_modo_falla VARCHAR(8),
    @fecha_recep   DATETIME,
    @hr_recep      DATETIME,
    @fecha_ini     DATETIME,
    @hr_ini        DATETIME,
    @detencion     NCHAR(2),
    @desc_breve    VARCHAR(300),
    @per_solicita  VARCHAR(20),
    @per_recepcion VARCHAR(20),
    @sesion        VARCHAR(15),
    @nombre_pc     VARCHAR(50),
    @desc_tecnica  VARCHAR(300),
    @mant_interna  BIT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.orden_trabajo
    SET idnodo          = @id_nodo,
        idtipo          = @id_tipo,
        tipo_trabajo    = @tipo_trabajo,
        id_sintoma      = @id_sintoma,
        id_modo_falla   = @id_modo_falla,
        fecha_recepcion = @fecha_recep,
        hora_recepcion  = @hr_recep,
        fecha_inicio_ot = @fecha_ini,
        hora_inicio_ot  = @hr_ini,
        detencion       = @detencion,
        desc_breve      = @desc_breve,
        per_solicita    = @per_solicita,
        per_recepcion   = @per_recepcion,
        desc_tecnica    = @desc_tecnica,
        mant_interna    = @mant_interna
    WHERE num_ot = @n_ot AND estado = 'abierta';

    IF @@ROWCOUNT > 0
    BEGIN
        UPDATE dbo.ot_nodos SET es_principal = CASE WHEN idnodo = @id_nodo THEN 1 ELSE 0 END WHERE num_ot = @n_ot;
        IF NOT EXISTS (SELECT 1 FROM dbo.ot_nodos WHERE num_ot = @n_ot AND idnodo = @id_nodo)
            INSERT INTO dbo.ot_nodos (num_ot, idnodo, es_principal) VALUES (@n_ot, @id_nodo, 1);

        EXEC dbo.ING_OPERACION @sesion, 'ACTUALIZACION', 'orden_trabajo', @n_ot, @nombre_pc;
        SELECT 1 AS cod_error, 'Orden de trabajo Modificada!!!' AS txt_error;
    END
    ELSE
    BEGIN
        SELECT 0 AS cod_error, 'Hubo un error al modificar la orden' AS txt_error;
    END
END
GO

CREATE OR ALTER PROCEDURE [dbo].[ING_OT_CERRADA]
    @n_ot          INT,
    @id_nodo       INT,
    @id_tipo       VARCHAR(8),
    @tipo_trab     VARCHAR(8),
    @id_sintoma    VARCHAR(8),
    @id_modo_falla VARCHAR(8),
    @fecha_recep   DATETIME,
    @hora_recep    DATETIME,
    @fecha_ini_ot  DATETIME,
    @hora_ini_ot   DATETIME,
    @fecha_fin_ot  DATETIME,
    @hora_fin_ot   DATETIME,
    @fecha_entrega DATETIME,
    @hora_entrega  DATETIME,
    @detencion     NCHAR(2),
    @desc_breve    VARCHAR(300),
    @desc_tecnica  VARCHAR(300),
    @tiempo_det    DECIMAL(18,2),
    @per_solicita  VARCHAR(20),
    @per_recepcion VARCHAR(20),
    @per_cierre    VARCHAR(20),
    @sesion        VARCHAR(15),
    @nombre_pc     VARCHAR(50),
    @estado_ot     VARCHAR(10),
    @mant_interna  BIT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.orden_trabajo WHERE num_ot = @n_ot)
    BEGIN
        SELECT 0 AS cod_error, 'La OT ya está creada en el sistema' AS txt_error;
        RETURN;
    END

    INSERT INTO dbo.orden_trabajo (
        num_ot, idnodo, idtipo, tipo_trabajo, id_sintoma, id_modo_falla,
        fecha_recepcion, hora_recepcion, fecha_inicio_ot, hora_inicio_ot,
        fecha_fin_ot, hora_fin_ot, fecha_entrega, hora_entrega,
        detencion, desc_breve, desc_tecnica, estado, tiempo_detencion,
        per_solicita, per_recepcion, per_cierre, mant_interna
    )
    VALUES (
        @n_ot, @id_nodo, @id_tipo, @tipo_trab, @id_sintoma, @id_modo_falla,
        @fecha_recep, @hora_recep, @fecha_ini_ot, @hora_ini_ot,
        @fecha_fin_ot, @hora_fin_ot, @fecha_entrega, @hora_entrega,
        @detencion, @desc_breve, @desc_tecnica, @estado_ot, @tiempo_det,
        @per_solicita, @per_recepcion, @per_cierre, @mant_interna
    );

    IF EXISTS (SELECT 1 FROM dbo.orden_trabajo WHERE num_ot = @n_ot)
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.ot_nodos WHERE num_ot = @n_ot AND idnodo = @id_nodo)
            INSERT INTO dbo.ot_nodos (num_ot, idnodo, es_principal) VALUES (@n_ot, @id_nodo, 1);

        EXEC dbo.ING_DET_RMES @id_nodo, @fecha_ini_ot, @hora_ini_ot, @tiempo_det, @tipo_trab, @id_modo_falla, @id_sintoma, @n_ot, @detencion, @desc_breve;
        EXEC dbo.ING_OPERACION @sesion, 'INSERCION', 'orden_trabajo', @n_ot, @nombre_pc;
        SELECT 1 AS cod_error, 'OT ingresada !!!' AS txt_error;
    END
    ELSE
    BEGIN
        SELECT 0 AS cod_error, 'Error al ingresar el registro' AS txt_error;
    END
END
GO

CREATE OR ALTER PROCEDURE [dbo].[UPD_OT_CERRADA]
    @n_ot          INT,
    @id_nodo       INT,
    @id_tipo       VARCHAR(8),
    @tipo_trabajo  VARCHAR(8),
    @id_sintoma    VARCHAR(8),
    @id_modo_falla VARCHAR(8),
    @fecha_recep   DATETIME,
    @hora_recep    DATETIME,
    @fecha_ini_ot  DATETIME,
    @hora_ini_ot   DATETIME,
    @fecha_fin_ot  DATETIME,
    @hora_fin_ot   DATETIME,
    @fecha_entrega DATETIME,
    @hora_entrega  DATETIME,
    @detencion     NCHAR(2),
    @desc_breve    VARCHAR(300),
    @desc_tecnica  VARCHAR(300),
    @tiempo_det    DECIMAL(18,2),
    @per_solicita  VARCHAR(20),
    @per_recepcion VARCHAR(20),
    @per_cierre    VARCHAR(20),
    @sesion        VARCHAR(15),
    @nombre_pc     VARCHAR(50),
    @estado_ot     VARCHAR(10),
    @mant_interna  BIT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.orden_trabajo
    SET idnodo           = @id_nodo,
        idtipo           = @id_tipo,
        tipo_trabajo     = @tipo_trabajo,
        id_sintoma       = @id_sintoma,
        id_modo_falla    = @id_modo_falla,
        fecha_recepcion  = @fecha_recep,
        hora_recepcion   = @hora_recep,
        fecha_inicio_ot  = @fecha_ini_ot,
        hora_inicio_ot   = @hora_ini_ot,
        fecha_fin_ot     = @fecha_fin_ot,
        hora_fin_ot      = @hora_fin_ot,
        fecha_entrega    = @fecha_entrega,
        hora_entrega     = @hora_entrega,
        detencion        = @detencion,
        desc_breve       = @desc_breve,
        desc_tecnica     = @desc_tecnica,
        estado           = @estado_ot,
        tiempo_detencion = @tiempo_det,
        per_solicita     = @per_solicita,
        per_recepcion    = @per_recepcion,
        per_cierre       = @per_cierre,
        mant_interna     = @mant_interna
    WHERE num_ot = @n_ot;

    IF @@ROWCOUNT > 0
    BEGIN
        UPDATE dbo.ot_nodos SET es_principal = CASE WHEN idnodo = @id_nodo THEN 1 ELSE 0 END WHERE num_ot = @n_ot;
        IF NOT EXISTS (SELECT 1 FROM dbo.ot_nodos WHERE num_ot = @n_ot AND idnodo = @id_nodo)
            INSERT INTO dbo.ot_nodos (num_ot, idnodo, es_principal) VALUES (@n_ot, @id_nodo, 1);

        IF EXISTS (SELECT 1 FROM dbo.detencion_rmes WHERE idot = @n_ot)
            EXEC dbo.UPD_DET_RMES @id_nodo, @fecha_ini_ot, @hora_ini_ot, @tiempo_det, @tipo_trabajo, @id_modo_falla, @id_sintoma, @n_ot, @detencion, @desc_breve;
        ELSE
            EXEC dbo.ING_DET_RMES @id_nodo, @fecha_ini_ot, @hora_ini_ot, @tiempo_det, @tipo_trabajo, @id_modo_falla, @id_sintoma, @n_ot, @detencion, @desc_breve;

        EXEC dbo.ING_OPERACION @sesion, 'ACTUALIZACION', 'orden_trabajo', @n_ot, @nombre_pc;
        SELECT 1 AS cod_error, 'Orden de trabajo Modificada !!!' AS txt_error;
    END
    ELSE
    BEGIN
        SELECT 0 AS cod_error, 'Hubo un error al modificar la orden de trabajo' AS txt_error;
    END
END
GO

CREATE OR ALTER PROCEDURE [dbo].[SEL_USUARIO_AUTH]
    @user VARCHAR(15)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 1 rut, idperfil, usuario, clave, estado
    FROM dbo.usuario
    WHERE UPPER(LTRIM(RTRIM(usuario))) = UPPER(LTRIM(RTRIM(@user)));
END
GO

CREATE OR ALTER PROCEDURE [dbo].[UPD_USUARIO_CLAVE_HASH]
    @user       VARCHAR(15),
    @clave_hash NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.usuario
    SET clave = @clave_hash
    WHERE UPPER(LTRIM(RTRIM(usuario))) = UPPER(LTRIM(RTRIM(@user)))
      AND (clave IS NULL OR clave NOT LIKE N'PBKDF2$%');
END
GO

CREATE OR ALTER PROCEDURE [dbo].[CRG_USUARIOS]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.rut AS RUT,
           u.usuario AS NOMBRE,
           CAST(N'••••••••' AS NVARCHAR(16)) AS CLAVE,
           p.desc_perfil AS PERFIL,
           u.estado AS ESTADO
    FROM dbo.usuario u
    INNER JOIN dbo.perfiles_usuario p ON u.idperfil = p.idperfil
    ORDER BY u.usuario;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[UPD_USUARIO]
    @rut       VARCHAR(20),
    @user      VARCHAR(15),
    @clave     NVARCHAR(255),
    @perfil    INT,
    @estado    CHAR(1),
    @sesion    VARCHAR(15),
    @nombre_pc VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @conservarClave BIT = CASE WHEN @clave IS NULL OR LTRIM(RTRIM(@clave)) = N'' OR @clave = N'••••••••' THEN 1 ELSE 0 END;

    UPDATE dbo.usuario
    SET usuario  = @user,
        clave    = CASE WHEN @conservarClave = 1 THEN clave ELSE @clave END,
        idperfil = @perfil,
        estado   = @estado
    WHERE rut = @rut;

    IF @@ROWCOUNT > 0
    BEGIN
        EXEC dbo.ING_OPERACION @sesion, 'ACTUALIZACION', 'usuario', @rut, @nombre_pc;
        SELECT 1 AS cod_error, 'Usuario Modificado' AS txt_error;
    END
    ELSE
    BEGIN
        SELECT 0 AS cod_error, 'Error al modificar usuario' AS txt_error;
    END
END
GO

CREATE OR ALTER PROCEDURE [dbo].[ING_TURNO_PERSONAL]
    @rut             INT,
    @fecha_desde     DATETIME,
    @fecha_hasta     DATETIME,
    @turno           VARCHAR(20),
    @sesion          VARCHAR(20),
    @nombre_pc       VARCHAR(50),
    @nombre_personal VARCHAR(100) = ''
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @nom VARCHAR(100) = LTRIM(RTRIM(ISNULL(@nombre_personal, '')));
    DECLARE @rutStr VARCHAR(20) = NULLIF(LTRIM(RTRIM(CAST(NULLIF(@rut, 0) AS VARCHAR(20)))), '');

    IF @nom = '' AND @rutStr IS NOT NULL
    BEGIN
        SELECT TOP 1 @nom = LTRIM(RTRIM(CONCAT(nombres, ' ', ap_paterno, ' ', ap_materno)))
        FROM dbo.personal
        WHERE LTRIM(RTRIM(rut)) = @rutStr;
    END

    INSERT INTO dbo.calendario_asignaciones_turno (rut, nombre_personal, fecha_desde, fecha_hasta, turno, usuario_registro, activo)
    VALUES (@rutStr, CASE WHEN @nom = '' THEN ISNULL(@rutStr, '(Sin nombre)') ELSE @nom END, CAST(@fecha_desde AS DATE), CAST(@fecha_hasta AS DATE), @turno, @sesion, 1);

    EXEC dbo.ING_OPERACION @sesion, 'INSERCION', 'calendario_turnos', @rutStr, @nombre_pc;
    SELECT 1 AS cod_error, 'Turno registrado correctamente.' AS txt_error;
END
GO
