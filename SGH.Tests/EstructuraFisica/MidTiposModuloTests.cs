using System.Text.Json;
using SGH.Application.Mid;
using SGH.Application.Sesion;
using SGH.Domain.EstructuraFisica.Interfaces;

namespace SGH.Tests.EstructuraFisica;

public sealed class MidTiposModuloTests
{
    [Fact]
    public async Task Crear_sin_nombre_falla()
    {
        var mid = new MidTiposModulo(new ConsultaNula(), new ComandoNulo());
        var ejecucion = await mid.EjecutarAsync(
            new FiltroPeticion
            {
                Opcion = "crear",
                Resto = new Dictionary<string, JsonElement>
                {
                    ["empresaMandanteId"] = JsonSerializer.SerializeToElement(3)
                }
            },
            new DatosSesion(1, 10, 3),
            CancellationToken.None);
        Assert.Equal(400, ejecucion.Status);
    }

    [Fact]
    public async Task Crear_sin_mandante_falla()
    {
        var mid = new MidTiposModulo(new ConsultaNula(), new ComandoNulo());
        var ejecucion = await mid.EjecutarAsync(
            new FiltroPeticion
            {
                Opcion = "crear",
                Resto = new Dictionary<string, JsonElement>
                {
                    ["nombre"] = JsonSerializer.SerializeToElement("Contenedor")
                }
            },
            new DatosSesion(1, 10, 3),
            CancellationToken.None);
        Assert.Equal(400, ejecucion.Status);
    }

    private sealed class ConsultaNula : IConsultaTiposModuloMantenimiento
    {
        public Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken) =>
            Task.FromResult(1);

        public Task<IReadOnlyList<TipoModuloFila>> ListarAsync(
            int mineraId, int? empresaMandanteId, string? nombre, bool? soloActivos, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<TipoModuloFila>>([]);

        public Task<TipoModuloDetalle?> ObtenerAsync(int id, int mineraId, CancellationToken cancellationToken) =>
            Task.FromResult<TipoModuloDetalle?>(null);

        public Task<IReadOnlyList<MandanteOpcion>> ListarMandantesAsync(int mineraId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<MandanteOpcion>>([]);
    }

    private sealed class ComandoNulo : IComandoTiposModuloMantenimiento
    {
        public Task<(bool Ok, string? Mensaje, int? Id)> GuardarAsync(TipoModuloGuardar datos, CancellationToken cancellationToken) =>
            Task.FromResult<(bool Ok, string? Mensaje, int? Id)>((true, null, 1));

        public Task<(bool Ok, string? Mensaje)> EliminarAsync(int id, int mineraId, int usuarioId, CancellationToken cancellationToken) =>
            Task.FromResult((true, (string?)null));
    }
}