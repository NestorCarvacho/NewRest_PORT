/*
  Parche HOTELDB — dbo.Empresas sin FechaEdicion / UsuarioEdicionId.
  Ejecutar si guardar/eliminar fallan con Msg 207 en esas columnas.
  Reemplaza solo he_sp_empresa_admin_guardar y he_sp_empresa_admin_eliminar.
*/

CREATE OR ALTER PROCEDURE dbo.he_sp_empresa_admin_guardar
    @Id int = NULL OUTPUT,
    @Rut varchar(25),
    @Nombre nvarchar(100),
    @TipoEmpresaTabla int,
    @TipoEmpresa varchar(10),
    @UnidadNegocioId int = NULL,
    @EmpresaMandanteId int,
    @MineraId int,
    @Email varchar(100) = NULL,
    @Telefono varchar(50) = NULL,
    @Contrato varchar(50) = NULL,
    @IsActive bit,
    @UsuarioId int,
    @Ret int = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Ret = 0;

    IF @MineraId IS NULL OR @MineraId <= 0
    BEGIN
        SET @Ret = 1;
        RETURN;
    END

    IF @UnidadNegocioId IS NOT NULL AND @UnidadNegocioId > 0
       AND NOT EXISTS (
           SELECT 1 FROM dbo.UnidadesNegocio WITH (NOLOCK)
           WHERE Id = @UnidadNegocioId AND MineraId = @MineraId)
    BEGIN
        SET @Ret = 2;
        RETURN;
    END

    IF @Id IS NULL OR @Id <= 0
    BEGIN
        SELECT @Id = ISNULL(MAX(Id), 0) + 1 FROM dbo.Empresas WITH (UPDLOCK, HOLDLOCK);
        INSERT INTO dbo.Empresas (
            Id, Rut, Nombre, TipoEmpresaTabla, TipoEmpresa, UnidadNegocioId,
            EmpresaMandanteId, MineraId, Email, Telefono, Contrato, IsActive,
            FechaCreacion, UsuarioCreacionId
        )
        VALUES (
            @Id, @Rut, @Nombre, @TipoEmpresaTabla, @TipoEmpresa, @UnidadNegocioId,
            @EmpresaMandanteId, @MineraId, @Email, @Telefono, @Contrato, @IsActive,
            SYSUTCDATETIME(), @UsuarioId
        );
    END
    ELSE
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.Empresas WITH (NOLOCK) WHERE Id = @Id AND MineraId = @MineraId)
        BEGIN
            SET @Ret = 3;
            RETURN;
        END

        UPDATE dbo.Empresas
        SET Rut = @Rut,
            Nombre = @Nombre,
            TipoEmpresaTabla = @TipoEmpresaTabla,
            TipoEmpresa = @TipoEmpresa,
            UnidadNegocioId = @UnidadNegocioId,
            Email = @Email,
            Telefono = @Telefono,
            Contrato = @Contrato,
            IsActive = @IsActive
        WHERE Id = @Id
          AND MineraId = @MineraId;
    END

    SELECT @Id AS Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_empresa_admin_eliminar
    @Id int,
    @MineraId int,
    @UsuarioId int,
    @Ret int = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Ret = 0;

    IF NOT EXISTS (SELECT 1 FROM dbo.Empresas WITH (NOLOCK) WHERE Id = @Id AND MineraId = @MineraId)
    BEGIN
        SET @Ret = 1;
        RETURN;
    END

    UPDATE dbo.Empresas
    SET IsActive = 0
    WHERE Id = @Id
      AND MineraId = @MineraId;
END
GO