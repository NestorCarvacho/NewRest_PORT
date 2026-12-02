using System.Data;
using Dapper;
using SGH.Domain.Organizacion.Interfaces;
using SGH.Infrastructure.Persistence;

namespace SGH.Infrastructure.Organizacion.Queries;

public sealed class ConsultaUnidadesNegocio(IFabricaConexionSql fabrica) : IConsultaUnidadesNegocio
{
    private sealed class UnidadNegocioSpFila
    {
        public int Id { get; init; }
        public string Nombre { get; init; } = "";
        public int Minera { get; init; }
        public string? MineraNombre { get; init; }
        public bool IsActive { get; init; }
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

    public async Task<IReadOnlyList<UnidadNegocioFila>> ListarAsync(
        int mineraId,
        bool? soloActivos,
        string? nombre,
        CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<UnidadNegocioSpFila>(new CommandDefinition(
            "dbo.UNG_ObtieneUnidadesNegocio",
            new
            {
                Minera = mineraId,
                IsActive = soloActivos,
                Nombre = string.IsNullOrWhiteSpace(nombre) ? null : nombre.Trim()
            },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas
            .Select(f => new UnidadNegocioFila(f.Id, f.Nombre, f.IsActive, f.Minera))
            .ToList();
    }

    public async Task<UnidadNegocioDetalle?> ObtenerAsync(int id, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        return await conexion.QuerySingleOrDefaultAsync<UnidadNegocioDetalle>(new CommandDefinition(
            "dbo.UNG_ObtieneUnidadNegocio",
            new { id },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
    }
}