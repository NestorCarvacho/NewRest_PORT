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