using System.Data;
using Dapper;
using SGH.Domain.Organizacion.Interfaces;
using SGH.Infrastructure.Persistence;

namespace SGH.Infrastructure.Organizacion.Queries;

public sealed class ConsultaDivisiones(IFabricaConexionSql fabrica) : IConsultaDivisiones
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

    public async Task<IReadOnlyList<DivisionFila>> ListarAsync(
        int mineraId,
        int? unidadNegocioId,
        bool? soloActivos,
        string? nombre,
        CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<DivisionFilaDb>(new CommandDefinition(
            "dbo.DIV_ObtieneDivisionesByFilter",
            new
            {
                MineraId = mineraId,
                UnidadNegocio = unidadNegocioId is > 0 ? unidadNegocioId : (int?)null,
                IsActive = soloActivos,
                Nombre = string.IsNullOrWhiteSpace(nombre) ? null : nombre.Trim()
            },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.Select(LeerFila).ToList();
    }

    public async Task<DivisionDetalle?> ObtenerAsync(int id, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var fila = await conexion.QuerySingleOrDefaultAsync<DivisionDetalleDb>(new CommandDefinition(
            "dbo.DIV_ObtieneDivision",
            new { id },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return fila is null ? null : LeerDetalle(fila);
    }

    private static DivisionFila LeerFila(DivisionFilaDb fila) =>
        new(
            fila.Id,
            fila.Nombre,
            fila.IsActive,
            fila.UnidadNegocio,
            fila.UnidadNegocioNombre);

    private static DivisionDetalle LeerDetalle(DivisionDetalleDb fila) =>
        new(fila.Id, fila.Nombre, fila.IsActive, fila.UnidadNegocio);

    /// <summary>Columnas tal como las devuelve el SP legado (UnidadNegocio, sin sufijo Id).</summary>
    private sealed class DivisionFilaDb
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public bool IsActive { get; set; }
        public int UnidadNegocio { get; set; }
        public string? UnidadNegocioNombre { get; set; }
    }

    private sealed class DivisionDetalleDb
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public bool IsActive { get; set; }
        public int UnidadNegocio { get; set; }
    }
}