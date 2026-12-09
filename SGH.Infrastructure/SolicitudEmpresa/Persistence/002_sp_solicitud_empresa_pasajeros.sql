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