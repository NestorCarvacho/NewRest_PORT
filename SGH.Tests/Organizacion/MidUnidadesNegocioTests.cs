using System.Text.Json;
using SGH.Application.Mid;
using SGH.Application.Sesion;
using SGH.Domain.Organizacion.Interfaces;

namespace SGH.Tests.Organizacion;

public sealed class MidUnidadesNegocioTests
{
    [Fact]
    public async Task Crear_nombre_largo_falla()
    {
        var mid = new MidUnidadesNegocio(new ConsultaNula(), new ComandoNulo());
        var ejecucion = await mid.EjecutarAsync(
            new FiltroPeticion
            {
                Opcion = "crear",
                Resto = new() { ["nombre"] = JsonSerializer.SerializeToElement("nombre largo") }
            },
            new DatosSesion(1, 10, 3),
            CancellationToken.None);
        Assert.Equal(400, ejecucion.Status);
    }

    private sealed class ConsultaNula : IConsultaUnidadesNegocio
    {
        public Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken) =>
            Task.FromResult(1);

        public Task<IReadOnlyList<UnidadNegocioFila>> ListarAsync(
            int mineraId, bool? soloActivos, string? nombre, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<UnidadNegocioFila>>([]);

        public Task<UnidadNegocioDetalle?> ObtenerAsync(int id, CancellationToken cancellationToken) =>
            Task.FromResult<UnidadNegocioDetalle?>(null);
    }

    private sealed class ComandoNulo : IComandoUnidadesNegocio
    {
        public Task<(bool Ok, string? Mensaje)> GuardarAsync(UnidadNegocioGuardar datos, CancellationToken cancellationToken) =>
            Task.FromResult((true, (string?)null));

        public Task<(bool Ok, string? Mensaje)> EliminarAsync(int id, CancellationToken cancellationToken) =>
            Task.FromResult((true, (string?)null));
    }
}