using System.Data;
using Dapper;
using SGH.Domain.EstructuraFisica.Interfaces;
using SGH.Infrastructure.Persistence;

namespace SGH.Infrastructure.EstructuraFisica.Queries;

public sealed class ConsultaStandardsHabitacionMantenimiento(IFabricaConexionSql fabrica) : IConsultaStandardsHabitacionMantenimiento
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

    public async Task<IReadOnlyList<StandardHabitacionFila>> ListarAsync(
        int mineraId,
        int? empresaMandanteId,
        int? campamentoId,
        string? nombre,
        bool? soloActivos,
        CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<StandardHabitacionFila>(new CommandDefinition(
            "dbo.he_sp_standard_habitacion_admin_listar",
            new
            {
                EmpresaMandanteId = empresaMandanteId ?? 0,
                MineraId = mineraId,
                CampamentoId = campamentoId ?? 0,
                Nombre = string.IsNullOrWhiteSpace(nombre) ? null : nombre.Trim(),
                SoloActivos = soloActivos ?? true
            },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.AsList();
    }

    public async Task<StandardHabitacionDetalle?> ObtenerAsync(int id, int mineraId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        return await conexion.QuerySingleOrDefaultAsync<StandardHabitacionDetalle>(new CommandDefinition(
            "dbo.he_sp_standard_habitacion_admin_obtener",
            new { Id = id, MineraId = mineraId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<MandanteOpcion>> ListarMandantesAsync(int mineraId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<MandanteOpcion>(new CommandDefinition(
            "dbo.he_sp_standard_habitacion_admin_catalogo_mandantes",
            new { MineraId = mineraId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.AsList();
    }

    public async Task<IReadOnlyList<CampamentoOpcion>> ListarCampamentosAsync(
        int mineraId,
        int? empresaMandanteId,
        CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<CampamentoOpcion>(new CommandDefinition(
            "dbo.he_sp_standard_habitacion_admin_catalogo_campamentos",
            new
            {
                MineraId = mineraId,
                EmpresaMandanteId = empresaMandanteId ?? 0
            },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.AsList();
    }
}