namespace SGH.Domain.EstructuraFisica.Interfaces;

public sealed record CampamentoFila(
    int Id,
    string Nombre,
    int EmpresaMandanteId,
    string? EmpresaMandanteNombre,
    string? Email,
    bool IsActive);

public sealed record CampamentoDetalle(
    int Id,
    string Nombre,
    int EmpresaMandanteId,
    string? EmpresaMandanteNombre,
    string? Email,
    string? Observacion,
    bool IsActive);

public sealed record MandanteOpcion(int Id, string Nombre);

public sealed record CampamentoGuardar(
    int Id,
    string Nombre,
    int EmpresaMandanteId,
    string? Email,
    string? Observacion,
    bool IsActive,
    int UsuarioId,
    int MineraId);

public interface IConsultaCampamentosMantenimiento
{
    Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken);

    Task<IReadOnlyList<CampamentoFila>> ListarAsync(
        int mineraId,
        int? empresaMandanteId,
        string? nombre,
        bool? soloActivos,
        CancellationToken cancellationToken);

    Task<CampamentoDetalle?> ObtenerAsync(int id, int mineraId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MandanteOpcion>> ListarMandantesAsync(int mineraId, CancellationToken cancellationToken);

    Task<bool> PerteneceAMineraAsync(int campamentoId, int mineraId, CancellationToken cancellationToken);
}

public interface IComandoCampamentosMantenimiento
{
    Task<(bool Ok, string? Mensaje, int? Id)> GuardarAsync(CampamentoGuardar datos, CancellationToken cancellationToken);

    Task<(bool Ok, string? Mensaje)> EliminarAsync(int id, int mineraId, int usuarioId, CancellationToken cancellationToken);
}