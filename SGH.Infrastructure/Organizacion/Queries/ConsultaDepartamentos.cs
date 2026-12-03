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
        var filas = await conexion.QueryAsync<DepartamentoFila>(new CommandDefinition(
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
        return filas.AsList();
    }

    public async Task<DepartamentoDetalle?> ObtenerAsync(int id, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        return await conexion.QuerySingleOrDefaultAsync<DepartamentoDetalle>(new CommandDefinition(
            "dbo.DEP_ObtieneDepartamento",
            new { id },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
    }
}