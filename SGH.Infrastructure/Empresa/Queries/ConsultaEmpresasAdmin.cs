using System.Data;
using Dapper;
using SGH.Domain.Cuenta;
using SGH.Domain.Empresa.Interfaces;
using SGH.Infrastructure.Persistence;

namespace SGH.Infrastructure.Empresa.Queries;

public sealed class ConsultaEmpresasAdmin(IFabricaConexionSql fabrica) : IConsultaEmpresasAdmin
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

    public async Task<IReadOnlyList<EmpresaFila>> ListarAsync(
        int mineraId,
        string? rut,
        string? nombre,
        string? tipoEmpresa,
        string? email,
        string? telefono,
        bool? soloActivos,
        CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<EmpresaFila>(new CommandDefinition(
            "dbo.he_sp_empresa_admin_listar",
            new
            {
                MineraId = mineraId,
                Rut = RutChileno.FiltroBusqueda(rut),
                Nombre = string.IsNullOrWhiteSpace(nombre) ? null : nombre.Trim(),
                TipoEmpresa = string.IsNullOrWhiteSpace(tipoEmpresa) ? null : tipoEmpresa.Trim(),
                Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim(),
                Telefono = string.IsNullOrWhiteSpace(telefono) ? null : telefono.Trim(),
                SoloActivos = soloActivos ?? true
            },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.AsList();
    }

    public async Task<EmpresaDetalle?> ObtenerAsync(int id, int mineraId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        return await conexion.QuerySingleOrDefaultAsync<EmpresaDetalle>(new CommandDefinition(
            "dbo.he_sp_empresa_admin_obtener",
            new { Id = id, MineraId = mineraId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
    }
}