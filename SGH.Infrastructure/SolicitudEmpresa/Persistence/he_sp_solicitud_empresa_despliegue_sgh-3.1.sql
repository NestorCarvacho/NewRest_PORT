/*
  SGH 3.1 — Solicitud empresa y pasajeros (despliegue completo en un solo archivo)

  Ejecutar en HOTELDB (misma instancia que ConnectionStrings:Hoteldb).
  Re-ejecutable: todos los objetos usan CREATE OR ALTER.

  Prerrequisitos en la base legado (no incluidos aquí):
    - Tablas: SolicitudesEmpresa (columna legado Campamento, no CampamentoId), PasajerosSolicitudEmpresa,
      Empresas, AreasEmpresa, EmpresasMandanteAreasEmpresaContratista, Campamentos, Listas (IdTabla 17), Turnos.
    - Procedimientos legados dbo.SOL_* citados en los wrappers.
    - dbo.HAB_ObtieneHabitacionesDisponiblesV2 (asignación de habitaciones).
    - dbo.he_sp_solicitud_listar_organizacion (módulo Solicitud alojamiento, ya desplegado).

  Orden interno: cabecera (001) → pasajeros (002) → habitaciones (003) → generar reservas (004).

  Equivalente a ejecutar en secuencia:
    001_sp_solicitud_empresa.sql
    002_sp_solicitud_empresa_pasajeros.sql
    003_sp_solicitud_empresa_habitaciones.sql
    004_sp_solicitud_empresa_generar_reservas.sql
*/

/* ========== 001 — Búsqueda, catálogo, obtener, guardar ========== */

CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_empresa_buscar
    @EmpresaMandanteId int,
    @CampamentoId int,
    @EmpresaContratistaId int,
    @Desde date = NULL,
    @Hasta date = NULL,
    @Estado varchar(1),
    @Numero int,
    @Usuario int,
    @Perfil int,
    @MaxFilas int = 5000
AS
BEGIN
    SET NOCOUNT ON;
    IF @Desde IS NULL AND @Hasta IS NULL
    BEGIN
        SET @Hasta = CAST(GETDATE() AS date);
        SET @Desde = DATEADD(day, -30, @Hasta);
    END;

    /* Mismo result set que SOL_ObtieneSolicitudEmpresa / SolicitudEmpresaDto (API legacy). */
    CREATE TABLE #Filas (
        Id int,
        Estado nvarchar(10),
        EstadoNombre nvarchar(200),
        FechaSolicitud nvarchar(30),
        EmpresaContratistaId int,
        EmpresaContratistaNombre nvarchar(400),
        EmpresaContratistaRut nvarchar(50),
        CampamentoId int,
        CampamentoNombre nvarchar(200),
        CampamentoEmail nvarchar(200),
        MotivoRequerimiento nvarchar(500),
        Adc nvarchar(100),
        EmailContactoCampamento nvarchar(100),
        NumeroContactoCampamento nvarchar(50),
        NombreContactoCampamento nvarchar(100),
        UnidadNegocioId int NULL,
        UnidadNegocioNombre nvarchar(200),
        DivisionId int NULL,
        DivisionNombre nvarchar(200),
        DepartamentoId int NULL,
        DepartamentoNombre nvarchar(200),
        NumeroContrato nvarchar(100),
        turno int,
        turnoNombre nvarchar(200),
        areaEmpresaSolicitanteId int,
        areaEmpresaSolicitanteNombre nvarchar(400),
        FechaFinalizacion nvarchar(30),
        MotivoRechazo nvarchar(200),
        ReservaVisita bit);

    INSERT INTO #Filas
    EXEC dbo.SOL_ObtieneSolicitudesEmpresa
        @EmpresaContratista = @EmpresaContratistaId,
        @FechaDesde = @Desde,
        @FechaHasta = @Hasta,
        @Estado = @Estado,
        @NumeroSolicitud = @Numero,
        @EmpresaMandante = @EmpresaMandanteId,
        @Usuario = @Usuario,
        @Perfil = @Perfil;

    SELECT TOP (@MaxFilas)
        f.Id AS Numero,
        COALESCE(
            TRY_CONVERT(datetime, f.FechaSolicitud, 103),
            TRY_CONVERT(datetime, f.FechaSolicitud, 126),
            TRY_CAST(f.FechaSolicitud AS datetime)) AS Fecha,
        f.EmpresaContratistaNombre AS Empresa,
        f.EstadoNombre AS Estado,
        f.Id AS SolicitudId,
        f.Estado AS EstadoCodigo,
        f.CampamentoId,
        f.EmpresaContratistaId
    FROM #Filas AS f
    WHERE f.CampamentoId = @CampamentoId
    ORDER BY Fecha DESC, f.Id DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_empresa_listar_catalogo
    @EmpresaMandanteId int,
    @CampamentoId int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT e.Id, e.Nombre
    FROM dbo.Empresas AS e WITH (NOLOCK)
    WHERE EXISTS (
        SELECT 1 FROM dbo.AreasEmpresa AS a WITH (NOLOCK)
        INNER JOIN dbo.EmpresasMandanteAreasEmpresaContratista AS rel WITH (NOLOCK)
            ON rel.AreaEmpresaContratistaId = a.Id AND rel.EmpresaMandanteId = @EmpresaMandanteId
        WHERE a.EmpresaId = e.Id)
    ORDER BY e.Nombre;

    SELECT Valor1 AS Id, Descripcion AS Nombre
    FROM dbo.Listas WITH (NOLOCK)
    WHERE IdTabla = 17 AND Tipo = 'Detalle'
    ORDER BY Orden, Descripcion;

    SELECT a.Id, e.Nombre + ' - ' + a.Nombre AS Nombre, a.TurnoId, e.Id AS EmpresaContratistaId,
           e.UnidadNegocioId, e.Rut AS EmpresaContratistaRut, e.Nombre AS EmpresaContratistaNombre,
           e.Contrato
    FROM dbo.EmpresasMandanteAreasEmpresaContratista AS rel WITH (NOLOCK)
    INNER JOIN dbo.AreasEmpresa AS a WITH (NOLOCK) ON a.Id = rel.AreaEmpresaContratistaId
    INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = a.EmpresaId
    WHERE rel.EmpresaMandanteId = @EmpresaMandanteId
    ORDER BY Nombre;

    SELECT Id, Nombre, DiasTrabajados, DiasLibres, TipoTurno
    FROM dbo.Turnos WITH (NOLOCK)
    WHERE EmpresaMandanteId = @EmpresaMandanteId
    ORDER BY Nombre;

    SELECT NULLIF(LTRIM(RTRIM(c.Email)), '') AS EmailCampamento
    FROM dbo.Campamentos AS c WITH (NOLOCK)
    WHERE c.Id = @CampamentoId;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_empresa_obtener
    @Id int,
    @EmpresaMandanteId int,
    @CampamentoId int
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (
        SELECT 1 FROM dbo.SolicitudesEmpresa AS s WITH (NOLOCK)
        WHERE s.Id = @Id AND s.Campamento = @CampamentoId)
        RETURN;

    EXEC dbo.SOL_ObtieneSolicitudEmpresa @Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_empresa_guardar
    @Id int,
    @EmpresaMandanteId int,
    @CampamentoId int,
    @UsuarioId int,
    @FechaSolicitud datetime,
    @EmpresaContratistaId int,
    @TurnoId int,
    @GrupoId int,
    @MotivoRequerimiento varchar(200) = NULL,
    @Adc varchar(100) = NULL,
    @Email varchar(100) = NULL,
    @Telefono varchar(20) = NULL,
    @NombreContacto varchar(100) = NULL,
    @UnidadNegocioId int = NULL,
    @DivisionId int = NULL,
    @DepartamentoId int = NULL,
    @NumeroContrato varchar(100) = NULL,
    @ReservaVisita int,
    @Estado varchar(1) = NULL,
    @MotivoRechazo varchar(200) = NULL,
    @Ret int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF @Id <> 0 AND NOT EXISTS (
            SELECT 1 FROM dbo.SolicitudesEmpresa AS s WITH (NOLOCK)
            WHERE s.Id = @Id AND s.Campamento = @CampamentoId)
            THROW 51030, 'La solicitud no existe en el campamento de la sesión.', 1;

        IF @Id = 0 AND NOT EXISTS (
            SELECT 1 FROM dbo.EmpresasMandanteAreasEmpresaContratista AS rel WITH (NOLOCK)
            WHERE rel.EmpresaMandanteId = @EmpresaMandanteId AND rel.AreaEmpresaContratistaId = @GrupoId)
            THROW 51031, 'El grupo no corresponde a la empresa de la sesión.', 1;

        IF @EmpresaContratistaId <= 0
        BEGIN
            SELECT @EmpresaContratistaId = e.Id
            FROM dbo.AreasEmpresa AS a WITH (NOLOCK)
            INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = a.EmpresaId
            WHERE a.Id = @GrupoId;
        END;

        DECLARE @EstadoLegado varchar(10) = ISNULL(@Estado, N'');
        DECLARE @MotivoRechazoLegado varchar(200) = ISNULL(@MotivoRechazo, N'');

        EXEC dbo.SOL_GuardaSolicitudEmpresa
            @id = @Id,
            @fecha = @FechaSolicitud,
            @empresaContratista = @EmpresaContratistaId,
            @turno = @TurnoId,
            @grupo = @GrupoId,
            @campamento = @CampamentoId,
            @motivoRequerimiento = @MotivoRequerimiento,
            @adc = @Adc,
            @emailContactoCampamento = @Email,
            @numeroContactoCampamento = @Telefono,
            @nombreContactoCampamento = @NombreContacto,
            @usuario = @UsuarioId,
            @estado = @EstadoLegado,
            @unidadNegocio = @UnidadNegocioId,
            @division = @DivisionId,
            @departamento = @DepartamentoId,
            @numeroContrato = @NumeroContrato,
            @motivoRechazo = @MotivoRechazoLegado,
            @reservaVisita = @ReservaVisita,
            @ret = @Ret OUTPUT;

        IF ISNULL(@Ret, 0) <= 0
            THROW 51032, 'No se pudo guardar la solicitud de empresa.', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
/* ========== 002 — Pasajeros ========== */

CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_empresa_listar_pasajeros
    @SolicitudId int,
    @EmpresaMandanteId int,
    @CampamentoId int
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (
        SELECT 1 FROM dbo.SolicitudesEmpresa AS s WITH (NOLOCK)
        WHERE s.Id = @SolicitudId AND s.Campamento = @CampamentoId)
        THROW 51030, 'La solicitud no existe en el campamento de la sesión.', 1;

    EXEC dbo.SOL_ObtienePasajerosSolicitudEmpresa @Id = @SolicitudId;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_empresa_guardar_pasajero
    @SolicitudId int,
    @PasajeroId int,
    @UsuarioPasajeroId int,
    @EmpresaMandanteId int,
    @CampamentoId int,
    @UsuarioId int,
    @Genero varchar(10),
    @TurnoId int,
    @FechaInicioTrabajo date,
    @FechaLlegada date,
    @FechaTerminoTrabajo date,
    @Estado varchar(1) = NULL,
    @Ret int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (
        SELECT 1 FROM dbo.SolicitudesEmpresa AS s WITH (NOLOCK)
        WHERE s.Id = @SolicitudId AND s.Campamento = @CampamentoId)
        THROW 51030, 'La solicitud no existe en el campamento de la sesión.', 1;

    DECLARE @SolicitudEmpresaLegado int = CASE WHEN @PasajeroId = 0 THEN @SolicitudId ELSE 0 END;
    DECLARE @UsuarioPasajeroLegado int = CASE WHEN @PasajeroId = 0 THEN @UsuarioPasajeroId ELSE 0 END;
    DECLARE @EstadoLegado varchar(10) = ISNULL(@Estado, N'');

    EXEC dbo.SOL_GuardaPasajeroSolicitudEmpresa
        @id = @PasajeroId,
        @solicitudEmpresaId = @SolicitudEmpresaLegado,
        @pasajero = @UsuarioPasajeroLegado,
        @genero = @Genero,
        @turno = @TurnoId,
        @fechaInicioTrabajo = @FechaInicioTrabajo,
        @fechaLlegada = @FechaLlegada,
        @fechaTerminoTrabajo = @FechaTerminoTrabajo,
        @usuario = @UsuarioId,
        @estado = @EstadoLegado,
        @ret = @Ret OUTPUT;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_empresa_eliminar_pasajero
    @SolicitudId int,
    @PasajeroId int,
    @EmpresaMandanteId int,
    @CampamentoId int
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (
        SELECT 1 FROM dbo.SolicitudesEmpresa AS s WITH (NOLOCK)
        WHERE s.Id = @SolicitudId AND s.Campamento = @CampamentoId)
        THROW 51030, 'La solicitud no existe en el campamento de la sesión.', 1;

    DECLARE @Ret int;
    EXEC dbo.SOL_EliminaPasajeroSolicitudEmpresa @id = @PasajeroId, @ret = @Ret OUTPUT;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_empresa_cargar_pasajero
    @SolicitudId int,
    @EmpresaMandanteId int,
    @CampamentoId int,
    @UsuarioId int,
    @Rut varchar(50),
    @Nombres varchar(100),
    @Apellidos varchar(100),
    @FechaLlegada date,
    @FechaInicioTrabajo date,
    @FechaTerminoTrabajo date,
    @Genero varchar(10),
    @Ret int OUTPUT,
    @Mensaje varchar(1000) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Mensaje = NULL;
    IF NOT EXISTS (
        SELECT 1 FROM dbo.SolicitudesEmpresa AS s WITH (NOLOCK)
        WHERE s.Id = @SolicitudId AND s.Campamento = @CampamentoId)
    BEGIN
        SET @Ret = 0;
        SET @Mensaje = 'La solicitud no existe en el campamento de la sesión.';
        RETURN;
    END;

    EXEC dbo.SOL_GuardaPasajeroSolicitudEmpresaMasivo
        @rut = @Rut,
        @nombres = @Nombres,
        @apellidos = @Apellidos,
        @fechaLlegada = @FechaLlegada,
        @fechaInicioTrabajo = @FechaInicioTrabajo,
        @fechaTerminoTrabajo = @FechaTerminoTrabajo,
        @genero = @Genero,
        @empresaMandante = @EmpresaMandanteId,
        @solicitud = @SolicitudId,
        @usuario = @UsuarioId,
        @ret = @Ret OUTPUT;

    IF ISNULL(@Ret, 0) <= 0 AND @Mensaje IS NULL
        SET @Mensaje = 'No se pudo cargar el pasajero.';
END
GO
/* ========== 003 — Habitaciones ========== */

CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_empresa_habitaciones_disponibles
    @SolicitudId int,
    @EmpresaMandanteId int,
    @CampamentoId int,
    @PasajeroId int = 0
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Grupo int, @Empresa int, @Desde datetime, @Hasta datetime;
    SELECT @Grupo = s.AreaEmpresaSolicitanteId, @Empresa = a.EmpresaId
    FROM dbo.SolicitudesEmpresa AS s WITH (NOLOCK)
    INNER JOIN dbo.AreasEmpresa AS a WITH (NOLOCK) ON a.Id = s.AreaEmpresaSolicitanteId
    WHERE s.Id = @SolicitudId AND s.Campamento = @CampamentoId;
    IF @Grupo IS NULL
        THROW 51030, 'La solicitud no existe en el campamento de la sesión.', 1;

    IF @PasajeroId > 0
    BEGIN
        SELECT @Desde = p.FechaLlegada, @Hasta = p.FechaTerminoTrabajo
        FROM dbo.PasajerosSolicitudEmpresa AS p WITH (NOLOCK)
        WHERE p.Id = @PasajeroId AND p.SolicitudEmpresaId = @SolicitudId;
    END;
    IF @Desde IS NULL
    BEGIN
        SELECT @Desde = MIN(p.FechaLlegada), @Hasta = MAX(p.FechaTerminoTrabajo)
        FROM dbo.PasajerosSolicitudEmpresa AS p WITH (NOLOCK)
        WHERE p.SolicitudEmpresaId = @SolicitudId;
    END;

    EXEC dbo.HAB_ObtieneHabitacionesDisponiblesV2
        @grupoEmpresa = @Grupo, @empresaContratista = @Empresa, @modulo = 0, @piso = 0,
        @habitacion = 0, @fechaLlegada = @Desde, @fechaSalida = @Hasta,
        @EmpresaMandante = @EmpresaMandanteId, @Campamento = @CampamentoId;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_empresa_asignar_habitacion
    @SolicitudId int,
    @PasajeroId int,
    @HabitacionId int,
    @EmpresaMandanteId int,
    @CampamentoId int,
    @UsuarioId int
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (
        SELECT 1 FROM dbo.SolicitudesEmpresa AS s WITH (NOLOCK)
        INNER JOIN dbo.PasajerosSolicitudEmpresa AS p WITH (NOLOCK) ON p.SolicitudEmpresaId = s.Id
        WHERE s.Id = @SolicitudId AND s.Campamento = @CampamentoId AND p.Id = @PasajeroId)
        THROW 51045, 'El pasajero no pertenece a la solicitud.', 1;

    DECLARE @Ret int;
    EXEC dbo.SOL_AsignaHabitacionPasajeroSolicitudEmpresa
        @id = @PasajeroId, @habitacion = @HabitacionId, @usuario = @UsuarioId,
        @origen = 'solicitudEmpresa', @ret = @Ret OUTPUT;
    IF ISNULL(@Ret, 0) <> @PasajeroId
        THROW 51057, 'El procedimiento legado no pudo asignar la habitación.', 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_empresa_desasignar_habitacion
    @SolicitudId int,
    @PasajeroId int,
    @EmpresaMandanteId int,
    @CampamentoId int,
    @UsuarioId int
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (
        SELECT 1 FROM dbo.SolicitudesEmpresa AS s WITH (NOLOCK)
        INNER JOIN dbo.PasajerosSolicitudEmpresa AS p WITH (NOLOCK) ON p.SolicitudEmpresaId = s.Id
        WHERE s.Id = @SolicitudId AND s.Campamento = @CampamentoId AND p.Id = @PasajeroId)
        THROW 51045, 'El pasajero no pertenece a la solicitud.', 1;

    DECLARE @Ret int;
    EXEC dbo.SOL_AsignaHabitacionPasajeroSolicitudEmpresa
        @id = @PasajeroId, @habitacion = NULL, @usuario = @UsuarioId,
        @origen = 'solicitudEmpresa', @ret = @Ret OUTPUT;
END
GO
/* ========== 004 — Generar reservas ========== */

CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_empresa_generar_reservas
    @SolicitudId int,
    @EmpresaMandanteId int,
    @CampamentoId int,
    @UsuarioId int,
    @PrimeraReservaId int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (
        SELECT 1 FROM dbo.SolicitudesEmpresa AS s WITH (NOLOCK)
        WHERE s.Id = @SolicitudId AND s.Campamento = @CampamentoId)
        THROW 51030, 'La solicitud no existe en el campamento de la sesión.', 1;

    CREATE TABLE #Validacion (
        PasajeroNombre nvarchar(500), HabitacionNombre nvarchar(500), Tipo int);

    INSERT INTO #Validacion
    EXEC dbo.SOL_ValidaGeneraReservasPorSolicitudEmpresa @SolicitudId = @SolicitudId;

    IF EXISTS (SELECT 1 FROM #Validacion)
        THROW 51058, 'La solicitud tiene pasajeros con errores de validación para generar reservas.', 1;

    DECLARE @Ret int;
    EXEC dbo.SOL_GeneraReservasPorSolicitudEmpresa
        @SolicitudId = @SolicitudId, @Usuario = @UsuarioId, @ret = @Ret OUTPUT;

    SET @PrimeraReservaId = ISNULL(@Ret, 0);
    IF @PrimeraReservaId <= 0
        THROW 51059, 'No se pudieron generar las reservas de la solicitud de empresa.', 1;
END
GO