using System.Data;
using Dapper;
using SGH.Domain.Empresa.Interfaces;
using SGH.Infrastructure.Persistence;

namespace SGH.Infrastructure.Empresa.Queries;

public sealed class ConsultaMatrizEmpresasAdmin(IFabricaConexionSql fabrica) : IConsultaMatrizEmpresasAdmin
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

    public async Task<IReadOnlyList<MatrizEmpresaFila>> ListarAsync(
        int mineraId,
        int? empresaMandanteId = null,
        CancellationToken cancellationToken = default)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<MatrizEmpresaFila>(new CommandDefinition(
            "dbo.he_sp_matriz_empresa_mandante_listar",
            new
            {
                MineraId = mineraId,
                EmpresaMandanteId = empresaMandanteId
            },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.ToList().AsReadOnly();
    }

    public async Task<MatrizEmpresaFila?> ObtenerAsync(
        int empresaMandanteId,
        int areaEmpresaContratistaId,
        int mineraId,
        CancellationToken cancellationToken = default)
    {
        using var conexion = fabrica.Crear();
        return await conexion.QuerySingleOrDefaultAsync<MatrizEmpresaFila>(new CommandDefinition(
            "dbo.he_sp_matriz_empresa_mandante_obtener",
            new
            {
                EmpresaMandanteId = empresaMandanteId,
                AreaEmpresaContratistaId = areaEmpresaContratistaId,
                MineraId = mineraId
            },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<dynamic>> ListarEmpresasMandanteAsync(int mineraId, CancellationToken cancellationToken = default)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync(new CommandDefinition(
            "SELECT DISTINCT e.Id, e.Nombre FROM dbo.Empresas e WITH (NOLOCK) WHERE e.MineraId = @MineraId ORDER BY e.Nombre",
            new { MineraId = mineraId },
            cancellationToken: cancellationToken));
        return filas.ToList();
    }

    public async Task<IReadOnlyList<dynamic>> ListarAreasAsync(int mineraId, CancellationToken cancellationToken = default)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync(new CommandDefinition(
            "SELECT DISTINCT ae.Id, ae.Nombre FROM dbo.AreasEmpresa ae WITH (NOLOCK) INNER JOIN dbo.Empresas e ON ae.EmpresaId = e.Id WHERE e.MineraId = @MineraId ORDER BY ae.Nombre",
            new { MineraId = mineraId },
            cancellationToken: cancellationToken));
        return filas.ToList();
    }
}
