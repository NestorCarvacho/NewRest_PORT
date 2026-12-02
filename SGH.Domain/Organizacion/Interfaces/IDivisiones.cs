namespace SGH.Domain.Organizacion.Interfaces;

public sealed record DivisionFila(
    int Id,
    string Nombre,
    bool IsActive,
    int UnidadNegocioId,
    string? UnidadNegocioNombre);

public sealed record DivisionDetalle(
    int Id,
    string Nombre,
    bool IsActive,
    int UnidadNegocioId);

public sealed record DivisionGuardar(
    int Id,
    string Nombre,
    bool IsActive,
    int UnidadNegocioId,
    int UsuarioId);

public interface IConsultaDivisiones
{
    Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken);

    Task<IReadOnlyList<DivisionFila>> ListarAsync(
        int mineraId,
        int? unidadNegocioId,
        bool? soloActivos,
        string? nombre,
        CancellationToken cancellationToken);

    Task<DivisionDetalle?> ObtenerAsync(int id, CancellationToken cancellationToken);
}

public interface IComandoDivisiones
{
    Task<(bool Ok, string? Mensaje)> GuardarAsync(DivisionGuardar datos, CancellationToken cancellationToken);

    Task<(bool Ok, string? Mensaje)> EliminarAsync(int id, CancellationToken cancellationToken);
}