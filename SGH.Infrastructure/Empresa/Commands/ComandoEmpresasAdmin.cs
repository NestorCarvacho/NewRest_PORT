using System.Data;
using SGH.Domain.Empresa.Interfaces;
using SGH.Infrastructure.Data;

namespace SGH.Infrastructure.Empresa.Commands;

public sealed class ComandoEmpresasAdmin : IComandoEmpresasAdmin
{
    public async Task<(bool Ok, string? Mensaje, int? Id)> GuardarAsync(EmpresaGuardar datos, CancellationToken cancellationToken)
    {
        var oDB = new AD_Global();
        var oCRB = await oDB.DBOpenAsync(300, cancellationToken);
        var idParam = datos.Id <= 0 ? (int?)null : datos.Id;
        if (oCRB.Resultado)
        {
            oDB.NameProcedure = "dbo.he_sp_empresa_admin_guardar";
            oCRB = oDB.AddParameter("@Id", idParam, ParameterDirection.InputOutput, SqlDbType.Int);
            oCRB = oDB.AddParameter("@Rut", datos.Rut);
            oCRB = oDB.AddParameter("@Nombre", datos.Nombre);
            oCRB = oDB.AddParameter("@TipoEmpresaTabla", datos.TipoEmpresaTabla);
            oCRB = oDB.AddParameter("@TipoEmpresa", datos.TipoEmpresa);
            oCRB = oDB.AddParameter("@UnidadNegocioId", datos.UnidadNegocioId);
            oCRB = oDB.AddParameter("@EmpresaMandanteId", datos.EmpresaMandanteId);
            oCRB = oDB.AddParameter("@MineraId", datos.MineraId);
            oCRB = oDB.AddParameter("@Email", datos.Email);
            oCRB = oDB.AddParameter("@Telefono", datos.Telefono);
            oCRB = oDB.AddParameter("@Contrato", datos.Contrato);
            oCRB = oDB.AddParameter("@IsActive", datos.IsActive);
            oCRB = oDB.AddParameter("@UsuarioId", datos.UsuarioId);
            oCRB = oDB.AddParameter("@Ret", null, ParameterDirection.Output, SqlDbType.Int);
        }

        if (oCRB.Resultado)
            oCRB = await oDB.ExecuteNonQueryAsync(cancellationToken);

        var codigo = oCRB.Resultado ? oDB.LeerSalidaInt("@Ret") : null;
        var idGuardado = oCRB.Resultado ? oDB.LeerSalidaInt("@Id") : null;
        oDB.DBClose();

        if (!oCRB.Resultado)
            return (false, oCRB.Mensaje, null);

        return codigo switch
        {
            null or 0 => (true, null, idGuardado ?? datos.Id),
            2 => (false, "La unidad de negocio no corresponde a la minera.", null),
            3 => (false, "La empresa no existe o no pertenece a la minera.", null),
            _ => (false, "No se pudo guardar la empresa.", null)
        };
    }

    public async Task<(bool Ok, string? Mensaje)> EliminarAsync(int id, int mineraId, int usuarioId, CancellationToken cancellationToken)
    {
        var oDB = new AD_Global();
        var oCRB = await oDB.DBOpenAsync(300, cancellationToken);
        if (oCRB.Resultado)
        {
            oDB.NameProcedure = "dbo.he_sp_empresa_admin_eliminar";
            oCRB = oDB.AddParameter("@Id", id);
            oCRB = oDB.AddParameter("@MineraId", mineraId);
            oCRB = oDB.AddParameter("@UsuarioId", usuarioId);
            oCRB = oDB.AddParameter("@Ret", null, ParameterDirection.Output, SqlDbType.Int);
        }

        if (oCRB.Resultado)
            oCRB = await oDB.ExecuteNonQueryAsync(cancellationToken);

        var codigo = oCRB.Resultado ? oDB.LeerSalidaInt("@Ret") : null;
        oDB.DBClose();

        if (!oCRB.Resultado)
            return (false, oCRB.Mensaje);

        return codigo is null or 0
            ? (true, null)
            : (false, "La empresa no existe o no pertenece a la minera.");
    }
}