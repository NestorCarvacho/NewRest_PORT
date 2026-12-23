namespace SGH.Domain.Empresa.Interfaces;

public sealed record AreaEmpresaFila(
    int Id,
    string Nombre,
    int EmpresaId,
    string? EmpresaNombre,
    int? TurnoId,
    string? TurnoNombre,
    bool IsActive,
    bool AsociadaMandanteSesion);

public sealed record AreaEmpresaDetalle(
    int Id,
    string Nombre,
    int EmpresaId,
    string? EmpresaNombre,
    int? TurnoId,
    string? TurnoNombre,
    bool IsActive,
    bool AsociadaMandanteSesion);

public sealed record AreaEmpresaGuardar(
    int Id,
    string Nombre,
    int EmpresaId,
    int? TurnoId,
    bool IsActive,
    int EmpresaMandanteId,
    int MineraId,
    int UsuarioId,
    bool AsociarMandanteSesion);

public sealed record TurnoAreaCatalogo(int Id, string Nombre);

public interface IConsultaAreasEmpresaAdmin
{
    Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken);

    Task<IReadOnlyList<AreaEmpresaFila>> ListarAsync(
        int mineraId,
        int empresaMandanteId,
        int? empresaId,
        string? nombre,
        bool? soloActivos,
        CancellationToken cancellationToken);

    Task<AreaEmpresaDetalle?> ObtenerAsync(int id, int mineraId, int empresaMandanteId, CancellationToken cancellationToken);

    Task<IReadOnlyList<TurnoAreaCatalogo>> ListarTurnosAsync(int empresaMandanteId, CancellationToken cancellationToken);
}

public interface IComandoAreasEmpresaAdmin
{
    Task<(bool Ok, string? Mensaje, int? Id)> GuardarAsync(AreaEmpresaGuardar datos, CancellationToken cancellationToken);

    Task<(bool Ok, string? Mensaje)> EliminarAsync(int id, int mineraId, int usuarioId, CancellationToken cancellationToken);
}