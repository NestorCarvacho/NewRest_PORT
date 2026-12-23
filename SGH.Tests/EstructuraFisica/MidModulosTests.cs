using System.Text.Json;
using SGH.Application.Mid;
using SGH.Application.Sesion;
using SGH.Domain.EstructuraFisica.Interfaces;

namespace SGH.Tests.EstructuraFisica;

public sealed class MidModulosTests
{
    [Fact]
    public async Task Crear_sin_nombre_falla()
    {
        var mid = new MidModulos(new ConsultaNula(), new ComandoNulo());
        var ejecucion = await mid.EjecutarAsync(
            new FiltroPeticion
            {
                Opcion = "crear",
                Resto = new Dictionary<string, JsonElement>
                {
                    ["pabellonId"] = JsonSerializer.SerializeToElement(5)
                }
            },
            new DatosSesion(1, 10, 3),
            CancellationToken.None);
        Assert.Equal(400, ejecucion.Status);
    }

    [Fact]
    public async Task Crear_sin_pabellon_falla()
    {
        var mid = new MidModulos(new ConsultaNula(), new ComandoNulo());
        var ejecucion = await mid.EjecutarAsync(
            new FiltroPeticion
            {
                Opcion = "crear",
                Resto = new Dictionary<string, JsonElement>
                {
                    ["nombre"] = JsonSerializer.SerializeToElement("Módulo A")
                }
            },
            new DatosSesion(1, 10, 3),
            CancellationToken.None);
        Assert.Equal(400, ejecucion.Status);
    }

    private sealed class ConsultaNula : IConsultaModulosMantenimiento
    {
        public Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken) =>
            Task.FromResult(1);

        public Task<IReadOnlyList<ModuloFila>> ListarAsync(
            int mineraId, int? campamentoId, int? pabellonId, int? tipoModuloId, string? nombre, bool? soloActivos,
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<ModuloFila>>([]);

        public Task<ModuloDetalle?> ObtenerAsync(int id, int mineraId, CancellationToken cancellationToken) =>
            Task.FromResult<ModuloDetalle?>(null);

        public Task<IReadOnlyList<CampamentoOpcionMinera>> ListarCampamentosAsync(int mineraId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<CampamentoOpcionMinera>>([]);

        public Task<IReadOnlyList<PabellonOpcionModulo>> ListarPabellonesAsync(
            int mineraId, int? campamentoId, bool? soloActivos, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<PabellonOpcionModulo>>([]);

        public Task<IReadOnlyList<TipoModuloOpcion>> ListarTiposModuloAsync(
            int empresaMandanteId, bool? soloActivos, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<TipoModuloOpcion>>([]);

        public Task<bool> PabellonEstaEnMineraAsync(int pabellonId, int mineraId, CancellationToken cancellationToken) =>
            Task.FromResult(true);
    }

    private sealed class ComandoNulo : IComandoModulosMantenimiento
    {
        public Task<(bool Ok, string? Mensaje, int? Id)> GuardarAsync(ModuloGuardar datos, CancellationToken cancellationToken) =>
            Task.FromResult<(bool Ok, string? Mensaje, int? Id)>((true, null, 1));

        public Task<(bool Ok, string? Mensaje)> EliminarAsync(int id, int mineraId, int usuarioId, CancellationToken cancellationToken) =>
            Task.FromResult((true, (string?)null));
    }
}