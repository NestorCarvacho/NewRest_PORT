using System.Text.Json;
using SGH.Application.Mid;
using SGH.Application.Sesion;
using SGH.Domain.Catalogo;

namespace SGH.Tests.Catalogo;

public sealed class MidCatalogosTests
{
    [Fact]
    public async Task Listar_usa_el_campamento_de_sesion_y_no_el_del_json()
    {
        var repo = new CatalogosFalsos();
        var filtro = new FiltroPeticion
        {
            Opcion = "grupos_listar",
            Resto = new Dictionary<string, JsonElement>
            {
                ["campamentoId"] = JsonSerializer.SerializeToElement(999)
            }
        };
        var result = await new MidCatalogos(repo).EjecutarAsync(filtro, new DatosSesion(3, 24, 8), default);
        Assert.Equal(200, result.Status);
        Assert.Equal(24, repo.CampamentoId);
        Assert.Equal(8, repo.MandanteId);
        Assert.Equal(3, repo.UsuarioId);
    }

    [Fact]
    public async Task Articulo_edicion_de_id_ajeno_no_guarda()
    {
        var repo = new CatalogosFalsos();
        var filtro = new FiltroPeticion
        {
            Opcion = "articulos_editar",
            Resto = new Dictionary<string, JsonElement>
            {
                ["id"] = JsonSerializer.SerializeToElement(42),
                ["grupoId"] = JsonSerializer.SerializeToElement(2),
                ["codigo"] = JsonSerializer.SerializeToElement("A"),
                ["nombre"] = JsonSerializer.SerializeToElement("Artículo")
            }
        };
        var result = await new MidCatalogos(repo).EjecutarAsync(filtro, new DatosSesion(3, 24, 8), default);
        Assert.Equal(404, result.Status);
        Assert.False(repo.Guardado);
    }

    private sealed class CatalogosFalsos : IAdministracionCatalogos
    {
        public int CampamentoId { get; private set; }
        public int MandanteId { get; private set; }
        public int UsuarioId { get; private set; }
        public bool Guardado { get; private set; }
        public Task<IReadOnlyList<GrupoArticulo>> ListarGruposAsync(int campamentoId, int mandanteId, int usuarioId, int? activo, CancellationToken ct)
        {
            CampamentoId = campamentoId;
            MandanteId = mandanteId;
            UsuarioId = usuarioId;
            return Task.FromResult<IReadOnlyList<GrupoArticulo>>([]);
        }
        public Task<GrupoArticulo?> ObtenerGrupoAsync(int id, int campamentoId, int mandanteId, int usuarioId, CancellationToken ct) => Task.FromResult<GrupoArticulo?>(null);
        public Task<IReadOnlyList<Articulo>> ListarArticulosAsync(int grupoId, int campamentoId, int mandanteId, int usuarioId, int? activo, CancellationToken ct) => Task.FromResult<IReadOnlyList<Articulo>>([]);
        public Task<Articulo?> ObtenerArticuloAsync(int id, int campamentoId, int mandanteId, int usuarioId, CancellationToken ct) => Task.FromResult<Articulo?>(null);
        public Task<IReadOnlyList<EstadoArticulo>> ListarEstadosAsync(int articuloId, int campamentoId, int mandanteId, int usuarioId, int? activo, CancellationToken ct) => Task.FromResult<IReadOnlyList<EstadoArticulo>>([]);
        public Task<EstadoArticulo?> ObtenerEstadoAsync(int id, int campamentoId, int mandanteId, int usuarioId, CancellationToken ct) => Task.FromResult<EstadoArticulo?>(null);
        public Task<int> GuardarAsync(string entidad, CatalogoGuardar datos, CancellationToken ct) { Guardado = true; return Task.FromResult(1); }
        public Task EliminarAsync(string entidad, int id, int campamentoId, int mandanteId, int usuarioId, CancellationToken ct) => Task.CompletedTask;
    }
}
