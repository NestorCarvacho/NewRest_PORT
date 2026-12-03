namespace SGH.Domain.Organizacion.Interfaces;

public sealed record DepartamentoFila(
    int Id,
    string Nombre,
    bool IsActive,
    int DivisionId,
    string? DivisionNombre,
    int? UnidadNegocioId,
    string? UnidadNegocioNombre);

public sealed record DepartamentoDetalle(
    int Id,
    string Nombre,
    bool IsActive,
    int DivisionId,
    int UnidadNegocioId);

public sealed record DepartamentoGuardar(
    int Id,
    string Nombre,
    bool IsActive,
    int DivisionId,
    int UsuarioId);

public interface IConsultaDepartamentos
{
    Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken);

    Task<IReadOnlyList<DepartamentoFila>> ListarAsync(
        int mineraId,
        int? unidadNegocioId,
        int? divisionId,
        bool? soloActivos,
        CancellationToken cancellationToken);

    Task<DepartamentoDetalle?> ObtenerAsync(int id, CancellationToken cancellationToken);
}

public interface IComandoDepartamentos
{
    Task<(bool Ok, string? Mensaje)> GuardarAsync(DepartamentoGuardar datos, CancellationToken cancellationToken);

    Task<(bool Ok, string? Mensaje)> EliminarAsync(int id, CancellationToken cancellationToken);
}