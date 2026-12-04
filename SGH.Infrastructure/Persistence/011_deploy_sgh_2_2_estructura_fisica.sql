/*
  SGH 2.2 — Despliegue consolidado estructura física en HOTELDB.
  Ejecutar en HOTELDB (sqlcmd/SSMS; GO en línea sola).
*/

USE [HOTELDB];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO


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



/*
  Menú Configuración → Campamentos (SGH 2.2.1).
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

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Link = N'/app/config/campamento' AND IsActive = 1)
BEGIN
    DECLARE @IdCamp int = (SELECT ISNULL(MAX(Id), 0) + 1 FROM dbo.Menus);
    INSERT INTO dbo.Menus (Id, Nombre, Link, PadreId, Ubicacion, Orden, Icono, IsActive, FechaCreacion, UsuarioCreacionId)
    VALUES (@IdCamp, N'Campamentos', N'/app/config/campamento', @PadreConfig, N'side', 25, NULL, 1, @Ahora, @Usuario);
END

/* Ejemplo: perfil administración (Id = 1). Repetir para otros PerfilId según política. */
DECLARE @MenuCamp int = (SELECT TOP 1 Id FROM dbo.Menus WHERE Link = N'/app/config/campamento' AND IsActive = 1);

IF @PadreConfig IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.MenusPerfil WHERE PerfilId = 1 AND MenuId = @PadreConfig)
    INSERT INTO dbo.MenusPerfil (PerfilId, MenuId, FechaCreacion, UsuarioCreacionId)
    VALUES (1, @PadreConfig, @Ahora, @Usuario);

IF @MenuCamp IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.MenusPerfil WHERE PerfilId = 1 AND MenuId = @MenuCamp)
    INSERT INTO dbo.MenusPerfil (PerfilId, MenuId, FechaCreacion, UsuarioCreacionId)
    VALUES (1, @MenuCamp, @Ahora, @Usuario);
GO



/*
  Menú Configuración → Pabellones (SGH 2.2.2).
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

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Link = N'/app/config/pabellones' AND IsActive = 1)
BEGIN
    DECLARE @IdPab int = (SELECT ISNULL(MAX(Id), 0) + 1 FROM dbo.Menus);
    INSERT INTO dbo.Menus (Id, Nombre, Link, PadreId, Ubicacion, Orden, Icono, IsActive, FechaCreacion, UsuarioCreacionId)
    VALUES (@IdPab, N'Pabellones', N'/app/config/pabellones', @PadreConfig, N'side', 26, NULL, 1, @Ahora, @Usuario);
END

/* Ejemplo: perfil administración (Id = 1). Repetir para otros PerfilId según política. */
DECLARE @MenuPab int = (SELECT TOP 1 Id FROM dbo.Menus WHERE Link = N'/app/config/pabellones' AND IsActive = 1);

IF @PadreConfig IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.MenusPerfil WHERE PerfilId = 1 AND MenuId = @PadreConfig)
    INSERT INTO dbo.MenusPerfil (PerfilId, MenuId, FechaCreacion, UsuarioCreacionId)
    VALUES (1, @PadreConfig, @Ahora, @Usuario);

IF @MenuPab IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.MenusPerfil WHERE PerfilId = 1 AND MenuId = @MenuPab)
    INSERT INTO dbo.MenusPerfil (PerfilId, MenuId, FechaCreacion, UsuarioCreacionId)
    VALUES (1, @MenuPab, @Ahora, @Usuario);
GO



/*
  Asigna Configuración → Campamentos y Pabellones a un perfil (MenusPerfil).
  Requiere 011_menu_config_campamentos.sql y 012_menu_config_pabellones.sql.
*/
SET NOCOUNT ON;

DECLARE @PerfilId int = 68;
DECLARE @Ahora datetime2 = SYSUTCDATETIME();
DECLARE @Usuario int = 1;

DECLARE @MenuCamp int = (SELECT TOP 1 Id FROM dbo.Menus WITH (NOLOCK) WHERE Link = N'/app/config/campamento' AND IsActive = 1);
DECLARE @MenuPab int = (SELECT TOP 1 Id FROM dbo.Menus WITH (NOLOCK) WHERE Link = N'/app/config/pabellones' AND IsActive = 1);

IF @MenuCamp IS NULL AND @MenuPab IS NULL
BEGIN
    RAISERROR(N'Faltan menús Campamentos/Pabellones. Ejecute 011 y 012.', 16, 1);
    RETURN;
END

DECLARE @PadreConfig int;
SELECT TOP (1) @PadreConfig = p.Id
FROM dbo.Menus AS p WITH (NOLOCK)
WHERE p.IsActive = 1
  AND p.Ubicacion = N'nav'
  AND EXISTS (
        SELECT 1
        FROM dbo.Menus AS h WITH (NOLOCK)
        WHERE h.PadreId = p.Id
          AND h.IsActive = 1
          AND h.Link IN (N'/app/config/campamento', N'/app/config/pabellones')
      );

IF @PadreConfig IS NULL
    SELECT TOP (1) @PadreConfig = m.Id
    FROM dbo.Menus AS m WITH (NOLOCK)
    WHERE m.IsActive = 1
      AND m.Ubicacion = N'nav'
      AND (m.Link LIKE N'%/config%' OR m.Nombre LIKE N'%Configur%')
    ORDER BY m.Id;

IF @PadreConfig IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.MenusPerfil WHERE PerfilId = @PerfilId AND MenuId = @PadreConfig)
    INSERT INTO dbo.MenusPerfil (PerfilId, MenuId, FechaCreacion, UsuarioCreacionId)
    VALUES (@PerfilId, @PadreConfig, @Ahora, @Usuario);

IF @MenuCamp IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.MenusPerfil WHERE PerfilId = @PerfilId AND MenuId = @MenuCamp)
    INSERT INTO dbo.MenusPerfil (PerfilId, MenuId, FechaCreacion, UsuarioCreacionId)
    VALUES (@PerfilId, @MenuCamp, @Ahora, @Usuario);

IF @MenuPab IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.MenusPerfil WHERE PerfilId = @PerfilId AND MenuId = @MenuPab)
    INSERT INTO dbo.MenusPerfil (PerfilId, MenuId, FechaCreacion, UsuarioCreacionId)
    VALUES (@PerfilId, @MenuPab, @Ahora, @Usuario);

SELECT @PerfilId AS PerfilId, @PadreConfig AS PadreConfigId, @MenuCamp AS MenuCampamentosId, @MenuPab AS MenuPabellonesId;
GO



/*
  Menú Configuración → Tipos de módulo (SGH 2.2.3).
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

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Link = N'/app/config/tipomodulo' AND IsActive = 1)
BEGIN
    DECLARE @IdTipo int = (SELECT ISNULL(MAX(Id), 0) + 1 FROM dbo.Menus);
    INSERT INTO dbo.Menus (Id, Nombre, Link, PadreId, Ubicacion, Orden, Icono, IsActive, FechaCreacion, UsuarioCreacionId)
    VALUES (@IdTipo, N'Tipos de módulo', N'/app/config/tipomodulo', @PadreConfig, N'side', 26, NULL, 1, @Ahora, @Usuario);
END
GO



/*
  Menú Configuración → Estándares de habitación (SGH 2.2.6).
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

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Link = N'/app/config/standardhabitacion' AND IsActive = 1)
BEGIN
    DECLARE @IdStd int = (SELECT ISNULL(MAX(Id), 0) + 1 FROM dbo.Menus);
    INSERT INTO dbo.Menus (Id, Nombre, Link, PadreId, Ubicacion, Orden, Icono, IsActive, FechaCreacion, UsuarioCreacionId)
    VALUES (@IdStd, N'Estándares de habitación', N'/app/config/standardhabitacion', @PadreConfig, N'side', 27, NULL, 1, @Ahora, @Usuario);
END
GO



/*
  SGH 2.2.3 / 2.2.6 — MenusPerfil Tipos de módulo y Estándares habitación.
  Ejecutar en HOTELDB tras los menús 014 y 015. Ajustar @PerfilId.
*/
SET NOCOUNT ON;

DECLARE @PerfilId int = 68;
DECLARE @Ahora datetime2 = SYSUTCDATETIME();
DECLARE @Usuario int = 1;

DECLARE @MenuTipo int = (SELECT TOP 1 Id FROM dbo.Menus WITH (NOLOCK) WHERE Link = N'/app/config/tipomodulo' AND IsActive = 1);
DECLARE @MenuStd int = (SELECT TOP 1 Id FROM dbo.Menus WITH (NOLOCK) WHERE Link = N'/app/config/standardhabitacion' AND IsActive = 1);

IF @MenuTipo IS NULL AND @MenuStd IS NULL
BEGIN
    RAISERROR(N'Faltan menús TiposModulo/Standards. Ejecute 014 y 015.', 16, 1);
    RETURN;
END

IF @MenuTipo IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.MenusPerfil WHERE PerfilId = @PerfilId AND MenuId = @MenuTipo)
    INSERT INTO dbo.MenusPerfil (PerfilId, MenuId, FechaCreacion, UsuarioCreacionId)
    VALUES (@PerfilId, @MenuTipo, @Ahora, @Usuario);

IF @MenuStd IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.MenusPerfil WHERE PerfilId = @PerfilId AND MenuId = @MenuStd)
    INSERT INTO dbo.MenusPerfil (PerfilId, MenuId, FechaCreacion, UsuarioCreacionId)
    VALUES (@PerfilId, @MenuStd, @Ahora, @Usuario);

SELECT @PerfilId AS PerfilId, @MenuTipo AS MenuTiposModuloId, @MenuStd AS MenuStandardsHabitacionId;
GO



/*
  Menú Configuración → Módulos físicos (SGH 2.2.4).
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

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Link = N'/app/config/modulo' AND IsActive = 1)
BEGIN
    DECLARE @IdMod int = (SELECT ISNULL(MAX(Id), 0) + 1 FROM dbo.Menus);
    INSERT INTO dbo.Menus (Id, Nombre, Link, PadreId, Ubicacion, Orden, Icono, IsActive, FechaCreacion, UsuarioCreacionId)
    VALUES (@IdMod, N'Módulos', N'/app/config/modulo', @PadreConfig, N'side', 28, NULL, 1, @Ahora, @Usuario);
END
GO



/*
  SGH 2.2.4 — MenusPerfil Módulos físicos.
  Ejecutar en HOTELDB tras 017_menu_config_modulos.sql. Ajustar @PerfilId.
*/
SET NOCOUNT ON;

DECLARE @PerfilId int = 68;
DECLARE @Ahora datetime2 = SYSUTCDATETIME();
DECLARE @Usuario int = 1;

DECLARE @MenuMod int = (SELECT TOP 1 Id FROM dbo.Menus WITH (NOLOCK) WHERE Link = N'/app/config/modulo' AND IsActive = 1);

IF @MenuMod IS NULL
BEGIN
    RAISERROR(N'Falta menú Módulos. Ejecute 017_menu_config_modulos.sql.', 16, 1);
    RETURN;
END

IF NOT EXISTS (SELECT 1 FROM dbo.MenusPerfil WHERE PerfilId = @PerfilId AND MenuId = @MenuMod)
    INSERT INTO dbo.MenusPerfil (PerfilId, MenuId, FechaCreacion, UsuarioCreacionId)
    VALUES (@PerfilId, @MenuMod, @Ahora, @Usuario);

SELECT @PerfilId AS PerfilId, @MenuMod AS MenuModulosId;
GO
