using System.Text.Json;
using SGH.Application.Mid;
using SGH.Application.Sesion;
using SGH.Domain.EstructuraFisica.Interfaces;

namespace SGH.Tests.EstructuraFisica;

public sealed class MidPabellonesTests
{
    [Fact]
    public async Task Crear_sin_nombre_falla()
    {
        var mid = new MidPabellones(new ConsultaNula(), new ComandoNulo());
        var ejecucion = await mid.EjecutarAsync(
            new FiltroPeticion
            {
                Opcion = "crear",
                Resto = new Dictionary<string, JsonElement>
                {
                    ["campamentoId"] = JsonSerializer.SerializeToElement(10),
                    ["tipoModuloId"] = JsonSerializer.SerializeToElement(1)
                }
            },
            new DatosSesion(1, 10, 3),
            CancellationToken.None);
        Assert.Equal(400, ejecucion.Status);
    }

    [Fact]
    public async Task Crear_sin_tipo_modulo_falla()
    {
        var mid = new MidPabellones(new ConsultaNula(), new ComandoNulo());
        var ejecucion = await mid.EjecutarAsync(
            new FiltroPeticion
            {
                Opcion = "crear",
                Resto = new Dictionary<string, JsonElement>
                {
                    ["nombre"] = JsonSerializer.SerializeToElement("Pabellón A"),
                    ["campamentoId"] = JsonSerializer.SerializeToElement(10)
                }
            },
            new DatosSesion(1, 10, 3),
            CancellationToken.None);
        Assert.Equal(400, ejecucion.Status);
    }

    private sealed class ConsultaNula : IConsultaPabellonesMantenimiento
    {
        public Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken) =>
            Task.FromResult(1);

        public Task<IReadOnlyList<PabellonFila>> ListarAsync(
            int mineraId, int? campamentoId, int? tipoModuloId, string? nombre, bool? soloActivos, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<PabellonFila>>([]);

        public Task<PabellonDetalle?> ObtenerAsync(int id, int mineraId, CancellationToken cancellationToken) =>
            Task.FromResult<PabellonDetalle?>(null);

        public Task<IReadOnlyList<CampamentoOpcionMinera>> ListarCampamentosAsync(int mineraId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<CampamentoOpcionMinera>>([]);

        public Task<IReadOnlyList<TipoModuloOpcion>> ListarTiposModuloAsync(
            int empresaMandanteId, bool? soloActivos, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<TipoModuloOpcion>>([]);

        public Task<bool> CampamentoEstaEnMineraAsync(int campamentoId, int mineraId, CancellationToken cancellationToken) =>
            Task.FromResult(true);
    }

    private sealed class ComandoNulo : IComandoPabellonesMantenimiento
    {
        public Task<(bool Ok, string? Mensaje, int? Id)> GuardarAsync(PabellonGuardar datos, CancellationToken cancellationToken) =>
            Task.FromResult<(bool Ok, string? Mensaje, int? Id)>((true, null, 1));

        public Task<(bool Ok, string? Mensaje)> EliminarAsync(int id, int mineraId, int usuarioId, CancellationToken cancellationToken) =>
            Task.FromResult((true, (string?)null));
    }
}