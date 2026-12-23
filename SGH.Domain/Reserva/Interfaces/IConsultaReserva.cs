using SGH.Domain.Reserva.Entities;

namespace SGH.Domain.Reserva.Interfaces;

public interface IConsultaReserva
{
    Task<IReadOnlyList<ReservaListada>> BuscarAsync(FiltroReserva filtro, CancellationToken cancellationToken);

    Task<CatalogoReserva> ObtenerCatalogoAsync(int empresaMandanteId, int campamentoId, CancellationToken cancellationToken);

    Task<bool> ReservaEstaEnCampamentoAsync(int reservaId, int campamentoId, CancellationToken cancellationToken);

    Task<bool> ReservaEstaEnCampamentoMasivoAsync(object reservaId, int campamentoId, CancellationToken cancellationToken);

    Task<string?> ValidarCupoHabitacionAsync(
        int reservaId,
        int habitacionId,
        DateTime fechaLlegada,
        DateTime? fechaSalida,
        int turnoId,
        int empresaMandanteId,
        int campamentoId,
        CancellationToken cancellationToken);

    Task<int?> BuscarConflictoPasajeroHabitacionAsync(
        int reservaId,
        int pasajeroId,
        int habitacionId,
        DateTime fechaLlegada,
        DateTime? fechaSalida,
        int campamentoId,
        CancellationToken cancellationToken);
}
