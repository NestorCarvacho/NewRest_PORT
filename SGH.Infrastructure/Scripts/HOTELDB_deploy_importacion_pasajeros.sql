/*
================================================================================
  HOTELDB — Solicitud pasajeros: importación bulk + eliminación bulk
  Ejecutar este archivo completo una vez en HOTELDB (SSMS / sqlcmd).

  Orden: 007 → 008 → 009 → 006 → 010 → 011 (índices) → 012 (eliminar lote).
  Idempotente.

  Medición import: Scripts/QA_importacion_perf_medicion.sql
================================================================================
*/
SET NOCOUNT ON;
GO

/******************************************************************************
 * Solicitud/Persistence/007_sp_solicitud_asegurar_periodo.sql
 ******************************************************************************/
CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_asegurar_periodo
    @SolicitudId int,
    @EmpresaMandanteId int,
    @CampamentoId int,
    @UsuarioId int = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @FechaCheckIn datetime, @FechaCheckOut datetime, @ConTurno bit, @TurnoId int;

    SELECT @FechaCheckIn = FechaCheckIn, @FechaCheckOut = FechaCheckOut,
           @ConTurno = ConSistemaTurno, @TurnoId = TurnoId
    FROM dbo.SolicitudesAlojamiento
    WHERE Id = @SolicitudId
      AND EmpresaMandanteId = @EmpresaMandanteId
      AND CampamentoId = @CampamentoId;

    IF @FechaCheckIn IS NULL OR @FechaCheckOut IS NOT NULL
        RETURN;

    DECLARE @Dias int = NULL;
    IF @ConTurno = 1 AND @TurnoId IS NOT NULL
        SELECT @Dias = DiasTrabajados FROM dbo.Turnos WHERE Id = @TurnoId;

    SET @FechaCheckOut = DATEADD(
        day,
        CASE WHEN @Dias IS NOT NULL AND @Dias > 0 THEN @Dias - 1 ELSE 0 END,
        CAST(CAST(@FechaCheckIn AS date) AS datetime));

    UPDATE dbo.SolicitudesAlojamiento
    SET FechaCheckOut = @FechaCheckOut,
        FechaActualizacion = GETDATE(),
        UsuarioActualizacionId = COALESCE(@UsuarioId, UsuarioActualizacionId)
    WHERE Id = @SolicitudId
      AND EmpresaMandanteId = @EmpresaMandanteId
      AND CampamentoId = @CampamentoId
      AND FechaCheckOut IS NULL;
END
GO
/******************************************************************************
 * Solicitud/Persistence/008_sp_reserva_finalizar_checkout.sql
 ******************************************************************************/
/*
    Reservas con check-out operativo deben salir de Estado 'A' para que
    SOL_GuardaPasajeroSolicitudAlojamientoMasivo no las trate como activas.
*/
CREATE OR ALTER PROCEDURE dbo.he_sp_reserva_finalizar_checkout
    @ReservaId int = NULL,
    @EmpresaMandanteId int = NULL,
    @IdentificadorRut varchar(25) = NULL,
    @UsuarioId int = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @RutNorm varchar(25) = NULL;
    IF @IdentificadorRut IS NOT NULL
        SET @RutNorm = REPLACE(REPLACE(REPLACE(UPPER(RTRIM(@IdentificadorRut)), '.', ''), '-', ''), ' ', '');

    UPDATE r
    SET r.FechaSalida = COALESCE(r.FechaSalida, r.CheckOut),
        r.Estado = 'F',
        r.FechaActualizacion = GETDATE(),
        r.UsuarioActualizacionId = COALESCE(@UsuarioId, r.UsuarioActualizacionId)
    FROM dbo.Reservas AS r
    INNER JOIN dbo.Campamentos AS camp WITH (NOLOCK) ON camp.Id = r.CampamentoId
    INNER JOIN dbo.Empresas AS emprCamp WITH (NOLOCK) ON emprCamp.Id = camp.EmpresaMandanteId
    INNER JOIN dbo.Empresas AS emprSesion WITH (NOLOCK) ON emprSesion.Id = @EmpresaMandanteId
    WHERE r.CheckOut IS NOT NULL
      AND r.Estado = 'A'
      AND (@ReservaId IS NULL OR r.Id = @ReservaId)
      AND emprCamp.MineraId = emprSesion.MineraId
      AND (@RutNorm IS NULL OR EXISTS (
            SELECT 1
            FROM dbo.Usuarios AS u WITH (NOLOCK)
            WHERE u.Id = r.PasajeroId
              AND REPLACE(REPLACE(REPLACE(UPPER(RTRIM(ISNULL(u.Rut, ''))), '.', ''), '-', ''), ' ', '') = @RutNorm
      ));
END
GO
/******************************************************************************
 * Solicitud/Persistence/009_sp_cargar_pasajero_masivo_core.sql
 ******************************************************************************/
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
/******************************************************************************
 * Solicitud/Persistence/006_sp_cargar_pasajero.sql
 ******************************************************************************/
CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_cargar_pasajero
    @SolicitudId int,
    @EmpresaMandanteId int,
    @CampamentoId int,
    @UsuarioId int,
    @Identificador varchar(25),
    @TipoIdentificador varchar(10),
    @Nombres varchar(100),
    @Apellidos varchar(100),
    @Genero varchar(10),
    @PeriodoYaAsegurado bit = 0,
    @Ret int OUTPUT,
    @Mensaje varchar(1000) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @Estado nvarchar(450);
    SELECT @Estado = Estado
    FROM dbo.SolicitudesAlojamiento WITH (NOLOCK)
    WHERE Id = @SolicitudId AND EmpresaMandanteId = @EmpresaMandanteId AND CampamentoId = @CampamentoId;
    IF @Estado IS NULL
        THROW 51030, 'La solicitud no existe en el campamento de la sesión.', 1;
    IF @Estado IN ('R', 'A')
        THROW 51043, 'No se pueden modificar los pasajeros de una solicitud reservada o anulada.', 1;

    /* he_sp_solicitud_asegurar_periodo: una vez por importación en C# (@PeriodoYaAsegurado = 1). */
    IF @PeriodoYaAsegurado = 0
        EXEC dbo.he_sp_solicitud_asegurar_periodo
            @SolicitudId = @SolicitudId,
            @EmpresaMandanteId = @EmpresaMandanteId,
            @CampamentoId = @CampamentoId,
            @UsuarioId = @UsuarioId;

    EXEC dbo.he_sp_reserva_finalizar_checkout
        @EmpresaMandanteId = @EmpresaMandanteId,
        @IdentificadorRut = @Identificador,
        @UsuarioId = @UsuarioId;

    BEGIN TRY
        BEGIN TRANSACTION;
        EXEC dbo.he_sp_solicitud_cargar_pasajero_masivo_core
            @Rut = @Identificador,
            @TipoIdentificador = @TipoIdentificador,
            @Nombres = @Nombres,
            @Apellidos = @Apellidos,
            @Solicitud = @SolicitudId,
            @Usuario = @UsuarioId,
            @Genero = @Genero,
            @Ret = @Ret OUTPUT,
            @Mensaje = @Mensaje OUTPUT;
        IF @Ret IS NULL
            THROW 51048, 'La carga masiva no devolvió un resultado válido.', 1;
        IF @Ret <= 0
        BEGIN
            ROLLBACK TRANSACTION;
            RETURN;
        END
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
/******************************************************************************
 * Solicitud/Persistence/010_tvp_cargar_pasajeros_bulk.sql
 ******************************************************************************/
/*
    Carga masiva: una invocación con todas las filas (TVP).
    Precálculo set-based (checkout único, conflictos de reserva, hints por fila) + core por fila.
    Ejecutar 009 (core), 007/008, luego 006 y este script.
*/
IF TYPE_ID(N'dbo.TvpFilaCargaPasajeroSolicitud') IS NULL
BEGIN
    CREATE TYPE dbo.TvpFilaCargaPasajeroSolicitud AS TABLE
    (
        NumeroFila int NOT NULL,
        Identificador varchar(25) NOT NULL,
        TipoIdentificador varchar(10) NOT NULL,
        Nombres varchar(100) NOT NULL,
        Apellidos varchar(100) NOT NULL,
        Genero varchar(10) NOT NULL,
        PRIMARY KEY CLUSTERED (NumeroFila)
    );
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_reserva_finalizar_checkout_importacion
    @EmpresaMandanteId int,
    @UsuarioId int = NULL,
    @Filas dbo.TvpFilaCargaPasajeroSolicitud READONLY
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM @Filas)
        RETURN;

    ;WITH Ruts AS (
        SELECT DISTINCT
            REPLACE(REPLACE(REPLACE(UPPER(RTRIM(Identificador)), '.', ''), '-', ''), ' ', '') AS RutNorm
        FROM @Filas
        WHERE Identificador IS NOT NULL AND LTRIM(RTRIM(Identificador)) <> N''
    )
    UPDATE r
    SET r.FechaSalida = COALESCE(r.FechaSalida, r.CheckOut),
        r.Estado = 'F',
        r.FechaActualizacion = GETDATE(),
        r.UsuarioActualizacionId = COALESCE(@UsuarioId, r.UsuarioActualizacionId)
    FROM dbo.Reservas AS r
    INNER JOIN dbo.Campamentos AS camp WITH (NOLOCK) ON camp.Id = r.CampamentoId
    INNER JOIN dbo.Empresas AS emprCamp WITH (NOLOCK) ON emprCamp.Id = camp.EmpresaMandanteId
    INNER JOIN dbo.Empresas AS emprSesion WITH (NOLOCK) ON emprSesion.Id = @EmpresaMandanteId
    INNER JOIN dbo.Usuarios AS u WITH (NOLOCK) ON u.Id = r.PasajeroId
    INNER JOIN Ruts AS rt ON REPLACE(REPLACE(REPLACE(UPPER(RTRIM(ISNULL(u.Rut, ''))), '.', ''), '-', ''), ' ', '') = rt.RutNorm
    WHERE r.CheckOut IS NOT NULL
      AND r.Estado = 'A'
      AND emprCamp.MineraId = emprSesion.MineraId;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_cargar_pasajeros_bulk
    @SolicitudId int,
    @EmpresaMandanteId int,
    @CampamentoId int,
    @UsuarioId int,
    @Filas dbo.TvpFilaCargaPasajeroSolicitud READONLY
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Estado nvarchar(450);
    SELECT @Estado = Estado
    FROM dbo.SolicitudesAlojamiento WITH (NOLOCK)
    WHERE Id = @SolicitudId AND EmpresaMandanteId = @EmpresaMandanteId AND CampamentoId = @CampamentoId;
    IF @Estado IS NULL
        THROW 51030, 'La solicitud no existe en el campamento de la sesión.', 1;
    IF @Estado IN ('R', 'A')
        THROW 51043, 'No se pueden modificar los pasajeros de una solicitud reservada o anulada.', 1;

    IF NOT EXISTS (SELECT 1 FROM @Filas)
        RETURN;

    EXEC dbo.he_sp_solicitud_asegurar_periodo
        @SolicitudId = @SolicitudId,
        @EmpresaMandanteId = @EmpresaMandanteId,
        @CampamentoId = @CampamentoId,
        @UsuarioId = @UsuarioId;

    EXEC dbo.he_sp_reserva_finalizar_checkout_importacion
        @EmpresaMandanteId = @EmpresaMandanteId,
        @UsuarioId = @UsuarioId,
        @Filas = @Filas;

    DECLARE @FechaCheckIn datetime, @FechaCheckOut datetime, @GrupoEmpresa int;
    SELECT @FechaCheckIn = FechaCheckIn,
           @FechaCheckOut = FechaCheckOut,
           @GrupoEmpresa = AreaEmpresaSolicitanteId
    FROM dbo.SolicitudesAlojamiento WITH (NOLOCK)
    WHERE Id = @SolicitudId
      AND EmpresaMandanteId = @EmpresaMandanteId
      AND CampamentoId = @CampamentoId;

    DECLARE @EmpresaContratistaSolicitud int;
    SELECT TOP (1) @EmpresaContratistaSolicitud = EmpresaId
    FROM dbo.AreasEmpresa WITH (NOLOCK)
    WHERE Id = @GrupoEmpresa;

    DECLARE @MineraId int;
    SELECT @MineraId = MineraId FROM dbo.Empresas WITH (NOLOCK) WHERE Id = @EmpresaMandanteId;

    CREATE TABLE #CampamentosMinera (Id int NOT NULL PRIMARY KEY);
    INSERT INTO #CampamentosMinera (Id)
    SELECT c.Id
    FROM dbo.Campamentos c WITH (NOLOCK)
    INNER JOIN dbo.Empresas e WITH (NOLOCK) ON e.Id = c.EmpresaMandanteId
    WHERE e.MineraId = @MineraId;

    CREATE TABLE #ConflictosPorRut (
        Rut varchar(25) NOT NULL PRIMARY KEY,
        ReservaId int NOT NULL,
        NombreCampamento nvarchar(255) NULL
    );

    ;WITH Ruts AS (SELECT DISTINCT Identificador AS Rut FROM @Filas),
    OverlapRaw AS (
        SELECT fr.Rut,
               res.Id AS ReservaId,
               camp.Nombre AS NombreCampamento,
               ROW_NUMBER() OVER (PARTITION BY fr.Rut ORDER BY res.Id) AS rn
        FROM Ruts fr
        INNER JOIN dbo.Usuarios u WITH (NOLOCK) ON u.Rut = fr.Rut
        INNER JOIN dbo.Reservas res WITH (NOLOCK) ON res.PasajeroId = u.Id
        INNER JOIN #CampamentosMinera cm ON cm.Id = res.CampamentoId
        INNER JOIN dbo.Habitaciones h WITH (NOLOCK) ON h.Id = res.HabitacionId
        INNER JOIN dbo.Modulos m WITH (NOLOCK) ON m.Id = h.ModuloId
        INNER JOIN dbo.Pabellones p WITH (NOLOCK) ON p.Id = m.PabellonId
        LEFT JOIN dbo.Campamentos camp WITH (NOLOCK) ON camp.Id = p.CampamentoId
        WHERE res.Estado = 'A'
          AND (
                (@FechaCheckOut IS NOT NULL AND (
                    (res.FechaLlegada <= @FechaCheckIn AND res.FechaSalida > @FechaCheckIn AND res.FechaSalida <= @FechaCheckOut) OR
                    ((res.FechaLlegada >= @FechaCheckIn AND res.FechaLlegada < @FechaCheckOut) AND res.FechaSalida >= @FechaCheckOut) OR
                    ((res.FechaLlegada >= @FechaCheckIn AND res.FechaLlegada < @FechaCheckOut) AND (res.FechaSalida > @FechaCheckIn AND res.FechaSalida <= @FechaCheckOut)) OR
                    (res.FechaLlegada < @FechaCheckIn AND res.FechaSalida > @FechaCheckOut)))
                OR ((res.FechaSalida IS NULL AND res.FechaLlegada >= @FechaCheckIn) AND (res.FechaLlegada < @FechaCheckOut))
                OR (res.FechaSalida IS NULL AND res.FechaLlegada <= @FechaCheckIn)
                OR (@FechaCheckOut IS NULL AND (res.FechaLlegada <= @FechaCheckIn AND res.FechaSalida > @FechaCheckIn))
                OR (@FechaCheckOut IS NULL AND (res.FechaLlegada > @FechaCheckIn))
                OR (@FechaCheckOut IS NULL AND res.FechaSalida IS NULL)
              )
    )
    INSERT INTO #ConflictosPorRut (Rut, ReservaId, NombreCampamento)
    SELECT Rut, ReservaId, NombreCampamento
    FROM OverlapRaw
    WHERE rn = 1;

    CREATE TABLE #Prep (
        NumeroFila int NOT NULL PRIMARY KEY,
        PasajeroId int NOT NULL,
        GrupoEmpresaPasajero int NULL,
        EmpresaContratistaPasajero int NULL,
        YaEnSolicitud bit NOT NULL,
        ConflictoReservaId int NULL,
        ConflictoCampamento nvarchar(255) NULL
    );

    INSERT INTO #Prep (
        NumeroFila, PasajeroId, GrupoEmpresaPasajero, EmpresaContratistaPasajero,
        YaEnSolicitud, ConflictoReservaId, ConflictoCampamento)
    SELECT f.NumeroFila,
           ISNULL(u.Id, 0),
           u.AreaEmpresaContratistaId,
           ae_p.EmpresaId,
           CASE WHEN ps.Id IS NOT NULL THEN 1 ELSE 0 END,
           CASE
               WHEN ps.Id IS NOT NULL THEN NULL
               WHEN co.ReservaId IS NOT NULL THEN co.ReservaId
               ELSE 0
           END,
           co.NombreCampamento
    FROM @Filas f
    OUTER APPLY (
        SELECT TOP (1) Id, AreaEmpresaContratistaId
        FROM dbo.Usuarios WITH (NOLOCK)
        WHERE Rut = f.Identificador
          AND EmpresaMandanteId = @EmpresaMandanteId
          AND IsActive = 1
    ) u
    LEFT JOIN dbo.AreasEmpresa ae_p WITH (NOLOCK) ON ae_p.Id = u.AreaEmpresaContratistaId
    LEFT JOIN dbo.PasajerosSolicitudAlojamiento ps WITH (NOLOCK)
        ON ps.SolicitudAlojamientoId = @SolicitudId AND ps.UsuarioPasajeroId = u.Id
    LEFT JOIN #ConflictosPorRut co ON co.Rut = f.Identificador;

    DECLARE @Resultados TABLE
    (
        NumeroFila int NOT NULL,
        CodigoRetorno int NOT NULL,
        Mensaje varchar(1000) NULL
    );

    DECLARE @NumeroFila int,
            @Identificador varchar(25),
            @TipoIdentificador varchar(10),
            @Nombres varchar(100),
            @Apellidos varchar(100),
            @Genero varchar(10);

    DECLARE cur CURSOR LOCAL FAST_FORWARD FOR
        SELECT f.NumeroFila, f.Identificador, f.TipoIdentificador, f.Nombres, f.Apellidos, f.Genero
        FROM @Filas f
        INNER JOIN #Prep p ON p.NumeroFila = f.NumeroFila
        ORDER BY f.NumeroFila;

    OPEN cur;
    FETCH NEXT FROM cur INTO @NumeroFila, @Identificador, @TipoIdentificador, @Nombres, @Apellidos, @Genero;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        DECLARE @Ret int = 0;
        DECLARE @Mensaje varchar(1000) = NULL;

        DECLARE @PasajeroId int, @GrupoPas int, @EmpresaContrPas int, @YaEn bit, @ConfRes int;
        DECLARE @ConfCamp nvarchar(255);
        SELECT @PasajeroId = PasajeroId,
               @GrupoPas = GrupoEmpresaPasajero,
               @EmpresaContrPas = EmpresaContratistaPasajero,
               @YaEn = YaEnSolicitud,
               @ConfRes = ConflictoReservaId,
               @ConfCamp = ConflictoCampamento
        FROM #Prep
        WHERE NumeroFila = @NumeroFila;

        BEGIN TRY
            BEGIN TRANSACTION;

            EXEC dbo.he_sp_solicitud_cargar_pasajero_masivo_core
                @Rut = @Identificador,
                @TipoIdentificador = @TipoIdentificador,
                @Nombres = @Nombres,
                @Apellidos = @Apellidos,
                @Solicitud = @SolicitudId,
                @Usuario = @UsuarioId,
                @Genero = @Genero,
                @Ret = @Ret OUTPUT,
                @Mensaje = @Mensaje OUTPUT,
                @ModoBulk = 1,
                @BulkPasajeroId = @PasajeroId,
                @BulkGrupoEmpresaPasajero = @GrupoPas,
                @BulkEmpresaContratistaPasajero = @EmpresaContrPas,
                @BulkEmpresaContratistaSolicitud = @EmpresaContratistaSolicitud,
                @BulkEmpresaMandante = @EmpresaMandanteId,
                @BulkFechaCheckIn = @FechaCheckIn,
                @BulkFechaCheckOut = @FechaCheckOut,
                @BulkGrupoEmpresa = @GrupoEmpresa,
                @BulkCampamento = @CampamentoId,
                @BulkYaEnSolicitud = @YaEn,
                @BulkConflictoReservaId = @ConfRes,
                @BulkConflictoCampamento = @ConfCamp;

            IF @Ret IS NULL
                THROW 51048, 'La carga masiva no devolvió un resultado válido.', 1;

            IF @Ret <= 0
            BEGIN
                ROLLBACK TRANSACTION;
                INSERT INTO @Resultados (NumeroFila, CodigoRetorno, Mensaje)
                VALUES (@NumeroFila, @Ret, @Mensaje);
            END
            ELSE
            BEGIN
                COMMIT TRANSACTION;
                INSERT INTO @Resultados (NumeroFila, CodigoRetorno, Mensaje)
                VALUES (@NumeroFila, @Ret, @Mensaje);
            END
        END TRY
        BEGIN CATCH
            IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
            INSERT INTO @Resultados (NumeroFila, CodigoRetorno, Mensaje)
            VALUES (@NumeroFila, -1, ERROR_MESSAGE());
        END CATCH;

        FETCH NEXT FROM cur INTO @NumeroFila, @Identificador, @TipoIdentificador, @Nombres, @Apellidos, @Genero;
    END

    CLOSE cur;
    DEALLOCATE cur;

    SELECT NumeroFila, CodigoRetorno, Mensaje
    FROM @Resultados
    ORDER BY NumeroFila;
END
GO
/******************************************************************************
 * Solicitud/Persistence/011_indexes_importacion_pasajeros.sql
 ******************************************************************************/
/*
    Índices de apoyo a importación / carga masiva (idempotente).
    Ejecutar en QA y medir; en producción validar impacto en escrituras antes de aplicar.
*/
SET NOCOUNT ON;

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_Usuarios_EmpresaMandante_Rut_IsActive'
      AND object_id = OBJECT_ID(N'dbo.Usuarios'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Usuarios_EmpresaMandante_Rut_IsActive
    ON dbo.Usuarios (EmpresaMandanteId, Rut, IsActive)
    INCLUDE (Id, AreaEmpresaContratistaId, Nombre, Apellidos, EmpresaContratistaId, Genero);
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_Usuarios_Rut_IsActive'
      AND object_id = OBJECT_ID(N'dbo.Usuarios'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Usuarios_Rut_IsActive
    ON dbo.Usuarios (Rut, IsActive)
    INCLUDE (Id);
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_Reservas_Pasajero_Estado_Campamento'
      AND object_id = OBJECT_ID(N'dbo.Reservas'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Reservas_Pasajero_Estado_Campamento
    ON dbo.Reservas (PasajeroId, Estado, CampamentoId)
    INCLUDE (FechaLlegada, FechaSalida, CheckOut, HabitacionId);
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_PasajerosSolicitud_Solicitud_Usuario'
      AND object_id = OBJECT_ID(N'dbo.PasajerosSolicitudAlojamiento'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_PasajerosSolicitud_Solicitud_Usuario
    ON dbo.PasajerosSolicitudAlojamiento (SolicitudAlojamientoId, UsuarioPasajeroId);
END
GO

PRINT N'011_indexes_importacion_pasajeros: listo.';
GO
/******************************************************************************
 * Solicitud/Persistence/012_sp_eliminar_pasajeros_bulk.sql
 ******************************************************************************/
/*
    Elimina varios registros de PasajerosSolicitudAlojamiento en una transacción.
    @Ids = Id de fila en la solicitud (no UsuarioPasajeroId).
*/
IF TYPE_ID(N'dbo.TvpPasajeroSolicitudId') IS NULL
BEGIN
    CREATE TYPE dbo.TvpPasajeroSolicitudId AS TABLE
    (
        PasajeroSolicitudId int NOT NULL PRIMARY KEY CLUSTERED
    );
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_eliminar_pasajeros_bulk
    @SolicitudId int,
    @EmpresaMandanteId int,
    @CampamentoId int,
    @Ids dbo.TvpPasajeroSolicitudId READONLY
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @Cantidad int = (SELECT COUNT(*) FROM @Ids);
    IF @Cantidad = 0
        RETURN;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Estado nvarchar(450);
        SELECT @Estado = Estado
        FROM dbo.SolicitudesAlojamiento WITH (UPDLOCK, HOLDLOCK)
        WHERE Id = @SolicitudId AND EmpresaMandanteId = @EmpresaMandanteId AND CampamentoId = @CampamentoId;
        IF @Estado IS NULL
            THROW 51030, 'La solicitud no existe en el campamento de la sesión.', 1;
        IF @Estado IN ('R', 'A')
            THROW 51043, 'No se pueden modificar los pasajeros de una solicitud reservada o anulada.', 1;

        DELETE p
        FROM dbo.PasajerosSolicitudAlojamiento AS p
        INNER JOIN @Ids AS i ON i.PasajeroSolicitudId = p.Id
        WHERE p.SolicitudAlojamientoId = @SolicitudId;

        IF @@ROWCOUNT <> @Cantidad
            THROW 51045, 'Uno o más pasajeros no pertenecen a la solicitud o ya fueron eliminados.', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
PRINT N'HOTELDB_deploy_importacion_pasajeros: despliegue terminado.';
SELECT o.name AS Objeto, o.type_desc AS Tipo
FROM sys.objects o
WHERE o.name IN (
    N'he_sp_solicitud_asegurar_periodo',
    N'he_sp_reserva_finalizar_checkout',
    N'he_sp_reserva_finalizar_checkout_importacion',
    N'he_sp_solicitud_cargar_pasajero_masivo_core',
    N'he_sp_solicitud_cargar_pasajero',
    N'he_sp_solicitud_cargar_pasajeros_bulk',
    N'he_sp_solicitud_eliminar_pasajeros_bulk',
    N'TvpFilaCargaPasajeroSolicitud',
    N'TvpPasajeroSolicitudId')
ORDER BY o.name;
GO
