using SGH.Application.Sesion;
using SGH.Domain.Cuenta;
using SGH.Domain.Cuenta.Interfaces;
using SGH.Domain.Seguridad;
using SGH.Domain.Seguridad.Interfaces;

namespace SGH.Application.Mid;

public sealed class MidUsuarios(
    IConsultaUsuariosAdmin consulta,
    IComandoUsuariosAdmin comando,
    IConsultaPerfilesAdmin perfiles,
    IVerificadorContrasena verificador)
{
    public const string Ruta = "Mid/MidUsuarios.cs";

    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        Accion("listar", "Listar", "dbo.he_sp_usuario_admin_listar", "Listado paginado de usuarios."),
        Accion("obtener", "Obtener", "dbo.he_sp_usuario_admin_obtener", "Detalle de usuario."),
        Accion("crear", "Crear", "dbo.he_sp_usuario_admin_guardar", "Alta de usuario."),
        Accion("editar", "Editar", "dbo.he_sp_usuario_admin_guardar", "Actualización de usuario."),
        Accion("catalogoperfiles", "Catálogo perfiles", "dbo.he_sp_perfil_listar", "Opciones para combo perfil."),
        Accion("catalogousuarios", "Catálogo usuarios", "dbo.he_sp_usuario_admin_listar", "Búsqueda de usuarios para filtros.")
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
            "catalogoperfiles" => await CatalogoPerfilesAsync(sesion, cancellationToken),
            "catalogousuarios" => await CatalogoUsuariosAsync(filtro, sesion, cancellationToken),
            _ => EjecucionMid.Fallo(400, $"La opción '{filtro.Opcion}' no está implementada en el Mid.")
        };
    }

    private async Task<EjecucionMid> CatalogoPerfilesAsync(DatosSesion sesion, CancellationToken cancellationToken)
    {
        var filas = await perfiles.ListarAsync(sesion.EmpresaMandanteId, soloActivos: true, cancellationToken);
        var opciones = filas.Select(f => new { f.Id, etiqueta = f.Nombre }).ToList();
        return EjecucionMid.Ok(opciones);
    }

    private async Task<EjecucionMid> CatalogoUsuariosAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var texto = RutChileno.TextoBusquedaUsuario(LecturaPeticion.Texto(filtro, "texto"));
        var pagina = LecturaPeticion.Entero(filtro, "pagina");
        if (pagina <= 0)
            pagina = 1;
        var tamano = LecturaPeticion.Entero(filtro, "tamanoPagina");
        if (tamano <= 0)
            tamano = ReglasUsuarioAdmin.TamanoCatalogoFiltro;
        if (tamano > ReglasUsuarioAdmin.TamanoPaginaMaximo)
            tamano = ReglasUsuarioAdmin.TamanoCatalogoFiltro;

        var listado = await consulta.ListarAsync(new FiltroListadoUsuariosAdmin(
            sesion.EmpresaMandanteId, texto, null, SoloActivos: false, pagina, tamano,
            OrdenColumna: "apellidos", OrdenAscendente: true), cancellationToken);
        var opciones = listado.Filas.Select(u => new
        {
            u.Id,
            etiqueta = $"{RutChileno.Formatear(u.Rut)} — {u.Nombre} {u.Apellidos}".Trim()
        }).ToList();
        return EjecucionMid.Ok(new
        {
            filas = opciones,
            listado.TotalRegistros,
            pagina,
            tamanoPagina = tamano
        });
    }

    private async Task<EjecucionMid> ListarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var pagina = LecturaPeticion.Entero(filtro, "pagina");
        if (pagina <= 0)
            pagina = 1;
        var tamano = LecturaPeticion.Entero(filtro, "tamanoPagina");
        if (tamano <= 0)
            tamano = ReglasUsuarioAdmin.TamanoPaginaPorDefecto;

        var validacion = ReglasUsuarioAdmin.ValidarListado(pagina, tamano);
        if (validacion is not null)
            return EjecucionMid.Fallo(400, validacion);

        var usuarioId = LecturaPeticion.EnteroOpcional(filtro, "usuarioId");
        var perfilId = LecturaPeticion.EnteroOpcional(filtro, "perfilId");
        var (ordenColumna, ordenAsc) = ReglasUsuarioAdmin.ResolverOrden(
            LecturaPeticion.Texto(filtro, "ordenColumna"),
            LecturaPeticion.Texto(filtro, "ordenDireccion"));
        var listado = await consulta.ListarAsync(new FiltroListadoUsuariosAdmin(
            sesion.EmpresaMandanteId,
            RutChileno.TextoBusquedaUsuario(LecturaPeticion.Texto(filtro, "texto")),
            RutChileno.FiltroBusqueda(LecturaPeticion.Texto(filtro, "rut")),
            !LecturaPeticion.Bandera(filtro, "incluirInactivos"),
            pagina,
            tamano,
            perfilId is > 0 ? perfilId : null,
            usuarioId is > 0 ? usuarioId : null,
            ordenColumna,
            ordenAsc), cancellationToken);

        var filas = listado.Filas
            .Select(u => u with { Rut = RutChileno.Formatear(u.Rut) })
            .ToList();
        return EjecucionMid.Ok(listado with { Filas = filas });
    }

    private async Task<EjecucionMid> ObtenerAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        if (id <= 0)
            return EjecucionMid.Fallo(400, "Seleccione un usuario.");

        var detalle = await consulta.ObtenerAsync(id, sesion.EmpresaMandanteId, cancellationToken);
        if (detalle is null)
            return EjecucionMid.Fallo(404, "El usuario no existe.");

        return EjecucionMid.Ok(detalle with { Rut = RutChileno.Formatear(detalle.Rut) });
    }

    private async Task<EjecucionMid> GuardarAsync(
        FiltroPeticion filtro,
        DatosSesion sesion,
        bool esAlta,
        CancellationToken cancellationToken)
    {
        var id = esAlta ? 0 : LecturaPeticion.Entero(filtro, "id");
        if (!esAlta && id <= 0)
            return EjecucionMid.Fallo(400, "Seleccione un usuario.");

        var rut = LecturaPeticion.Texto(filtro, "rut");
        var nombre = LecturaPeticion.Texto(filtro, "nombre");
        var apellidos = LecturaPeticion.Texto(filtro, "apellidos");
        var perfilId = LecturaPeticion.Entero(filtro, "perfilId");
        var contrasena = LecturaPeticion.Texto(filtro, "contrasena");

        var regla = ReglasUsuarioAdmin.ValidarAltaEdicion(rut, nombre, apellidos, perfilId, contrasena, esAlta);
        if (regla is not null)
            return EjecucionMid.Fallo(400, regla);

        var activo = !LecturaPeticion.Bandera(filtro, "inactivo");
        string? hash = null;
        if (esAlta || !string.IsNullOrWhiteSpace(contrasena))
            hash = verificador.CrearHashBcrypt(contrasena!.Trim());

        var mandante = LecturaPeticion.Entero(filtro, "empresaMandanteId");
        if (mandante <= 0)
            mandante = sesion.EmpresaMandanteId;

        var rutAlmacenado = RutChileno.SinFormato(rut);
        var nuevoId = await comando.GuardarAsync(new UsuarioAdminGuardar(
            esAlta ? null : id,
            rutAlmacenado,
            nombre!.Trim(),
            apellidos!.Trim(),
            perfilId,
            mandante,
            activo,
            hash,
            sesion.UsuarioId), cancellationToken);

        return EjecucionMid.Ok(new { resultado = true, mensaje = esAlta ? "Usuario creado." : "Usuario actualizado.", id = nuevoId });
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