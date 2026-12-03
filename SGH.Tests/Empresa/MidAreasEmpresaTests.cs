using System.Text.Json;
using SGH.Application.Mid;
using SGH.Application.Sesion;
using SGH.Domain.Empresa.Interfaces;

namespace SGH.Tests.Empresa;

public sealed class MidAreasEmpresaTests
{
    [Fact]
    public async Task Crear_sin_empresa_falla()
    {
        var mid = new MidAreasEmpresa(new ConsultaNula(), new ComandoNulo(), new EmpresasNula());
        var ejecucion = await mid.EjecutarAsync(
            new FiltroPeticion
            {
                Opcion = "crear",
                Resto = new Dictionary<string, JsonElement>
                {
                    ["nombre"] = JsonSerializer.SerializeToElement("AREA")
                }
            },
            new DatosSesion(1, 10, 3),
            CancellationToken.None);
        Assert.Equal(400, ejecucion.Status);
    }

    private sealed class ConsultaNula : IConsultaAreasEmpresaAdmin
    {
        public Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken) =>
            Task.FromResult(1);

        public Task<IReadOnlyList<AreaEmpresaFila>> ListarAsync(
            int mineraId, int empresaMandanteId, int? empresaId, string? nombre, bool? soloActivos, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<AreaEmpresaFila>>([]);

        public Task<AreaEmpresaDetalle?> ObtenerAsync(int id, int mineraId, int empresaMandanteId, CancellationToken cancellationToken) =>
            Task.FromResult<AreaEmpresaDetalle?>(null);

        public Task<IReadOnlyList<TurnoAreaCatalogo>> ListarTurnosAsync(int empresaMandanteId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<TurnoAreaCatalogo>>([]);
    }

    private sealed class ComandoNulo : IComandoAreasEmpresaAdmin
    {
        public Task<(bool Ok, string? Mensaje, int? Id)> GuardarAsync(AreaEmpresaGuardar datos, CancellationToken cancellationToken) =>
            Task.FromResult((true, (string?)null, (int?)1));

        public Task<(bool Ok, string? Mensaje)> EliminarAsync(int id, int mineraId, int usuarioId, CancellationToken cancellationToken) =>
            Task.FromResult((true, (string?)null));
    }

    private sealed class EmpresasNula : IConsultaEmpresasAdmin
    {
        public Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken) =>
            Task.FromResult(1);

        public Task<IReadOnlyList<EmpresaFila>> ListarAsync(
            int mineraId, string? rut, string? nombre, string? tipoEmpresa, string? email, string? telefono, bool? soloActivos, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<EmpresaFila>>([]);

        public Task<EmpresaDetalle?> ObtenerAsync(int id, int mineraId, CancellationToken cancellationToken) =>
            Task.FromResult<EmpresaDetalle?>(null);
    }
}