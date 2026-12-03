namespace SGH.Domain.EstructuraFisica.Interfaces;

public sealed record PabellonFila(
    int Id,
    string Nombre,
    int CampamentoId,
    string? CampamentoNombre,
    int TipoModuloId,
    string? TipoModuloNombre,
    bool IsActive);

public sealed record PabellonDetalle(
    int Id,
    string Nombre,
    int CampamentoId,
    string? CampamentoNombre,
    int TipoModuloId,
    string? TipoModuloNombre,
    string? Observacion,
    bool IsActive);

public sealed record TipoModuloOpcion(int Id, string Nombre);

public sealed record CampamentoOpcionMinera(int Id, string Nombre);

public sealed record PabellonGuardar(
    int Id,
    string Nombre,
    int CampamentoId,
    int TipoModuloId,
    string? Observacion,
    bool IsActive,
    int UsuarioId,
    int MineraId);

public interface IConsultaPabellonesMantenimiento
{
    Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PabellonFila>> ListarAsync(
        int mineraId,
        int? campamentoId,
        int? tipoModuloId,
        string? nombre,
        bool? soloActivos,
        CancellationToken cancellationToken);

    Task<PabellonDetalle?> ObtenerAsync(int id, int mineraId, CancellationToken cancellationToken);

    Task<IReadOnlyList<CampamentoOpcionMinera>> ListarCampamentosAsync(int mineraId, CancellationToken cancellationToken);

    Task<IReadOnlyList<TipoModuloOpcion>> ListarTiposModuloAsync(int empresaMandanteId, bool? soloActivos, CancellationToken cancellationToken);

    Task<bool> CampamentoEstaEnMineraAsync(int campamentoId, int mineraId, CancellationToken cancellationToken);
}

public interface IComandoPabellonesMantenimiento
{
    Task<(bool Ok, string? Mensaje, int? Id)> GuardarAsync(PabellonGuardar datos, CancellationToken cancellationToken);

    Task<(bool Ok, string? Mensaje)> EliminarAsync(int id, int mineraId, int usuarioId, CancellationToken cancellationToken);
}