using SGH.Application.Sesion;
using SGH.Domain.Seguridad;
using SGH.Domain.Seguridad.Interfaces;

namespace SGH.Application.Mid;

public sealed class MidPerfilesUsuario(
    IConsultaPerfilesUsuarioAdmin consulta,
    IComandoPerfilesUsuarioAdmin comando,
    IConsultaUsuariosAdmin usuarios,
    IConsultaPerfilesAdmin perfiles,
    IConsultaCampamentosAdmin campamentos)
{
    public const string Ruta = "Mid/MidPerfilesUsuario.cs";

    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        Accion("listar", "Listar", "dbo.he_sp_perfiles_usuario_listar", "Asignaciones usuario–perfil–campamento."),
        Accion("obtener", "Obtener", "dbo.he_sp_perfiles_usuario_listar", "Detalle de asignación."),
        Accion("crear", "Crear", "dbo.he_sp_perfiles_usuario_guardar", "Nueva asignación."),
        Accion("editar", "Editar", "dbo.he_sp_perfiles_usuario_guardar", "Editar asignación."),
        Accion("catalogousuarios", "Catálogo usuarios", "dbo.he_sp_usuario_admin_listar", "Búsqueda de usuarios."),
        Accion("catalogoperfiles", "Catálogo perfiles", "dbo.he_sp_perfil_listar", "Opciones perfil."),
        Accion("catalogocampamentos", "Catálogo campamentos", "dbo.he_sp_usuario_campamento_admin_listar", "Campamentos mandante.")
    ];

    public async Task<EjecucionMid> EjecutarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var bloqueo = AlcanceSeguridadAdmin.BloquearSiSinMandante(sesion);
        if (bloqueo is not null)
            return bloqueo;

        return filtro.Opcion switch
        {
            "listar" => await ListarAsync(filtro, sesion, cancellationToken),
            "obtener" => await ObtenerAsync(filtro, sesion, cancellationToken),
            "crear" => await GuardarAsync(filtro, sesion, esAlta: true, cancellationToken),
            "editar" => await GuardarAsync(filtro, sesion, esAlta: false, cancellationToken),
            "catalogousuarios" => await CatalogoUsuariosAsync(filtro, sesion, cancellationToken),
            "catalogoperfiles" => await CatalogoPerfilesAsync(sesion, cancellationToken),
            "catalogocampamentos" => await CatalogoCampamentosAsync(sesion, cancellationToken),
            _ => EjecucionMid.Fallo(400, $"La opción '{filtro.Opcion}' no está implementada en el Mid.")
        };
    }

    private async Task<EjecucionMid> CatalogoUsuariosAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var texto = LecturaPeticion.Texto(filtro, "texto");
        var listado = await usuarios.ListarAsync(new FiltroListadoUsuariosAdmin(
            sesion.EmpresaMandanteId, texto, null, true, 1, 30), cancellationToken);
        var opciones = listado.Filas.Select(u => new { u.Id, etiqueta = $"{u.Rut} — {u.Nombre} {u.Apellidos}".Trim() }).ToList();
        return EjecucionMid.Ok(opciones);
    }

    private async Task<EjecucionMid> CatalogoPerfilesAsync(DatosSesion sesion, CancellationToken cancellationToken)
    {
        var filas = await perfiles.ListarAsync(sesion.EmpresaMandanteId, true, cancellationToken);
        return EjecucionMid.Ok(filas.Select(f => new { f.Id, etiqueta = f.Nombre }).ToList());
    }

    private async Task<EjecucionMid> CatalogoCampamentosAsync(DatosSesion sesion, CancellationToken cancellationToken)
    {
        var filas = await campamentos.ListarAsync(sesion.EmpresaMandanteId, cancellationToken);
        return EjecucionMid.Ok(filas.Select(c => new { c.Id, etiqueta = c.Nombre }).ToList());
    }

    private async Task<EjecucionMid> ObtenerAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        if (id <= 0)
            return EjecucionMid.Fallo(400, "Seleccione una asignación.");
        var filas = await consulta.ListarAsync(sesion.EmpresaMandanteId, null, null, true, cancellationToken);
        var fila = filas.FirstOrDefault(f => f.Id == id);
        if (fila is null)
            return EjecucionMid.Fallo(404, "La asignación no existe.");
        return EjecucionMid.Ok(fila);
    }

    private async Task<EjecucionMid> ListarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var usuarioId = LecturaPeticion.EnteroOpcional(filtro, "usuarioId");
        var campamentoId = LecturaPeticion.EnteroOpcional(filtro, "campamentoId");
        var filas = await consulta.ListarAsync(
            sesion.EmpresaMandanteId,
            usuarioId is > 0 ? usuarioId : null,
            campamentoId is > 0 ? campamentoId : null,
            !LecturaPeticion.Bandera(filtro, "incluirInactivos"),
            cancellationToken);
        return EjecucionMid.Ok(filas);
    }

    private async Task<EjecucionMid> GuardarAsync(
        FiltroPeticion filtro,
        DatosSesion sesion,
        bool esAlta,
        CancellationToken cancellationToken)
    {
        var id = esAlta ? 0 : LecturaPeticion.Entero(filtro, "id");
        if (!esAlta && id <= 0)
            return EjecucionMid.Fallo(400, "Seleccione una asignación.");

        var usuarioId = LecturaPeticion.Entero(filtro, "usuarioId");
        var perfilId = LecturaPeticion.Entero(filtro, "perfilId");
        var campamentoId = LecturaPeticion.Entero(filtro, "campamentoId");
        var mandante = LecturaPeticion.Entero(filtro, "empresaMandanteId");
        if (mandante <= 0)
            mandante = sesion.EmpresaMandanteId;

        var regla = ReglasPerfilUsuarioAdmin.ValidarGuardar(usuarioId, perfilId, campamentoId, mandante);
        if (regla is not null)
            return EjecucionMid.Fallo(400, regla);

        var activo = !LecturaPeticion.Bandera(filtro, "inactivo");

        var nuevoId = await comando.GuardarAsync(new PerfilUsuarioGuardar(
            esAlta ? null : id,
            usuarioId,
            perfilId,
            campamentoId,
            mandante,
            activo,
            sesion.UsuarioId), cancellationToken);

        return EjecucionMid.Ok(new { resultado = true, mensaje = esAlta ? "Asignación creada." : "Asignación actualizada.", id = nuevoId });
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