using System.Data;
using Dapper;
using SGH.Domain.Seguridad.Interfaces;
using SGH.Infrastructure.Persistence;

namespace SGH.Infrastructure.Seguridad.Commands;

public sealed class ComandoUsuariosAdmin(IFabricaConexionSql fabrica) : IComandoUsuariosAdmin
{
    public async Task<int> GuardarAsync(UsuarioAdminGuardar datos, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var parametros = new DynamicParameters();
        parametros.Add("@Id", datos.Id.GetValueOrDefault(0), DbType.Int32, ParameterDirection.InputOutput);
        parametros.Add("@Rut", datos.Rut);
        parametros.Add("@Nombre", datos.Nombre);
        parametros.Add("@Apellidos", datos.Apellidos);
        parametros.Add("@PerfilId", datos.PerfilId);
        parametros.Add("@EmpresaMandanteId", datos.EmpresaMandanteId);
        parametros.Add("@IsActive", datos.IsActive);
        parametros.Add("@PasswordHash", datos.PasswordHash);
        parametros.Add("@UsuarioId", datos.UsuarioSesionId);

        await conexion.ExecuteAsync(new CommandDefinition(
            "dbo.he_sp_usuario_admin_guardar",
            parametros,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));

        return parametros.Get<int>("@Id");
    }
}

public sealed class ComandoPerfilesAdmin(IFabricaConexionSql fabrica) : IComandoPerfilesAdmin
{
    public async Task<int> GuardarAsync(PerfilGuardar datos, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var parametros = new DynamicParameters();
        parametros.Add("@Id", datos.Id.GetValueOrDefault(0), DbType.Int32, ParameterDirection.InputOutput);
        parametros.Add("@Nombre", datos.Nombre);
        parametros.Add("@Descripcion", datos.Descripcion);
        parametros.Add("@IsActive", datos.IsActive);
        parametros.Add("@MineraId", datos.MineraId);
        parametros.Add("@UsuarioId", datos.UsuarioSesionId);

        await conexion.ExecuteAsync(new CommandDefinition(
            "dbo.he_sp_perfil_guardar",
            parametros,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));

        return parametros.Get<int>("@Id");
    }
}

public sealed class ComandoPerfilesUsuarioAdmin(IFabricaConexionSql fabrica) : IComandoPerfilesUsuarioAdmin
{
    public async Task<int> GuardarAsync(PerfilUsuarioGuardar datos, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var parametros = new DynamicParameters();
        parametros.Add("@Id", datos.Id.GetValueOrDefault(0), DbType.Int32, ParameterDirection.InputOutput);
        parametros.Add("@UsuarioIdAsignacion", datos.UsuarioId);
        parametros.Add("@PerfilId", datos.PerfilId);
        parametros.Add("@CampamentoId", datos.CampamentoId);
        parametros.Add("@EmpresaMandanteId", datos.EmpresaMandanteId);
        parametros.Add("@IsActive", datos.IsActive);
        parametros.Add("@UsuarioId", datos.UsuarioSesionId);

        await conexion.ExecuteAsync(new CommandDefinition(
            "dbo.he_sp_perfiles_usuario_guardar",
            parametros,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));

        return parametros.Get<int>("@Id");
    }
}

public sealed class ComandoMenusAdmin(IFabricaConexionSql fabrica) : IComandoMenusAdmin
{
    public async Task<int> GuardarMenuAsync(MenuAdminGuardar datos, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var parametros = new DynamicParameters();
        parametros.Add("@Id", datos.Id.GetValueOrDefault(0), DbType.Int32, ParameterDirection.InputOutput);
        parametros.Add("@Nombre", datos.Nombre);
        parametros.Add("@Link", datos.Link);
        parametros.Add("@PadreId", datos.PadreId);
        parametros.Add("@Ubicacion", datos.Ubicacion);
        parametros.Add("@Orden", datos.Orden);
        parametros.Add("@Icono", datos.Icono);
        parametros.Add("@IsActive", datos.IsActive);
        parametros.Add("@UsuarioId", datos.UsuarioSesionId);

        await conexion.ExecuteAsync(new CommandDefinition(
            "dbo.he_sp_menu_admin_guardar",
            parametros,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));

        return parametros.Get<int>("@Id");
    }

    public async Task AgregarMenuPerfilAsync(int perfilId, int menuId, int usuarioId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        await conexion.ExecuteAsync(new CommandDefinition(
            "dbo.he_sp_menus_perfil_agregar",
            new { PerfilId = perfilId, MenuId = menuId, UsuarioId = usuarioId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
    }

    public async Task<int> QuitarMenuPerfilAsync(int perfilId, int menuId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        return await conexion.ExecuteScalarAsync<int>(new CommandDefinition(
            "dbo.he_sp_menus_perfil_quitar",
            new { PerfilId = perfilId, MenuId = menuId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
    }
}

public sealed class ComandoPoliticasAdmin(IFabricaConexionSql fabrica) : IComandoPoliticasAdmin
{
    public async Task<int> GuardarAsync(PoliticaGuardar datos, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var parametros = new DynamicParameters();
        parametros.Add("@Id", datos.Id.GetValueOrDefault(0), DbType.Int32, ParameterDirection.InputOutput);
        parametros.Add("@Nombre", datos.Nombre);
        parametros.Add("@Version", datos.Version);
        parametros.Add("@Texto", datos.Texto);
        parametros.Add("@IsActive", datos.IsActive);
        parametros.Add("@UsuarioId", datos.UsuarioSesionId);

        await conexion.ExecuteAsync(new CommandDefinition(
            "dbo.he_sp_politica_admin_guardar",
            parametros,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));

        return parametros.Get<int>("@Id");
    }
}