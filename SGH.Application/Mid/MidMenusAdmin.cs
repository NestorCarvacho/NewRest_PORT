using SGH.Application.Sesion;
using SGH.Domain.Seguridad;
using SGH.Domain.Seguridad.Interfaces;

namespace SGH.Application.Mid;

public sealed class MidMenusAdmin(IConsultaMenusAdmin consulta, IComandoMenusAdmin comando)
{
    public const string Ruta = "Mid/MidMenusAdmin.cs";

    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        Accion("listar", "Listar", "dbo.he_sp_menu_admin_listar", "Ítems de menú."),
        Accion("obtener", "Obtener", "dbo.he_sp_menu_admin_obtener", "Detalle de ítem."),
        Accion("crear", "Crear", "dbo.he_sp_menu_admin_guardar", "Alta de menú."),
        Accion("editar", "Editar", "dbo.he_sp_menu_admin_guardar", "Edición de menú."),
        Accion("listarperfil", "Menú por perfil", "dbo.he_sp_menus_perfil_listar", "Matriz MenusPerfil."),
        Accion("agregarperfil", "Agregar a perfil", "dbo.he_sp_menus_perfil_agregar", "Asociar ítem a perfil."),
        Accion("quitarperfil", "Quitar de perfil", "dbo.he_sp_menus_perfil_quitar", "Quitar ítem de perfil.")
    ];

    public async Task<EjecucionMid> EjecutarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var bloqueo = AlcanceSeguridadAdmin.BloquearSiSinMandante(sesion);
        if (bloqueo is not null)
            return bloqueo;

        return filtro.Opcion switch
        {
            "listar" => await ListarAsync(filtro, cancellationToken),
            "obtener" => await ObtenerAsync(filtro, cancellationToken),
            "crear" => await GuardarMenuAsync(filtro, sesion, esAlta: true, cancellationToken),
            "editar" => await GuardarMenuAsync(filtro, sesion, esAlta: false, cancellationToken),
            "listarperfil" => await ListarPerfilAsync(filtro, cancellationToken),
            "agregarperfil" => await AgregarPerfilAsync(filtro, sesion, cancellationToken),
            "quitarperfil" => await QuitarPerfilAsync(filtro, cancellationToken),
            _ => EjecucionMid.Fallo(400, $"La opción '{filtro.Opcion}' no está implementada en el Mid.")
        };
    }

    private async Task<EjecucionMid> ListarAsync(FiltroPeticion filtro, CancellationToken cancellationToken)
    {
        var filas = await consulta.ListarAsync(!LecturaPeticion.Bandera(filtro, "incluirInactivos"), cancellationToken);
        return EjecucionMid.Ok(filas);
    }

    private async Task<EjecucionMid> ObtenerAsync(FiltroPeticion filtro, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        if (id <= 0)
            return EjecucionMid.Fallo(400, "Seleccione un ítem de menú.");
        var detalle = await consulta.ObtenerAsync(id, cancellationToken);
        if (detalle is null)
            return EjecucionMid.Fallo(404, "El ítem no existe.");
        return EjecucionMid.Ok(detalle);
    }

    private async Task<EjecucionMid> GuardarMenuAsync(
        FiltroPeticion filtro,
        DatosSesion sesion,
        bool esAlta,
        CancellationToken cancellationToken)
    {
        var id = esAlta ? 0 : LecturaPeticion.Entero(filtro, "id");
        if (!esAlta && id <= 0)
            return EjecucionMid.Fallo(400, "Seleccione un ítem de menú.");

        var nombre = LecturaPeticion.Texto(filtro, "nombre");
        var link = LecturaPeticion.Texto(filtro, "link");
        var regla = ReglasMenuAdmin.ValidarGuardar(nombre, link);
        if (regla is not null)
            return EjecucionMid.Fallo(400, regla);

        var padreId = LecturaPeticion.EnteroOpcional(filtro, "padreId");
        var ubicacion = LecturaPeticion.Texto(filtro, "ubicacion") ?? "side";
        var orden = LecturaPeticion.Entero(filtro, "orden");
        var icono = LecturaPeticion.Texto(filtro, "icono");
        var activo = !LecturaPeticion.Bandera(filtro, "inactivo");

        var nuevoId = await comando.GuardarMenuAsync(new MenuAdminGuardar(
            esAlta ? null : id,
            nombre!.Trim(),
            link!.Trim(),
            padreId is > 0 ? padreId : null,
            ubicacion,
            orden,
            icono,
            activo,
            sesion.UsuarioId), cancellationToken);

        return EjecucionMid.Ok(new { resultado = true, mensaje = esAlta ? "Menú creado." : "Menú actualizado.", id = nuevoId });
    }

    private async Task<EjecucionMid> ListarPerfilAsync(FiltroPeticion filtro, CancellationToken cancellationToken)
    {
        var perfilId = LecturaPeticion.Entero(filtro, "perfilId");
        if (perfilId <= 0)
            return EjecucionMid.Fallo(400, "Seleccione un perfil.");
        var filas = await consulta.ListarPorPerfilAsync(perfilId, cancellationToken);
        return EjecucionMid.Ok(filas);
    }

    private async Task<EjecucionMid> AgregarPerfilAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var perfilId = LecturaPeticion.Entero(filtro, "perfilId");
        var menuId = LecturaPeticion.Entero(filtro, "menuId");
        if (perfilId <= 0 || menuId <= 0)
            return EjecucionMid.Fallo(400, "Seleccione perfil e ítem de menú.");
        await comando.AgregarMenuPerfilAsync(perfilId, menuId, sesion.UsuarioId, cancellationToken);
        return EjecucionMid.Ok(new { resultado = true, mensaje = "Ítem asociado al perfil." });
    }

    private async Task<EjecucionMid> QuitarPerfilAsync(FiltroPeticion filtro, CancellationToken cancellationToken)
    {
        var perfilId = LecturaPeticion.Entero(filtro, "perfilId");
        var menuId = LecturaPeticion.Entero(filtro, "menuId");
        if (perfilId <= 0 || menuId <= 0)
            return EjecucionMid.Fallo(400, "Seleccione perfil e ítem de menú.");
        await comando.QuitarMenuPerfilAsync(perfilId, menuId, cancellationToken);
        return EjecucionMid.Ok(new { resultado = true, mensaje = "Ítem quitado del perfil." });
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