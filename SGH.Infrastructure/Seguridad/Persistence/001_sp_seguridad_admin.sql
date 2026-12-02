/*
    SGH 2.3 — procedimientos de administración (Usuarios, Perfiles, PerfilesUsuario, Menús, Políticas).
    Ejecutar en HOTELDB. Ajusta nombres de columnas al diccionario local si difieren.
*/
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ---- Campamentos (combo administración) ---- */
CREATE OR ALTER PROCEDURE dbo.he_sp_campamento_admin_listar
    @EmpresaMandanteId int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        c.Id,
        c.Nombre,
        c.EmpresaMandanteId
    FROM dbo.Campamentos AS c WITH (NOLOCK)
    WHERE (@EmpresaMandanteId <= 0 OR c.EmpresaMandanteId = @EmpresaMandanteId)
    ORDER BY c.Nombre, c.Id;
END
GO

/* ---- Usuarios (listado paginado) ---- */
CREATE OR ALTER PROCEDURE dbo.he_sp_usuario_admin_listar
    @EmpresaMandanteId int,
    @Texto nvarchar(100) = NULL,
    @Rut varchar(25) = NULL,
    @SoloActivos bit = 1,
    @Pagina int = 1,
    @TamanoPagina int = 10,
    @PerfilId int = NULL,
    @UsuarioId int = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @TamanoPagina < 1 OR @TamanoPagina > 100 SET @TamanoPagina = 10;
    IF @Pagina < 1 SET @Pagina = 1;

    DECLARE @Offset int = (@Pagina - 1) * @TamanoPagina;

    ;WITH Filtrado AS (
        SELECT
            u.Id,
            u.Rut,
            u.Nombre,
            u.Apellidos,
            u.PerfilId,
            p.Nombre AS PerfilNombre,
            u.EmpresaMandanteId,
            u.IsActive
        FROM dbo.Usuarios AS u WITH (NOLOCK)
        LEFT JOIN dbo.Perfiles AS p WITH (NOLOCK) ON p.Id = u.PerfilId
        WHERE (@EmpresaMandanteId <= 0 OR u.EmpresaMandanteId = @EmpresaMandanteId)
          AND (@SoloActivos = 0 OR u.IsActive = 1)
          AND (@UsuarioId IS NULL OR @UsuarioId <= 0 OR u.Id = @UsuarioId)
          AND (@PerfilId IS NULL OR @PerfilId <= 0 OR u.PerfilId = @PerfilId)
          AND (@Rut IS NULL OR LTRIM(RTRIM(@Rut)) = '' OR u.Rut LIKE '%' + LTRIM(RTRIM(@Rut)) + '%')
          AND (
              @Texto IS NULL OR LTRIM(RTRIM(@Texto)) = ''
              OR u.Nombre LIKE '%' + LTRIM(RTRIM(@Texto)) + '%'
              OR u.Apellidos LIKE '%' + LTRIM(RTRIM(@Texto)) + '%'
              OR u.Rut LIKE '%' + LTRIM(RTRIM(@Texto)) + '%'
          )
    )
    SELECT COUNT(1) AS TotalRegistros FROM Filtrado;

    /* El CTE solo alcanza un statement; se repite para el listado paginado. */
    ;WITH Filtrado AS (
        SELECT
            u.Id,
            u.Rut,
            u.Nombre,
            u.Apellidos,
            u.PerfilId,
            p.Nombre AS PerfilNombre,
            u.EmpresaMandanteId,
            u.IsActive
        FROM dbo.Usuarios AS u WITH (NOLOCK)
        LEFT JOIN dbo.Perfiles AS p WITH (NOLOCK) ON p.Id = u.PerfilId
        WHERE (@EmpresaMandanteId <= 0 OR u.EmpresaMandanteId = @EmpresaMandanteId)
          AND (@SoloActivos = 0 OR u.IsActive = 1)
          AND (@UsuarioId IS NULL OR @UsuarioId <= 0 OR u.Id = @UsuarioId)
          AND (@PerfilId IS NULL OR @PerfilId <= 0 OR u.PerfilId = @PerfilId)
          AND (@Rut IS NULL OR LTRIM(RTRIM(@Rut)) = '' OR u.Rut LIKE '%' + LTRIM(RTRIM(@Rut)) + '%')
          AND (
              @Texto IS NULL OR LTRIM(RTRIM(@Texto)) = ''
              OR u.Nombre LIKE '%' + LTRIM(RTRIM(@Texto)) + '%'
              OR u.Apellidos LIKE '%' + LTRIM(RTRIM(@Texto)) + '%'
              OR u.Rut LIKE '%' + LTRIM(RTRIM(@Texto)) + '%'
          )
    )
    SELECT
        Id,
        Rut,
        Nombre,
        Apellidos,
        PerfilId,
        PerfilNombre,
        EmpresaMandanteId,
        IsActive
    FROM Filtrado
    ORDER BY Apellidos, Nombre, Id
    OFFSET @Offset ROWS FETCH NEXT @TamanoPagina ROWS ONLY;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_usuario_admin_obtener
    @Id int,
    @EmpresaMandanteId int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        u.Id,
        u.Rut,
        u.Nombre,
        u.Apellidos,
        u.PerfilId,
        u.EmpresaMandanteId,
        u.IsActive
    FROM dbo.Usuarios AS u WITH (NOLOCK)
    WHERE u.Id = @Id
      AND (@EmpresaMandanteId <= 0 OR u.EmpresaMandanteId = @EmpresaMandanteId);
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_usuario_admin_guardar
    @Id int = NULL OUTPUT,
    @Rut varchar(25),
    @Nombre nvarchar(100),
    @Apellidos nvarchar(100),
    @PerfilId int,
    @EmpresaMandanteId int,
    @IsActive bit,
    @PasswordHash nvarchar(100) = NULL,
    @UsuarioId int
AS
BEGIN
    SET NOCOUNT ON;

    IF @Id IS NULL OR @Id <= 0
    BEGIN
        INSERT INTO dbo.Usuarios (
            Rut, Nombre, Apellidos, PerfilId, EmpresaMandanteId, IsActive,
            Password, PasswordV2, Md5Retirado
        )
        VALUES (
            @Rut, @Nombre, @Apellidos, @PerfilId, @EmpresaMandanteId, @IsActive,
            @PasswordHash, @PasswordHash, 1
        );
        SET @Id = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        UPDATE dbo.Usuarios
        SET Rut = @Rut,
            Nombre = @Nombre,
            Apellidos = @Apellidos,
            PerfilId = @PerfilId,
            EmpresaMandanteId = @EmpresaMandanteId,
            IsActive = @IsActive
        WHERE Id = @Id
          AND (@EmpresaMandanteId <= 0 OR EmpresaMandanteId = @EmpresaMandanteId);
    END

    SELECT @Id AS Id;
END
GO

/* ---- Perfiles ---- */
CREATE OR ALTER PROCEDURE dbo.he_sp_perfil_listar
    @EmpresaMandanteId int = 0,
    @SoloActivos bit = 1
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.Id,
        p.Nombre,
        p.Descripcion,
        p.IsActive,
        p.MineraId
    FROM dbo.Perfiles AS p WITH (NOLOCK)
    WHERE (@SoloActivos = 0 OR p.IsActive = 1)
      AND (@EmpresaMandanteId <= 0 OR p.MineraId IS NULL OR p.MineraId = @EmpresaMandanteId)
    ORDER BY p.Nombre, p.Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_perfil_obtener
    @Id int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Nombre, Descripcion, IsActive, MineraId
    FROM dbo.Perfiles WITH (NOLOCK)
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_perfil_guardar
    @Id int = NULL OUTPUT,
    @Nombre nvarchar(100),
    @Descripcion nvarchar(400),
    @IsActive bit,
    @MineraId int = NULL,
    @UsuarioId int
AS
BEGIN
    SET NOCOUNT ON;

    IF @Id IS NULL OR @Id <= 0
    BEGIN
        INSERT INTO dbo.Perfiles (
            Nombre, Descripcion, IsActive, MineraId,
            FechaCreacion, UsuarioCreacionId
        )
        VALUES (
            @Nombre, @Descripcion, @IsActive, @MineraId,
            SYSUTCDATETIME(), @UsuarioId
        );
        SET @Id = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        UPDATE dbo.Perfiles
        SET Nombre = @Nombre,
            Descripcion = @Descripcion,
            IsActive = @IsActive,
            MineraId = @MineraId,
            FechaActualizacion = SYSUTCDATETIME(),
            UsuarioActualizacionId = @UsuarioId
        WHERE Id = @Id;
    END

    SELECT @Id AS Id;
END
GO

/* ---- PerfilesUsuario ---- */
CREATE OR ALTER PROCEDURE dbo.he_sp_perfiles_usuario_listar
    @EmpresaMandanteId int,
    @UsuarioIdFiltro int = NULL,
    @CampamentoId int = NULL,
    @SoloActivos bit = 1
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        pu.id AS Id,
        pu.usuarioId AS UsuarioId,
        u.Rut AS UsuarioRut,
        u.Nombre AS UsuarioNombre,
        u.Apellidos AS UsuarioApellidos,
        pu.perfilId AS PerfilId,
        p.Nombre AS PerfilNombre,
        pu.campamentoId AS CampamentoId,
        pu.empresaMandanteId AS EmpresaMandanteId,
        pu.IsActive
    FROM dbo.PerfilesUsuario AS pu WITH (NOLOCK)
    INNER JOIN dbo.Usuarios AS u WITH (NOLOCK) ON u.Id = pu.usuarioId
    INNER JOIN dbo.Perfiles AS p WITH (NOLOCK) ON p.Id = pu.perfilId
  WHERE (@EmpresaMandanteId <= 0 OR pu.empresaMandanteId = @EmpresaMandanteId)
      AND (@UsuarioIdFiltro IS NULL OR @UsuarioIdFiltro <= 0 OR pu.usuarioId = @UsuarioIdFiltro)
      AND (@CampamentoId IS NULL OR @CampamentoId <= 0 OR pu.campamentoId = @CampamentoId)
      AND (@SoloActivos = 0 OR pu.IsActive = 1)
    ORDER BY u.Apellidos, u.Nombre, pu.id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_perfiles_usuario_guardar
    @Id int = NULL OUTPUT,
    @UsuarioIdAsignacion int,
    @PerfilId int,
    @CampamentoId int,
    @EmpresaMandanteId int,
    @IsActive bit,
    @UsuarioId int
AS
BEGIN
    SET NOCOUNT ON;

    IF @Id IS NULL OR @Id <= 0
    BEGIN
        INSERT INTO dbo.PerfilesUsuario (
            usuarioId, perfilId, campamentoId, empresaMandanteId, IsActive,
            fechaCreacion, usuarioCreacionId
        )
        VALUES (
            @UsuarioIdAsignacion, @PerfilId, @CampamentoId, @EmpresaMandanteId, @IsActive,
            SYSUTCDATETIME(), @UsuarioId
        );
        SET @Id = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        UPDATE dbo.PerfilesUsuario
        SET usuarioId = @UsuarioIdAsignacion,
            perfilId = @PerfilId,
            campamentoId = @CampamentoId,
            empresaMandanteId = @EmpresaMandanteId,
            IsActive = @IsActive,
            fechaActualizacion = SYSUTCDATETIME(),
            usuarioActualizacionId = @UsuarioId
        WHERE id = @Id;
    END

    SELECT @Id AS Id;
END
GO

/* ---- Menús ---- */
CREATE OR ALTER PROCEDURE dbo.he_sp_menu_admin_listar
    @SoloActivos bit = 1
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Nombre, Link, PadreId, Ubicacion, Orden, Icono, IsActive
    FROM dbo.Menus WITH (NOLOCK)
    WHERE (@SoloActivos = 0 OR IsActive = 1)
    ORDER BY ISNULL(PadreId, 0), Orden, Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_menu_admin_obtener
    @Id int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Nombre, Link, PadreId, Ubicacion, Orden, Icono, IsActive
    FROM dbo.Menus WITH (NOLOCK)
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_menu_admin_guardar
    @Id int = NULL OUTPUT,
    @Nombre nvarchar(100),
    @Link nvarchar(200),
    @PadreId int = NULL,
    @Ubicacion nvarchar(50),
    @Orden int,
    @Icono nvarchar(200) = NULL,
    @IsActive bit,
    @UsuarioId int
AS
BEGIN
    SET NOCOUNT ON;

    IF @Id IS NULL OR @Id <= 0
    BEGIN
        SELECT @Id = ISNULL(MAX(Id), 0) + 1 FROM dbo.Menus WITH (UPDLOCK, HOLDLOCK);
        INSERT INTO dbo.Menus (
            Id, Nombre, Link, PadreId, Ubicacion, Orden, Icono, IsActive,
            FechaCreacion, UsuarioCreacionId
        )
        VALUES (
            @Id, @Nombre, @Link, @PadreId, @Ubicacion, @Orden, @Icono, @IsActive,
            SYSUTCDATETIME(), @UsuarioId
        );
    END
    ELSE
    BEGIN
        /* dbo.Menus solo documenta FechaCreacion/UsuarioCreacionId (sin columnas de actualización). */
        UPDATE dbo.Menus
        SET Nombre = @Nombre,
            Link = @Link,
            PadreId = @PadreId,
            Ubicacion = @Ubicacion,
            Orden = @Orden,
            Icono = @Icono,
            IsActive = @IsActive
        WHERE Id = @Id;
    END

    SELECT @Id AS Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_menus_perfil_listar
    @PerfilId int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT mp.PerfilId, mp.MenuId, m.Nombre AS MenuNombre, m.Link
    FROM dbo.MenusPerfil AS mp WITH (NOLOCK)
    INNER JOIN dbo.Menus AS m WITH (NOLOCK) ON m.Id = mp.MenuId
    WHERE mp.PerfilId = @PerfilId
    ORDER BY m.Orden, m.Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_menus_perfil_agregar
    @PerfilId int,
    @MenuId int,
    @UsuarioId int
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.MenusPerfil WHERE PerfilId = @PerfilId AND MenuId = @MenuId)
    BEGIN
        INSERT INTO dbo.MenusPerfil (PerfilId, MenuId, FechaCreacion, UsuarioCreacionId)
        VALUES (@PerfilId, @MenuId, SYSUTCDATETIME(), @UsuarioId);
    END
    SELECT 1 AS Resultado;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_menus_perfil_quitar
    @PerfilId int,
    @MenuId int
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.MenusPerfil WHERE PerfilId = @PerfilId AND MenuId = @MenuId;
    SELECT @@ROWCOUNT AS Filas;
END
GO

/* ---- Políticas (tabla dbo.Politicas si existe; si no, devuelve vacío) ---- */
CREATE OR ALTER PROCEDURE dbo.he_sp_politica_admin_listar
AS
BEGIN
    SET NOCOUNT ON;
    IF OBJECT_ID(N'dbo.Politicas', N'U') IS NULL
    BEGIN
        SELECT CAST(NULL AS int) AS Id WHERE 1 = 0;
        RETURN;
    END
    SELECT Id, Nombre, Version, IsActive
    FROM dbo.Politicas WITH (NOLOCK)
    ORDER BY Id DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_politica_admin_obtener
    @Id int
AS
BEGIN
    SET NOCOUNT ON;
    IF OBJECT_ID(N'dbo.Politicas', N'U') IS NULL
    BEGIN
        SELECT CAST(NULL AS int) AS Id WHERE 1 = 0;
        RETURN;
    END
    SELECT Id, Nombre, Version, Texto, IsActive
    FROM dbo.Politicas WITH (NOLOCK)
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_politica_admin_guardar
    @Id int = NULL OUTPUT,
    @Nombre nvarchar(200),
    @Version nvarchar(50),
    @Texto nvarchar(MAX),
    @IsActive bit,
    @UsuarioId int
AS
BEGIN
    SET NOCOUNT ON;
    IF OBJECT_ID(N'dbo.Politicas', N'U') IS NULL
        THROW 51023, 'No existe la tabla dbo.Politicas en HOTELDB.', 1;

    IF @Id IS NULL OR @Id <= 0
    BEGIN
        INSERT INTO dbo.Politicas (Nombre, Version, Texto, IsActive, FechaCreacion, UsuarioCreacionId)
        VALUES (@Nombre, @Version, @Texto, @IsActive, SYSUTCDATETIME(), @UsuarioId);
        SET @Id = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        UPDATE dbo.Politicas
        SET Nombre = @Nombre, Version = @Version, Texto = @Texto, IsActive = @IsActive,
            FechaActualizacion = SYSUTCDATETIME(), UsuarioActualizacionId = @UsuarioId
        WHERE Id = @Id;
    END
    SELECT @Id AS Id;
END
GO