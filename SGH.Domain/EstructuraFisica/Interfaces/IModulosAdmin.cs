namespace SGH.Domain.EstructuraFisica.Interfaces;

public sealed record ModuloFila(
    int Id,
    string Nombre,
    int PabellonId,
    string? PabellonNombre,
    int CampamentoId,
    string? CampamentoNombre,
    int TipoModuloId,
    string? TipoModuloNombre,
    bool IsActive);

public sealed record ModuloDetalle(
    int Id,
    string Nombre,
    int PabellonId,
    string? PabellonNombre,
    int CampamentoId,
    string? CampamentoNombre,
    int TipoModuloId,
    string? TipoModuloNombre,
    string? Observacion,
    bool IsActive);

public sealed record PabellonOpcionModulo(int Id, string Nombre, int CampamentoId);

public sealed record ModuloGuardar(
    int Id,
    string Nombre,
    int PabellonId,
    string? Observacion,
    bool IsActive,
    int UsuarioId,
    int MineraId);

public interface IConsultaModulosMantenimiento
{
    Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ModuloFila>> ListarAsync(
        int mineraId,
        int? campamentoId,
        int? pabellonId,
        int? tipoModuloId,
        string? nombre,
        bool? soloActivos,
        CancellationToken cancellationToken);

    Task<ModuloDetalle?> ObtenerAsync(int id, int mineraId, CancellationToken cancellationToken);

    Task<IReadOnlyList<CampamentoOpcionMinera>> ListarCampamentosAsync(int mineraId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PabellonOpcionModulo>> ListarPabellonesAsync(
        int mineraId,
        int? campamentoId,
        bool? soloActivos,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<TipoModuloOpcion>> ListarTiposModuloAsync(
        int empresaMandanteId,
        bool? soloActivos,
        CancellationToken cancellationToken);

    Task<bool> PabellonEstaEnMineraAsync(int pabellonId, int mineraId, CancellationToken cancellationToken);
}

public interface IComandoModulosMantenimiento
{
    Task<(bool Ok, string? Mensaje, int? Id)> GuardarAsync(ModuloGuardar datos, CancellationToken cancellationToken);

    Task<(bool Ok, string? Mensaje)> EliminarAsync(int id, int mineraId, int usuarioId, CancellationToken cancellationToken);
}