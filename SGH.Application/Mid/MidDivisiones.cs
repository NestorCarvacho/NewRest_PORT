using SGH.Application.Sesion;
using SGH.Domain.Organizacion;
using SGH.Domain.Organizacion.Interfaces;

namespace SGH.Application.Mid;

public sealed class MidDivisiones(
    IConsultaDivisiones consulta,
    IComandoDivisiones comando,
    IConsultaUnidadesNegocio consultaUnidades)
{
    public const string Ruta = "Mid/MidDivisiones.cs";

    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        Accion("listar", "Listar", "dbo.DIV_ObtieneDivisionesByFilter", "Listado filtrado."),
        Accion("obtener", "Obtener", "dbo.DIV_ObtieneDivision", "Detalle."),
        Accion("catalogo", "Catálogo", "dbo.UNG_ObtieneUnidadesNegocio", "Unidades de negocio activas."),
        Accion("crear", "Crear", "dbo.DIV_GuardaDivision", "Alta."),
        Accion("editar", "Editar", "dbo.DIV_GuardaDivision", "Edición."),
        Accion("eliminar", "Eliminar", "dbo.DIV_EliminaDivision", "Baja.")
    ];

    public async Task<EjecucionMid> EjecutarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var bloqueo = AlcanceMid.BloquearSiSinAlcance(sesion);
        if (bloqueo is not null)
            return bloqueo;

        var mineraId = await consulta.ResolverMineraIdAsync(sesion.EmpresaMandanteId, cancellationToken);
        var reglaMinera = ReglasDivision.ValidarMinera(mineraId);
        if (reglaMinera is not null)
            return EjecucionMid.Fallo(400, reglaMinera);

        return filtro.Opcion switch
        {
            "listar" => await ListarAsync(filtro, mineraId, cancellationToken),
            "obtener" => await ObtenerAsync(filtro, cancellationToken),
            "catalogo" => await CatalogoAsync(mineraId, cancellationToken),
            "crear" => await GuardarAsync(filtro, sesion, esAlta: true, cancellationToken),
            "editar" => await GuardarAsync(filtro, sesion, esAlta: false, cancellationToken),
            "eliminar" => await EliminarAsync(filtro, cancellationToken),
            _ => EjecucionMid.Fallo(400, $"La opción '{filtro.Opcion}' no está implementada en el Mid.")
        };
    }

    private async Task<EjecucionMid> ListarAsync(FiltroPeticion filtro, int mineraId, CancellationToken cancellationToken)
    {
        var unidadNegocioId = LecturaPeticion.EnteroOpcional(filtro, "unidadNegocioId");
        var nombre = LecturaPeticion.Texto(filtro, "nombre");
        var soloActivos = LecturaPeticion.Bandera(filtro, "incluirInactivas") ? (bool?)null : true;
        var filas = await consulta.ListarAsync(mineraId, unidadNegocioId, soloActivos, nombre, cancellationToken);
        return EjecucionMid.Ok(filas);
    }

    private async Task<EjecucionMid> ObtenerAsync(FiltroPeticion filtro, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        var regla = ReglasDivision.ValidarId(id);
        if (regla is not null)
            return EjecucionMid.Fallo(400, regla);

        var detalle = await consulta.ObtenerAsync(id, cancellationToken);
        if (detalle is null)
            return EjecucionMid.Fallo(404, "La división no existe.");
        return EjecucionMid.Ok(detalle);
    }

    private async Task<EjecucionMid> CatalogoAsync(int mineraId, CancellationToken cancellationToken)
    {
        var unidades = await consultaUnidades.ListarAsync(mineraId, true, null, cancellationToken);
        return EjecucionMid.Ok(unidades);
    }

    private async Task<EjecucionMid> GuardarAsync(
        FiltroPeticion filtro,
        DatosSesion sesion,
        bool esAlta,
        CancellationToken cancellationToken)
    {
        var id = esAlta ? 0 : LecturaPeticion.Entero(filtro, "id");
        if (!esAlta)
        {
            var reglaId = ReglasDivision.ValidarId(id);
            if (reglaId is not null)
                return EjecucionMid.Fallo(400, reglaId);
        }

        var nombre = LecturaPeticion.Texto(filtro, "nombre");
        var reglaNombre = ReglasDivision.ValidarNombre(nombre);
        if (reglaNombre is not null)
            return EjecucionMid.Fallo(400, reglaNombre);

        var unidadNegocioId = LecturaPeticion.Entero(filtro, "unidadNegocioId");
        var reglaUn = ReglasDivision.ValidarUnidadNegocio(unidadNegocioId);
        if (reglaUn is not null)
            return EjecucionMid.Fallo(400, reglaUn);

        var activo = !LecturaPeticion.Bandera(filtro, "inactivo");

        var resultado = await comando.GuardarAsync(new DivisionGuardar(
            id,
            nombre!.Trim(),
            activo,
            unidadNegocioId,
            sesion.UsuarioId), cancellationToken);

        if (!resultado.Ok)
            return EjecucionMid.Fallo(400, resultado.Mensaje ?? "No se pudo guardar la división.");

        return EjecucionMid.Ok(new
        {
            resultado = true,
            mensaje = esAlta ? "División creada." : "División actualizada.",
            id = esAlta ? 0 : id
        });
    }

    private async Task<EjecucionMid> EliminarAsync(FiltroPeticion filtro, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        var regla = ReglasDivision.ValidarId(id);
        if (regla is not null)
            return EjecucionMid.Fallo(400, regla);

        var resultado = await comando.EliminarAsync(id, cancellationToken);
        if (!resultado.Ok)
            return EjecucionMid.Fallo(400, resultado.Mensaje ?? "No se pudo eliminar la división.");

        return EjecucionMid.Ok(new { resultado = true, mensaje = "División eliminada." });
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