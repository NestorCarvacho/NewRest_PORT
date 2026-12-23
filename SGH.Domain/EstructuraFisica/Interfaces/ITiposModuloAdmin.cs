namespace SGH.Domain.EstructuraFisica.Interfaces;

public sealed record TipoModuloFila(
    int Id,
    string Nombre,
    int EmpresaMandanteId,
    string? EmpresaMandanteNombre,
    bool IsEditable,
    bool IsActive);

public sealed record TipoModuloDetalle(
    int Id,
    string Nombre,
    int EmpresaMandanteId,
    string? EmpresaMandanteNombre,
    bool IsEditable,
    bool IsActive);

public sealed record TipoModuloGuardar(
    int Id,
    string Nombre,
    int EmpresaMandanteId,
    bool IsEditable,
    bool IsActive,
    int UsuarioId,
    int MineraId);

public interface IConsultaTiposModuloMantenimiento
{
    Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken);

    Task<IReadOnlyList<TipoModuloFila>> ListarAsync(
        int mineraId,
        int? empresaMandanteId,
        string? nombre,
        bool? soloActivos,
        CancellationToken cancellationToken);

    Task<TipoModuloDetalle?> ObtenerAsync(int id, int mineraId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MandanteOpcion>> ListarMandantesAsync(int mineraId, CancellationToken cancellationToken);
}

public interface IComandoTiposModuloMantenimiento
{
    Task<(bool Ok, string? Mensaje, int? Id)> GuardarAsync(TipoModuloGuardar datos, CancellationToken cancellationToken);

    Task<(bool Ok, string? Mensaje)> EliminarAsync(int id, int mineraId, int usuarioId, CancellationToken cancellationToken);
}