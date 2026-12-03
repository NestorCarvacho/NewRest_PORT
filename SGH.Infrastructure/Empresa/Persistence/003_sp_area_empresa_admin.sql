/*
  SGH 2.1.3 — Administración de dbo.AreasEmpresa (CRUD Mid).
  Ejecutar en HOTELDB antes de usar /Configuracion/AreasEmpresa.
  El legado persistía con EF; estos SP reemplazan CUD para NewRest.
*/

CREATE OR ALTER PROCEDURE dbo.he_sp_area_empresa_admin_listar
    @MineraId int,
    @EmpresaMandanteId int,
    @EmpresaId int = NULL,
    @Nombre nvarchar(100) = NULL,
    @SoloActivos bit = 1
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.Id,
        a.Nombre,
        a.EmpresaId,
        e.Nombre AS EmpresaNombre,
        a.TurnoId,
        t.Nombre AS TurnoNombre,
        a.IsActive,
        CAST(CASE WHEN rel.EmpresaMandanteId IS NOT NULL THEN 1 ELSE 0 END AS bit) AS AsociadaMandanteSesion
    FROM dbo.AreasEmpresa AS a WITH (NOLOCK)
    INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = a.EmpresaId
    LEFT JOIN dbo.Turnos AS t WITH (NOLOCK) ON t.Id = a.TurnoId
    LEFT JOIN dbo.EmpresasMandanteAreasEmpresaContratista AS rel WITH (NOLOCK)
        ON rel.AreaEmpresaContratistaId = a.Id AND rel.EmpresaMandanteId = @EmpresaMandanteId
    WHERE e.MineraId = @MineraId
      AND (@SoloActivos = 0 OR a.IsActive = 1)
      AND (@EmpresaId IS NULL OR @EmpresaId <= 0 OR a.EmpresaId = @EmpresaId)
      AND (@Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = '' OR a.Nombre LIKE '%' + LTRIM(RTRIM(@Nombre)) + '%')
    ORDER BY a.Nombre, a.Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_area_empresa_admin_obtener
    @Id int,
    @MineraId int,
    @EmpresaMandanteId int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.Id,
        a.Nombre,
        a.EmpresaId,
        e.Nombre AS EmpresaNombre,
        a.TurnoId,
        t.Nombre AS TurnoNombre,
        a.IsActive,
        CAST(CASE WHEN rel.EmpresaMandanteId IS NOT NULL THEN 1 ELSE 0 END AS bit) AS AsociadaMandanteSesion
    FROM dbo.AreasEmpresa AS a WITH (NOLOCK)
    INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = a.EmpresaId
    LEFT JOIN dbo.Turnos AS t WITH (NOLOCK) ON t.Id = a.TurnoId
    LEFT JOIN dbo.EmpresasMandanteAreasEmpresaContratista AS rel WITH (NOLOCK)
        ON rel.AreaEmpresaContratistaId = a.Id AND rel.EmpresaMandanteId = @EmpresaMandanteId
    WHERE a.Id = @Id
      AND e.MineraId = @MineraId;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_area_empresa_admin_turnos
    @EmpresaMandanteId int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Nombre
    FROM dbo.Turnos WITH (NOLOCK)
    WHERE EmpresaMandanteId = @EmpresaMandanteId AND IsActive = 1
    ORDER BY Nombre, Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_area_empresa_admin_guardar
    @Id int = NULL OUTPUT,
    @Nombre nvarchar(100),
    @EmpresaId int,
    @TurnoId int = NULL,
    @IsActive bit,
    @EmpresaMandanteId int,
    @MineraId int,
    @UsuarioId int,
    @AsociarMandante bit = 1,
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

    IF NOT EXISTS (
        SELECT 1 FROM dbo.Empresas WITH (NOLOCK)
        WHERE Id = @EmpresaId AND MineraId = @MineraId)
    BEGIN
        SET @Ret = 2;
        RETURN;
    END

    IF @TurnoId IS NOT NULL AND @TurnoId > 0
       AND NOT EXISTS (
           SELECT 1 FROM dbo.Turnos WITH (NOLOCK)
           WHERE Id = @TurnoId AND EmpresaMandanteId = @EmpresaMandanteId)
    BEGIN
        SET @Ret = 3;
        RETURN;
    END

    IF @Id IS NULL OR @Id <= 0
    BEGIN
        SELECT @Id = ISNULL(MAX(Id), 0) + 1 FROM dbo.AreasEmpresa WITH (UPDLOCK, HOLDLOCK);
        INSERT INTO dbo.AreasEmpresa (Id, Nombre, EmpresaId, TurnoId, IsActive, FechaCreacion, UsuarioCreacionId)
        VALUES (@Id, @Nombre, @EmpresaId, NULLIF(@TurnoId, 0), @IsActive, SYSUTCDATETIME(), @UsuarioId);
    END
    ELSE
    BEGIN
        IF NOT EXISTS (
            SELECT 1
            FROM dbo.AreasEmpresa AS a WITH (NOLOCK)
            INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = a.EmpresaId
            WHERE a.Id = @Id AND e.MineraId = @MineraId)
        BEGIN
            SET @Ret = 4;
            RETURN;
        END

        UPDATE dbo.AreasEmpresa
        SET Nombre = @Nombre,
            EmpresaId = @EmpresaId,
            TurnoId = NULLIF(@TurnoId, 0),
            IsActive = @IsActive
        WHERE Id = @Id;
    END

    IF @AsociarMandante = 1
    BEGIN
        IF NOT EXISTS (
            SELECT 1 FROM dbo.EmpresasMandanteAreasEmpresaContratista WITH (NOLOCK)
            WHERE EmpresaMandanteId = @EmpresaMandanteId AND AreaEmpresaContratistaId = @Id)
        BEGIN
            INSERT INTO dbo.EmpresasMandanteAreasEmpresaContratista (
                EmpresaMandanteId, AreaEmpresaContratistaId, FechaCreacion, UsuarioCreacionId)
            VALUES (@EmpresaMandanteId, @Id, SYSUTCDATETIME(), @UsuarioId);
        END
    END
    ELSE
    BEGIN
        DELETE FROM dbo.EmpresasMandanteAreasEmpresaContratista
        WHERE EmpresaMandanteId = @EmpresaMandanteId AND AreaEmpresaContratistaId = @Id;
    END

    SELECT @Id AS Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_area_empresa_admin_eliminar
    @Id int,
    @MineraId int,
    @UsuarioId int,
    @Ret int = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Ret = 0;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.AreasEmpresa AS a WITH (NOLOCK)
        INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = a.EmpresaId
        WHERE a.Id = @Id AND e.MineraId = @MineraId)
    BEGIN
        SET @Ret = 1;
        RETURN;
    END

    UPDATE dbo.AreasEmpresa
    SET IsActive = 0
    WHERE Id = @Id;
END
GO