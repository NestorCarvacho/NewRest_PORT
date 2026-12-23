using System.Data;
using Dapper;
using SGH.Domain.Listas.Interfaces;
using SGH.Infrastructure.Persistence;

namespace SGH.Infrastructure.Listas.Queries;

public sealed class ConsultaListasMaestras(IFabricaConexionSql fabrica) : IConsultaListasMaestras
{
    /// <summary>Fila cruda de LIS_*; Dapper no mapea bien a records con menos propiedades.</summary>
    private sealed class ListaSpFila
    {
        public int IdTabla { get; set; }
        public string Tipo { get; set; } = "";
        public string Descripcion { get; set; } = "";
        public string Valor1 { get; set; } = "";
        public int Orden { get; set; }
        public bool IsEditable { get; set; }
        public int? MineraId { get; set; }
    }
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

    private const string SqlCabecerasMineraYGlobales = """
        SELECT IdTabla, Tipo, Descripcion, Valor1, Orden, IsEditable, MineraId
        FROM dbo.Listas WITH (NOLOCK)
        WHERE Tipo = N'Cabecera'
          AND (MineraId IS NULL OR MineraId = @Minera)
        ORDER BY IdTabla, MineraId DESC
        """;

    private const string SqlCabecerasConDetalleEditable = """
        SELECT cab.IdTabla, cab.Tipo, cab.Descripcion, cab.Valor1, cab.Orden, cab.IsEditable, cab.MineraId
        FROM dbo.Listas cab WITH (NOLOCK)
        WHERE cab.Tipo = N'Cabecera'
          AND (cab.MineraId IS NULL OR cab.MineraId = @Minera)
          AND EXISTS (
              SELECT 1
              FROM dbo.Listas det WITH (NOLOCK)
              WHERE det.IdTabla = cab.IdTabla
                AND det.Tipo = N'Detalle'
                AND det.IsEditable = 1
                AND (det.MineraId IS NULL OR det.MineraId = @Minera))
        ORDER BY cab.IdTabla, cab.MineraId DESC
        """;

    public async Task<IReadOnlyList<ListaCatalogoCabecera>> ListarCatalogosAsync(
        int mineraId,
        bool soloConDetalleEditable,
        CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        IReadOnlyList<ListaSpFila> filas;
        if (soloConDetalleEditable)
        {
            filas = (await conexion.QueryAsync<ListaSpFila>(new CommandDefinition(
                SqlCabecerasConDetalleEditable,
                new { Minera = mineraId },
                cancellationToken: cancellationToken))).ToList();
        }
        else
        {
            var filasSp = (await conexion.QueryAsync<ListaSpFila>(new CommandDefinition(
                "dbo.LIS_ObtieneListas",
                new { minera = mineraId },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken))).ToList();

            filas = filasSp;
            if (filasSp.Count == 0)
            {
                filas = (await conexion.QueryAsync<ListaSpFila>(new CommandDefinition(
                    SqlCabecerasMineraYGlobales,
                    new { Minera = mineraId },
                    cancellationToken: cancellationToken))).ToList();
            }
        }

        return filas
            .Where(r => string.Equals(r.Tipo, "Cabecera", StringComparison.OrdinalIgnoreCase))
            .GroupBy(r => r.IdTabla)
            .Select(grupo =>
            {
                var fila = grupo.FirstOrDefault(r => r.MineraId == mineraId) ?? grupo.First();
                return new ListaCatalogoCabecera(fila.IdTabla, fila.Tipo, fila.Descripcion, fila.Valor1);
            })
            .OrderBy(c => c.IdTabla)
            .ToList();
    }

    private const string SqlItemsMineraYGlobales = """
        SELECT IdTabla, Tipo, Descripcion, Valor1, Orden, IsEditable, MineraId
        FROM dbo.Listas WITH (NOLOCK)
        WHERE IdTabla = @IdTabla
          AND (MineraId IS NULL OR MineraId = @Minera)
        ORDER BY Tipo, Orden, Valor1
        """;

    public async Task<IReadOnlyList<ListaItemFila>> ListarItemsAsync(int mineraId, int idTabla, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filasSp = (await conexion.QueryAsync<ListaSpFila>(new CommandDefinition(
            "dbo.LIS_ObtenerListasPorMinera",
            new { Minera = mineraId, IdTabla = idTabla },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken))).ToList();

        var filas = filasSp;
        if (filasSp.Count == 0)
        {
            // Varios catálogos (p. ej. IdTabla 3) viven con MineraId NULL; el join de empresa usa ese criterio.
            filas = (await conexion.QueryAsync<ListaSpFila>(new CommandDefinition(
                SqlItemsMineraYGlobales,
                new { IdTabla = idTabla, Minera = mineraId },
                cancellationToken: cancellationToken))).ToList();
        }

        return filas
            .Select(r => new ListaItemFila(
                r.IdTabla,
                r.Tipo,
                r.Descripcion,
                r.Valor1,
                r.Orden,
                r.IsEditable,
                r.MineraId))
            .ToList();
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