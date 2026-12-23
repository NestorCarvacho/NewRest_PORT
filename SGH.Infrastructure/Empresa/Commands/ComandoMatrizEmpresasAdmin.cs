using System.Data;
using Dapper;
using SGH.Domain.Empresa.Interfaces;
using SGH.Infrastructure.Persistence;

namespace SGH.Infrastructure.Empresa.Commands;

public sealed class ComandoMatrizEmpresasAdmin(IFabricaConexionSql fabrica) : IComandoMatrizEmpresasAdmin
{
    public async Task<(bool Ok, string? Mensaje, int? Id)> CrearAsync(
        MatrizEmpresaGuardar datos,
        CancellationToken cancellationToken = default)
    {
        using var conexion = fabrica.Crear();

        var parametros = new DynamicParameters();
        parametros.Add("@EmpresaMandanteId", datos.EmpresaMandanteId);
        parametros.Add("@AreaEmpresaContratistaId", datos.AreaEmpresaContratistaId);
        parametros.Add("@MineraId", datos.MineraId);
        parametros.Add("@UsuarioId", datos.UsuarioId);
        parametros.Add("@Ret", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await conexion.ExecuteAsync(new CommandDefinition(
            "dbo.he_sp_matriz_empresa_mandante_guardar",
            parametros,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));

        var ret = parametros.Get<int>("@Ret");
        return ret switch
        {
            0 => (true, null, datos.EmpresaMandanteId),
            1 => (false, "Empresa mandante inválida o no existe.", null),
            2 => (false, "Área de empresa contratista inválida o no existe.", null),
            3 => (false, "La relación ya existe.", null),
            _ => (false, "Error al guardar la relación.", null)
        };
    }

    public async Task<(bool Ok, string? Mensaje)> EliminarAsync(
        int empresaMandanteId,
        int areaEmpresaContratistaId,
        int mineraId,
        CancellationToken cancellationToken = default)
    {
        using var conexion = fabrica.Crear();

        var parametros = new DynamicParameters();
        parametros.Add("@EmpresaMandanteId", empresaMandanteId);
        parametros.Add("@AreaEmpresaContratistaId", areaEmpresaContratistaId);
        parametros.Add("@MineraId", mineraId);
        parametros.Add("@Ret", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await conexion.ExecuteAsync(new CommandDefinition(
            "dbo.he_sp_matriz_empresa_mandante_eliminar",
            parametros,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));

        var ret = parametros.Get<int>("@Ret");
        return ret switch
        {
            0 => (true, null),
            1 => (false, "Empresa mandante no encontrada en la minera."),
            _ => (false, "Error al eliminar la relación.")
        };
    }
}
