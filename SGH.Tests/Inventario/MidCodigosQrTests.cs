using System.Text;
using System.Text.Json;
using SGH.Application.Censo.DTOs;
using SGH.Application.Censo.Interfaces;
using SGH.Application.Mid;
using SGH.Application.Sesion;
using SGH.Application.Transversal;

namespace SGH.Tests.Inventario;

public sealed class MidCodigosQrTests
{
    [Fact]
    public async Task Generar_solo_incluye_habitaciones_del_modulo_y_campamento_de_sesion()
    {
        var catalogo = new CatalogoCensoDto(
            [new OpcionCensoDto(1, "Módulo A", 0), new OpcionCensoDto(2, "Módulo B", 0)],
            [new OpcionCensoDto(10, "Piso 1", 1), new OpcionCensoDto(20, "Piso 2", 2)],
            [],
            [],
            [
                new OpcionHabitacionCensoDto(100, "Habitación 1", 10, 0, 1),
                new OpcionHabitacionCensoDto(200, "Habitación 2", 20, 0, 1)
            ]);
        var generador = new GeneradorQrDePrueba();
        var mid = new MidCodigosQr(new CatalogoDePrueba(catalogo), generador);
        using var documento = JsonDocument.Parse("""{"moduloId":1,"pisoId":0,"habitacionId":0,"tamano":256}""");
        var filtro = new FiltroPeticion
        {
            Opcion = "generar",
            Resto = documento.RootElement.EnumerateObject().ToDictionary(x => x.Name, x => x.Value)
        };

        var resultado = await mid.EjecutarAsync(filtro, new DatosSesion(5, 9, 3), CancellationToken.None);
        using var registros = JsonDocument.Parse(JsonSerializer.Serialize(resultado.Registros));

        Assert.Equal(EjecucionMid.OkStatus, resultado.Status);
        var codigos = registros.RootElement.GetProperty("codigos");
        Assert.Equal(1, codigos.GetArrayLength());
        Assert.Equal(100, codigos[0].GetProperty("habitacionId").GetInt32());
        Assert.Contains(generador.Contenidos, contenido => contenido.Contains("\"c\":\"9\"", StringComparison.Ordinal));
    }

    private sealed class CatalogoDePrueba(CatalogoCensoDto catalogo) : IObtenerCatalogoCenso
    {
        public Task<ResultadoCatalogoCenso> EjecutarAsync(int empresaMandanteId, int campamentoId, CancellationToken cancellationToken) =>
            Task.FromResult<ResultadoCatalogoCenso>(new ResultadoCatalogoCenso.Listo(catalogo));
    }

    private sealed class GeneradorQrDePrueba : IGeneradorCodigoQr
    {
        public List<string> Contenidos { get; } = [];

        public byte[] CrearPng(string contenido, int pixelesPorModulo = 10)
        {
            Contenidos.Add(contenido);
            return Encoding.UTF8.GetBytes(contenido);
        }

        public byte[] CrearPngCensoHabitacion(int habitacionId, int pixelesPorModulo = 10) =>
            Encoding.UTF8.GetBytes(habitacionId.ToString());
    }
}
