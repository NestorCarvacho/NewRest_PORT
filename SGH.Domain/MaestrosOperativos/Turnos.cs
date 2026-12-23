namespace SGH.Domain.MaestrosOperativos;

public sealed record Turno(
    int Id,
    string Nombre,
    int EmpresaMandanteId,
    int DiasTrabajados,
    int DiasLibres,
    int? SabanasProgramados,
    int TipoTurnoTabla,
    string TipoTurno,
    bool IsActive);

public sealed record TurnoGuardar(
    int Id,
    int EmpresaMandanteId,
    int UsuarioId,
    string Nombre,
    int DiasTrabajados,
    int DiasLibres,
    int? SabanasProgramados,
    int TipoTurnoTabla,
    string TipoTurno,
    bool IsActive);

public interface IAdministracionTurnos
{
    Task<IReadOnlyList<Turno>> ListarAsync(
        int empresaMandanteId,
        string? nombre,
        bool incluirInactivos,
        CancellationToken cancellationToken);
    Task<Turno?> ObtenerAsync(int id, int empresaMandanteId, CancellationToken cancellationToken);
    Task<int> GuardarAsync(TurnoGuardar turno, CancellationToken cancellationToken);
    Task EliminarAsync(int id, int empresaMandanteId, CancellationToken cancellationToken);
}
