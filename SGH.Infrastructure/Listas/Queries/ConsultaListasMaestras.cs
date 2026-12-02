using System.Data;
using Dapper;
using SGH.Domain.Listas.Interfaces;
using SGH.Infrastructure.Persistence;

namespace SGH.Infrastructure.Listas.Queries;

public sealed class ConsultaListasMaestras(IFabricaConexionSql fabrica) : IConsultaListasMaestras
{
    public async Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken)
    {
        if (empresaMandanteId <= 0)
            return 0;

        using var conexion = fabrica.Crear();
        var mineraId = await conexion.ExecuteScalarAsync<int?>(new CommandDefinition(
            "SELECT MineraId FROM dbo.Empresas WITH (NOLOCK) WHERE Id = @Id",
            new { Id = empresaMandanteId },
            cancellationToken: cancellationToken));
        return mineraId ?? 0;
    }

    public async Task<IReadOnlyList<ListaCatalogoCabecera>> ListarCatalogosAsync(int mineraId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<ListaCatalogoCabecera>(new CommandDefinition(
            "dbo.LIS_ObtieneListas",
            new { minera = mineraId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.AsList();
    }

    public async Task<IReadOnlyList<ListaItemFila>> ListarItemsAsync(int mineraId, int idTabla, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<ListaItemFila>(new CommandDefinition(
            "dbo.LIS_ObtenerListasPorMinera",
            new { Minera = mineraId, IdTabla = idTabla },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.AsList();
    }

    public async Task<ListaItemFila?> ObtenerItemAsync(
        int mineraId,
        int idTabla,
        string tipo,
        string valor1,
        CancellationToken cancellationToken)
    {
        var filas = await ListarItemsAsync(mineraId, idTabla, cancellationToken);
        return filas.FirstOrDefault(item =>
            string.Equals(item.Valor1, valor1, StringComparison.OrdinalIgnoreCase)
            && (string.IsNullOrWhiteSpace(tipo)
                || string.Equals(item.Tipo, tipo, StringComparison.OrdinalIgnoreCase)));
    }
}