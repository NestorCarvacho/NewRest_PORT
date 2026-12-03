using System.Text.Json;
using SGH.Application.Mid;
using SGH.Application.Sesion;
using SGH.Domain.Organizacion.Interfaces;

namespace SGH.Tests.Organizacion;

public sealed class MidDepartamentosTests
{
    [Fact]
    public async Task Crear_sin_division_falla()
    {
        var mid = new MidDepartamentos(new ConsultaNula(), new ComandoNulo(), new UnidadesNula(), new DivisionesNula());
        var ejecucion = await mid.EjecutarAsync(
            new FiltroPeticion
            {
                Opcion = "crear",
                Resto = new Dictionary<string, JsonElement>
                {
                    ["nombre"] = JsonSerializer.SerializeToElement("DEPTO")
                }
            },
            new DatosSesion(1, 10, 3),
            CancellationToken.None);
        Assert.Equal(400, ejecucion.Status);
    }

    private sealed class ConsultaNula : IConsultaDepartamentos
    {
        public Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken) =>
            Task.FromResult(1);

        public Task<IReadOnlyList<DepartamentoFila>> ListarAsync(
            int mineraId, int? unidadNegocioId, int? divisionId, bool? soloActivos, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<DepartamentoFila>>([]);

        public Task<DepartamentoDetalle?> ObtenerAsync(int id, CancellationToken cancellationToken) =>
            Task.FromResult<DepartamentoDetalle?>(null);
    }

    private sealed class ComandoNulo : IComandoDepartamentos
    {
        public Task<(bool Ok, string? Mensaje)> GuardarAsync(DepartamentoGuardar datos, CancellationToken cancellationToken) =>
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

    private sealed class DivisionesNula : IConsultaDivisiones
    {
        public Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken) =>
            Task.FromResult(1);

        public Task<IReadOnlyList<DivisionFila>> ListarAsync(
            int mineraId, int? unidadNegocioId, bool? soloActivos, string? nombre, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<DivisionFila>>([]);

        public Task<DivisionDetalle?> ObtenerAsync(int id, CancellationToken cancellationToken) =>
            Task.FromResult<DivisionDetalle?>(null);
    }
}