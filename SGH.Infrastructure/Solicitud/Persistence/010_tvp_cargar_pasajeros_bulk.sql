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