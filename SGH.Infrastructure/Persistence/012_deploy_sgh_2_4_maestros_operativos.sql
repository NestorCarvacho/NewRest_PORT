CREATE OR ALTER PROCEDURE dbo.he_sp_turno_admin_listar
    @EmpresaMandanteId int,
    @Nombre nvarchar(20) = NULL,
    @IncluirInactivos bit = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Nombre, EmpresaMandanteId, DiasTrabajados, DiasLibres, SabanasProgramados,
           TipoTurnoTabla, TipoTurno, IsActive
    FROM dbo.Turnos WITH (NOLOCK)
    WHERE EmpresaMandanteId = @EmpresaMandanteId
      AND (@Nombre IS NULL OR Nombre LIKE '%' + @Nombre + '%')
      AND (@IncluirInactivos = 1 OR IsActive = 1)
    ORDER BY Nombre, Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_turno_admin_obtener
    @Id int,
    @EmpresaMandanteId int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Nombre, EmpresaMandanteId, DiasTrabajados, DiasLibres, SabanasProgramados,
           TipoTurnoTabla, TipoTurno, IsActive
    FROM dbo.Turnos WITH (NOLOCK)
    WHERE Id = @Id AND EmpresaMandanteId = @EmpresaMandanteId;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_turno_admin_guardar
    @Id int = NULL OUTPUT,
    @EmpresaMandanteId int,
    @Nombre nvarchar(20),
    @DiasTrabajados int,
    @DiasLibres int,
    @SabanasProgramados int = NULL,
    @TipoTurnoTabla int,
    @TipoTurno nvarchar(450),
    @IsActive bit,
    @UsuarioId int,
    @Ret int = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Ret = 0;

    IF NOT EXISTS (SELECT 1 FROM dbo.Empresas WITH (NOLOCK) WHERE Id = @EmpresaMandanteId)
    BEGIN
        SET @Ret = 1;
        RETURN;
    END

    IF @Id IS NULL OR @Id <= 0
    BEGIN
        INSERT INTO dbo.Turnos
            (Nombre, EmpresaMandanteId, DiasTrabajados, DiasLibres, SabanasProgramados,
             TipoTurnoTabla, TipoTurno, IsActive, FechaCreacion, UsuarioCreacionId)
        VALUES
            (@Nombre, @EmpresaMandanteId, @DiasTrabajados, @DiasLibres, @SabanasProgramados,
             @TipoTurnoTabla, @TipoTurno, @IsActive, SYSUTCDATETIME(), @UsuarioId);
        SET @Id = CONVERT(int, SCOPE_IDENTITY());
    END
    ELSE
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.Turnos WITH (UPDLOCK, HOLDLOCK)
                       WHERE Id = @Id AND EmpresaMandanteId = @EmpresaMandanteId)
        BEGIN
            SET @Ret = 2;
            RETURN;
        END

        UPDATE dbo.Turnos
        SET Nombre = @Nombre,
            DiasTrabajados = @DiasTrabajados,
            DiasLibres = @DiasLibres,
            SabanasProgramados = @SabanasProgramados,
            TipoTurnoTabla = @TipoTurnoTabla,
            TipoTurno = @TipoTurno,
            IsActive = @IsActive,
            UsuarioActualizacionId = @UsuarioId,
            FechaActualizacion = SYSUTCDATETIME()
        WHERE Id = @Id AND EmpresaMandanteId = @EmpresaMandanteId;
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_turno_admin_eliminar
    @Id int,
    @EmpresaMandanteId int,
    @Ret int = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Ret = 0;
    IF NOT EXISTS (SELECT 1 FROM dbo.Turnos WITH (UPDLOCK, HOLDLOCK)
                   WHERE Id = @Id AND EmpresaMandanteId = @EmpresaMandanteId)
    BEGIN
        SET @Ret = 1;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.AreasEmpresa WITH (NOLOCK) WHERE TurnoId = @Id)
       OR EXISTS (SELECT 1 FROM dbo.RegistrosArticulos WITH (NOLOCK) WHERE TurnoRecibeId = @Id)
       OR EXISTS (SELECT 1 FROM dbo.Reservas WITH (NOLOCK) WHERE TurnoId = @Id)
       OR EXISTS (SELECT 1 FROM dbo.SolicitudesAlojamiento WITH (NOLOCK)
                  WHERE TurnoId = @Id OR TurnoRotacionId = @Id)
        THROW 50003, 'El turno tiene registros relacionados y no se puede eliminar.', 1;

    DELETE dbo.Turnos WHERE Id = @Id AND EmpresaMandanteId = @EmpresaMandanteId;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_precio_admin_obtener
    @Id int,
    @EmpresaMandanteId int
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @MineraId int;
    SELECT @MineraId = MineraId FROM dbo.Empresas WITH (NOLOCK) WHERE Id = @EmpresaMandanteId;
    IF @MineraId IS NULL RETURN;

    SELECT Id, PrecioAlojamiento, AlojamientoActivo, PrecioLavadoSabana, LavadoSabanasActivo,
           PrecioJabon, JabonActivo, PrecioShampoo, ShampooActivo, PrecioLavadoToalla, LavadoToallaActivo
    FROM dbo.PreciosEstadoPago WITH (NOLOCK)
    WHERE Id = @Id AND MineraId = @MineraId;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_precio_admin_actualizar
    @Id int,
    @EmpresaMandanteId int,
    @PrecioAlojamiento decimal(10,2),
    @AlojamientoActivo int,
    @PrecioLavadoSabana decimal(10,2),
    @LavadoSabanasActivo int,
    @PrecioJabon decimal(10,2),
    @JabonActivo int,
    @PrecioShampoo decimal(10,2),
    @ShampooActivo int,
    @PrecioLavadoToalla decimal(10,2),
    @LavadoToallaActivo int,
    @Ret int = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Ret = 0;
    DECLARE @MineraId int;
    SELECT @MineraId = MineraId FROM dbo.Empresas WITH (NOLOCK) WHERE Id = @EmpresaMandanteId;

    IF @MineraId IS NULL OR NOT EXISTS (
        SELECT 1 FROM dbo.PreciosEstadoPago WITH (UPDLOCK, HOLDLOCK)
        WHERE Id = @Id AND MineraId = @MineraId)
    BEGIN
        SET @Ret = 1;
        RETURN;
    END

    EXEC dbo.PRC_GuardaPrecios
        @Id = @Id,
        @PrecioAlojamiento = @PrecioAlojamiento,
        @AlojamientoActivo = @AlojamientoActivo,
        @PrecioLavadoSabana = @PrecioLavadoSabana,
        @LavadoSabanasActivo = @LavadoSabanasActivo,
        @PrecioJabon = @PrecioJabon,
        @JabonActivo = @JabonActivo,
        @PrecioShampoo = @PrecioShampoo,
        @ShampooActivo = @ShampooActivo,
        @PrecioLavadoToalla = @PrecioLavadoToalla,
        @LavadoToallaActivo = @LavadoToallaActivo,
        @ret = @Ret OUTPUT;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_plantilla_ubicacion_admin_listar
    @CampamentoId int,
    @IncluirInactivas bit = 0
AS
BEGIN
    SET NOCOUNT ON;

    CREATE TABLE #Archivos
    (
        Id int NOT NULL,
        PlantillaUbicacionId int NOT NULL,
        Nombre nvarchar(255) NULL,
        ContentType nvarchar(255) NULL
    );
    DECLARE @AdjuntosDisponibles bit = 0;

    BEGIN TRY
        INSERT INTO #Archivos (Id, PlantillaUbicacionId, Nombre, ContentType)
        EXEC sys.sp_executesql N'
            SELECT Id, PlantillaUbicacionId, Nombre, ContentType
            FROM files.PlantillaUbicacionFiles WITH (NOLOCK);';
        SET @AdjuntosDisponibles = 1;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() NOT IN (208, 5313, 942) THROW;
    END CATCH;

    SELECT p.Id, p.CampamentoId, p.Nombre, p.IsActive, p.PersonasCantidadMin, p.PersonasCantidadMax,
           p.MinutosMin, p.MinutosMax, p.TieneServiciosAlimentacion, p.FechaReservaDesde, p.FechaReservaHasta,
           p.ReservaDiasAnticipacion, p.ReservaDiasCancelacion, p.ReservaTotalEnMes,
           f.Id AS ArchivoId, f.Nombre AS ArchivoNombre, f.ContentType AS ArchivoContentType,
           i.Id AS ImagenId, i.Nombre AS ImagenNombre, i.ContentType AS ImagenContentType
    FROM dbo.PlantillaUbicacion p WITH (NOLOCK)
    OUTER APPLY (SELECT TOP (1) Id, Nombre, ContentType FROM #Archivos
                 WHERE PlantillaUbicacionId = p.Id AND ContentType NOT LIKE 'image%' ORDER BY Id DESC) f
    OUTER APPLY (SELECT TOP (1) Id, Nombre, ContentType FROM #Archivos
                 WHERE PlantillaUbicacionId = p.Id AND ContentType LIKE 'image%' ORDER BY Id DESC) i
    WHERE p.CampamentoId = @CampamentoId
      AND (@IncluirInactivas = 1 OR p.IsActive = 1)
    ORDER BY p.Nombre, p.Id;

    SELECT @AdjuntosDisponibles AS AdjuntosDisponibles;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_plantilla_ubicacion_admin_archivos_disponibles
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        EXEC sys.sp_executesql N'SELECT TOP (0) Id FROM files.PlantillaUbicacionFiles;';
        SELECT CAST(1 AS bit) AS AdjuntosDisponibles;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() IN (208, 5313, 942)
            SELECT CAST(0 AS bit) AS AdjuntosDisponibles;
        ELSE
            THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_plantilla_ubicacion_admin_obtener
    @Id int,
    @CampamentoId int
AS
BEGIN
    SET NOCOUNT ON;

    CREATE TABLE #Archivos
    (
        Id int NOT NULL,
        PlantillaUbicacionId int NOT NULL,
        Nombre nvarchar(255) NULL,
        ContentType nvarchar(255) NULL
    );
    BEGIN TRY
        INSERT INTO #Archivos (Id, PlantillaUbicacionId, Nombre, ContentType)
        EXEC sys.sp_executesql
            N'SELECT Id, PlantillaUbicacionId, Nombre, ContentType
              FROM files.PlantillaUbicacionFiles WITH (NOLOCK)
              WHERE PlantillaUbicacionId = @PlantillaUbicacionId;',
            N'@PlantillaUbicacionId int',
            @PlantillaUbicacionId = @Id;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() NOT IN (208, 5313, 942) THROW;
    END CATCH;

    SELECT Id, CampamentoId, Nombre, IsActive, PersonasCantidadMin, PersonasCantidadMax,
           MinutosMin, MinutosMax, TieneServiciosAlimentacion, FechaReservaDesde, FechaReservaHasta,
           ReservaDiasAnticipacion, ReservaDiasCancelacion, ReservaTotalEnMes
    FROM dbo.PlantillaUbicacion WITH (NOLOCK)
    WHERE Id = @Id AND CampamentoId = @CampamentoId;

    SELECT d.Id, d.DiaNumber, d.IsSelected, d.HoraInicio, d.HoraTermino
    FROM dbo.PlantillaUbicacionDiaSemana d WITH (NOLOCK)
    INNER JOIN dbo.PlantillaUbicacion p WITH (NOLOCK) ON p.Id = d.PlantillaUbicacionId
    WHERE d.PlantillaUbicacionId = @Id AND p.CampamentoId = @CampamentoId
    ORDER BY DiaNumber;

    SELECT f.Id, f.Nombre, f.ContentType
    FROM #Archivos f
    INNER JOIN dbo.PlantillaUbicacion p WITH (NOLOCK) ON p.Id = f.PlantillaUbicacionId
    WHERE f.PlantillaUbicacionId = @Id AND p.CampamentoId = @CampamentoId
    ORDER BY Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_plantilla_ubicacion_admin_eliminar
    @Id int,
    @CampamentoId int,
    @Ret int = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Ret = 0;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlantillaUbicacion WITH (UPDLOCK, HOLDLOCK)
                   WHERE Id = @Id AND CampamentoId = @CampamentoId)
    BEGIN
        SET @Ret = 1;
        RETURN;
    END

    DECLARE @ArchivosDisponibles TABLE (Disponible bit);
    INSERT INTO @ArchivosDisponibles
    EXEC dbo.he_sp_plantilla_ubicacion_admin_archivos_disponibles;
    IF NOT EXISTS (SELECT 1 FROM @ArchivosDisponibles WHERE Disponible = 1)
    BEGIN
        SET @Ret = 2;
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;
        EXEC sys.sp_executesql
            N'DELETE FROM files.PlantillaUbicacionFiles WHERE PlantillaUbicacionId = @PlantillaUbicacionId;',
            N'@PlantillaUbicacionId int',
            @PlantillaUbicacionId = @Id;
        DELETE FROM dbo.PlantillaUbicacionDiaSemana WHERE PlantillaUbicacionId = @Id;
        DELETE FROM dbo.PlantillaUbicacion WHERE Id = @Id AND CampamentoId = @CampamentoId;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_plantilla_ubicacion_admin_descargar
    @Id int,
    @CampamentoId int,
    @ArchivoId int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT f.Nombre, f.ContentType, f.Archivo
    FROM files.PlantillaUbicacionFiles f WITH (NOLOCK)
    INNER JOIN dbo.PlantillaUbicacion p WITH (NOLOCK) ON p.Id = f.PlantillaUbicacionId
    WHERE p.Id = @Id AND p.CampamentoId = @CampamentoId AND f.Id = @ArchivoId;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_activo_admin_obtener
    @Id int,
    @CampamentoId int
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Activos WITH (NOLOCK) WHERE Id = @Id AND CampamentoId = @CampamentoId)
        RETURN;
    EXEC dbo.ACT_ActivoById @Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_activo_admin_guardar
    @Id int,
    @CampamentoId int,
    @Codigo varchar(50),
    @Nombre varchar(50),
    @Descripcion varchar(255),
    @HabitacionId int,
    @Clasificacion varchar(100) = NULL,
    @M2 numeric(18,0) = NULL,
    @Modelo varchar(30) = NULL,
    @Serie varchar(30) = NULL,
    @Observacion varchar(500) = NULL,
    @UsuarioCreacionId int = NULL,
    @UsuarioActualizacionId int = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @Id > 0 AND NOT EXISTS (
        SELECT 1 FROM dbo.Activos WITH (UPDLOCK, HOLDLOCK)
        WHERE Id = @Id AND CampamentoId = @CampamentoId)
        THROW 50002, 'El activo no existe en el campamento de la sesión.', 1;

    IF @Id > 0
        EXEC dbo.ACT_ActivoModifica
            @Id = @Id,
            @CampamentoId = @CampamentoId,
            @Codigo = @Codigo,
            @Nombre = @Nombre,
            @Descripcion = @Descripcion,
            @HabitacionId = @HabitacionId,
            @Clasificacion = @Clasificacion,
            @M2 = @M2,
            @Modelo = @Modelo,
            @Serie = @Serie,
            @Observacion = @Observacion,
            @UsuarioActualizacionId = @UsuarioActualizacionId;
    ELSE
        EXEC dbo.ACT_ActivoAgrega
            @CampamentoId = @CampamentoId,
            @Codigo = @Codigo,
            @Nombre = @Nombre,
            @Descripcion = @Descripcion,
            @HabitacionId = @HabitacionId,
            @Clasificacion = @Clasificacion,
            @M2 = @M2,
            @Observacion = @Observacion,
            @Modelo = @Modelo,
            @Serie = @Serie,
            @UsuarioCreacionId = @UsuarioCreacionId;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_activo_admin_eliminar
    @Id int,
    @CampamentoId int
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Activos WITH (UPDLOCK, HOLDLOCK)
                   WHERE Id = @Id AND CampamentoId = @CampamentoId)
        THROW 50002, 'El activo no existe en el campamento de la sesión.', 1;
    EXEC dbo.ACT_ActivoElimina @Id = @Id;
END
GO
