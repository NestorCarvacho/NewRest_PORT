namespace SGH.Domain.Catalogo;

public sealed record GrupoArticulo(int Id, int CampamentoId, string Codigo, string Nombre, bool IsActive);
public sealed record Articulo(int Id, int GrupoId, string Codigo, string Nombre, bool IsActive, bool ReqDevolucion, int? DiasProxEntrega);
public sealed record EstadoArticulo(int Id, int ArticuloId, string Codigo, string Nombre, string? Descripcion, bool IsActive);
public sealed record CatalogoGuardar(int Id, int PadreId, int CampamentoId, int EmpresaMandanteId, int UsuarioId,
    string Codigo, string Nombre, bool IsActive, bool ReqDevolucion = false, int DiasProxEntrega = 0, string? Descripcion = null);

public interface IAdministracionCatalogos
{
    Task<IReadOnlyList<GrupoArticulo>> ListarGruposAsync(int campamentoId, int mandanteId, int usuarioId, int? activo, CancellationToken ct);
    Task<GrupoArticulo?> ObtenerGrupoAsync(int id, int campamentoId, int mandanteId, int usuarioId, CancellationToken ct);
    Task<IReadOnlyList<Articulo>> ListarArticulosAsync(int grupoId, int campamentoId, int mandanteId, int usuarioId, int? activo, CancellationToken ct);
    Task<Articulo?> ObtenerArticuloAsync(int id, int campamentoId, int mandanteId, int usuarioId, CancellationToken ct);
    Task<IReadOnlyList<EstadoArticulo>> ListarEstadosAsync(int articuloId, int campamentoId, int mandanteId, int usuarioId, int? activo, CancellationToken ct);
    Task<EstadoArticulo?> ObtenerEstadoAsync(int id, int campamentoId, int mandanteId, int usuarioId, CancellationToken ct);
    Task<int> GuardarAsync(string entidad, CatalogoGuardar datos, CancellationToken ct);
    Task EliminarAsync(string entidad, int id, int campamentoId, int mandanteId, int usuarioId, CancellationToken ct);
}
