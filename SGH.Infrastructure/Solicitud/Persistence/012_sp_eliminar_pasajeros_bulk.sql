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