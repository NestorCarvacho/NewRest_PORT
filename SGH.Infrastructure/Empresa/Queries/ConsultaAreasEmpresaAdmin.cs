using System.Data;
using Dapper;
using SGH.Domain.Empresa.Interfaces;
using SGH.Infrastructure.Persistence;

namespace SGH.Infrastructure.Empresa.Queries;

public sealed class ConsultaAreasEmpresaAdmin(IFabricaConexionSql fabrica) : IConsultaAreasEmpresaAdmin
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

    public async Task<IReadOnlyList<AreaEmpresaFila>> ListarAsync(
        int mineraId,
        int empresaMandanteId,
        int? empresaId,
        string? nombre,
        bool? soloActivos,
        CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<AreaEmpresaFila>(new CommandDefinition(
            "dbo.he_sp_area_empresa_admin_listar",
            new
            {
                MineraId = mineraId,
                EmpresaMandanteId = empresaMandanteId,
                EmpresaId = empresaId is > 0 ? empresaId : (int?)null,
                Nombre = string.IsNullOrWhiteSpace(nombre) ? null : nombre.Trim(),
                SoloActivos = soloActivos ?? true
            },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.AsList();
    }

    public async Task<AreaEmpresaDetalle?> ObtenerAsync(
        int id,
        int mineraId,
        int empresaMandanteId,
        CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        return await conexion.QuerySingleOrDefaultAsync<AreaEmpresaDetalle>(new CommandDefinition(
            "dbo.he_sp_area_empresa_admin_obtener",
            new { Id = id, MineraId = mineraId, EmpresaMandanteId = empresaMandanteId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<TurnoAreaCatalogo>> ListarTurnosAsync(int empresaMandanteId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<TurnoAreaCatalogo>(new CommandDefinition(
            "dbo.he_sp_area_empresa_admin_turnos",
            new { EmpresaMandanteId = empresaMandanteId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.AsList();
    }
}