using System.Data;
using Dapper;
using SGH.Domain.EstructuraFisica.Interfaces;
using SGH.Infrastructure.Persistence;

namespace SGH.Infrastructure.EstructuraFisica.Queries;

public sealed class ConsultaModulosMantenimiento(IFabricaConexionSql fabrica) : IConsultaModulosMantenimiento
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

    public async Task<IReadOnlyList<ModuloFila>> ListarAsync(
        int mineraId,
        int? campamentoId,
        int? pabellonId,
        int? tipoModuloId,
        string? nombre,
        bool? soloActivos,
        CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<ModuloFila>(new CommandDefinition(
            "dbo.he_sp_modulo_admin_listar",
            new
            {
                MineraId = mineraId,
                CampamentoId = campamentoId ?? 0,
                PabellonId = pabellonId ?? 0,
                TipoModuloId = tipoModuloId ?? 0,
                Nombre = string.IsNullOrWhiteSpace(nombre) ? null : nombre.Trim(),
                SoloActivos = soloActivos ?? true
            },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.AsList();
    }

    public async Task<ModuloDetalle?> ObtenerAsync(int id, int mineraId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        return await conexion.QuerySingleOrDefaultAsync<ModuloDetalle>(new CommandDefinition(
            "dbo.he_sp_modulo_admin_obtener",
            new { Id = id, MineraId = mineraId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<CampamentoOpcionMinera>> ListarCampamentosAsync(int mineraId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<CampamentoOpcionMinera>(new CommandDefinition(
            "dbo.he_sp_modulo_admin_catalogo_campamentos",
            new { MineraId = mineraId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.AsList();
    }

    public async Task<IReadOnlyList<PabellonOpcionModulo>> ListarPabellonesAsync(
        int mineraId,
        int? campamentoId,
        bool? soloActivos,
        CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<PabellonOpcionModulo>(new CommandDefinition(
            "dbo.he_sp_modulo_admin_catalogo_pabellones",
            new
            {
                MineraId = mineraId,
                CampamentoId = campamentoId ?? 0,
                SoloActivos = soloActivos ?? true
            },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.AsList();
    }

    public async Task<IReadOnlyList<TipoModuloOpcion>> ListarTiposModuloAsync(
        int empresaMandanteId,
        bool? soloActivos,
        CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<TipoModuloOpcion>(new CommandDefinition(
            "dbo.he_sp_pabellon_admin_catalogo_tipos_modulo",
            new { EmpresaMandanteId = empresaMandanteId, SoloActivos = soloActivos ?? true },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.AsList();
    }

    public async Task<bool> PabellonEstaEnMineraAsync(int pabellonId, int mineraId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        return await conexion.ExecuteScalarAsync<int>(new CommandDefinition(
            """
            SELECT 1
            FROM dbo.Pabellones AS p WITH (NOLOCK)
            INNER JOIN dbo.Campamentos AS c WITH (NOLOCK) ON c.Id = p.CampamentoId
            INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = c.EmpresaMandanteId
            WHERE p.Id = @PabellonId AND e.MineraId = @MineraId
            """,
            new { PabellonId = pabellonId, MineraId = mineraId },
            cancellationToken: cancellationToken)) == 1;
    }
}