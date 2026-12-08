/*
===============================================================================
  MIGRACIÓN DBA INTEGRAL — SISTEMA DE GESTIÓN MANTENCIÓN (v2026.3.5)
  Servidor objetivo : SrvMagicInfo (SQL Server 2022)
  Bases aplicables  : [mantencion_debug] (primero) y [mantencion] (después)
  Prerrequisito     : Contar con respaldo FULL COPY_ONLY verificado con CHECKSUM.
  Seguridad/Uso     : Script 100% idempotente. Preserva compatibilidad con clientes
                      v2026.3.4 / v2026.3.5 vigentes antes de migrar hashes.
===============================================================================
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;

-- ---------------------------------------------------------------------------
-- 1. Ampliación de dbo.usuario.clave a NVARCHAR(255) y SPs de autenticación
-- ---------------------------------------------------------------------------
IF EXISTS (
    SELECT 1
    FROM sys.columns c
    INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
    WHERE c.object_id = OBJECT_ID('dbo.usuario')
      AND c.name = 'clave'
      AND (t.name <> 'nvarchar' OR c.max_length <> 510)
)
BEGIN
    ALTER TABLE dbo.usuario ALTER COLUMN clave NVARCHAR(255) NOT NULL;
    PRINT 'OK: dbo.usuario.clave ampliada a NVARCHAR(255) NOT NULL.';
END
ELSE
BEGIN
    PRINT 'SKIP: dbo.usuario.clave ya tiene tipo NVARCHAR(255) NOT NULL.';
END
GO

CREATE OR ALTER PROCEDURE [dbo].[buscarUsuario]
    @user varchar(15),
    @pass nvarchar(255)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.usuario WHERE usuario = @user)
    BEGIN
        IF 'A' = (SELECT TOP 1 estado FROM dbo.usuario WHERE usuario = @user)
        BEGIN
            IF @pass = (SELECT TOP 1 clave FROM dbo.usuario WHERE usuario = @user)
                SELECT 1 AS cod_resp, 'encontrado' AS respuesta;
            ELSE
                SELECT 0 AS cod_resp, 'contraseña incorrecta' AS respuesta;
        END
        ELSE
        BEGIN
            SELECT 0 AS cod_resp, 'Usuario Desactivado' AS respuesta;
        END
    END
    ELSE
    BEGIN
        SELECT 0 AS cod_resp, 'el usuario no existe' AS respuesta;
    END
END
GO

CREATE OR ALTER PROCEDURE [dbo].[CRG_PERMISOS_USUARIO]
    @rut     varchar(20),
    @usuario varchar(15),
    @clave   nvarchar(255)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @rut_tmp varchar(20);

    IF @usuario = '0'
    BEGIN
        SELECT idpermiso, estado
        FROM dbo.permisos_usuario
        WHERE rut = @rut;
    END
    ELSE
    BEGIN
        SELECT TOP 1 @rut_tmp = rut
        FROM dbo.usuario
        WHERE usuario = @usuario AND clave = @clave;

        SELECT idpermiso, estado
        FROM dbo.permisos_usuario
        WHERE rut = @rut_tmp;
    END
END
GO

CREATE OR ALTER PROCEDURE [dbo].[ING_USUARIO]
    @rut       varchar(20),
    @id_perfil int,
    @usuario   varchar(15),
    @clave     nvarchar(255),
    @estado    nchar(1),
    @sesion    varchar(15),
    @nombre_pc varchar(50)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.usuario WHERE rut = @rut AND usuario = @usuario)
    BEGIN
        INSERT INTO dbo.usuario (rut, idperfil, usuario, clave, estado)
        VALUES (@rut, @id_perfil, @usuario, @clave, @estado);

        IF EXISTS (SELECT 1 FROM dbo.usuario WHERE rut = @rut AND usuario = @usuario)
        BEGIN
            EXEC dbo.ING_OPERACION @sesion, 'INSERCION', 'usuario', @rut, @nombre_pc;
            SELECT 1 AS cod_error, 'USUARIO INGRESADO!!!' AS txt_error;
        END
        ELSE
        BEGIN
            SELECT 0 AS cod_error, 'Error al ingresar el usuario' AS txt_error;
        END
    END
    ELSE
    BEGIN
        SELECT 1 AS cod_error, 'El usuario ya existe en el sistema' AS txt_error;
    END
END
GO

CREATE OR ALTER PROCEDURE [dbo].[UPD_USUARIO]
    @rut       varchar(20),
    @user      varchar(15),
    @clave     nvarchar(255),
    @perfil    int,
    @estado    char(1),
    @sesion    varchar(15),
    @nombre_pc varchar(50)
AS
BEGIN
    DECLARE @usuario_tmp varchar(15),
            @clave_tmp   nvarchar(255),
            @perfil_tmp  int,
            @estado_tmp  char(1);
    SET NOCOUNT ON;

    UPDATE dbo.usuario
    SET usuario = @user, clave = @clave, idperfil = @perfil, estado = @estado
    WHERE rut = @rut;

    SELECT @usuario_tmp = usuario, @clave_tmp = clave, @perfil_tmp = idperfil, @estado_tmp = estado
    FROM dbo.usuario
    WHERE rut = @rut;

    IF @usuario_tmp = @user AND @clave_tmp = @clave AND @perfil_tmp = @perfil AND @estado_tmp = @estado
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

-- ---------------------------------------------------------------------------
-- 2. Índices no agrupados de cobertura por fecha (OT, Histórica y Auditoría)
-- ---------------------------------------------------------------------------
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.orden_trabajo') AND name = 'IX_orden_trabajo_fecha_inicio'
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_orden_trabajo_fecha_inicio
    ON dbo.orden_trabajo (fecha_inicio_ot, idnodo)
    INCLUDE (estado, detencion, tipo_trabajo, idtipo, tiempo_detencion);
    PRINT 'OK: Creado IX_orden_trabajo_fecha_inicio.';
END
ELSE
    PRINT 'SKIP: IX_orden_trabajo_fecha_inicio ya existe.';

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.orden_trabajo_historico') AND name = 'IX_orden_trabajo_hist_fecha_inicio'
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_orden_trabajo_hist_fecha_inicio
    ON dbo.orden_trabajo_historico (fecha_inicio_ot, idnodo)
    INCLUDE (estado, detencion, tipo_trabajo, idtipo, tiempo_detencion);
    PRINT 'OK: Creado IX_orden_trabajo_hist_fecha_inicio.';
END
ELSE
    PRINT 'SKIP: IX_orden_trabajo_hist_fecha_inicio ya existe.';

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.auditoria') AND name = 'IX_auditoria_fecha_op'
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_auditoria_fecha_op
    ON dbo.auditoria (fecha_op, hora_op)
    INCLUDE (sesion, operacion, tabla, reg_afectado, nombre_pc);
    PRINT 'OK: Creado IX_auditoria_fecha_op.';
END
ELSE
    PRINT 'SKIP: IX_auditoria_fecha_op ya existe.';

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.nodo') AND name = 'IX_nodo_nodo_padre'
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_nodo_nodo_padre
    ON dbo.nodo (nodo_padre)
    INCLUDE (desc_nodo, nivel, estado_nodo, aplica_mantencion, grupo);
    PRINT 'OK: Creado IX_nodo_nodo_padre.';
END
ELSE
    PRINT 'SKIP: IX_nodo_nodo_padre ya existe.';
GO

-- ---------------------------------------------------------------------------
-- 3. Definición segura de PRIMARY KEY en las 4 tablas faltantes
-- ---------------------------------------------------------------------------
-- 3.1 dbo.detalle_pedido
IF NOT EXISTS (
    SELECT 1 FROM sys.key_constraints
    WHERE parent_object_id = OBJECT_ID('dbo.detalle_pedido') AND type = 'PK'
)
BEGIN
    IF EXISTS (SELECT 1 FROM dbo.detalle_pedido GROUP BY idpedido, posicion, iditem HAVING COUNT(*) > 1)
        THROW 50001, 'Existen claves duplicadas en dbo.detalle_pedido; abortando PK.', 1;

    ALTER TABLE dbo.detalle_pedido
    ADD CONSTRAINT PK_detalle_pedido PRIMARY KEY CLUSTERED (idpedido, posicion, iditem);
    PRINT 'OK: Creada PK_detalle_pedido.';
END
ELSE
    PRINT 'SKIP: dbo.detalle_pedido ya tiene PK.';

-- 3.2 dbo.personal_sta (requiere GO tras ALTER COLUMN para recompilar metadatos NULL)
IF EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.personal_sta') AND name = 'rut' AND is_nullable = 1
)
BEGIN
    IF EXISTS (SELECT 1 FROM dbo.personal_sta WHERE rut IS NULL)
        THROW 50002, 'Existen filas con rut NULL en dbo.personal_sta; abortando PK.', 1;

    ALTER TABLE dbo.personal_sta ALTER COLUMN rut INT NOT NULL;
    PRINT 'OK: dbo.personal_sta.rut convertida a NOT NULL.';
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.key_constraints
    WHERE parent_object_id = OBJECT_ID('dbo.personal_sta') AND type = 'PK'
)
BEGIN
    IF EXISTS (SELECT 1 FROM dbo.personal_sta GROUP BY rut HAVING COUNT(*) > 1)
        THROW 50003, 'Existen RUT duplicados en dbo.personal_sta; abortando PK.', 1;

    ALTER TABLE dbo.personal_sta
    ADD CONSTRAINT PK_personal_sta PRIMARY KEY CLUSTERED (rut);
    PRINT 'OK: Creada PK_personal_sta.';
END
ELSE
    PRINT 'SKIP: dbo.personal_sta ya tiene PK.';
GO

-- 3.3 dbo.turnos_personal
IF NOT EXISTS (
    SELECT 1 FROM sys.key_constraints
    WHERE parent_object_id = OBJECT_ID('dbo.turnos_personal') AND type = 'PK'
)
BEGIN
    IF EXISTS (SELECT 1 FROM dbo.turnos_personal GROUP BY id_programa, fecha_inicio_turno, id_sistema_turno HAVING COUNT(*) > 1)
        THROW 50004, 'Existen claves duplicadas en dbo.turnos_personal; abortando PK.', 1;

    ALTER TABLE dbo.turnos_personal
    ADD CONSTRAINT PK_turnos_personal PRIMARY KEY CLUSTERED (id_programa, fecha_inicio_turno, id_sistema_turno);
    PRINT 'OK: Creada PK_turnos_personal.';
END
ELSE
    PRINT 'SKIP: dbo.turnos_personal ya tiene PK.';

-- 3.4 dbo.valor_moneda
IF NOT EXISTS (
    SELECT 1 FROM sys.key_constraints
    WHERE parent_object_id = OBJECT_ID('dbo.valor_moneda') AND type = 'PK'
)
BEGIN
    IF EXISTS (SELECT 1 FROM dbo.valor_moneda GROUP BY idmoneda, fecha_ingreso HAVING COUNT(*) > 1)
        THROW 50005, 'Existen claves duplicadas en dbo.valor_moneda; abortando PK.', 1;

    ALTER TABLE dbo.valor_moneda
    ADD CONSTRAINT PK_valor_moneda PRIMARY KEY CLUSTERED (idmoneda, fecha_ingreso);
    PRINT 'OK: Creada PK_valor_moneda.';
END
ELSE
    PRINT 'SKIP: dbo.valor_moneda ya tiene PK.';
GO

-- ---------------------------------------------------------------------------
-- 4. Reconciliación jerárquica de dbo.nodo (idnodo = 135 BOMBA DE CAL)
--    Nota: idnodo = 0 se mantiene con nodo_padre = 0 por ser el padre sintético
--    exigido por FK_nodo_nodo para la raíz idnodo = 1 (CAMBIASO HNOS SA).
-- ---------------------------------------------------------------------------
IF EXISTS (SELECT 1 FROM dbo.nodo WHERE idnodo = 135 AND nodo_padre = 135)
   AND EXISTS (SELECT 1 FROM dbo.nodo WHERE idnodo = 178)
BEGIN
    UPDATE dbo.nodo
    SET nodo_padre = 178
    WHERE idnodo = 135 AND nodo_padre = 135;
    PRINT 'OK: Reconciliado idnodo = 135 (BOMBA DE CAL) bajo nodo_padre = 178 (S.WATER).';
END
ELSE
BEGIN
    PRINT 'SKIP: idnodo = 135 ya estaba reconciliado.';
END
GO

UPDATE STATISTICS dbo.orden_trabajo WITH FULLSCAN;
UPDATE STATISTICS dbo.orden_trabajo_historico WITH FULLSCAN;
UPDATE STATISTICS dbo.auditoria WITH FULLSCAN;
UPDATE STATISTICS dbo.nodo WITH FULLSCAN;
PRINT 'OK: Estadísticas actualizadas.';
GO
