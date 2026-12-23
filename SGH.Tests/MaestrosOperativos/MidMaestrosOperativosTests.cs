using System.Text.Json;
using SGH.Application.Mid;
using SGH.Application.Sesion;
using SGH.Domain.MaestrosOperativos;

namespace SGH.Tests.MaestrosOperativos;

public sealed class MidMaestrosOperativosTests
{
    [Fact]
    public async Task Turnos_sin_alcance_no_consulta_persistencia()
    {
        var repositorio = new TurnosNulo();
        var ejecucion = await new MidTurnos(repositorio).EjecutarAsync(
            new FiltroPeticion { Opcion = "listar" },
            new DatosSesion(5, 0, 7),
            CancellationToken.None);

        Assert.Equal(400, ejecucion.Status);
        Assert.False(repositorio.ListadoConsultado);
    }

    [Fact]
    public async Task Activos_usa_usuario_y_campamento_de_sesion_para_listar()
    {
        var repositorio = new ActivosNulo();
        var filtro = new FiltroPeticion
        {
            Opcion = "listar",
            Resto = new Dictionary<string, JsonElement>
            {
                ["campamentoId"] = JsonSerializer.SerializeToElement(999),
                ["usuarioId"] = JsonSerializer.SerializeToElement(999),
                ["nombre"] = JsonSerializer.SerializeToElement("cama")
            }
        };

        var ejecucion = await new MidActivos(repositorio).EjecutarAsync(
            filtro,
            new DatosSesion(5, 10, 7),
            CancellationToken.None);

        Assert.Equal(200, ejecucion.Status);
        Assert.Equal(5, repositorio.UsuarioId);
        Assert.Equal(10, repositorio.CampamentoId);
        Assert.Equal("cama", repositorio.Filtro?.Nombre);
    }

    [Fact]
    public void Precios_no_ofrece_alta_ni_eliminacion_legacy()
    {
        Assert.Equal(
            ["listar", "obtener", "editar"],
            MidPrecios.Opciones.Select(opcion => opcion.Opcion).ToArray());
    }

    [Fact]
    public async Task Plantillas_no_edita_registro_de_otro_campamento()
    {
        var repositorio = new PlantillasNulas();
        var ejecucion = await new MidPlantillasUbicacion(repositorio).EjecutarAsync(
            new FiltroPeticion
            {
                Opcion = "editar",
                Resto = new Dictionary<string, JsonElement>
                {
                    ["id"] = JsonSerializer.SerializeToElement(42),
                    ["nombre"] = JsonSerializer.SerializeToElement("Plantilla")
                }
            },
            new DatosSesion(5, 10, 7),
            CancellationToken.None);

        Assert.Equal(404, ejecucion.Status);
        Assert.False(repositorio.Guardado);
    }

    [Fact]
    public async Task Plantillas_rechaza_adjuntos_si_el_almacenamiento_no_esta_disponible()
    {
        var repositorio = new PlantillasNulas();
        var ejecucion = await new MidPlantillasUbicacion(repositorio).EjecutarAsync(
            new FiltroPeticion
            {
                Opcion = "crear",
                Resto = new Dictionary<string, JsonElement>
                {
                    ["nombre"] = JsonSerializer.SerializeToElement("Plantilla"),
                    ["archivo"] = JsonSerializer.SerializeToElement(new { nombre = "archivo.pdf", contentType = "application/pdf", contenidoBase64 = "AQ==" })
                }
            },
            new DatosSesion(5, 10, 7),
            CancellationToken.None);

        Assert.Equal(503, ejecucion.Status);
        Assert.False(repositorio.Guardado);
    }

    private sealed class TurnosNulo : IAdministracionTurnos
    {
        public bool ListadoConsultado { get; private set; }

        public Task<IReadOnlyList<Turno>> ListarAsync(
            int empresaMandanteId,
            string? nombre,
            bool incluirInactivos,
            CancellationToken cancellationToken)
        {
            ListadoConsultado = true;
            return Task.FromResult<IReadOnlyList<Turno>>([]);
        }

        public Task<Turno?> ObtenerAsync(int id, int empresaMandanteId, CancellationToken cancellationToken) =>
            Task.FromResult<Turno?>(null);

        public Task<int> GuardarAsync(TurnoGuardar turno, CancellationToken cancellationToken) => Task.FromResult(1);

        public Task EliminarAsync(int id, int empresaMandanteId, CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class ActivosNulo : IAdministracionActivos
    {
        public int UsuarioId { get; private set; }
        public int CampamentoId { get; private set; }
        public FiltroActivos? Filtro { get; private set; }

        public Task<IReadOnlyList<Activo>> ListarAsync(
            int usuarioId,
            int campamentoId,
            FiltroActivos filtro,
            CancellationToken cancellationToken)
        {
            UsuarioId = usuarioId;
            CampamentoId = campamentoId;
            Filtro = filtro;
            return Task.FromResult<IReadOnlyList<Activo>>([]);
        }

        public Task<Activo?> ObtenerAsync(int id, int campamentoId, CancellationToken cancellationToken) =>
            Task.FromResult<Activo?>(null);

        public Task<int> GuardarAsync(ActivoGuardar activo, CancellationToken cancellationToken) => Task.FromResult(1);

        public Task EliminarAsync(int id, int campamentoId, CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class PlantillasNulas : IAdministracionPlantillasUbicacion
    {
        public bool Guardado { get; private set; }

        public Task<PlantillasUbicacionListado> ListarAsync(
            int campamentoId,
            bool incluirInactivas,
            CancellationToken cancellationToken) =>
            Task.FromResult(new PlantillasUbicacionListado([], false));

        public Task<PlantillaUbicacion?> ObtenerAsync(int id, int campamentoId, CancellationToken cancellationToken) =>
            Task.FromResult<PlantillaUbicacion?>(null);

        public Task<bool> AdjuntosDisponiblesAsync(CancellationToken cancellationToken) =>
            Task.FromResult(false);

        public Task<int> GuardarAsync(PlantillaUbicacionGuardar plantilla, CancellationToken cancellationToken)
        {
            Guardado = true;
            return Task.FromResult(1);
        }

        public Task EliminarAsync(int id, int campamentoId, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task<DescargaPlantilla?> DescargarAsync(
            int id,
            int campamentoId,
            int archivoId,
            CancellationToken cancellationToken) =>
            Task.FromResult<DescargaPlantilla?>(null);
    }
}
