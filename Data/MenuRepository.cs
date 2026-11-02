using System.Data;
using System.Globalization;
using Dapper;
using SGH.Web.Models;

namespace SGH.Web.Data;

public interface IMenuRepository
{
    Task<IReadOnlyList<MenuItem>> ObtieneMenusAsync(int perfilId, int usuarioId);
}

public class MenuRepository(IDbConnectionFactory db) : IMenuRepository
{
    public async Task<IReadOnlyList<MenuItem>> ObtieneMenusAsync(int perfilId, int usuarioId)
    {
        using var cn = db.Create();
        var flat = (await cn.QueryAsync<MenuItem>(
            "dbo.NV_MNU_ObtieneMenusPerfilUsuario",
            new { PerfilId = perfilId, UsuarioId = usuarioId, Cultura = CultureInfo.CurrentUICulture.Name },
            commandType: CommandType.StoredProcedure)).ToList();

        var byId = flat.ToDictionary(m => m.Id);
        foreach (var m in flat.Where(m => m.Padre is not null))
            if (byId.TryGetValue(m.Padre!.Value, out var parent))
                parent.Children.Add(m);

        // Solo raíces: un hijo cuyo padre el perfil no tiene asignado queda fuera del menú.
        return flat.Where(m => m.Padre is null).OrderBy(m => m.Orden).ToList();
    }
}
