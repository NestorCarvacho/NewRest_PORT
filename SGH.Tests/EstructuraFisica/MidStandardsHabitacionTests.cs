using System.Text.Json;
using SGH.Application.Mid;
using SGH.Application.Sesion;
using SGH.Domain.EstructuraFisica.Interfaces;

namespace SGH.Tests.EstructuraFisica;

public sealed class MidStandardsHabitacionTests
{
    [Fact]
    public async Task Crear_sin_nombre_falla()
    {
        var mid = new MidStandardsHabitacion(new ConsultaNula(), new ComandoNulo());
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
        var mid = new MidStandardsHabitacion(new ConsultaNula(), new ComandoNulo());
        var ejecucion = await mid.EjecutarAsync(
            new FiltroPeticion
            {
                Opcion = "crear",
                Resto = new Dictionary<string, JsonElement>
                {
                    ["nombre"] = JsonSerializer.SerializeToElement("Estándar base")
                }
            },
            new DatosSesion(1, 10, 3),
            CancellationToken.None);
        Assert.Equal(400, ejecucion.Status);
    }

    private sealed class ConsultaNula : IConsultaStandardsHabitacionMantenimiento
    {
        public Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken) =>
            Task.FromResult(1);

        public Task<IReadOnlyList<StandardHabitacionFila>> ListarAsync(
            int mineraId, int? empresaMandanteId, int? campamentoId, string? nombre, bool? soloActivos,
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<StandardHabitacionFila>>([]);

        public Task<StandardHabitacionDetalle?> ObtenerAsync(int id, int mineraId, CancellationToken cancellationToken) =>
            Task.FromResult<StandardHabitacionDetalle?>(null);

        public Task<IReadOnlyList<MandanteOpcion>> ListarMandantesAsync(int mineraId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<MandanteOpcion>>([]);

        public Task<IReadOnlyList<CampamentoOpcion>> ListarCampamentosAsync(
            int mineraId, int? empresaMandanteId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<CampamentoOpcion>>([]);
    }

    private sealed class ComandoNulo : IComandoStandardsHabitacionMantenimiento
    {
        public Task<(bool Ok, string? Mensaje, int? Id)> GuardarAsync(
            StandardHabitacionGuardar datos, CancellationToken cancellationToken) =>
            Task.FromResult<(bool Ok, string? Mensaje, int? Id)>((true, null, 1));

        public Task<(bool Ok, string? Mensaje)> EliminarAsync(
            int id, int mineraId, int usuarioId, CancellationToken cancellationToken) =>
            Task.FromResult((true, (string?)null));
    }
}