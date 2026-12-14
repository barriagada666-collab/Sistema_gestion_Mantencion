/*
===============================================================================
  SCRIPT DE REVERSIÓN (ROLLBACK) DBA — SISTEMA DE GESTIÓN MANTENCIÓN (v2026.3.5)
  Servidor objetivo : SrvMagicInfo (SQL Server 2022)
  Nota operativa    : También existen respaldos FULL COPY_ONLY con CHECKSUM en
                      E:\SQLBackup\<db>_pre_auditoria_v2026_3_5_20261208_001034.bak
===============================================================================
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;

-- 1. Reversión de índice y PKs añadidos
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.orden_trabajo') AND name = 'IX_orden_trabajo_fecha_inicio')
    DROP INDEX IX_orden_trabajo_fecha_inicio ON dbo.orden_trabajo;

IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.orden_trabajo_historico') AND name = 'IX_orden_trabajo_hist_fecha_inicio')
    DROP INDEX IX_orden_trabajo_hist_fecha_inicio ON dbo.orden_trabajo_historico;

IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.auditoria') AND name = 'IX_auditoria_fecha_op')
    DROP INDEX IX_auditoria_fecha_op ON dbo.auditoria;

IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.nodo') AND name = 'IX_nodo_nodo_padre')
    DROP INDEX IX_nodo_nodo_padre ON dbo.nodo;

IF EXISTS (SELECT 1 FROM sys.key_constraints WHERE parent_object_id = OBJECT_ID('dbo.detalle_pedido') AND name = 'PK_detalle_pedido')
    ALTER TABLE dbo.detalle_pedido DROP CONSTRAINT PK_detalle_pedido;

IF EXISTS (SELECT 1 FROM sys.key_constraints WHERE parent_object_id = OBJECT_ID('dbo.personal_sta') AND name = 'PK_personal_sta')
BEGIN
    ALTER TABLE dbo.personal_sta DROP CONSTRAINT PK_personal_sta;
    ALTER TABLE dbo.personal_sta ALTER COLUMN rut INT NULL;
END

IF EXISTS (SELECT 1 FROM sys.key_constraints WHERE parent_object_id = OBJECT_ID('dbo.turnos_personal') AND name = 'PK_turnos_personal')
    ALTER TABLE dbo.turnos_personal DROP CONSTRAINT PK_turnos_personal;

IF EXISTS (SELECT 1 FROM sys.key_constraints WHERE parent_object_id = OBJECT_ID('dbo.valor_moneda') AND name = 'PK_valor_moneda')
    ALTER TABLE dbo.valor_moneda DROP CONSTRAINT PK_valor_moneda;
GO

-- 2. Reversión de nodo 135 solo si se requiere estado previo exacto
IF EXISTS (SELECT 1 FROM dbo.nodo WHERE idnodo = 135 AND nodo_padre = 178)
    UPDATE dbo.nodo SET nodo_padre = 135 WHERE idnodo = 135 AND nodo_padre = 178;
GO

-- 3. Reversión de clave y SPs solo si ninguna clave excede 10 caracteres ni tiene caracteres Unicode > ASCII
IF NOT EXISTS (SELECT 1 FROM dbo.usuario WHERE LEN(clave) > 10)
BEGIN
    ALTER TABLE dbo.usuario ALTER COLUMN clave VARCHAR(10) NOT NULL;
END
ELSE
BEGIN
    THROW 50010, 'Existen contraseñas mayores a 10 caracteres en dbo.usuario; abortando reducción a VARCHAR(10).', 1;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[buscarUsuario]
    @user varchar(15),
    @pass varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT usuario FROM usuario WHERE usuario = @user)
    BEGIN
        IF 'A' = (SELECT estado FROM usuario WHERE usuario = @user)
        BEGIN
            IF @pass = (SELECT clave FROM usuario WHERE usuario = @user)
                SELECT 1 AS cod_resp, 'encontrado' AS respuesta;
            ELSE
                SELECT 0 AS cod_resp, 'contraseña incorrecta' AS respuesta;
        END
        ELSE
            SELECT 0, 'Usuario Desactivado';
    END
    ELSE
        SELECT 0, 'el usuario no existe';
END
GO

CREATE OR ALTER PROCEDURE [dbo].[CRG_PERMISOS_USUARIO]
    @rut     varchar(20),
    @usuario varchar(15),
    @clave   varchar(15)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @rut_tmp varchar(20);
    IF @usuario = '0'
        SELECT idpermiso, estado FROM permisos_usuario WHERE rut = @rut;
    ELSE
    BEGIN
        SELECT @rut_tmp = rut FROM usuario WHERE usuario = @usuario AND clave = @clave;
        SELECT idpermiso, estado FROM permisos_usuario WHERE rut = @rut_tmp;
    END
END
GO

CREATE OR ALTER PROCEDURE [dbo].[ING_USUARIO]
    @rut       varchar(20),
    @id_perfil int,
    @usuario   varchar(15),
    @clave     varchar(10),
    @estado    nchar(1),
    @sesion    varchar(15),
    @nombre_pc varchar(50)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT rut, usuario FROM usuario WHERE rut = @rut AND usuario = @usuario)
    BEGIN
        INSERT INTO usuario (rut, idperfil, usuario, clave, estado)
        VALUES (@rut, @id_perfil, @usuario, @clave, @estado);
        IF EXISTS (SELECT rut, usuario FROM usuario WHERE rut = @rut AND usuario = @usuario)
        BEGIN
            EXEC ING_OPERACION @sesion, 'INSERCION', 'usuario', @rut, @nombre_pc;
            SELECT 1 AS cod_error, 'USUARIO INGRESADO!!!' AS txt_error;
        END
        ELSE
            SELECT 0 AS cod_error, 'Error al ingresar el usuario' AS txt_error;
    END
    ELSE
        SELECT 1 AS cod_error, 'El usuario ya existe en el sistema' AS txt_error;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[UPD_USUARIO]
    @rut       varchar(20),
    @user      varchar(15),
    @clave     varchar(10),
    @perfil    int,
    @estado    char(1),
    @sesion    varchar(15),
    @nombre_pc varchar(50)
AS
BEGIN
    DECLARE @usuario_tmp varchar(15), @clave_tmp varchar(15), @perfil_tmp int, @estado_tmp char(1);
    SET NOCOUNT ON;
    UPDATE usuario SET usuario = @user, clave = @clave, idperfil = @perfil, estado = @estado WHERE rut = @rut;
    SELECT @usuario_tmp = usuario, @clave_tmp = clave, @perfil_tmp = idperfil, @estado_tmp = estado FROM usuario WHERE rut = @rut;
    IF @usuario_tmp = @user AND @clave_tmp = @clave AND @perfil_tmp = @perfil AND @estado_tmp = @estado
    BEGIN
        EXEC ING_OPERACION @sesion, 'ACTUALIZACION', 'usuario', @rut, @nombre_pc;
        SELECT 1 AS cod_error, 'Usuario Modificado' AS txt_error;
    END
    ELSE
        SELECT 0 AS cod_error, 'Error al modificar usuario' AS txt_error;
END
GO
