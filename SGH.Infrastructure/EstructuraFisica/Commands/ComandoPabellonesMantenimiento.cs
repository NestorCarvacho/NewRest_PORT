using System.Data;
using SGH.Domain.Alcance;
using SGH.Domain.EstructuraFisica.Interfaces;
using SGH.Infrastructure.Data;

namespace SGH.Infrastructure.EstructuraFisica.Commands;

public sealed class ComandoPabellonesMantenimiento : IComandoPabellonesMantenimiento
{
    public async Task<(bool Ok, string? Mensaje, int? Id)> GuardarAsync(
        PabellonGuardar datos,
        CancellationToken cancellationToken)
    {
        var oDB = new AD_Global();
        var oCRB = await oDB.DBOpenAsync(300, cancellationToken);
        var idParam = datos.Id <= 0 ? (int?)null : datos.Id;
        if (oCRB.Resultado)
        {
            oDB.NameProcedure = "dbo.he_sp_pabellon_admin_guardar";
            oCRB = oDB.AddParameter("@Id", idParam, ParameterDirection.InputOutput, SqlDbType.Int);
            oCRB = oDB.AddParameter("@Nombre", datos.Nombre);
            oCRB = oDB.AddParameter("@CampamentoId", datos.CampamentoId);
            oCRB = oDB.AddParameter("@TipoModuloId", datos.TipoModuloId);
            oCRB = oDB.AddParameter("@MineraId", datos.MineraId);
            oCRB = oDB.AddParameter("@Observacion", datos.Observacion);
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
            2 => (false, ReglasAlcance.RegistroAjenoCampamento, null),
            3 => (false, "El tipo de módulo no corresponde al mandante del campamento.", null),
            4 => (false, "El pabellón no existe o no pertenece a la minera.", null),
            _ => (false, "No se pudo guardar el pabellón.", null)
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
            oDB.NameProcedure = "dbo.he_sp_pabellon_admin_eliminar";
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
            : (false, "El pabellón no existe o no pertenece a la minera.");
    }
}