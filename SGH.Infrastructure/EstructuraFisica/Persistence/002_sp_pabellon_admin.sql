CREATE OR ALTER PROCEDURE dbo.he_sp_pabellon_admin_listar
    @MineraId int,
    @CampamentoId int = 0,
    @TipoModuloId int = 0,
    @Nombre nvarchar(100) = NULL,
    @SoloActivos bit = 1
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-12-03
    --  description: Listado de pabellones por minera, campamento y tipo módulo.
    --======================================================
    SET NOCOUNT ON;

    SELECT
        p.Id,
        p.Nombre,
        p.CampamentoId,
        c.Nombre AS CampamentoNombre,
        p.TipoModuloId,
        tm.Nombre AS TipoModuloNombre,
        p.IsActive
    FROM dbo.Pabellones AS p WITH (NOLOCK)
    INNER JOIN dbo.Campamentos AS c WITH (NOLOCK) ON c.Id = p.CampamentoId
    INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = c.EmpresaMandanteId
    LEFT JOIN dbo.TiposModulo AS tm WITH (NOLOCK) ON tm.Id = p.TipoModuloId
    WHERE e.MineraId = @MineraId
      AND (@CampamentoId <= 0 OR p.CampamentoId = @CampamentoId)
      AND (@TipoModuloId <= 0 OR p.TipoModuloId = @TipoModuloId)
      AND (@SoloActivos = 0 OR p.IsActive = 1)
      AND (@Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = ''
          OR p.Nombre LIKE '%' + LTRIM(RTRIM(@Nombre)) + '%')
    ORDER BY c.Nombre, p.Nombre, p.Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_pabellon_admin_obtener
    @Id int,
    @MineraId int
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-12-03
    --  description: Detalle de pabellón por id y minera.
    --======================================================
    SET NOCOUNT ON;

    SELECT
        p.Id,
        p.Nombre,
        p.CampamentoId,
        c.Nombre AS CampamentoNombre,
        p.TipoModuloId,
        tm.Nombre AS TipoModuloNombre,
        p.Observacion,
        p.IsActive
    FROM dbo.Pabellones AS p WITH (NOLOCK)
    INNER JOIN dbo.Campamentos AS c WITH (NOLOCK) ON c.Id = p.CampamentoId
    INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = c.EmpresaMandanteId
    LEFT JOIN dbo.TiposModulo AS tm WITH (NOLOCK) ON tm.Id = p.TipoModuloId
    WHERE p.Id = @Id
      AND e.MineraId = @MineraId;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_pabellon_admin_catalogo_campamentos
    @MineraId int
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-12-03
    --  description: Campamentos activos de la minera para combos.
    --======================================================
    SET NOCOUNT ON;

    SELECT c.Id, c.Nombre
    FROM dbo.Campamentos AS c WITH (NOLOCK)
    INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = c.EmpresaMandanteId
    WHERE e.MineraId = @MineraId
      AND c.IsActive = 1
    ORDER BY c.Nombre, c.Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_pabellon_admin_catalogo_tipos_modulo
    @EmpresaMandanteId int,
    @SoloActivos bit = 1
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-12-03
    --  description: Tipos de módulo del mandante para formulario de pabellón.
    --======================================================
    SET NOCOUNT ON;

    SELECT tm.Id, tm.Nombre
    FROM dbo.TiposModulo AS tm WITH (NOLOCK)
    WHERE tm.EmpresaMandanteId = @EmpresaMandanteId
      AND (@SoloActivos = 0 OR tm.IsActive = 1)
    ORDER BY tm.Nombre, tm.Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_pabellon_admin_guardar
    @Id int = NULL OUTPUT,
    @Nombre nvarchar(100),
    @CampamentoId int,
    @TipoModuloId int,
    @MineraId int,
    @Observacion nvarchar(MAX) = NULL,
    @IsActive bit,
    @UsuarioId int,
    @Ret int = NULL OUTPUT
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-12-03
    --  description: Alta o actualización de pabellón (CRUD Mid 2.2.2).
    --======================================================
    SET NOCOUNT ON;
    SET @Ret = 0;

    IF @MineraId IS NULL OR @MineraId <= 0
    BEGIN
        SET @Ret = 1;
        RETURN;
    END

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.Campamentos AS c WITH (NOLOCK)
        INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = c.EmpresaMandanteId
        WHERE c.Id = @CampamentoId AND e.MineraId = @MineraId)
    BEGIN
        SET @Ret = 2;
        RETURN;
    END

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.TiposModulo AS tm WITH (NOLOCK)
        INNER JOIN dbo.Campamentos AS c WITH (NOLOCK) ON c.EmpresaMandanteId = tm.EmpresaMandanteId
        WHERE tm.Id = @TipoModuloId AND c.Id = @CampamentoId)
    BEGIN
        SET @Ret = 3;
        RETURN;
    END

    IF @Id IS NULL OR @Id <= 0
    BEGIN
        INSERT INTO dbo.Pabellones (
            CampamentoId, Nombre, Observacion, TipoModuloId, IsActive,
            AreaTabla, Area,
            FechaCreacion, UsuarioCreacionId
        )
        VALUES (
            @CampamentoId, @Nombre, @Observacion, @TipoModuloId, @IsActive,
            0, NULL,
            SYSUTCDATETIME(), @UsuarioId
        );
        SET @Id = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        IF NOT EXISTS (
            SELECT 1
            FROM dbo.Pabellones AS p WITH (NOLOCK)
            INNER JOIN dbo.Campamentos AS c WITH (NOLOCK) ON c.Id = p.CampamentoId
            INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = c.EmpresaMandanteId
            WHERE p.Id = @Id AND e.MineraId = @MineraId)
        BEGIN
            SET @Ret = 4;
            RETURN;
        END

        UPDATE dbo.Pabellones
        SET Nombre = @Nombre,
            CampamentoId = @CampamentoId,
            TipoModuloId = @TipoModuloId,
            Observacion = @Observacion,
            IsActive = @IsActive,
            FechaActualizacion = SYSUTCDATETIME(),
            UsuarioActualizacionId = @UsuarioId
        WHERE Id = @Id;
    END

    SELECT @Id AS Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_pabellon_admin_eliminar
    @Id int,
    @MineraId int,
    @UsuarioId int,
    @Ret int = NULL OUTPUT
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-12-03
    --  description: Baja lógica de pabellón validando minera.
    --======================================================
    SET NOCOUNT ON;
    SET @Ret = 0;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.Pabellones AS p WITH (NOLOCK)
        INNER JOIN dbo.Campamentos AS c WITH (NOLOCK) ON c.Id = p.CampamentoId
        INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = c.EmpresaMandanteId
        WHERE p.Id = @Id AND e.MineraId = @MineraId)
    BEGIN
        SET @Ret = 1;
        RETURN;
    END

    UPDATE dbo.Pabellones
    SET IsActive = 0,
        FechaActualizacion = SYSUTCDATETIME(),
        UsuarioActualizacionId = @UsuarioId
    WHERE Id = @Id;
END
GO
