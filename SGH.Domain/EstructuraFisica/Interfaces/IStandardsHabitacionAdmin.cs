namespace SGH.Domain.EstructuraFisica.Interfaces;

public sealed record StandardHabitacionFila(
    int Id,
    string Nombre,
    int EmpresaMandanteId,
    string? EmpresaMandanteNombre,
    bool IsEditable,
    bool IsActive);

public sealed record StandardHabitacionDetalle(
    int Id,
    string Nombre,
    int EmpresaMandanteId,
    string? EmpresaMandanteNombre,
    bool IsEditable,
    bool IsActive);

public sealed record StandardHabitacionGuardar(
    int Id,
    string Nombre,
    int EmpresaMandanteId,
    bool IsEditable,
    bool IsActive,
    int UsuarioId,
    int MineraId);

public sealed record CampamentoOpcion(int Id, string Nombre);

public interface IConsultaStandardsHabitacionMantenimiento
{
    Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken);

    Task<IReadOnlyList<StandardHabitacionFila>> ListarAsync(
        int mineraId,
        int? empresaMandanteId,
        int? campamentoId,
        string? nombre,
        bool? soloActivos,
        CancellationToken cancellationToken);

    Task<StandardHabitacionDetalle?> ObtenerAsync(int id, int mineraId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MandanteOpcion>> ListarMandantesAsync(int mineraId, CancellationToken cancellationToken);

    Task<IReadOnlyList<CampamentoOpcion>> ListarCampamentosAsync(
        int mineraId,
        int? empresaMandanteId,
        CancellationToken cancellationToken);
}

public interface IComandoStandardsHabitacionMantenimiento
{
    Task<(bool Ok, string? Mensaje, int? Id)> GuardarAsync(StandardHabitacionGuardar datos, CancellationToken cancellationToken);

    Task<(bool Ok, string? Mensaje)> EliminarAsync(int id, int mineraId, int usuarioId, CancellationToken cancellationToken);
}