using System.Data;
using SGH.Domain.Listas.Interfaces;
using SGH.Infrastructure.Data;

namespace SGH.Infrastructure.Listas.Commands;

public sealed class ComandoListasMaestras : IComandoListasMaestras
{
    public async Task<(bool Ok, string? Mensaje)> GuardarItemAsync(ListaItemGuardar datos, CancellationToken cancellationToken)
    {
        var oDB = new AD_Global();
        var oCRB = await oDB.DBOpenAsync(300, cancellationToken);
        if (oCRB.Resultado)
        {
            oDB.NameProcedure = "dbo.LIS_GuardaItemLista";
            oCRB = oDB.AddParameter("@id", datos.Id);
            oCRB = oDB.AddParameter("@idTabla", datos.IdTabla);
            oCRB = oDB.AddParameter("@Descripcion", datos.Descripcion);
            oCRB = oDB.AddParameter("@Orden", datos.Orden);
            oCRB = oDB.AddParameter("@Usuario", datos.UsuarioId);
            oCRB = oDB.AddParameter("@Minera", datos.MineraId);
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
            : (false, "No se pudo guardar el ítem de lista.");
    }

    public async Task<(bool Ok, string? Mensaje)> EliminarItemAsync(ListaItemEliminar datos, CancellationToken cancellationToken)
    {
        var oDB = new AD_Global();
        var oCRB = await oDB.DBOpenAsync(300, cancellationToken);
        if (oCRB.Resultado)
        {
            oDB.NameProcedure = "dbo.LIS_EliminaItemLista";
            oCRB = oDB.AddParameter("@idTabla", datos.IdTabla);
            oCRB = oDB.AddParameter("@valor1", datos.Valor1);
            oCRB = oDB.AddParameter("@minera", datos.MineraId);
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
            : (false, "No se pudo eliminar el ítem de lista.");
    }
}