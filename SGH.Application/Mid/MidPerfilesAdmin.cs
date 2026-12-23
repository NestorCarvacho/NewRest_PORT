using SGH.Application.Sesion;
using SGH.Domain.Seguridad;
using SGH.Domain.Seguridad.Interfaces;

namespace SGH.Application.Mid;

public sealed class MidPerfilesAdmin(IConsultaPerfilesAdmin consulta, IComandoPerfilesAdmin comando)
{
    public const string Ruta = "Mid/MidPerfilesAdmin.cs";

    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        Accion("listar", "Listar", "dbo.he_sp_perfil_listar", "Catálogo de perfiles."),
        Accion("obtener", "Obtener", "dbo.he_sp_perfil_obtener", "Detalle de perfil."),
        Accion("crear", "Crear", "dbo.he_sp_perfil_guardar", "Alta de perfil."),
        Accion("editar", "Editar", "dbo.he_sp_perfil_guardar", "Edición de perfil.")
    ];

    public async Task<EjecucionMid> EjecutarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var bloqueo = AlcanceSeguridadAdmin.BloquearSiSinMandante(sesion);
        if (bloqueo is not null)
            return bloqueo;

        return filtro.Opcion switch
        {
            "listar" => await ListarAsync(filtro, sesion, cancellationToken),
            "obtener" => await ObtenerAsync(filtro, cancellationToken),
            "crear" => await GuardarAsync(filtro, sesion, esAlta: true, cancellationToken),
            "editar" => await GuardarAsync(filtro, sesion, esAlta: false, cancellationToken),
            _ => EjecucionMid.Fallo(400, $"La opción '{filtro.Opcion}' no está implementada en el Mid.")
        };
    }

    private async Task<EjecucionMid> ListarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var filas = await consulta.ListarAsync(
            sesion.EmpresaMandanteId,
            !LecturaPeticion.Bandera(filtro, "incluirInactivos"),
            cancellationToken);
        return EjecucionMid.Ok(filas);
    }

    private async Task<EjecucionMid> ObtenerAsync(FiltroPeticion filtro, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        if (id <= 0)
            return EjecucionMid.Fallo(400, "Seleccione un perfil.");
        var detalle = await consulta.ObtenerAsync(id, cancellationToken);
        if (detalle is null)
            return EjecucionMid.Fallo(404, "El perfil no existe.");
        return EjecucionMid.Ok(detalle);
    }

    private async Task<EjecucionMid> GuardarAsync(
        FiltroPeticion filtro,
        DatosSesion sesion,
        bool esAlta,
        CancellationToken cancellationToken)
    {
        var id = esAlta ? 0 : LecturaPeticion.Entero(filtro, "id");
        if (!esAlta && id <= 0)
            return EjecucionMid.Fallo(400, "Seleccione un perfil.");

        var nombre = LecturaPeticion.Texto(filtro, "nombre");
        var regla = ReglasPerfilAdmin.ValidarGuardar(nombre);
        if (regla is not null)
            return EjecucionMid.Fallo(400, regla);

        var descripcion = LecturaPeticion.Texto(filtro, "descripcion") ?? string.Empty;
        var activo = !LecturaPeticion.Bandera(filtro, "inactivo");
        var mineraId = LecturaPeticion.EnteroOpcional(filtro, "mineraId");

        var nuevoId = await comando.GuardarAsync(new PerfilGuardar(
            esAlta ? null : id,
            nombre!.Trim(),
            descripcion,
            activo,
            mineraId,
            sesion.UsuarioId), cancellationToken);

        return EjecucionMid.Ok(new { resultado = true, mensaje = esAlta ? "Perfil creado." : "Perfil actualizado.", id = nuevoId });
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