using System.Text.Json;
using SGH.Application.Mid;
using SGH.Application.Sesion;
using SGH.Domain.EstructuraFisica.Interfaces;

namespace SGH.Tests.EstructuraFisica;

public sealed class MidCampamentosTests
{
    [Fact]
    public async Task Crear_sin_nombre_falla()
    {
        var mid = new MidCampamentos(new ConsultaNula(), new ComandoNulo());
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
        var mid = new MidCampamentos(new ConsultaNula(), new ComandoNulo());
        var ejecucion = await mid.EjecutarAsync(
            new FiltroPeticion
            {
                Opcion = "crear",
                Resto = new Dictionary<string, JsonElement>
                {
                    ["nombre"] = JsonSerializer.SerializeToElement("Campo Norte")
                }
            },
            new DatosSesion(1, 10, 3),
            CancellationToken.None);
        Assert.Equal(400, ejecucion.Status);
    }

    private sealed class ConsultaNula : IConsultaCampamentosMantenimiento
    {
        public Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken) =>
            Task.FromResult(1);

        public Task<IReadOnlyList<CampamentoFila>> ListarAsync(
            int mineraId, int? empresaMandanteId, string? nombre, bool? soloActivos, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<CampamentoFila>>([]);

        public Task<CampamentoDetalle?> ObtenerAsync(int id, int mineraId, CancellationToken cancellationToken) =>
            Task.FromResult<CampamentoDetalle?>(null);

        public Task<IReadOnlyList<MandanteOpcion>> ListarMandantesAsync(int mineraId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<MandanteOpcion>>([]);

        public Task<bool> PerteneceAMineraAsync(int campamentoId, int mineraId, CancellationToken cancellationToken) =>
            Task.FromResult(false);
    }

    private sealed class ComandoNulo : IComandoCampamentosMantenimiento
    {
        public Task<(bool Ok, string? Mensaje, int? Id)> GuardarAsync(CampamentoGuardar datos, CancellationToken cancellationToken) =>
            Task.FromResult<(bool Ok, string? Mensaje, int? Id)>((true, null, 1));

        public Task<(bool Ok, string? Mensaje)> EliminarAsync(int id, int mineraId, int usuarioId, CancellationToken cancellationToken) =>
            Task.FromResult((true, (string?)null));
    }
}