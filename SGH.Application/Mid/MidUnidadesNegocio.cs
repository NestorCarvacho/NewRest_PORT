using SGH.Application.Sesion;
using SGH.Domain.Organizacion;
using SGH.Domain.Organizacion.Interfaces;

namespace SGH.Application.Mid;

public sealed class MidUnidadesNegocio(IConsultaUnidadesNegocio consulta, IComandoUnidadesNegocio comando)
{
    public const string Ruta = "Mid/MidUnidadesNegocio.cs";

    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        Accion("listar", "Listar", "dbo.UNG_ObtieneUnidadesNegocio", "Listado filtrado."),
        Accion("obtener", "Obtener", "dbo.UNG_ObtieneUnidadNegocio", "Detalle."),
        Accion("crear", "Crear", "dbo.UNG_GuardaUnidadNegocio", "Alta."),
        Accion("editar", "Editar", "dbo.UNG_GuardaUnidadNegocio", "Edición."),
        Accion("eliminar", "Eliminar", "dbo.UNG_EliminaUnidadNegocio", "Baja.")
    ];

    public async Task<EjecucionMid> EjecutarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var bloqueo = AlcanceMid.BloquearSiSinAlcance(sesion);
        if (bloqueo is not null)
            return bloqueo;

        var mineraId = await consulta.ResolverMineraIdAsync(sesion.EmpresaMandanteId, cancellationToken);
        var reglaMinera = ReglasUnidadNegocio.ValidarMinera(mineraId);
        if (reglaMinera is not null)
            return EjecucionMid.Fallo(400, reglaMinera);

        return filtro.Opcion switch
        {
            "listar" => await ListarAsync(filtro, mineraId, cancellationToken),
            "obtener" => await ObtenerAsync(filtro, cancellationToken),
            "crear" => await GuardarAsync(filtro, sesion, mineraId, esAlta: true, cancellationToken),
            "editar" => await GuardarAsync(filtro, sesion, mineraId, esAlta: false, cancellationToken),
            "eliminar" => await EliminarAsync(filtro, cancellationToken),
            _ => EjecucionMid.Fallo(400, $"La opción '{filtro.Opcion}' no está implementada en el Mid.")
        };
    }

    private async Task<EjecucionMid> ListarAsync(FiltroPeticion filtro, int mineraId, CancellationToken cancellationToken)
    {
        var nombre = LecturaPeticion.Texto(filtro, "nombre");
        var soloActivos = LecturaPeticion.Bandera(filtro, "soloActivos") ? true : (bool?)null;
        var filas = await consulta.ListarAsync(mineraId, soloActivos, nombre, cancellationToken);
        return EjecucionMid.Ok(filas);
    }

    private async Task<EjecucionMid> ObtenerAsync(FiltroPeticion filtro, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        var regla = ReglasUnidadNegocio.ValidarId(id);
        if (regla is not null)
            return EjecucionMid.Fallo(400, regla);

        var detalle = await consulta.ObtenerAsync(id, cancellationToken);
        if (detalle is null)
            return EjecucionMid.Fallo(404, "La unidad de negocio no existe.");
        return EjecucionMid.Ok(detalle);
    }

    private async Task<EjecucionMid> GuardarAsync(
        FiltroPeticion filtro,
        DatosSesion sesion,
        int mineraId,
        bool esAlta,
        CancellationToken cancellationToken)
    {
        var id = esAlta ? 0 : LecturaPeticion.Entero(filtro, "id");
        if (!esAlta)
        {
            var reglaId = ReglasUnidadNegocio.ValidarId(id);
            if (reglaId is not null)
                return EjecucionMid.Fallo(400, reglaId);
        }

        var nombre = LecturaPeticion.Texto(filtro, "nombre");
        var reglaNombre = ReglasUnidadNegocio.ValidarNombre(nombre);
        if (reglaNombre is not null)
            return EjecucionMid.Fallo(400, reglaNombre);

        var activo = !LecturaPeticion.Bandera(filtro, "inactivo");

        var resultado = await comando.GuardarAsync(new UnidadNegocioGuardar(
            id,
            nombre!.Trim(),
            activo,
            mineraId,
            sesion.UsuarioId), cancellationToken);

        if (!resultado.Ok)
            return EjecucionMid.Fallo(400, resultado.Mensaje ?? "No se pudo guardar la unidad de negocio.");

        return EjecucionMid.Ok(new
        {
            resultado = true,
            mensaje = esAlta ? "Unidad de negocio creada." : "Unidad de negocio actualizada.",
            id = esAlta ? 0 : id
        });
    }

    private async Task<EjecucionMid> EliminarAsync(FiltroPeticion filtro, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        var regla = ReglasUnidadNegocio.ValidarId(id);
        if (regla is not null)
            return EjecucionMid.Fallo(400, regla);

        var resultado = await comando.EliminarAsync(id, cancellationToken);
        if (!resultado.Ok)
            return EjecucionMid.Fallo(400, resultado.Mensaje ?? "No se pudo eliminar la unidad de negocio.");

        return EjecucionMid.Ok(new { resultado = true, mensaje = "Unidad de negocio eliminada." });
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