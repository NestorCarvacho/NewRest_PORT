CREATE OR ALTER PROCEDURE dbo.he_sp_tipo_modulo_admin_listar
    @EmpresaMandanteId int = 0,
    @MineraId int = 0,
    @Nombre nvarchar(100) = NULL,
    @SoloActivos bit = 1
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-12-03
    --  description: Listado de tipos de módulo por minera y mandante.
    --======================================================
    SET NOCOUNT ON;

    SELECT
        t.Id,
        t.Nombre,
        t.EmpresaMandanteId,
        e.Nombre AS EmpresaMandanteNombre,
        t.IsEditable,
        t.IsActive
    FROM dbo.TiposModulo AS t WITH (NOLOCK)
    INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = t.EmpresaMandanteId
    WHERE e.MineraId = @MineraId
      AND (@EmpresaMandanteId <= 0 OR t.EmpresaMandanteId = @EmpresaMandanteId)
      AND (@SoloActivos = 0 OR t.IsActive = 1)
      AND (@Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = ''
          OR t.Nombre LIKE '%' + LTRIM(RTRIM(@Nombre)) + '%')
    ORDER BY t.Nombre, t.Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_tipo_modulo_admin_obtener
    @Id int,
    @MineraId int
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-12-03
    --  description: Detalle de tipo de módulo por id y minera.
    --======================================================
    SET NOCOUNT ON;

    SELECT
        t.Id,
        t.Nombre,
        t.EmpresaMandanteId,
        e.Nombre AS EmpresaMandanteNombre,
        t.IsEditable,
        t.IsActive
    FROM dbo.TiposModulo AS t WITH (NOLOCK)
    INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = t.EmpresaMandanteId
    WHERE t.Id = @Id
      AND e.MineraId = @MineraId;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_tipo_modulo_admin_catalogo_mandantes
    @MineraId int
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-12-03
    --  description: Catálogo de empresas mandantes activas por minera.
    --======================================================
    SET NOCOUNT ON;

    SELECT e.Id, e.Nombre
    FROM dbo.Empresas AS e WITH (NOLOCK)
    WHERE e.MineraId = @MineraId
      AND e.IsActive = 1
    ORDER BY e.Nombre, e.Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_tipo_modulo_admin_guardar
    @Id int = NULL OUTPUT,
    @Nombre nvarchar(100),
    @EmpresaMandanteId int,
    @MineraId int,
    @IsEditable bit,
    @IsActive bit,
    @UsuarioId int,
    @Ret int = NULL OUTPUT
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-12-03
    --  description: Alta o actualización de tipo de módulo (CRUD Mid 2.2.3).
    --======================================================
    SET NOCOUNT ON;
    SET @Ret = 0;

    IF @MineraId IS NULL OR @MineraId <= 0
    BEGIN
        SET @Ret = 1;
        RETURN;
    END

    IF NOT EXISTS (
        SELECT 1 FROM dbo.Empresas WITH (NOLOCK)
        WHERE Id = @EmpresaMandanteId AND MineraId = @MineraId AND IsActive = 1)
    BEGIN
        SET @Ret = 2;
        RETURN;
    END

    IF @Id IS NULL OR @Id <= 0
    BEGIN
        INSERT INTO dbo.TiposModulo (
            Nombre, EmpresaMandanteId, IsEditable, IsActive,
            FechaCreacion, UsuarioCreacionId
        )
        VALUES (
            @Nombre, @EmpresaMandanteId, @IsEditable, @IsActive,
            SYSUTCDATETIME(), @UsuarioId
        );
        SET @Id = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        IF NOT EXISTS (
            SELECT 1
            FROM dbo.TiposModulo AS t WITH (NOLOCK)
            INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = t.EmpresaMandanteId
            WHERE t.Id = @Id AND e.MineraId = @MineraId)
        BEGIN
            SET @Ret = 3;
            RETURN;
        END

        UPDATE t
        SET Nombre = @Nombre,
            EmpresaMandanteId = @EmpresaMandanteId,
            IsEditable = @IsEditable,
            IsActive = @IsActive,
            FechaActualizacion = SYSUTCDATETIME(),
            UsuarioActualizacionId = @UsuarioId
        FROM dbo.TiposModulo AS t
        INNER JOIN dbo.Empresas AS e ON e.Id = t.EmpresaMandanteId
        WHERE t.Id = @Id
          AND e.MineraId = @MineraId;
    END

    SELECT @Id AS Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_tipo_modulo_admin_eliminar
    @Id int,
    @MineraId int,
    @UsuarioId int,
    @Ret int = NULL OUTPUT
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-12-03
    --  description: Baja lógica de tipo de módulo validando minera.
    --======================================================
    SET NOCOUNT ON;
    SET @Ret = 0;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.TiposModulo AS t WITH (NOLOCK)
        INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = t.EmpresaMandanteId
        WHERE t.Id = @Id AND e.MineraId = @MineraId)
    BEGIN
        SET @Ret = 1;
        RETURN;
    END

    BEGIN TRY
        UPDATE t
        SET IsActive = 0,
            FechaActualizacion = SYSUTCDATETIME(),
            UsuarioActualizacionId = @UsuarioId
        FROM dbo.TiposModulo AS t
        INNER JOIN dbo.Empresas AS e ON e.Id = t.EmpresaMandanteId
        WHERE t.Id = @Id
          AND e.MineraId = @MineraId;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 547
            SET @Ret = 2;
        ELSE
            THROW;
    END CATCH
END
GO
