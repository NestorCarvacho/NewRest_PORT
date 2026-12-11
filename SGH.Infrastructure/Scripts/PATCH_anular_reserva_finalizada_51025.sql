/*
  Parche: anular reserva en estado F (finalizada).

  Síntoma en app: (51025) La reserva ya está anulada o finalizada.
  Causa: he_sp_reserva_anular antiguo con AND Estado IN ('N', 'F').

  Ejecutar en HOTELDB. Idéntico a Reserva/Persistence/003_sp_reserva_anular.sql.
*/
USE HOTELDB;
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_reserva_anular
    @ReservaId int,
    @EmpresaMandanteId int,
    @CampamentoId int,
    @UsuarioId int
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.Reservas WITH (UPDLOCK, HOLDLOCK)
        WHERE Id = @ReservaId AND CampamentoId = @CampamentoId)
        THROW 51020, 'La reserva no corresponde al campamento.', 1;

    IF EXISTS (
        SELECT 1 FROM dbo.Reservas
        WHERE Id = @ReservaId AND Estado = 'N')
        THROW 51025, 'La reserva ya está anulada.', 1;

    UPDATE dbo.Reservas
    SET Estado = 'N',
        UsuarioActualizacionId = @UsuarioId,
        FechaActualizacion = GETDATE()
    WHERE Id = @ReservaId AND CampamentoId = @CampamentoId;
END
GO