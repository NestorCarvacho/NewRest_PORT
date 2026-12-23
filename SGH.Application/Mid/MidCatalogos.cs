using SGH.Application.Sesion;
using SGH.Domain.Catalogo;

namespace SGH.Application.Mid;

public sealed class MidCatalogos(IAdministracionCatalogos catalogos)
{
    public const string Ruta = "Mid/MidCatalogos.cs";
    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        Accion("grupos_listar", "Listar grupos", "he_sp_grupo_articulo_admin_listar"),
        Accion("grupos_obtener", "Obtener grupo", "he_sp_grupo_articulo_admin_obtener"),
        Accion("grupos_crear", "Crear grupo", "he_sp_grupo_articulo_admin_guardar"),
        Accion("grupos_editar", "Editar grupo", "he_sp_grupo_articulo_admin_guardar"),
        Accion("grupos_eliminar", "Eliminar grupo", "he_sp_grupo_articulo_admin_eliminar"),
        Accion("articulos_listar", "Listar artículos", "he_sp_articulo_admin_listar"),
        Accion("articulos_obtener", "Obtener artículo", "he_sp_articulo_admin_obtener"),
        Accion("articulos_crear", "Crear artículo", "he_sp_articulo_admin_guardar"),
        Accion("articulos_editar", "Editar artículo", "he_sp_articulo_admin_guardar"),
        Accion("articulos_eliminar", "Eliminar artículo", "he_sp_articulo_admin_eliminar"),
        Accion("estados_listar", "Listar estados", "he_sp_estado_articulo_admin_listar"),
        Accion("estados_obtener", "Obtener estado", "he_sp_estado_articulo_admin_obtener"),
        Accion("estados_crear", "Crear estado", "he_sp_estado_articulo_admin_guardar"),
        Accion("estados_editar", "Editar estado", "he_sp_estado_articulo_admin_guardar"),
        Accion("estados_eliminar", "Eliminar estado", "he_sp_estado_articulo_admin_eliminar")
    ];

    public async Task<EjecucionMid> EjecutarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken ct)
    {
        var bloqueo = AlcanceMid.BloquearSiSinAlcance(sesion);
        if (bloqueo is not null) return bloqueo;
        var id = LecturaPeticion.Entero(filtro, "id");
        var activoRecibido = LecturaPeticion.EnteroOpcional(filtro, "isActive");
        int? activo = activoRecibido is null ? null : activoRecibido == 1 ? 1 : 0;
        var opcion = filtro.Opcion ?? "";
        var (entidad, accion) = opcion.Split('_', 2) is var partes ? (partes[0], partes[1]) : ("", "");
        if (entidad is not ("grupos" or "articulos" or "estados"))
            return MidTurnos.NoImplementada(opcion);
        var padreId = entidad switch {
            "articulos" => LecturaPeticion.Entero(filtro, "grupoId"),
            "estados" => LecturaPeticion.Entero(filtro, "articuloId"),
            _ => 0
        };
        if (accion == "listar")
        {
            if (entidad == "grupos") return EjecucionMid.Ok(await catalogos.ListarGruposAsync(sesion.CampamentoId, sesion.EmpresaMandanteId, sesion.UsuarioId, activo, ct));
            if (padreId <= 0) return EjecucionMid.Fallo(400, entidad == "articulos" ? "Seleccione un grupo válido." : "Seleccione un artículo válido.");
            var padreExiste = entidad == "articulos"
                ? await catalogos.ObtenerGrupoAsync(padreId, sesion.CampamentoId, sesion.EmpresaMandanteId, sesion.UsuarioId, ct) is not null
                : await catalogos.ObtenerArticuloAsync(padreId, sesion.CampamentoId, sesion.EmpresaMandanteId, sesion.UsuarioId, ct) is not null;
            if (!padreExiste) return EjecucionMid.Fallo(404, "El registro padre no existe en el campamento de la sesión.");
            return EjecucionMid.Ok(entidad == "articulos"
                ? await catalogos.ListarArticulosAsync(padreId, sesion.CampamentoId, sesion.EmpresaMandanteId, sesion.UsuarioId, activo, ct)
                : await catalogos.ListarEstadosAsync(padreId, sesion.CampamentoId, sesion.EmpresaMandanteId, sesion.UsuarioId, activo, ct));
        }
        if (accion == "obtener")
        {
            if (id <= 0) return EjecucionMid.Fallo(400, "Seleccione un registro válido.");
            object? item = entidad == "grupos" ? await catalogos.ObtenerGrupoAsync(id, sesion.CampamentoId, sesion.EmpresaMandanteId, sesion.UsuarioId, ct)
                : entidad == "articulos" ? await catalogos.ObtenerArticuloAsync(id, sesion.CampamentoId, sesion.EmpresaMandanteId, sesion.UsuarioId, ct)
                : await catalogos.ObtenerEstadoAsync(id, sesion.CampamentoId, sesion.EmpresaMandanteId, sesion.UsuarioId, ct);
            return item is null ? EjecucionMid.Fallo(404, "El registro no existe.") : EjecucionMid.Ok(item);
        }
        if (accion == "eliminar")
        {
            if (id <= 0) return EjecucionMid.Fallo(400, "Seleccione un registro válido.");
            var existente = entidad == "grupos" ? await catalogos.ObtenerGrupoAsync(id, sesion.CampamentoId, sesion.EmpresaMandanteId, sesion.UsuarioId, ct) is not null
                : entidad == "articulos" ? await catalogos.ObtenerArticuloAsync(id, sesion.CampamentoId, sesion.EmpresaMandanteId, sesion.UsuarioId, ct) is not null
                : await catalogos.ObtenerEstadoAsync(id, sesion.CampamentoId, sesion.EmpresaMandanteId, sesion.UsuarioId, ct) is not null;
            if (!existente) return EjecucionMid.Fallo(404, "El registro no existe.");
            await catalogos.EliminarAsync(entidad, id, sesion.CampamentoId, sesion.EmpresaMandanteId, sesion.UsuarioId, ct);
            return EjecucionMid.Ok(new { resultado = true, mensaje = "Registro eliminado." });
        }
        if (accion is not ("crear" or "editar")) return MidTurnos.NoImplementada(opcion);
        if (accion == "editar" && id <= 0) return EjecucionMid.Fallo(400, "Seleccione un registro válido.");
        var codigo = LecturaPeticion.Texto(filtro, "codigo")?.Trim();
        var nombre = LecturaPeticion.Texto(filtro, "nombre")?.Trim();
        var descripcion = LecturaPeticion.Texto(filtro, "descripcion")?.Trim();
        if (entidad != "grupos" && padreId <= 0)
            return EjecucionMid.Fallo(400, entidad == "articulos" ? "Seleccione un grupo válido." : "Seleccione un artículo válido.");
        if (accion == "crear" && entidad != "grupos")
        {
            var padreExiste = entidad == "articulos"
                ? await catalogos.ObtenerGrupoAsync(padreId, sesion.CampamentoId, sesion.EmpresaMandanteId, sesion.UsuarioId, ct) is not null
                : await catalogos.ObtenerArticuloAsync(padreId, sesion.CampamentoId, sesion.EmpresaMandanteId, sesion.UsuarioId, ct) is not null;
            if (!padreExiste) return EjecucionMid.Fallo(404, "El registro padre no existe en el campamento de la sesión.");
        }
        var padre = entidad == "grupos" ? 0 : padreId;
        var datos = new CatalogoGuardar(id, padre, sesion.CampamentoId, sesion.EmpresaMandanteId, sesion.UsuarioId,
            codigo ?? "", nombre ?? "", !LecturaPeticion.Bandera(filtro, "inactivo"),
            LecturaPeticion.Bandera(filtro, "reqDevolucion"), LecturaPeticion.Entero(filtro, "diasProxEntrega"), descripcion);
        var errorValidacion = ReglasCatalogo.ValidarGuardar(datos, entidad);
        if (errorValidacion is not null) return EjecucionMid.Fallo(400, errorValidacion);
        if (accion == "editar")
        {
            var existente = entidad == "grupos" ? await catalogos.ObtenerGrupoAsync(id, sesion.CampamentoId, sesion.EmpresaMandanteId, sesion.UsuarioId, ct) is not null
                : entidad == "articulos" ? await catalogos.ObtenerArticuloAsync(id, sesion.CampamentoId, sesion.EmpresaMandanteId, sesion.UsuarioId, ct) is not null
                : await catalogos.ObtenerEstadoAsync(id, sesion.CampamentoId, sesion.EmpresaMandanteId, sesion.UsuarioId, ct) is not null;
            if (!existente) return EjecucionMid.Fallo(404, "El registro no existe.");
        }
        var nuevoId = await catalogos.GuardarAsync(entidad, datos, ct);
        return EjecucionMid.Ok(new { resultado = true, mensaje = accion == "crear" ? "Registro creado." : "Registro actualizado.", id = nuevoId });
    }

    private static AccionApi Accion(string opcion, string etiqueta, string procedimiento) => new()
    {
        Id = opcion, Opcion = opcion, Etiqueta = etiqueta, Mid = Ruta, Procedimiento = procedimiento,
        Descripcion = $"{etiqueta} del catálogo de artículos."
    };
}
