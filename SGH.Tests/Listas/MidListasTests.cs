using System.Text.Json;
using SGH.Application.Mid;
using SGH.Application.Sesion;
using SGH.Domain.Listas.Interfaces;

namespace SGH.Tests.Listas;

public sealed class MidListasTests
{
    [Fact]
    public async Task Listar_sin_mandante_falla()
    {
        var mid = new MidListas(new ConsultaNula(), new ComandoNulo());
        var ejecucion = await mid.EjecutarAsync(
            new FiltroPeticion { Opcion = "listar", Resto = new() { ["idTabla"] = JsonSerializer.SerializeToElement(5) } },
            new DatosSesion(1, 10, 0),
            CancellationToken.None);
        Assert.Equal(400, ejecucion.Status);
    }

    [Fact]
    public async Task Crear_sin_descripcion_falla()
    {
        var mid = new MidListas(new ConsultaNula(), new ComandoNulo());
        var ejecucion = await mid.EjecutarAsync(
            new FiltroPeticion
            {
                Opcion = "crear",
                Resto = new()
                {
                    ["idTabla"] = JsonSerializer.SerializeToElement(5),
                    ["valor1"] = JsonSerializer.SerializeToElement("9"),
                    ["descripcion"] = JsonSerializer.SerializeToElement(" ")
                }
            },
            new DatosSesion(1, 10, 3),
            CancellationToken.None);
        Assert.Equal(400, ejecucion.Status);
    }

    private sealed class ConsultaNula : IConsultaListasMaestras
    {
        public Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken) =>
            Task.FromResult(1);

        public Task<IReadOnlyList<ListaCatalogoCabecera>> ListarCatalogosAsync(
            int mineraId,
            bool soloConDetalleEditable,
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<ListaCatalogoCabecera>>([]);

        public Task<IReadOnlyList<ListaItemFila>> ListarItemsAsync(int mineraId, int idTabla, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<ListaItemFila>>([]);

        public Task<ListaItemFila?> ObtenerItemAsync(int mineraId, int idTabla, string tipo, string valor1, CancellationToken cancellationToken) =>
            Task.FromResult<ListaItemFila?>(null);
    }

    private sealed class ComandoNulo : IComandoListasMaestras
    {
        public Task<(bool Ok, string? Mensaje)> GuardarItemAsync(ListaItemGuardar datos, CancellationToken cancellationToken) =>
            Task.FromResult((true, (string?)null));

        public Task<(bool Ok, string? Mensaje)> EliminarItemAsync(ListaItemEliminar datos, CancellationToken cancellationToken) =>
            Task.FromResult((true, (string?)null));
    }
}