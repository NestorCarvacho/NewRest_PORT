using System.Data;
using Dapper;
using SGH.Domain.Organizacion.Interfaces;
using SGH.Infrastructure.Persistence;

namespace SGH.Infrastructure.Organizacion.Queries;

public sealed class ConsultaDepartamentos(IFabricaConexionSql fabrica) : IConsultaDepartamentos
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

    public async Task<IReadOnlyList<DepartamentoFila>> ListarAsync(
        int mineraId,
        int? unidadNegocioId,
        int? divisionId,
        bool? soloActivos,
        CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<DepartamentoFilaDb>(new CommandDefinition(
            "dbo.DEP_ObtieneDepartamentosByFilter",
            new
            {
                MineraId = mineraId,
                UnidadNegocio = unidadNegocioId is > 0 ? unidadNegocioId : (int?)null,
                Division = divisionId is > 0 ? divisionId : (int?)null,
                IsActive = soloActivos
            },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.Select(LeerFila).ToList();
    }

    public async Task<DepartamentoDetalle?> ObtenerAsync(int id, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var fila = await conexion.QuerySingleOrDefaultAsync<DepartamentoDetalleDb>(new CommandDefinition(
            "dbo.DEP_ObtieneDepartamento",
            new { id },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        if (fila is null)
            return null;

        var detalle = LeerDetalle(fila);
        var unidadNegocioId = await conexion.ExecuteScalarAsync<int?>(new CommandDefinition(
            "SELECT UnidadNegocioId FROM dbo.Divisiones WITH (NOLOCK) WHERE Id = @Id",
            new { Id = detalle.DivisionId },
            cancellationToken: cancellationToken));
        return detalle with { UnidadNegocioId = unidadNegocioId ?? 0 };
    }

    private static DepartamentoFila LeerFila(DepartamentoFilaDb fila) =>
        new(
            fila.Id,
            fila.Nombre,
            fila.IsActive,
            fila.Division,
            fila.DivisionNombre,
            fila.UnidadNegocio,
            fila.UnidadNegocioNombre);

    private static DepartamentoDetalle LeerDetalle(DepartamentoDetalleDb fila) =>
        new(fila.Id, fila.Nombre, fila.IsActive, fila.Division, 0);

    /// <summary>Columnas tal como las devuelve el SP legado (Division / UnidadNegocio, sin sufijo Id).</summary>
    private sealed class DepartamentoFilaDb
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public int Division { get; set; }
        public string? DivisionNombre { get; set; }
        public int UnidadNegocio { get; set; }
        public string? UnidadNegocioNombre { get; set; }
        public bool IsActive { get; set; }
    }

    private sealed class DepartamentoDetalleDb
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public int Division { get; set; }
        public bool IsActive { get; set; }
    }
}