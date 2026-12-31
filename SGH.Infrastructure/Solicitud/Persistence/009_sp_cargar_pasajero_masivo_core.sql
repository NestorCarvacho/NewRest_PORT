/*
    Regla de carga masiva por fila (port desde SOL_GuardaPasajeroSolicitudAlojamientoMasivo).
    Usado por he_sp_solicitud_cargar_pasajero (una fila) y he_sp_solicitud_cargar_pasajeros_bulk (TVP).
    No abre transacción: la envuelve el llamador.
    Lecturas con WITH (NOLOCK), convención HOTELDB / legado.
*/
CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_cargar_pasajero_masivo_core
    @Rut varchar(25),
    @TipoIdentificador varchar(10),
    @Nombres varchar(100),
    @Apellidos varchar(100),
    @Solicitud int,
    @Usuario int,
    @Genero varchar(10),
    @Ret int OUTPUT,
    @Mensaje varchar(1000) OUTPUT,
    @ModoBulk bit = 0,
    @BulkPasajeroId int = NULL,
    @BulkGrupoEmpresaPasajero int = NULL,
    @BulkEmpresaContratistaPasajero int = NULL,
    @BulkEmpresaContratistaSolicitud int = NULL,
    @BulkEmpresaMandante int = NULL,
    @BulkFechaCheckIn datetime = NULL,
    @BulkFechaCheckOut datetime = NULL,
    @BulkGrupoEmpresa int = NULL,
    @BulkCampamento int = NULL,
    @BulkYaEnSolicitud bit = NULL,
    @BulkConflictoReservaId int = NULL,
    @BulkConflictoCampamento nvarchar(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SET @Ret = 0;
    SET @Mensaje = NULL;

    CREATE TABLE #ReservasExistentes (
        Id INT,
        Nombre NVARCHAR(255)
    );

    DECLARE @empresaMandante int;
    DECLARE @empresaContratistaSolicitud int;
    DECLARE @grupoEmpresaPasajero int;
    DECLARE @empresaContratistaPasajero int;
    DECLARE @fechaCheckIn datetime;
    DECLARE @fechaCheckOut datetime;
    DECLARE @pasajeroId int;
    DECLARE @grupoEmpresa int;
    DECLARE @idNuevoPasajero int;
    DECLARE @campamento int;

    IF @ModoBulk = 1
    BEGIN
        SET @empresaMandante = @BulkEmpresaMandante;
        SET @fechaCheckIn = @BulkFechaCheckIn;
        SET @fechaCheckOut = @BulkFechaCheckOut;
        SET @grupoEmpresa = @BulkGrupoEmpresa;
        SET @campamento = @BulkCampamento;
        SET @empresaContratistaSolicitud = @BulkEmpresaContratistaSolicitud;
        SET @pasajeroId = NULLIF(@BulkPasajeroId, 0);
        SET @grupoEmpresaPasajero = @BulkGrupoEmpresaPasajero;
        SET @empresaContratistaPasajero = @BulkEmpresaContratistaPasajero;
    END
    ELSE
    BEGIN
        SELECT @empresaMandante = EmpresaMandanteId,
               @fechaCheckIn = FechaCheckIn,
               @fechaCheckOut = FechaCheckOut,
               @grupoEmpresa = AreaEmpresaSolicitanteId,
               @campamento = CampamentoId
        FROM dbo.SolicitudesAlojamiento WITH (NOLOCK)
        WHERE Id = @Solicitud;

        SELECT TOP (1) @pasajeroId = Id, @grupoEmpresaPasajero = AreaEmpresaContratistaId
        FROM dbo.Usuarios WITH (NOLOCK)
        WHERE EmpresaMandanteId = @empresaMandante
          AND Rut = @Rut
          AND IsActive = 1;
    END

    IF (@pasajeroId IS NOT NULL)
    BEGIN
        IF NOT EXISTS (
            SELECT 1 FROM dbo.PerfilesUsuario WITH (NOLOCK)
            WHERE EmpresaMandanteId = @empresaMandante AND usuarioRut = @Rut AND PerfilId = 2)
        BEGIN
            INSERT INTO dbo.PerfilesUsuario (
                usuarioId, perfilId, usuarioRut, campamentoId, empresaMandanteId,
                fechaCreacion, usuarioCreacionId, IsActive)
            VALUES (@pasajeroId, 2, @Rut, @campamento, @empresaMandante, GETDATE(), @Usuario, 1);
        END

        IF @ModoBulk = 0 OR @BulkEmpresaContratistaPasajero IS NULL
            SELECT TOP (1) @empresaContratistaPasajero = EmpresaId FROM dbo.AreasEmpresa WITH (NOLOCK) WHERE Id = @grupoEmpresaPasajero;
        IF @ModoBulk = 0 OR @BulkEmpresaContratistaSolicitud IS NULL
            SELECT TOP (1) @empresaContratistaSolicitud = EmpresaId FROM dbo.AreasEmpresa WITH (NOLOCK) WHERE Id = @grupoEmpresa;

        IF (@ModoBulk = 1 AND @BulkYaEnSolicitud = 1)
            OR (@ModoBulk = 0 AND EXISTS (
            SELECT 1 FROM dbo.PasajerosSolicitudAlojamiento WITH (NOLOCK)
            WHERE SolicitudAlojamientoId = @Solicitud AND UsuarioPasajeroId = @pasajeroId))
        BEGIN
            SET @Ret = 1;
            SET @Mensaje = N'OK';

            UPDATE dbo.Usuarios
            SET Nombre = @Nombres,
                Apellidos = @Apellidos,
                FechaActualizacion = GETDATE(),
                UsuarioActualizacionId = @Usuario,
                Genero = SUBSTRING(@Genero, 1, 1)
            WHERE Id = @pasajeroId;
        END
        ELSE IF (@ModoBulk = 0 OR @BulkYaEnSolicitud = 0)
        BEGIN
            DECLARE @RutPasajero varchar(20) = @Rut;
            DECLARE @MineraId int;

            IF @ModoBulk = 1 AND @BulkConflictoReservaId IS NOT NULL
            BEGIN
                IF @BulkConflictoReservaId > 0
                    INSERT INTO #ReservasExistentes (Id, Nombre)
                    VALUES (@BulkConflictoReservaId, @BulkConflictoCampamento);
            END
            ELSE
            BEGIN
                SELECT @MineraId = MineraId FROM dbo.Empresas WITH (NOLOCK) WHERE Id = @empresaMandante;

                INSERT INTO #ReservasExistentes (Id, Nombre)
                SELECT r.Id, c.Nombre
                FROM dbo.Reservas r WITH (NOLOCK)
                INNER JOIN dbo.Habitaciones h WITH (NOLOCK) ON h.Id = r.HabitacionId
                INNER JOIN dbo.Modulos m WITH (NOLOCK) ON m.Id = h.ModuloId
                INNER JOIN dbo.Pabellones p WITH (NOLOCK) ON p.Id = m.PabellonId
                LEFT JOIN dbo.Campamentos c WITH (NOLOCK) ON p.CampamentoId = c.Id
                WHERE r.PasajeroId IN (SELECT Id FROM dbo.Usuarios WITH (NOLOCK) WHERE Rut = @RutPasajero)
                  AND r.CampamentoId IN (
                      SELECT Id FROM dbo.Campamentos WITH (NOLOCK)
                      WHERE EmpresaMandanteId IN (SELECT Id FROM dbo.Empresas WITH (NOLOCK) WHERE MineraId = @MineraId))
                  AND r.Estado = 'A'
                  AND (
                        (@fechaCheckOut IS NOT NULL AND (
                            (r.FechaLlegada <= @fechaCheckIn AND r.FechaSalida > @fechaCheckIn AND r.FechaSalida <= @fechaCheckOut) OR
                            ((r.FechaLlegada >= @fechaCheckIn AND r.FechaLlegada < @fechaCheckOut) AND r.FechaSalida >= @fechaCheckOut) OR
                            ((r.FechaLlegada >= @fechaCheckIn AND r.FechaLlegada < @fechaCheckOut) AND (r.FechaSalida > @fechaCheckIn AND r.FechaSalida <= @fechaCheckOut)) OR
                            (r.FechaLlegada < @fechaCheckIn AND r.FechaSalida > @fechaCheckOut)))
                        OR ((r.FechaSalida IS NULL AND r.FechaLlegada >= @fechaCheckIn) AND (r.FechaLlegada < @fechaCheckOut))
                        OR (r.FechaSalida IS NULL AND r.FechaLlegada <= @fechaCheckIn)
                        OR (@fechaCheckOut IS NULL AND (r.FechaLlegada <= @fechaCheckIn AND r.FechaSalida > @fechaCheckIn))
                        OR (@fechaCheckOut IS NULL AND (r.FechaLlegada > @fechaCheckIn))
                        OR (@fechaCheckOut IS NULL AND r.FechaSalida IS NULL)
                      );
            END

            IF NOT EXISTS (SELECT 1 FROM #ReservasExistentes)
            BEGIN
                INSERT INTO dbo.PasajerosSolicitudAlojamiento (
                    SolicitudAlojamientoId, UsuarioPasajeroId, CheckIn, CheckOut, FechaCreacion, UsuarioCreacionId)
                VALUES (@Solicitud, @pasajeroId, @fechaCheckIn, @fechaCheckOut, GETDATE(), @Usuario);

                SET @Ret = SCOPE_IDENTITY();
                SET @Mensaje = N'OK';

                UPDATE dbo.Usuarios
                SET Nombre = @Nombres,
                    Apellidos = @Apellidos,
                    FechaActualizacion = GETDATE(),
                    UsuarioActualizacionId = @Usuario,
                    Genero = SUBSTRING(@Genero, 1, 1)
                WHERE Id = @pasajeroId;

                IF (@Ret > 0)
                BEGIN
                    DECLARE @empresaMandantePasajero int;
                    DECLARE @salida int;

                    SELECT @empresaMandantePasajero = EmpresaMandanteId FROM dbo.Usuarios WITH (NOLOCK) WHERE Id = @pasajeroId;
                    IF @ModoBulk = 0
                        SELECT @campamento = CampamentoId FROM dbo.SolicitudesAlojamiento WITH (NOLOCK) WHERE Id = @Solicitud;

                    EXEC @salida = dbo.HAB_ObtieneHabitacionesDisponibles_PreAsignadaUsuario
                        @pasajeroId, @fechaCheckIn, @fechaCheckOut, @empresaMandantePasajero, @campamento, N'S';

                    IF (@salida IS NOT NULL AND @salida > 0)
                    BEGIN
                        UPDATE dbo.PasajerosSolicitudAlojamiento
                        SET HabitacionId = @salida
                        WHERE Id = @Ret;
                    END
                END
            END
            ELSE
            BEGIN
                DECLARE @IdReservaExistente int;
                DECLARE @NombreCampamento varchar(200);
                DECLARE @descPasajero varchar(1000);

                SELECT TOP (1) @IdReservaExistente = Id, @NombreCampamento = Nombre FROM #ReservasExistentes;

                SET @Ret = -1;
                SELECT @descPasajero = Rut + N' | ' + Nombre + N' ' + Apellidos FROM dbo.Usuarios WITH (NOLOCK) WHERE Id = @pasajeroId;
                SET @Mensaje = @descPasajero + N'. Pasajero ya cuenta con reservas para el periodo. Reserva #'
                    + CONVERT(varchar(20), @IdReservaExistente) + N' | Campamento ' + @NombreCampamento;
            END
        END

        IF (@empresaContratistaPasajero != @empresaContratistaSolicitud)
        BEGIN
            UPDATE dbo.Usuarios
            SET EmpresaContratistaId = @empresaContratistaSolicitud,
                AreaEmpresaContratistaId = @grupoEmpresa,
                FechaActualizacion = GETDATE(),
                UsuarioActualizacionId = @Usuario
            WHERE Id = @pasajeroId;
        END

        IF (@grupoEmpresaPasajero != @grupoEmpresa)
        BEGIN
            UPDATE dbo.Usuarios
            SET AreaEmpresaContratistaId = @grupoEmpresa,
                FechaActualizacion = GETDATE(),
                UsuarioActualizacionId = @Usuario
            WHERE Id = @pasajeroId;
        END
    END
    ELSE
    BEGIN
        DECLARE @campamentoId int = @campamento;
        IF @ModoBulk = 0
            SELECT @campamentoId = CampamentoId FROM dbo.SolicitudesAlojamiento WITH (NOLOCK) WHERE Id = @Solicitud;

        INSERT INTO dbo.Usuarios (
            Rut, Nombre, Apellidos, PerfilId, IsActive, EmpresaMandanteId, AreaEmpresaContratistaId,
            FechaCreacion, UsuarioCreacionId, ResponsableReserva, ReservaUbicaciones, TipoIdentificador, Genero)
        VALUES (
            @Rut, @Nombres, @Apellidos, 2, 1, @empresaMandante, @grupoEmpresa, GETDATE(), @Usuario,
            0, 0, @TipoIdentificador, SUBSTRING(@Genero, 1, 1));

        SET @idNuevoPasajero = SCOPE_IDENTITY();

        INSERT INTO dbo.PerfilesUsuario (
            usuarioId, perfilId, usuarioRut, campamentoId, empresaMandanteId,
            fechaCreacion, usuarioCreacionId, IsActive)
        VALUES (@idNuevoPasajero, 2, @Rut, @campamentoId, @empresaMandante, GETDATE(), @Usuario, 1);

        INSERT INTO dbo.PasajerosSolicitudAlojamiento (
            SolicitudAlojamientoId, UsuarioPasajeroId, CheckIn, CheckOut, FechaCreacion, UsuarioCreacionId)
        VALUES (@Solicitud, @idNuevoPasajero, @fechaCheckIn, @fechaCheckOut, GETDATE(), @Usuario);

        SET @Ret = SCOPE_IDENTITY();
        SET @Mensaje = N'OK';
    END

    IF @@ERROR <> 0
        SET @Ret = -1;
END
GO