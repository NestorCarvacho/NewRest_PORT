using System.Data;
using Dapper;
using SGH.Domain.Seguridad.Interfaces;
using SGH.Infrastructure.Persistence;

namespace SGH.Infrastructure.Seguridad.Queries;

public sealed class ConsultaCampamentosAdmin(IFabricaConexionSql fabrica) : IConsultaCampamentosAdmin
{
    public async Task<IReadOnlyList<CampamentoOpcion>> ListarAsync(int empresaMandanteId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<CampamentoOpcion>(new CommandDefinition(
            "dbo.he_sp_usuario_campamento_admin_listar",
            new { EmpresaMandanteId = empresaMandanteId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.AsList();
    }
}

public sealed class ConsultaUsuariosAdmin(IFabricaConexionSql fabrica) : IConsultaUsuariosAdmin
{
    public async Task<ListadoUsuariosPaginado> ListarAsync(FiltroListadoUsuariosAdmin filtro, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        using var multi = await conexion.QueryMultipleAsync(new CommandDefinition(
            "dbo.he_sp_usuario_admin_listar",
            new
            {
                EmpresaMandanteId = filtro.EmpresaMandanteId,
                Texto = filtro.Texto,
                Rut = filtro.Rut,
                SoloActivos = filtro.SoloActivos,
                Pagina = filtro.Pagina,
                TamanoPagina = filtro.TamanoPagina,
                PerfilId = filtro.PerfilId,
                UsuarioId = filtro.UsuarioId,
                OrdenColumna = filtro.OrdenColumna,
                OrdenAsc = filtro.OrdenAscendente
            },
            commandType: CommandType.StoredProcedure,
            commandTimeout: 120,
            cancellationToken: cancellationToken));

        var total = await multi.ReadSingleAsync<int>();
        var filas = (await multi.ReadAsync<UsuarioAdminListado>()).AsList();
        return new ListadoUsuariosPaginado(filas, total, filtro.Pagina, filtro.TamanoPagina);
    }

    public async Task<UsuarioAdminDetalle?> ObtenerAsync(int id, int empresaMandanteId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        return await conexion.QuerySingleOrDefaultAsync<UsuarioAdminDetalle>(new CommandDefinition(
            "dbo.he_sp_usuario_admin_obtener",
            new { Id = id, EmpresaMandanteId = empresaMandanteId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
    }
}

public sealed class ConsultaPerfilesAdmin(IFabricaConexionSql fabrica) : IConsultaPerfilesAdmin
{
    public async Task<IReadOnlyList<PerfilListado>> ListarAsync(int empresaMandanteId, bool soloActivos, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<PerfilListado>(new CommandDefinition(
            "dbo.he_sp_perfil_listar",
            new { EmpresaMandanteId = empresaMandanteId, SoloActivos = soloActivos },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.AsList();
    }

    public async Task<PerfilDetalle?> ObtenerAsync(int id, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        return await conexion.QuerySingleOrDefaultAsync<PerfilDetalle>(new CommandDefinition(
            "dbo.he_sp_perfil_obtener",
            new { Id = id },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
    }
}

public sealed class ConsultaPerfilesUsuarioAdmin(IFabricaConexionSql fabrica) : IConsultaPerfilesUsuarioAdmin
{
    public async Task<IReadOnlyList<PerfilUsuarioListado>> ListarAsync(
        int empresaMandanteId,
        int? usuarioId,
        int? campamentoId,
        bool soloActivos,
        CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<PerfilUsuarioListado>(new CommandDefinition(
            "dbo.he_sp_perfiles_usuario_listar",
            new
            {
                EmpresaMandanteId = empresaMandanteId,
                UsuarioIdFiltro = usuarioId,
                CampamentoId = campamentoId,
                SoloActivos = soloActivos
            },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.AsList();
    }
}

public sealed class ConsultaMenusAdmin(IFabricaConexionSql fabrica) : IConsultaMenusAdmin
{
    public async Task<IReadOnlyList<MenuAdminListado>> ListarAsync(bool soloActivos, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<MenuAdminListado>(new CommandDefinition(
            "dbo.he_sp_menu_admin_listar",
            new { SoloActivos = soloActivos },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.AsList();
    }

    public async Task<MenuAdminListado?> ObtenerAsync(int id, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        return await conexion.QuerySingleOrDefaultAsync<MenuAdminListado>(new CommandDefinition(
            "dbo.he_sp_menu_admin_obtener",
            new { Id = id },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<MenuPerfilFila>> ListarPorPerfilAsync(int perfilId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<MenuPerfilFila>(new CommandDefinition(
            "dbo.he_sp_menus_perfil_listar",
            new { PerfilId = perfilId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.AsList();
    }
}

public sealed class ConsultaPoliticasAdmin(IFabricaConexionSql fabrica) : IConsultaPoliticasAdmin
{
    public async Task<IReadOnlyList<PoliticaListado>> ListarAsync(CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<PoliticaListado>(new CommandDefinition(
            "dbo.he_sp_politica_admin_listar",
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.AsList();
    }

    public async Task<PoliticaDetalle?> ObtenerAsync(int id, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        return await conexion.QuerySingleOrDefaultAsync<PoliticaDetalle>(new CommandDefinition(
            "dbo.he_sp_politica_admin_obtener",
            new { Id = id },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
    }
}