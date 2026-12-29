/*
    Carga masiva: una invocación con todas las filas (TVP).
    Dentro se llama SOL_GuardaPasajeroSolicitudAlojamientoMasivo por fila (misma regla legado).
    Ejecutar después de 006_sp_cargar_pasajero.sql y 007/008.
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
    FROM dbo.SolicitudesAlojamiento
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
        SELECT NumeroFila, Identificador, TipoIdentificador, Nombres, Apellidos, Genero
        FROM @Filas
        ORDER BY NumeroFila;

    OPEN cur;
    FETCH NEXT FROM cur INTO @NumeroFila, @Identificador, @TipoIdentificador, @Nombres, @Apellidos, @Genero;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        EXEC dbo.he_sp_reserva_finalizar_checkout
            @EmpresaMandanteId = @EmpresaMandanteId,
            @IdentificadorRut = @Identificador,
            @UsuarioId = @UsuarioId;

        DECLARE @Ret int = 0;
        DECLARE @Mensaje varchar(1000) = NULL;

        BEGIN TRY
            BEGIN TRANSACTION;

            DECLARE @ResultadoLegacy TABLE (resultado int, mensaje varchar(1000));
            INSERT INTO @ResultadoLegacy
            EXEC dbo.SOL_GuardaPasajeroSolicitudAlojamientoMasivo
                @rut = @Identificador,
                @tipoIdentificador = @TipoIdentificador,
                @nombres = @Nombres,
                @apellidos = @Apellidos,
                @solicitud = @SolicitudId,
                @usuario = @UsuarioId,
                @genero = @Genero,
                @ret = @Ret OUTPUT;

            SELECT TOP (1) @Mensaje = mensaje FROM @ResultadoLegacy;

            IF @Ret IS NULL
                THROW 51048, 'El procedimiento legado no devolvió un resultado válido.', 1;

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