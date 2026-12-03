using System.Data;
using SGH.Domain.Organizacion.Interfaces;
using SGH.Infrastructure.Data;

namespace SGH.Infrastructure.Organizacion.Commands;

public sealed class ComandoDepartamentos : IComandoDepartamentos
{
    public async Task<(bool Ok, string? Mensaje)> GuardarAsync(DepartamentoGuardar datos, CancellationToken cancellationToken)
    {
        var oDB = new AD_Global();
        var oCRB = await oDB.DBOpenAsync(300, cancellationToken);
        if (oCRB.Resultado)
        {
            oDB.NameProcedure = "dbo.DEP_GuardaDepartamento";
            oCRB = oDB.AddParameter("@id", datos.Id);
            oCRB = oDB.AddParameter("@nombre", datos.Nombre);
            oCRB = oDB.AddParameter("@division", datos.DivisionId);
            oCRB = oDB.AddParameter("@isActive", datos.IsActive ? 1 : 0);
            oCRB = oDB.AddParameter("@usuario", datos.UsuarioId);
            oCRB = oDB.AddParameter("@ret", null, ParameterDirection.Output, SqlDbType.Int);
        }

        if (oCRB.Resultado)
            oCRB = await oDB.ExecuteNonQueryAsync(cancellationToken);

        var codigo = oCRB.Resultado ? oDB.LeerSalidaInt("@ret") : null;
        oDB.DBClose();

        if (!oCRB.Resultado)
            return (false, oCRB.Mensaje);

        return codigo is null or 0
            ? (true, null)
            : (false, "No se pudo guardar el departamento.");
    }

    public async Task<(bool Ok, string? Mensaje)> EliminarAsync(int id, CancellationToken cancellationToken)
    {
        var oDB = new AD_Global();
        var oCRB = await oDB.DBOpenAsync(300, cancellationToken);
        if (oCRB.Resultado)
        {
            oDB.NameProcedure = "dbo.DEP_EliminaDepartamento";
            oCRB = oDB.AddParameter("@id", id);
            oCRB = oDB.AddParameter("@ret", null, ParameterDirection.Output, SqlDbType.Int);
        }

        if (oCRB.Resultado)
            oCRB = await oDB.ExecuteNonQueryAsync(cancellationToken);

        var codigo = oCRB.Resultado ? oDB.LeerSalidaInt("@ret") : null;
        oDB.DBClose();

        if (!oCRB.Resultado)
            return (false, oCRB.Mensaje);

        return codigo is null or 0
            ? (true, null)
            : (false, "No se pudo eliminar el departamento.");
    }
}