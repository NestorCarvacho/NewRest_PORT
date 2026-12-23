/*
  SGH 2.1 — Despliegue único en HOTELDB (maestros organización / configuración).
  Ejecutar este archivo una vez en la base HOTELDB antes de usar:
  - /Configuracion/Empresas, UnidadesNegocio, Divisiones, Departamentos, AreasEmpresa
  - Menús de configuración (Listas, UN, Empresas, Divisiones, Departamentos, Áreas)

  Origen: scripts modulares en SGH.Infrastructure/*/Persistence (se mantienen para diff).
  Tras desplegar, asignar entradas nuevas en MenusPerfil según política del mandante.
*/

-- ========== 001_sp_empresa_admin.sql ==========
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
      AND (@Rut IS NULL OR LTRIM(RTRIM(@Rut)) = ''
          OR REPLACE(REPLACE(REPLACE(UPPER(LTRIM(RTRIM(e.Rut))), '.', ''), '-', ''), ' ', '')
             LIKE '%' + REPLACE(REPLACE(REPLACE(UPPER(LTRIM(RTRIM(@Rut))), '.', ''), '-', ''), ' ', '') + '%')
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
-- ========== 003_sp_area_empresa_admin.sql ==========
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
-- ========== Menús configuración SGH 2.1 (006–009) ==========
/*
  Menú Configuración → Listas maestras y Unidades de negocio (SGH 2.1).
  Ejecutar en HOTELDB. Asignar MenusPerfil según política del mandante.
*/

DECLARE @PadreConfig int;
SELECT TOP (1) @PadreConfig = m.Id
FROM dbo.Menus AS m WITH (NOLOCK)
WHERE m.IsActive = 1
  AND m.Ubicacion = N'nav'
  AND (m.Link LIKE N'%/config%' OR m.Nombre LIKE N'%Configur%')
ORDER BY m.Id;

IF @PadreConfig IS NULL
    SET @PadreConfig = 4;

DECLARE @Ahora datetime2 = SYSUTCDATETIME();
DECLARE @Usuario int = 1;

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Link = N'/app/config/lista' AND IsActive = 1)
BEGIN
    DECLARE @IdLista int = (SELECT ISNULL(MAX(Id), 0) + 1 FROM dbo.Menus);
    INSERT INTO dbo.Menus (Id, Nombre, Link, PadreId, Ubicacion, Orden, Icono, IsActive, FechaCreacion, UsuarioCreacionId)
    VALUES (@IdLista, N'Listas', N'/app/config/lista', @PadreConfig, N'side', 20, NULL, 1, @Ahora, @Usuario);
END

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Link = N'/app/config/unidadesNegocio' AND IsActive = 1)
BEGIN
    DECLARE @IdUn int = (SELECT ISNULL(MAX(Id), 0) + 1 FROM dbo.Menus);
    INSERT INTO dbo.Menus (Id, Nombre, Link, PadreId, Ubicacion, Orden, Icono, IsActive, FechaCreacion, UsuarioCreacionId)
    VALUES (@IdUn, N'Unidades de negocio', N'/app/config/unidadesNegocio', @PadreConfig, N'side', 21, NULL, 1, @Ahora, @Usuario);
END
GO

/*
  Menú Configuración → Empresas y Divisiones (SGH 2.1.2 / 2.1.4b).
  Ejecutar en HOTELDB. Asignar MenusPerfil según política del mandante.
*/

DECLARE @PadreConfig int;
SELECT TOP (1) @PadreConfig = m.Id
FROM dbo.Menus AS m WITH (NOLOCK)
WHERE m.IsActive = 1
  AND m.Ubicacion = N'nav'
  AND (m.Link LIKE N'%/config%' OR m.Nombre LIKE N'%Configur%')
ORDER BY m.Id;

IF @PadreConfig IS NULL
    SET @PadreConfig = 4;

DECLARE @Ahora datetime2 = SYSUTCDATETIME();
DECLARE @Usuario int = 1;

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Link = N'/app/config/empresa' AND IsActive = 1)
BEGIN
    DECLARE @IdEmp int = (SELECT ISNULL(MAX(Id), 0) + 1 FROM dbo.Menus);
    INSERT INTO dbo.Menus (Id, Nombre, Link, PadreId, Ubicacion, Orden, Icono, IsActive, FechaCreacion, UsuarioCreacionId)
    VALUES (@IdEmp, N'Empresas', N'/app/config/empresa', @PadreConfig, N'side', 22, NULL, 1, @Ahora, @Usuario);
END

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Link = N'/app/config/divisiones' AND IsActive = 1)
BEGIN
    DECLARE @IdDiv int = (SELECT ISNULL(MAX(Id), 0) + 1 FROM dbo.Menus);
    INSERT INTO dbo.Menus (Id, Nombre, Link, PadreId, Ubicacion, Orden, Icono, IsActive, FechaCreacion, UsuarioCreacionId)
    VALUES (@IdDiv, N'Divisiones', N'/app/config/divisiones', @PadreConfig, N'side', 23, NULL, 1, @Ahora, @Usuario);
END
GO

/*
  Menú Configuración → Departamentos (SGH 2.1.4c).
  Ejecutar en HOTELDB. Asignar MenusPerfil según política del mandante.
*/

DECLARE @PadreConfig int;
SELECT TOP (1) @PadreConfig = m.Id
FROM dbo.Menus AS m WITH (NOLOCK)
WHERE m.IsActive = 1
  AND m.Ubicacion = N'nav'
  AND (m.Link LIKE N'%/config%' OR m.Nombre LIKE N'%Configur%')
ORDER BY m.Id;

IF @PadreConfig IS NULL
    SET @PadreConfig = 4;

DECLARE @Ahora datetime2 = SYSUTCDATETIME();
DECLARE @Usuario int = 1;

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Link = N'/app/config/departamentos' AND IsActive = 1)
BEGIN
    DECLARE @IdDep int = (SELECT ISNULL(MAX(Id), 0) + 1 FROM dbo.Menus);
    INSERT INTO dbo.Menus (Id, Nombre, Link, PadreId, Ubicacion, Orden, Icono, IsActive, FechaCreacion, UsuarioCreacionId)
    VALUES (@IdDep, N'Departamentos', N'/app/config/departamentos', @PadreConfig, N'side', 24, NULL, 1, @Ahora, @Usuario);
END
GO

/*
  Menú Configuración → Áreas de empresa (SGH 2.1.3).
  Ejecutar en HOTELDB. Asignar MenusPerfil según política del mandante.
*/

DECLARE @PadreConfig int;
SELECT TOP (1) @PadreConfig = m.Id
FROM dbo.Menus AS m WITH (NOLOCK)
WHERE m.IsActive = 1
  AND m.Ubicacion = N'nav'
  AND (m.Link LIKE N'%/config%' OR m.Nombre LIKE N'%Configur%')
ORDER BY m.Id;

IF @PadreConfig IS NULL
    SET @PadreConfig = 4;

DECLARE @Ahora datetime2 = SYSUTCDATETIME();
DECLARE @Usuario int = 1;

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Link = N'/app/config/areasempresa' AND IsActive = 1)
BEGIN
    DECLARE @IdArea int = (SELECT ISNULL(MAX(Id), 0) + 1 FROM dbo.Menus);
    INSERT INTO dbo.Menus (Id, Nombre, Link, PadreId, Ubicacion, Orden, Icono, IsActive, FechaCreacion, UsuarioCreacionId)
    VALUES (@IdArea, N'Áreas de empresa', N'/app/config/areasempresa', @PadreConfig, N'side', 25, NULL, 1, @Ahora, @Usuario);
END
GO