CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_generar_reservas
    @SolicitudId int,
    @EmpresaMandanteId int,
    @CampamentoId int,
    @UsuarioId int,
    @PrimeraReservaId int OUTPUT
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-11-23
    --  description: Genera las reservas para una solicitud de alojamiento.
    --======================================================
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @Bloqueo int;
        DECLARE @Recurso nvarchar(255) = CONCAT('SGH_Solicitud_Habitacion_', @CampamentoId);
        EXEC @Bloqueo = sys.sp_getapplock @Resource = @Recurso, @LockMode = 'Exclusive',
            @LockOwner = 'Transaction', @LockTimeout = 10000;
        IF @Bloqueo < 0
            THROW 51055, 'No se pudo bloquear la generación de reservas. Intente nuevamente.', 1;
        DECLARE @Estado nvarchar(450), @ConTurno bit, @TurnoId int, @Detalle51056 nvarchar(500);
        SELECT @Estado = Estado, @ConTurno = ConSistemaTurno, @TurnoId = TurnoId
        FROM dbo.SolicitudesAlojamiento WITH (UPDLOCK, HOLDLOCK)
        WHERE Id = @SolicitudId AND EmpresaMandanteId = @EmpresaMandanteId AND CampamentoId = @CampamentoId;
        IF @Estado IS NULL
            THROW 51030, 'La solicitud no existe en el campamento de la sesión.', 1;
        IF @Estado <> 'P'
            THROW 51049, 'Solo se pueden generar reservas de una solicitud pendiente.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.PasajerosSolicitudAlojamiento WHERE SolicitudAlojamientoId = @SolicitudId)
            THROW 51050, 'Agregue al menos un pasajero o cupo antes de generar reservas.', 1;
        IF EXISTS (SELECT 1 FROM dbo.PasajerosSolicitudAlojamiento WHERE SolicitudAlojamientoId = @SolicitudId AND HabitacionId IS NULL)
            THROW 51051, 'Asigne una habitación a todos los pasajeros antes de generar reservas.', 1;
        IF @ConTurno = 1 AND NOT EXISTS (
            SELECT 1 FROM dbo.Turnos WHERE Id = @TurnoId AND DiasTrabajados > 0 AND DiasLibres >= 0)
            THROW 51052, 'El turno de la solicitud no tiene una duración válida.', 1;

        EXEC dbo.he_sp_solicitud_asegurar_periodo
            @SolicitudId = @SolicitudId,
            @EmpresaMandanteId = @EmpresaMandanteId,
            @CampamentoId = @CampamentoId,
            @UsuarioId = @UsuarioId;

        DECLARE @Disponibles TABLE (
            pabellonId int, pabellonName nvarchar(100), moduloId int, moduloName nvarchar(100),
            habitacionId int, habitacionName nvarchar(100), totalCamas int, sexo nvarchar(100),
            tipoInstalacion nvarchar(100), StandardHabitacion nvarchar(100),
            areaEmpresaContratista int, cantidadCamasAsignadas int, cantidadCamasDisponibles int);
        CREATE TABLE #SGH_SolicitudDisponibles (
            pabellonId int, pabellonName nvarchar(100), moduloId int, moduloName nvarchar(100),
            habitacionId int, habitacionName nvarchar(100), totalCamas int, sexo nvarchar(100),
            tipoInstalacion nvarchar(100), StandardHabitacion nvarchar(100),
            areaEmpresaContratista int, cantidadCamasAsignadas int, cantidadCamasDisponibles int);
        EXEC dbo.he_sp_solicitud_poblar_disponibles @SolicitudId, @EmpresaMandanteId, @CampamentoId;
        ;WITH Unicas AS (
            SELECT d.*,
                ROW_NUMBER() OVER (
                    PARTITION BY d.habitacionId
                    ORDER BY d.cantidadCamasDisponibles DESC, d.areaEmpresaContratista DESC) AS rn
            FROM #SGH_SolicitudDisponibles AS d
        )
        INSERT INTO @Disponibles (
            pabellonId, pabellonName, moduloId, moduloName, habitacionId, habitacionName,
            totalCamas, sexo, tipoInstalacion, StandardHabitacion, areaEmpresaContratista,
            cantidadCamasAsignadas, cantidadCamasDisponibles)
        SELECT pabellonId, pabellonName, moduloId, moduloName, habitacionId, habitacionName,
               totalCamas, sexo, tipoInstalacion, StandardHabitacion, areaEmpresaContratista,
               cantidadCamasAsignadas, cantidadCamasDisponibles
        FROM Unicas
        WHERE rn = 1;
        IF EXISTS (
            SELECT 1
            FROM dbo.PasajerosSolicitudAlojamiento p
            LEFT JOIN @Disponibles d ON d.habitacionId = p.HabitacionId
            WHERE p.SolicitudAlojamientoId = @SolicitudId
            GROUP BY p.HabitacionId, d.habitacionId, d.cantidadCamasDisponibles
            HAVING d.habitacionId IS NULL OR COUNT(*) > d.cantidadCamasDisponibles)
        BEGIN
            SET @Detalle51056 = NULL;
            SELECT TOP (1) @Detalle51056 = CASE
                WHEN d.habitacionId IS NULL THEN
                    CONCAT(
                        N'La habitación asignada ',
                        COALESCE(NULLIF(LTRIM(RTRIM(h.Nombre)), N''), CONCAT(N'Id ', p.HabitacionId)),
                        N' no está disponible para el período o grupo de esta solicitud. Desasígnela y elija una habitación del listado de asignación.')
                ELSE
                    CONCAT(
                        N'La habitación ',
                        COALESCE(d.habitacionName, CONCAT(N'Id ', p.HabitacionId)),
                        N' no tiene cupo suficiente (',
                        CAST(COUNT(*) AS nvarchar(10)),
                        N' pasajero(s) asignados, ',
                        CAST(d.cantidadCamasDisponibles AS nvarchar(10)),
                        N' cama(s) disponibles).')
            END
            FROM dbo.PasajerosSolicitudAlojamiento p
            LEFT JOIN @Disponibles d ON d.habitacionId = p.HabitacionId
            LEFT JOIN dbo.Habitaciones h ON h.Id = p.HabitacionId
            WHERE p.SolicitudAlojamientoId = @SolicitudId
            GROUP BY p.HabitacionId, d.habitacionId, d.habitacionName, d.cantidadCamasDisponibles, h.Nombre
            HAVING d.habitacionId IS NULL OR COUNT(*) > d.cantidadCamasDisponibles;

            IF @Detalle51056 IS NULL OR @Detalle51056 = N''
                SET @Detalle51056 = N'La disponibilidad de las habitaciones cambió. Revise las asignaciones antes de generar reservas.';

            ;THROW 51056, @Detalle51056, 1;
        END

        UPDATE r
        SET r.FechaSalida = COALESCE(r.FechaSalida, r.CheckOut),
            r.Estado = 'F',
            r.FechaActualizacion = GETDATE(),
            r.UsuarioActualizacionId = @UsuarioId
        FROM dbo.Reservas AS r
        INNER JOIN dbo.PasajerosSolicitudAlojamiento AS p ON p.UsuarioPasajeroId = r.PasajeroId
        INNER JOIN dbo.Campamentos AS camp ON camp.Id = r.CampamentoId
        INNER JOIN dbo.Empresas AS emprCamp ON emprCamp.Id = camp.EmpresaMandanteId
        INNER JOIN dbo.Empresas AS e ON e.Id = @EmpresaMandanteId AND emprCamp.MineraId = e.MineraId
        WHERE p.SolicitudAlojamientoId = @SolicitudId
          AND r.CheckOut IS NOT NULL
          AND r.Estado = 'A';

        DECLARE @Conflictos TABLE (PasajeroId int, PasajeroNombre varchar(1000), ReservaId int, Tipo int);
        INSERT INTO @Conflictos
        EXEC dbo.HAB_ValidaCreacionReserva_Solicitud @SolicitudId = @SolicitudId;
        IF EXISTS (SELECT 1 FROM @Conflictos)
        BEGIN
            DECLARE @Mensaje nvarchar(2048);
            SELECT TOP (1) @Mensaje = CASE WHEN Tipo = 1
                THEN CONCAT(N'El pasajero ', PasajeroNombre, N' ya tiene una reserva para el periodo solicitado. Reserva N', NCHAR(176), N' ', ReservaId, N'.')
                ELSE PasajeroNombre END
            FROM @Conflictos;
            IF @Mensaje IS NULL OR @Mensaje = ''
                SET @Mensaje = 'La validación legada detectó un conflicto de reserva.';
            THROW 51053, @Mensaje, 1;
        END

        EXEC dbo.RES_CreaReserva @solicitudId = @SolicitudId, @usuarioCreacionId = @UsuarioId,
            @ret = @PrimeraReservaId OUTPUT;
        IF ISNULL(@PrimeraReservaId, 0) <= 0 OR NOT EXISTS (
            SELECT 1 FROM dbo.Reservas WHERE Id = @PrimeraReservaId AND SolicitudAlojamientoId = @SolicitudId)
            THROW 51054, 'El procedimiento legado no devolvió una reserva válida.', 1;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
