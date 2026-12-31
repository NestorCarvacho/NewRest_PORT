using SGH.Domain.Aseo;

namespace SGH.Domain.Aseo.Interfaces;

public interface IAseoRepository
{
    Task<IReadOnlyList<AseoListadoFila>> ListarPorUsuarioAsync(
        int campamentoId,
        int empresaMandanteId,
        int usuarioId,
        DateTime fecha,
        CancellationToken ct);

    Task<HabitacionAseoQr?> ObtenerHabitacionQrAsync(
        int campamentoId,
        int empresaMandanteId,
        int habitacionId,
        CancellationToken ct);

    Task<ResultadoAseo> GuardarQrAsync(NuevoAseoQr aseo, CancellationToken ct);
}