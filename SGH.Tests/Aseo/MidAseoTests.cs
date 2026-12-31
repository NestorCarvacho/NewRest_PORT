using System.Text.Json;
using SGH.Application.Censo.DTOs;
using SGH.Application.Censo.Interfaces;
using SGH.Application.Mid;
using SGH.Application.Sesion;
using SGH.Domain.Aseo;
using SGH.Domain.Aseo.Interfaces;

namespace SGH.Tests.Aseo;

public sealed class MidAseoTests
{
    [Fact]
    public async Task Habitacion_qr_devuelve_detalle_en_campamento()
    {
        var repo = new AseoRepoDePrueba
        {
            Detalle = new HabitacionAseoQr(
                5, "H-5", "Mod A", "Piso 1", 2, 7,
                [new AseoGrupoServicio(7, "Grupo A")],
                [new AseoItemChecklist(1, "Camas", false)])
        };
        var mid = new MidAseo(repo, new CatalogoCensoDePrueba());
        using var doc = JsonDocument.Parse("""{"habitacionId":5}""");
        var filtro = new FiltroPeticion
        {
            Opcion = "obtenerhabitacionqr",
            Resto = doc.RootElement.EnumerateObject().ToDictionary(x => x.Name, x => x.Value)
        };

        var resultado = await mid.EjecutarAsync(filtro, new DatosSesion(1, 9, 3), CancellationToken.None);

        Assert.Equal(EjecucionMid.OkStatus, resultado.Status);
    }

  private sealed class AseoRepoDePrueba : IAseoRepository
    {
        public HabitacionAseoQr? Detalle { get; init; }

        public Task<IReadOnlyList<AseoListadoFila>> ListarPorUsuarioAsync(
            int campamentoId, int empresaMandanteId, int usuarioId, DateTime fecha, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<AseoListadoFila>>([]);

        public Task<HabitacionAseoQr?> ObtenerHabitacionQrAsync(
            int campamentoId, int empresaMandanteId, int habitacionId, CancellationToken ct) =>
            Task.FromResult(Detalle);

        public Task<ResultadoAseo> GuardarQrAsync(NuevoAseoQr aseo, CancellationToken ct) =>
            Task.FromResult(new ResultadoAseo(true, "ok", 1));
    }

    private sealed class CatalogoCensoDePrueba : IObtenerCatalogoCenso
    {
        public Task<ResultadoCatalogoCenso> EjecutarAsync(int empresaMandanteId, int campamentoId, CancellationToken cancellationToken) =>
            Task.FromResult<ResultadoCatalogoCenso>(new ResultadoCatalogoCenso.Listo(
                new CatalogoCensoDto([], [], [], [], [])));
    }
}