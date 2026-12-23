using System.Text.Json;
using SGH.Application.Mid;
using SGH.Application.Sesion;
using SGH.Domain.Organizacion.Interfaces;

namespace SGH.Tests.Organizacion;

public sealed class MidDivisionesTests
{
    [Fact]
    public async Task Crear_sin_unidad_falla()
    {
        var mid = new MidDivisiones(new ConsultaNula(), new ComandoNulo(), new UnidadesNula());
        var ejecucion = await mid.EjecutarAsync(
            new FiltroPeticion
            {
                Opcion = "crear",
                Resto = new Dictionary<string, JsonElement>
                {
                    ["nombre"] = JsonSerializer.SerializeToElement("DIV")
                }
            },
            new DatosSesion(1, 10, 3),
            CancellationToken.None);
        Assert.Equal(400, ejecucion.Status);
    }

    private sealed class ConsultaNula : IConsultaDivisiones
    {
        public Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken) =>
            Task.FromResult(1);

        public Task<IReadOnlyList<DivisionFila>> ListarAsync(
            int mineraId, int? unidadNegocioId, bool? soloActivos, string? nombre, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<DivisionFila>>([]);

        public Task<DivisionDetalle?> ObtenerAsync(int id, CancellationToken cancellationToken) =>
            Task.FromResult<DivisionDetalle?>(null);
    }

    private sealed class ComandoNulo : IComandoDivisiones
    {
        public Task<(bool Ok, string? Mensaje)> GuardarAsync(DivisionGuardar datos, CancellationToken cancellationToken) =>
            Task.FromResult((true, (string?)null));

        public Task<(bool Ok, string? Mensaje)> EliminarAsync(int id, CancellationToken cancellationToken) =>
            Task.FromResult((true, (string?)null));
    }

    private sealed class UnidadesNula : IConsultaUnidadesNegocio
    {
        public Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken) =>
            Task.FromResult(1);

        public Task<IReadOnlyList<UnidadNegocioFila>> ListarAsync(
            int mineraId, bool? soloActivos, string? nombre, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<UnidadNegocioFila>>([]);

        public Task<UnidadNegocioDetalle?> ObtenerAsync(int id, CancellationToken cancellationToken) =>
            Task.FromResult<UnidadNegocioDetalle?>(null);
    }
}