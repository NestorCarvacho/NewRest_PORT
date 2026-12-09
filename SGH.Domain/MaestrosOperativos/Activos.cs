namespace SGH.Domain.MaestrosOperativos;

public sealed record Activo(
    int Id,
    int CampamentoId,
    string Codigo,
    string Nombre,
    string? Descripcion,
    string? Clasificacion,
    decimal? M2,
    int HabitacionId,
    int? ModuloId,
    int? PabellonId,
    string? Modelo,
    string? Serie,
    string? Observacion,
    string? PabellonNombre,
    string? ModuloNombre,
    string? HabitacionNombre,
    string? ClasificacionNombre,
    string? UsuarioCreacionNombre,
    string? UsuarioActualizacionNombre);

public sealed record FiltroActivos(string? Nombre, int? PabellonId, int? ModuloId, int? HabitacionId);

public sealed record ActivoGuardar(
    int Id,
    int CampamentoId,
    int UsuarioId,
    string Codigo,
    string Nombre,
    string? Descripcion,
    string? Clasificacion,
    decimal? M2,
    int HabitacionId,
    string? Modelo,
    string? Serie,
    string? Observacion);

public interface IAdministracionActivos
{
    Task<IReadOnlyList<Activo>> ListarAsync(int usuarioId, int campamentoId, FiltroActivos filtro, CancellationToken cancellationToken);
    Task<Activo?> ObtenerAsync(int id, int campamentoId, CancellationToken cancellationToken);
    Task<int> GuardarAsync(ActivoGuardar activo, CancellationToken cancellationToken);
    Task EliminarAsync(int id, int campamentoId, CancellationToken cancellationToken);
}
