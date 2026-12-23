using System.Data;
using SGH.Domain.EstructuraFisica;
using SGH.Domain.EstructuraFisica.Interfaces;
using SGH.Infrastructure.Data;

namespace SGH.Infrastructure.EstructuraFisica.Commands;

public sealed class ComandoStandardsHabitacionMantenimiento : IComandoStandardsHabitacionMantenimiento
{
    public async Task<(bool Ok, string? Mensaje, int? Id)> GuardarAsync(
        StandardHabitacionGuardar datos,
        CancellationToken cancellationToken)
    {
        var oDB = new AD_Global();
        var oCRB = await oDB.DBOpenAsync(300, cancellationToken);
        var idParam = datos.Id <= 0 ? (int?)null : datos.Id;
        if (oCRB.Resultado)
        {
            oDB.NameProcedure = "dbo.he_sp_standard_habitacion_admin_guardar";
            oCRB = oDB.AddParameter("@Id", idParam, ParameterDirection.InputOutput, SqlDbType.Int);
            oCRB = oDB.AddParameter("@Nombre", datos.Nombre);
            oCRB = oDB.AddParameter("@EmpresaMandanteId", datos.EmpresaMandanteId);
            oCRB = oDB.AddParameter("@MineraId", datos.MineraId);
            oCRB = oDB.AddParameter("@IsEditable", datos.IsEditable);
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
            2 => (false, "La empresa mandante no corresponde a la minera.", null),
            3 => (false, ReglasStandardHabitacion.StandardAjenoMinera, null),
            _ => (false, "No se pudo guardar el estándar de habitación.", null)
        };
    }

    public async Task<(bool Ok, string? Mensaje)> EliminarAsync(
        int id,
        int mineraId,
        int usuarioId,
        CancellationToken cancellationToken)
    {
        var oDB = new AD_Global();
        var oCRB = await oDB.DBOpenAsync(300, cancellationToken);
        if (oCRB.Resultado)
        {
            oDB.NameProcedure = "dbo.he_sp_standard_habitacion_admin_eliminar";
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

        return codigo switch
        {
            null or 0 => (true, null),
            1 => (false, ReglasStandardHabitacion.StandardAjenoMinera),
            2 => (false, ReglasStandardHabitacion.ConReferencias),
            _ => (false, "No se pudo desactivar el estándar de habitación.")
        };
    }
}