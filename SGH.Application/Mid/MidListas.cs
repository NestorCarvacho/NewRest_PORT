using SGH.Application.Sesion;
using SGH.Domain.Listas;
using SGH.Domain.Listas.Interfaces;

namespace SGH.Application.Mid;

public sealed class MidListas(IConsultaListasMaestras consulta, IComandoListasMaestras comando)
{
    public const string Ruta = "Mid/MidListas.cs";

    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        Accion("listarCatalogos", "Catálogos", "dbo.LIS_ObtieneListas", "Cabeceras por minera."),
        Accion("listar", "Listar", "dbo.LIS_ObtenerListasPorMinera", "Ítems de un IdTabla."),
        Accion("obtener", "Obtener", "dbo.LIS_ObtenerListasPorMinera", "Detalle de un ítem."),
        Accion("crear", "Crear", "dbo.LIS_GuardaItemLista", "Alta de ítem."),
        Accion("editar", "Editar", "dbo.LIS_GuardaItemLista", "Edición de ítem."),
        Accion("eliminar", "Eliminar", "dbo.LIS_EliminaItemLista", "Baja de ítem.")
    ];

    public async Task<EjecucionMid> EjecutarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var bloqueo = AlcanceMid.BloquearSiSinAlcance(sesion);
        if (bloqueo is not null)
            return bloqueo;

        var mineraId = await consulta.ResolverMineraIdAsync(sesion.EmpresaMandanteId, cancellationToken);
        var reglaMinera = ReglasListas.ValidarMinera(mineraId);
        if (reglaMinera is not null)
            return EjecucionMid.Fallo(400, reglaMinera);

        return filtro.Opcion switch
        {
            "listarCatalogos" => await ListarCatalogosAsync(mineraId, cancellationToken),
            "listar" => await ListarItemsAsync(filtro, mineraId, cancellationToken),
            "obtener" => await ObtenerAsync(filtro, mineraId, cancellationToken),
            "crear" => await GuardarAsync(filtro, sesion, mineraId, esAlta: true, cancellationToken),
            "editar" => await GuardarAsync(filtro, sesion, mineraId, esAlta: false, cancellationToken),
            "eliminar" => await EliminarAsync(filtro, sesion, mineraId, cancellationToken),
            _ => EjecucionMid.Fallo(400, $"La opción '{filtro.Opcion}' no está implementada en el Mid.")
        };
    }

    private async Task<EjecucionMid> ListarCatalogosAsync(int mineraId, CancellationToken cancellationToken)
    {
        var filas = await consulta.ListarCatalogosAsync(mineraId, soloConDetalleEditable: true, cancellationToken);
        return EjecucionMid.Ok(filas);
    }

    private async Task<EjecucionMid> ListarItemsAsync(FiltroPeticion filtro, int mineraId, CancellationToken cancellationToken)
    {
        var idTabla = LecturaPeticion.Entero(filtro, "idTabla");
        var regla = ReglasListas.ValidarIdTabla(idTabla);
        if (regla is not null)
            return EjecucionMid.Fallo(400, regla);

        var filas = await consulta.ListarItemsAsync(mineraId, idTabla, cancellationToken);
        var detalle = filas
            .Where(f => !string.Equals(f.Tipo, "Cabecera", StringComparison.OrdinalIgnoreCase))
            .Where(f => f.IsEditable)
            .ToList();
        return EjecucionMid.Ok(detalle);
    }

    private async Task<EjecucionMid> ObtenerAsync(FiltroPeticion filtro, int mineraId, CancellationToken cancellationToken)
    {
        var idTabla = LecturaPeticion.Entero(filtro, "idTabla");
        var reglaTabla = ReglasListas.ValidarIdTabla(idTabla);
        if (reglaTabla is not null)
            return EjecucionMid.Fallo(400, reglaTabla);

        var valor1 = LecturaPeticion.Texto(filtro, "valor1");
        var reglaValor = ReglasListas.ValidarValor1(valor1);
        if (reglaValor is not null)
            return EjecucionMid.Fallo(400, reglaValor);

        var tipo = LecturaPeticion.Texto(filtro, "tipo") ?? "Detalle";
        var item = await consulta.ObtenerItemAsync(mineraId, idTabla, tipo, valor1!.Trim(), cancellationToken);
        if (item is null)
            return EjecucionMid.Fallo(404, "El ítem no existe en el catálogo.");
        return EjecucionMid.Ok(item);
    }

    private async Task<EjecucionMid> GuardarAsync(
        FiltroPeticion filtro,
        DatosSesion sesion,
        int mineraId,
        bool esAlta,
        CancellationToken cancellationToken)
    {
        var idTabla = LecturaPeticion.Entero(filtro, "idTabla");
        var reglaTabla = ReglasListas.ValidarIdTabla(idTabla);
        if (reglaTabla is not null)
            return EjecucionMid.Fallo(400, reglaTabla);

        var descripcion = LecturaPeticion.Texto(filtro, "descripcion");
        var reglaDesc = ReglasListas.ValidarDescripcion(descripcion);
        if (reglaDesc is not null)
            return EjecucionMid.Fallo(400, reglaDesc);

        var valor1 = LecturaPeticion.Texto(filtro, "valor1");
        var reglaValor = ReglasListas.ValidarValor1(valor1);
        if (reglaValor is not null)
            return EjecucionMid.Fallo(400, reglaValor);

        var orden = LecturaPeticion.Entero(filtro, "orden");
        if (orden < 0)
            orden = 0;

        if (!esAlta)
        {
            var existente = await consulta.ObtenerItemAsync(
                mineraId,
                idTabla,
                LecturaPeticion.Texto(filtro, "tipo") ?? "Detalle",
                valor1!.Trim(),
                cancellationToken);
            if (existente is null)
                return EjecucionMid.Fallo(404, "El ítem no existe en el catálogo.");
            if (!existente.IsEditable)
                return EjecucionMid.Fallo(400, ReglasListas.ItemNoEditable);
        }

        var id = esAlta ? 0 : LecturaPeticion.Entero(filtro, "id");

        var resultado = await comando.GuardarItemAsync(new ListaItemGuardar(
            id,
            idTabla,
            descripcion!.Trim(),
            valor1!.Trim(),
            orden,
            mineraId,
            sesion.UsuarioId), cancellationToken);

        if (!resultado.Ok)
            return EjecucionMid.Fallo(400, resultado.Mensaje ?? "No se pudo guardar el ítem de lista.");

        return EjecucionMid.Ok(new
        {
            resultado = true,
            mensaje = esAlta ? "Ítem creado." : "Ítem actualizado.",
            idTabla,
            valor1 = valor1.Trim()
        });
    }

    private async Task<EjecucionMid> EliminarAsync(
        FiltroPeticion filtro,
        DatosSesion sesion,
        int mineraId,
        CancellationToken cancellationToken)
    {
        var idTabla = LecturaPeticion.Entero(filtro, "idTabla");
        var reglaTabla = ReglasListas.ValidarIdTabla(idTabla);
        if (reglaTabla is not null)
            return EjecucionMid.Fallo(400, reglaTabla);

        var valor1 = LecturaPeticion.Texto(filtro, "valor1");
        var reglaValor = ReglasListas.ValidarValor1(valor1);
        if (reglaValor is not null)
            return EjecucionMid.Fallo(400, reglaValor);

        var existente = await consulta.ObtenerItemAsync(
            mineraId,
            idTabla,
            LecturaPeticion.Texto(filtro, "tipo") ?? "Detalle",
            valor1!.Trim(),
            cancellationToken);
        if (existente is null)
            return EjecucionMid.Fallo(404, "El ítem no existe en el catálogo.");
        if (!existente.IsEditable)
            return EjecucionMid.Fallo(400, ReglasListas.ItemNoEditable);

        var resultado = await comando.EliminarItemAsync(new ListaItemEliminar(
            idTabla,
            valor1!.Trim(),
            mineraId,
            sesion.UsuarioId), cancellationToken);

        if (!resultado.Ok)
            return EjecucionMid.Fallo(400, resultado.Mensaje ?? "No se pudo eliminar el ítem de lista.");

        return EjecucionMid.Ok(new { resultado = true, mensaje = "Ítem eliminado." });
    }

    private static AccionApi Accion(string opcion, string etiqueta, string procedimiento, string descripcion) => new()
    {
        Id = opcion,
        Opcion = opcion,
        Etiqueta = etiqueta,
        Mid = Ruta,
        Procedimiento = procedimiento,
        Descripcion = descripcion
    };
}