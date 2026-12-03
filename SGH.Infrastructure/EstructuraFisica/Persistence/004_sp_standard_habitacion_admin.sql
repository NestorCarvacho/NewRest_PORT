CREATE OR ALTER PROCEDURE dbo.he_sp_standard_habitacion_admin_listar
    @EmpresaMandanteId int = 0,
    @MineraId int = 0,
    @CampamentoId int = 0,
    @Nombre nvarchar(100) = NULL,
    @SoloActivos bit = 1
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-12-03
    --  description: Listado de estándares de habitación; filtro opcional por campamento.
    --======================================================
    SET NOCOUNT ON;

    SELECT
        s.Id,
        s.Nombre,
        s.EmpresaMandanteId,
        e.Nombre AS EmpresaMandanteNombre,
        s.IsEditable,
        s.IsActive
    FROM dbo.StandardsHabitacion AS s WITH (NOLOCK)
    INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = s.EmpresaMandanteId
    WHERE e.MineraId = @MineraId
      AND (@EmpresaMandanteId <= 0 OR s.EmpresaMandanteId = @EmpresaMandanteId)
      AND (@SoloActivos = 0 OR s.IsActive = 1)
      AND (@Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = ''
          OR s.Nombre LIKE '%' + LTRIM(RTRIM(@Nombre)) + '%')
      AND (
          @CampamentoId <= 0
          OR EXISTS (
              SELECT 1
              FROM dbo.Habitaciones AS h WITH (NOLOCK)
              INNER JOIN dbo.Modulos AS m WITH (NOLOCK) ON m.Id = h.ModuloId
              INNER JOIN dbo.Pabellones AS p WITH (NOLOCK) ON p.Id = m.PabellonId
              WHERE h.StandardHabitacionId = s.Id
                AND p.CampamentoId = @CampamentoId
          )
          OR NOT EXISTS (
              SELECT 1
              FROM dbo.Habitaciones AS h2 WITH (NOLOCK)
              WHERE h2.StandardHabitacionId = s.Id
          )
      )
    ORDER BY s.Nombre, s.Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_standard_habitacion_admin_obtener
    @Id int,
    @MineraId int
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-12-03
    --  description: Detalle de estándar de habitación por id y minera.
    --======================================================
    SET NOCOUNT ON;

    SELECT
        s.Id,
        s.Nombre,
        s.EmpresaMandanteId,
        e.Nombre AS EmpresaMandanteNombre,
        s.IsEditable,
        s.IsActive
    FROM dbo.StandardsHabitacion AS s WITH (NOLOCK)
    INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = s.EmpresaMandanteId
    WHERE s.Id = @Id
      AND e.MineraId = @MineraId;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_standard_habitacion_admin_catalogo_mandantes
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

CREATE OR ALTER PROCEDURE dbo.he_sp_standard_habitacion_admin_catalogo_campamentos
    @MineraId int,
    @EmpresaMandanteId int = 0
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-12-03
    --  description: Campamentos activos para filtro de estándares.
    --======================================================
    SET NOCOUNT ON;

    SELECT c.Id, c.Nombre
    FROM dbo.Campamentos AS c WITH (NOLOCK)
    INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = c.EmpresaMandanteId
    WHERE e.MineraId = @MineraId
      AND c.IsActive = 1
      AND (@EmpresaMandanteId <= 0 OR c.EmpresaMandanteId = @EmpresaMandanteId)
    ORDER BY c.Nombre, c.Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_standard_habitacion_admin_guardar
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
    --  description: Alta o actualización de estándar de habitación (CRUD Mid 2.2.6).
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
        INSERT INTO dbo.StandardsHabitacion (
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
            FROM dbo.StandardsHabitacion AS s WITH (NOLOCK)
            INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = s.EmpresaMandanteId
            WHERE s.Id = @Id AND e.MineraId = @MineraId)
        BEGIN
            SET @Ret = 3;
            RETURN;
        END

        UPDATE s
        SET Nombre = @Nombre,
            EmpresaMandanteId = @EmpresaMandanteId,
            IsEditable = @IsEditable,
            IsActive = @IsActive,
            FechaActualizacion = SYSUTCDATETIME(),
            UsuarioActualizacionId = @UsuarioId
        FROM dbo.StandardsHabitacion AS s
        INNER JOIN dbo.Empresas AS e ON e.Id = s.EmpresaMandanteId
        WHERE s.Id = @Id
          AND e.MineraId = @MineraId;
    END

    SELECT @Id AS Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_standard_habitacion_admin_eliminar
    @Id int,
    @MineraId int,
    @UsuarioId int,
    @Ret int = NULL OUTPUT
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-12-03
    --  description: Baja lógica de estándar; retorno por referencias en habitación o inventario.
    --======================================================
    SET NOCOUNT ON;
    SET @Ret = 0;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.StandardsHabitacion AS s WITH (NOLOCK)
        INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = s.EmpresaMandanteId
        WHERE s.Id = @Id AND e.MineraId = @MineraId)
    BEGIN
        SET @Ret = 1;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.Habitaciones WITH (NOLOCK) WHERE StandardHabitacionId = @Id)
        OR EXISTS (SELECT 1 FROM dbo.ItemsInventario WITH (NOLOCK) WHERE StandardHabitacionId = @Id)
    BEGIN
        SET @Ret = 2;
        RETURN;
    END

    BEGIN TRY
        UPDATE s
        SET IsActive = 0,
            FechaActualizacion = SYSUTCDATETIME(),
            UsuarioActualizacionId = @UsuarioId
        FROM dbo.StandardsHabitacion AS s
        INNER JOIN dbo.Empresas AS e ON e.Id = s.EmpresaMandanteId
        WHERE s.Id = @Id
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
