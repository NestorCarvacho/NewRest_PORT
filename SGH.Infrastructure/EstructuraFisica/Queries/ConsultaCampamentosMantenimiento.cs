using System.Data;
using Dapper;
using SGH.Domain.EstructuraFisica.Interfaces;
using SGH.Infrastructure.Persistence;

namespace SGH.Infrastructure.EstructuraFisica.Queries;

public sealed class ConsultaCampamentosMantenimiento(IFabricaConexionSql fabrica) : IConsultaCampamentosMantenimiento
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

    public async Task<IReadOnlyList<CampamentoFila>> ListarAsync(
        int mineraId,
        int? empresaMandanteId,
        string? nombre,
        bool? soloActivos,
        CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<CampamentoFila>(new CommandDefinition(
            "dbo.he_sp_campamento_admin_listar",
            new
            {
                EmpresaMandanteId = empresaMandanteId ?? 0,
                MineraId = mineraId,
                Nombre = string.IsNullOrWhiteSpace(nombre) ? null : nombre.Trim(),
                SoloActivos = soloActivos ?? true
            },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.AsList();
    }

    public async Task<CampamentoDetalle?> ObtenerAsync(int id, int mineraId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        return await conexion.QuerySingleOrDefaultAsync<CampamentoDetalle>(new CommandDefinition(
            "dbo.he_sp_campamento_admin_obtener",
            new { Id = id, MineraId = mineraId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<MandanteOpcion>> ListarMandantesAsync(int mineraId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<MandanteOpcion>(new CommandDefinition(
            "dbo.he_sp_campamento_admin_catalogo_mandantes",
            new { MineraId = mineraId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.AsList();
    }

    public async Task<bool> PerteneceAMineraAsync(int campamentoId, int mineraId, CancellationToken cancellationToken)
    {
        var detalle = await ObtenerAsync(campamentoId, mineraId, cancellationToken);
        return detalle is not null;
    }
}