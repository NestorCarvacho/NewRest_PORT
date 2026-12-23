using SGH.Application.Sesion;
using SGH.Domain.Seguridad;
using SGH.Domain.Seguridad.Interfaces;

namespace SGH.Application.Mid;

public sealed class MidPoliticasAdmin(IConsultaPoliticasAdmin consulta, IComandoPoliticasAdmin comando)
{
    public const string Ruta = "Mid/MidPoliticasAdmin.cs";

    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        Accion("listar", "Listar", "dbo.he_sp_politica_admin_listar", "Políticas / términos."),
        Accion("obtener", "Obtener", "dbo.he_sp_politica_admin_obtener", "Detalle de política."),
        Accion("crear", "Crear", "dbo.he_sp_politica_admin_guardar", "Nueva política."),
        Accion("editar", "Editar", "dbo.he_sp_politica_admin_guardar", "Edición de política.")
    ];

    public async Task<EjecucionMid> EjecutarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var bloqueo = AlcanceSeguridadAdmin.BloquearSiSinMandante(sesion);
        if (bloqueo is not null)
            return bloqueo;

        return filtro.Opcion switch
        {
            "listar" => await ListarAsync(cancellationToken),
            "obtener" => await ObtenerAsync(filtro, cancellationToken),
            "crear" => await GuardarAsync(filtro, sesion, esAlta: true, cancellationToken),
            "editar" => await GuardarAsync(filtro, sesion, esAlta: false, cancellationToken),
            _ => EjecucionMid.Fallo(400, $"La opción '{filtro.Opcion}' no está implementada en el Mid.")
        };
    }

    private async Task<EjecucionMid> ListarAsync(CancellationToken cancellationToken)
    {
        var filas = await consulta.ListarAsync(cancellationToken);
        return EjecucionMid.Ok(filas);
    }

    private async Task<EjecucionMid> ObtenerAsync(FiltroPeticion filtro, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        if (id <= 0)
            return EjecucionMid.Fallo(400, "Seleccione una política.");
        var detalle = await consulta.ObtenerAsync(id, cancellationToken);
        if (detalle is null)
            return EjecucionMid.Fallo(404, "La política no existe.");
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
            return EjecucionMid.Fallo(400, "Seleccione una política.");

        var nombre = LecturaPeticion.Texto(filtro, "nombre");
        var version = LecturaPeticion.Texto(filtro, "version");
        var texto = LecturaPeticion.Texto(filtro, "texto");
        var regla = ReglasPoliticaAdmin.ValidarGuardar(nombre, version, texto);
        if (regla is not null)
            return EjecucionMid.Fallo(400, regla);

        var activo = !LecturaPeticion.Bandera(filtro, "inactivo");

        try
        {
            var nuevoId = await comando.GuardarAsync(new PoliticaGuardar(
                esAlta ? null : id,
                nombre!.Trim(),
                version!.Trim(),
                texto!,
                activo,
                sesion.UsuarioId), cancellationToken);

            return EjecucionMid.Ok(new { resultado = true, mensaje = esAlta ? "Política creada." : "Política actualizada.", id = nuevoId });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("Politicas", StringComparison.OrdinalIgnoreCase))
        {
            return EjecucionMid.Fallo(400, ReglasPoliticaAdmin.TablaAusente);
        }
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