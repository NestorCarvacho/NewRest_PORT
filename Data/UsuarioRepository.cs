using System.Data;
using Dapper;
using SGH.Web.Models;

namespace SGH.Web.Data;

public interface IUsuarioRepository
{
    Task<IReadOnlyList<PerfilLoginDto>> ObtienePerfilesLoginAsync(string rut, string passwordHash);
    Task<UsuarioAuthDto?> ObtieneUsuarioAuthAsync(string rut, string passwordHash, int perfilUsuarioId);
}

public class UsuarioRepository(IDbConnectionFactory db) : IUsuarioRepository
{
    public async Task<IReadOnlyList<PerfilLoginDto>> ObtienePerfilesLoginAsync(string rut, string passwordHash)
    {
        using var cn = db.Create();
        var rows = await cn.QueryAsync<PerfilLoginDto>(
            "dbo.NV_USU_ObtienePerfilesLogin",
            new { Rut = rut, Password = passwordHash },
            commandType: CommandType.StoredProcedure);
        return rows.ToList();
    }

    public async Task<UsuarioAuthDto?> ObtieneUsuarioAuthAsync(string rut, string passwordHash, int perfilUsuarioId)
    {
        using var cn = db.Create();
        return await cn.QueryFirstOrDefaultAsync<UsuarioAuthDto>(
            "dbo.NV_USU_ObtieneUsuarioAuth",
            new { Rut = rut, Password = passwordHash, PerfilUsuarioId = perfilUsuarioId },
            commandType: CommandType.StoredProcedure);
    }
}
