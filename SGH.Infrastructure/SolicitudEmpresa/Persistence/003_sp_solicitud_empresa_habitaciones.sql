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