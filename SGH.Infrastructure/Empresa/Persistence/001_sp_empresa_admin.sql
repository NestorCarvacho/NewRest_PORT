/*
  SGH 2.1.2 — Administración de dbo.Empresas (CRUD Mid).
  Ejecutar en HOTELDB antes de usar /Empresas/Datos.
*/

CREATE OR ALTER PROCEDURE dbo.he_sp_empresa_admin_listar
    @MineraId int,
    @Rut varchar(25) = NULL,
    @Nombre nvarchar(100) = NULL,
    @TipoEmpresa varchar(10) = NULL,
    @Email varchar(100) = NULL,
    @Telefono varchar(50) = NULL,
    @SoloActivos bit = 1
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        e.Id,
        e.Rut,
        e.Nombre,
        e.TipoEmpresaTabla,
        e.TipoEmpresa,
        tipo.Descripcion AS TipoNombre,
        e.UnidadNegocioId,
        un.Nombre AS UnidadNegocioNombre,
        e.EmpresaMandanteId,
        e.Email,
        e.Telefono,
        e.Contrato,
        e.IsActive,
        e.MineraId
    FROM dbo.Empresas AS e WITH (NOLOCK)
    LEFT JOIN dbo.Listas AS tipo WITH (NOLOCK)
        ON tipo.IdTabla = e.TipoEmpresaTabla
       AND tipo.Valor1 = e.TipoEmpresa
       AND tipo.Tipo = N'Detalle'
       AND (tipo.MineraId IS NULL OR tipo.MineraId = e.MineraId)
    LEFT JOIN dbo.UnidadesNegocio AS un WITH (NOLOCK) ON un.Id = e.UnidadNegocioId
    WHERE e.MineraId = @MineraId
      AND (@SoloActivos = 0 OR e.IsActive = 1)
      AND (@Rut IS NULL OR LTRIM(RTRIM(@Rut)) = '' OR e.Rut LIKE '%' + LTRIM(RTRIM(@Rut)) + '%')
      AND (@Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = '' OR e.Nombre LIKE '%' + LTRIM(RTRIM(@Nombre)) + '%')
      AND (@TipoEmpresa IS NULL OR LTRIM(RTRIM(@TipoEmpresa)) = '' OR e.TipoEmpresa = LTRIM(RTRIM(@TipoEmpresa)))
      AND (@Email IS NULL OR LTRIM(RTRIM(@Email)) = '' OR e.Email LIKE '%' + LTRIM(RTRIM(@Email)) + '%')
      AND (@Telefono IS NULL OR LTRIM(RTRIM(@Telefono)) = '' OR e.Telefono LIKE '%' + LTRIM(RTRIM(@Telefono)) + '%')
    ORDER BY e.Nombre, e.Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_empresa_admin_obtener
    @Id int,
    @MineraId int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        e.Id,
        e.Rut,
        e.Nombre,
        e.TipoEmpresaTabla,
        e.TipoEmpresa,
        tipo.Descripcion AS TipoNombre,
        e.UnidadNegocioId,
        un.Nombre AS UnidadNegocioNombre,
        e.EmpresaMandanteId,
        e.Email,
        e.Telefono,
        e.Contrato,
        e.IsActive,
        e.MineraId
    FROM dbo.Empresas AS e WITH (NOLOCK)
    LEFT JOIN dbo.Listas AS tipo WITH (NOLOCK)
        ON tipo.IdTabla = e.TipoEmpresaTabla
       AND tipo.Valor1 = e.TipoEmpresa
       AND tipo.Tipo = N'Detalle'
       AND (tipo.MineraId IS NULL OR tipo.MineraId = e.MineraId)
    LEFT JOIN dbo.UnidadesNegocio AS un WITH (NOLOCK) ON un.Id = e.UnidadNegocioId
    WHERE e.Id = @Id
      AND e.MineraId = @MineraId;
END
GO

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
            IsActive = @IsActive,
            FechaEdicion = SYSUTCDATETIME(),
            UsuarioEdicionId = @UsuarioId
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
    SET IsActive = 0,
        FechaEdicion = SYSUTCDATETIME(),
        UsuarioEdicionId = @UsuarioId
    WHERE Id = @Id
      AND MineraId = @MineraId;
END
GO