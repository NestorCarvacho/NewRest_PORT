CREATE OR ALTER PROCEDURE dbo.he_sp_modulo_admin_listar
    @MineraId int,
    @CampamentoId int = 0,
    @PabellonId int = 0,
    @TipoModuloId int = 0,
    @Nombre nvarchar(100) = NULL,
    @SoloActivos bit = 1
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-12-04
    --  description: Listado de módulos físicos por minera, campamento, pabellón y tipo.
    --======================================================
    SET NOCOUNT ON;

    SELECT
        m.Id,
        m.Nombre,
        m.PabellonId,
        p.Nombre AS PabellonNombre,
        p.CampamentoId,
        c.Nombre AS CampamentoNombre,
        p.TipoModuloId,
        tm.Nombre AS TipoModuloNombre,
        m.IsActive
    FROM dbo.Modulos AS m WITH (NOLOCK)
    INNER JOIN dbo.Pabellones AS p WITH (NOLOCK) ON p.Id = m.PabellonId
    INNER JOIN dbo.Campamentos AS c WITH (NOLOCK) ON c.Id = p.CampamentoId
    INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = c.EmpresaMandanteId
    LEFT JOIN dbo.TiposModulo AS tm WITH (NOLOCK) ON tm.Id = p.TipoModuloId
    WHERE e.MineraId = @MineraId
      AND (@CampamentoId <= 0 OR p.CampamentoId = @CampamentoId)
      AND (@PabellonId <= 0 OR m.PabellonId = @PabellonId)
      AND (@TipoModuloId <= 0 OR p.TipoModuloId = @TipoModuloId)
      AND (@SoloActivos = 0 OR m.IsActive = 1)
      AND (@Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = ''
          OR m.Nombre LIKE '%' + LTRIM(RTRIM(@Nombre)) + '%')
    ORDER BY c.Nombre, p.Nombre, m.Nombre, m.Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_modulo_admin_obtener
    @Id int,
    @MineraId int
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-12-04
    --  description: Detalle de módulo físico por id y minera.
    --======================================================
    SET NOCOUNT ON;

    SELECT
        m.Id,
        m.Nombre,
        m.PabellonId,
        p.Nombre AS PabellonNombre,
        p.CampamentoId,
        c.Nombre AS CampamentoNombre,
        p.TipoModuloId,
        tm.Nombre AS TipoModuloNombre,
        m.Observacion,
        m.IsActive
    FROM dbo.Modulos AS m WITH (NOLOCK)
    INNER JOIN dbo.Pabellones AS p WITH (NOLOCK) ON p.Id = m.PabellonId
    INNER JOIN dbo.Campamentos AS c WITH (NOLOCK) ON c.Id = p.CampamentoId
    INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = c.EmpresaMandanteId
    LEFT JOIN dbo.TiposModulo AS tm WITH (NOLOCK) ON tm.Id = p.TipoModuloId
    WHERE m.Id = @Id
      AND e.MineraId = @MineraId;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_modulo_admin_catalogo_campamentos
    @MineraId int
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-12-04
    --  description: Campamentos activos de la minera para filtros y formularios.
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

CREATE OR ALTER PROCEDURE dbo.he_sp_modulo_admin_catalogo_pabellones
    @MineraId int,
    @CampamentoId int = 0,
    @SoloActivos bit = 1
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-12-04
    --  description: Pabellones de la minera; filtro opcional por campamento.
    --======================================================
    SET NOCOUNT ON;

    SELECT p.Id, p.Nombre, p.CampamentoId
    FROM dbo.Pabellones AS p WITH (NOLOCK)
    INNER JOIN dbo.Campamentos AS c WITH (NOLOCK) ON c.Id = p.CampamentoId
    INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = c.EmpresaMandanteId
    WHERE e.MineraId = @MineraId
      AND (@CampamentoId <= 0 OR p.CampamentoId = @CampamentoId)
      AND (@SoloActivos = 0 OR p.IsActive = 1)
    ORDER BY p.Nombre, p.Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_modulo_admin_guardar
    @Id int = NULL OUTPUT,
    @Nombre nvarchar(100),
    @PabellonId int,
    @MineraId int,
    @Observacion nvarchar(MAX) = NULL,
    @IsActive bit,
    @UsuarioId int,
    @Ret int = NULL OUTPUT
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-12-04
    --  description: Alta o actualización de módulo físico (CRUD Mid 2.2.4).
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
        FROM dbo.Pabellones AS p WITH (NOLOCK)
        INNER JOIN dbo.Campamentos AS c WITH (NOLOCK) ON c.Id = p.CampamentoId
        INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = c.EmpresaMandanteId
        WHERE p.Id = @PabellonId AND e.MineraId = @MineraId)
    BEGIN
        SET @Ret = 2;
        RETURN;
    END

    IF @Id IS NULL OR @Id <= 0
    BEGIN
        INSERT INTO dbo.Modulos (
            PabellonId, Nombre, Observacion, IsActive,
            FechaCreacion, UsuarioCreacionId
        )
        VALUES (
            @PabellonId, @Nombre, @Observacion, @IsActive,
            SYSUTCDATETIME(), @UsuarioId
        );
        SET @Id = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        IF NOT EXISTS (
            SELECT 1
            FROM dbo.Modulos AS m WITH (NOLOCK)
            INNER JOIN dbo.Pabellones AS p WITH (NOLOCK) ON p.Id = m.PabellonId
            INNER JOIN dbo.Campamentos AS c WITH (NOLOCK) ON c.Id = p.CampamentoId
            INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = c.EmpresaMandanteId
            WHERE m.Id = @Id AND e.MineraId = @MineraId)
        BEGIN
            SET @Ret = 3;
            RETURN;
        END

        UPDATE m
        SET Nombre = @Nombre,
            PabellonId = @PabellonId,
            Observacion = @Observacion,
            IsActive = @IsActive,
            FechaActualizacion = SYSUTCDATETIME(),
            UsuarioActualizacionId = @UsuarioId
        FROM dbo.Modulos AS m
        INNER JOIN dbo.Pabellones AS p ON p.Id = m.PabellonId
        INNER JOIN dbo.Campamentos AS c ON c.Id = p.CampamentoId
        INNER JOIN dbo.Empresas AS e ON e.Id = c.EmpresaMandanteId
        WHERE m.Id = @Id
          AND e.MineraId = @MineraId;
    END

    SELECT @Id AS Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_modulo_admin_eliminar
    @Id int,
    @MineraId int,
    @UsuarioId int,
    @Ret int = NULL OUTPUT
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-12-04
    --  description: Baja lógica de módulo; bloqueo si hay habitaciones asociadas.
    --======================================================
    SET NOCOUNT ON;
    SET @Ret = 0;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.Modulos AS m WITH (NOLOCK)
        INNER JOIN dbo.Pabellones AS p WITH (NOLOCK) ON p.Id = m.PabellonId
        INNER JOIN dbo.Campamentos AS c WITH (NOLOCK) ON c.Id = p.CampamentoId
        INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = c.EmpresaMandanteId
        WHERE m.Id = @Id AND e.MineraId = @MineraId)
    BEGIN
        SET @Ret = 1;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.Habitaciones WITH (NOLOCK) WHERE ModuloId = @Id AND IsActive = 1)
    BEGIN
        SET @Ret = 2;
        RETURN;
    END

    UPDATE m
    SET IsActive = 0,
        FechaActualizacion = SYSUTCDATETIME(),
        UsuarioActualizacionId = @UsuarioId
    FROM dbo.Modulos AS m
    INNER JOIN dbo.Pabellones AS p ON p.Id = m.PabellonId
    INNER JOIN dbo.Campamentos AS c ON c.Id = p.CampamentoId
    INNER JOIN dbo.Empresas AS e ON e.Id = c.EmpresaMandanteId
    WHERE m.Id = @Id
      AND e.MineraId = @MineraId;
END
GO