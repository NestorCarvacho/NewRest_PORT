CREATE OR ALTER PROCEDURE dbo.he_sp_campamento_admin_listar
    @EmpresaMandanteId int = 0,
    @MineraId int = 0,
    @Nombre nvarchar(100) = NULL,
    @SoloActivos bit = 1
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-12-03
    --  description: Listado de campamentos por minera, mandante y nombre (combo @MineraId = 0).
    --======================================================
    SET NOCOUNT ON;

    IF @MineraId > 0
    BEGIN
        SELECT
            c.Id,
            c.Nombre,
            c.EmpresaMandanteId,
            e.Nombre AS EmpresaMandanteNombre,
            c.Email,
            c.IsActive
        FROM dbo.Campamentos AS c WITH (NOLOCK)
        INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = c.EmpresaMandanteId
        WHERE e.MineraId = @MineraId
          AND (@EmpresaMandanteId <= 0 OR c.EmpresaMandanteId = @EmpresaMandanteId)
          AND (@SoloActivos = 0 OR c.IsActive = 1)
          AND (@Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = ''
              OR c.Nombre LIKE '%' + LTRIM(RTRIM(@Nombre)) + '%')
        ORDER BY c.Nombre, c.Id;
        RETURN;
    END

    SELECT
        c.Id,
        c.Nombre,
        c.EmpresaMandanteId
    FROM dbo.Campamentos AS c WITH (NOLOCK)
    WHERE (@EmpresaMandanteId <= 0 OR c.EmpresaMandanteId = @EmpresaMandanteId)
      AND (@SoloActivos = 0 OR c.IsActive = 1)
    ORDER BY c.Nombre, c.Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_campamento_admin_obtener
    @Id int,
    @MineraId int
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-12-03
    --  description: Detalle de campamento por id acotado a la minera de sesión.
    --======================================================
    SET NOCOUNT ON;

    SELECT
        c.Id,
        c.Nombre,
        c.EmpresaMandanteId,
        e.Nombre AS EmpresaMandanteNombre,
        c.Email,
        c.Observacion,
        c.IsActive
    FROM dbo.Campamentos AS c WITH (NOLOCK)
    INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = c.EmpresaMandanteId
    WHERE c.Id = @Id
      AND e.MineraId = @MineraId;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_campamento_admin_catalogo_mandantes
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

CREATE OR ALTER PROCEDURE dbo.he_sp_campamento_admin_guardar
    @Id int = NULL OUTPUT,
    @Nombre nvarchar(100),
    @EmpresaMandanteId int,
    @MineraId int,
    @Email varchar(100) = NULL,
    @Observacion nvarchar(MAX) = NULL,
    @IsActive bit,
    @UsuarioId int,
    @Ret int = NULL OUTPUT
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-12-03
    --  description: Alta o actualización de campamento (CRUD Mid 2.2.1).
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
        INSERT INTO dbo.Campamentos (
            Nombre, EmpresaMandanteId, Observacion, Email, IsActive,
            FechaCreacion, UsuarioCreacionId,
            AllowAutoRegistro, AllowPublicFechaLlegadaEdit, PublicFechaInicioTrabajoMaxDias
        )
        VALUES (
            @Nombre, @EmpresaMandanteId, @Observacion, @Email, @IsActive,
            SYSUTCDATETIME(), @UsuarioId,
            0, 0, 0
        );
        SET @Id = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        IF NOT EXISTS (
            SELECT 1
            FROM dbo.Campamentos AS c WITH (NOLOCK)
            INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = c.EmpresaMandanteId
            WHERE c.Id = @Id AND e.MineraId = @MineraId)
        BEGIN
            SET @Ret = 3;
            RETURN;
        END

        UPDATE c
        SET Nombre = @Nombre,
            EmpresaMandanteId = @EmpresaMandanteId,
            Observacion = @Observacion,
            Email = @Email,
            IsActive = @IsActive,
            FechaActualizacion = SYSUTCDATETIME(),
            UsuarioActualizacionId = @UsuarioId
        FROM dbo.Campamentos AS c
        INNER JOIN dbo.Empresas AS e ON e.Id = c.EmpresaMandanteId
        WHERE c.Id = @Id
          AND e.MineraId = @MineraId;
    END

    SELECT @Id AS Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_campamento_admin_eliminar
    @Id int,
    @MineraId int,
    @UsuarioId int,
    @Ret int = NULL OUTPUT
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-12-03
    --  description: Baja lógica de campamento validando minera.
    --======================================================
    SET NOCOUNT ON;
    SET @Ret = 0;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.Campamentos AS c WITH (NOLOCK)
        INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = c.EmpresaMandanteId
        WHERE c.Id = @Id AND e.MineraId = @MineraId)
    BEGIN
        SET @Ret = 1;
        RETURN;
    END

    UPDATE c
    SET IsActive = 0,
        FechaActualizacion = SYSUTCDATETIME(),
        UsuarioActualizacionId = @UsuarioId
    FROM dbo.Campamentos AS c
    INNER JOIN dbo.Empresas AS e ON e.Id = c.EmpresaMandanteId
    WHERE c.Id = @Id
      AND e.MineraId = @MineraId;
END
GO
