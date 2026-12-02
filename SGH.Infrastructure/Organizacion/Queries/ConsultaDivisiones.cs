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
        var filas = await conexion.QueryAsync<DivisionFila>(new CommandDefinition(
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
        return filas.AsList();
    }

    public async Task<DivisionDetalle?> ObtenerAsync(int id, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        return await conexion.QuerySingleOrDefaultAsync<DivisionDetalle>(new CommandDefinition(
            "dbo.DIV_ObtieneDivision",
            new { id },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
    }
}