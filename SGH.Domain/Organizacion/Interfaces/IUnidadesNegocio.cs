namespace SGH.Domain.Organizacion.Interfaces;

public sealed record UnidadNegocioFila(int Id, string Nombre, bool IsActive, int? MineraId);

public sealed record UnidadNegocioDetalle(int Id, string Nombre, bool IsActive, int MineraId);

public sealed record UnidadNegocioGuardar(int Id, string Nombre, bool IsActive, int MineraId, int UsuarioId);

public interface IConsultaUnidadesNegocio
{
    Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken);

    Task<IReadOnlyList<UnidadNegocioFila>> ListarAsync(
        int mineraId,
        bool? soloActivos,
        string? nombre,
        CancellationToken cancellationToken);

    Task<UnidadNegocioDetalle?> ObtenerAsync(int id, CancellationToken cancellationToken);
}

public interface IComandoUnidadesNegocio
{
    Task<(bool Ok, string? Mensaje)> GuardarAsync(UnidadNegocioGuardar datos, CancellationToken cancellationToken);

    Task<(bool Ok, string? Mensaje)> EliminarAsync(int id, CancellationToken cancellationToken);
}