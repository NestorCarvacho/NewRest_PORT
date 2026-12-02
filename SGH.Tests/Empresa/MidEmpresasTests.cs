using System.Text.Json;
using SGH.Application.Mid;
using SGH.Application.Sesion;
using SGH.Domain.Empresa.Interfaces;
using SGH.Domain.Listas.Interfaces;
using SGH.Domain.Organizacion.Interfaces;

namespace SGH.Tests.Empresa;

public sealed class MidEmpresasTests
{
    [Fact]
    public async Task Crear_sin_tipo_falla()
    {
        var mid = new MidEmpresas(new ConsultaNula(), new ComandoNulo(), new ListasNula(), new UnidadesNula());
        var ejecucion = await mid.EjecutarAsync(
            new FiltroPeticion
            {
                Opcion = "crear",
                Resto = new Dictionary<string, JsonElement>
                {
                    ["rut"] = JsonSerializer.SerializeToElement("1-9"),
                    ["nombre"] = JsonSerializer.SerializeToElement("ACME")
                }
            },
            new DatosSesion(1, 10, 3),
            CancellationToken.None);
        Assert.Equal(400, ejecucion.Status);
    }

    private sealed class ConsultaNula : IConsultaEmpresasAdmin
    {
        public Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken) =>
            Task.FromResult(1);

        public Task<IReadOnlyList<EmpresaFila>> ListarAsync(
            int mineraId, string? rut, string? nombre, string? tipoEmpresa, string? email, string? telefono,
            bool? soloActivos, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<EmpresaFila>>([]);

        public Task<EmpresaDetalle?> ObtenerAsync(int id, int mineraId, CancellationToken cancellationToken) =>
            Task.FromResult<EmpresaDetalle?>(null);
    }

    private sealed class ComandoNulo : IComandoEmpresasAdmin
    {
        public Task<(bool Ok, string? Mensaje, int? Id)> GuardarAsync(EmpresaGuardar datos, CancellationToken cancellationToken) =>
            Task.FromResult<(bool Ok, string? Mensaje, int? Id)>((true, null, 1));

        public Task<(bool Ok, string? Mensaje)> EliminarAsync(int id, int mineraId, int usuarioId, CancellationToken cancellationToken) =>
            Task.FromResult((true, (string?)null));
    }

    private sealed class ListasNula : IConsultaListasMaestras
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

        public Task<ListaItemFila?> ObtenerItemAsync(
            int mineraId, int idTabla, string tipo, string valor1, CancellationToken cancellationToken) =>
            Task.FromResult<ListaItemFila?>(null);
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