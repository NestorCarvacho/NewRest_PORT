using SGH.Application.Sesion;
using SGH.Domain.Organizacion;
using SGH.Domain.Organizacion.Interfaces;

namespace SGH.Application.Mid;

public sealed class MidDepartamentos(
    IConsultaDepartamentos consulta,
    IComandoDepartamentos comando,
    IConsultaUnidadesNegocio consultaUnidades,
    IConsultaDivisiones consultaDivisiones)
{
    public const string Ruta = "Mid/MidDepartamentos.cs";

    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        Accion("listar", "Listar", "dbo.DEP_ObtieneDepartamentosByFilter", "Listado filtrado."),
        Accion("obtener", "Obtener", "dbo.DEP_ObtieneDepartamento", "Detalle."),
        Accion("catalogo", "Catálogo", "dbo.UNG_ObtieneUnidadesNegocio", "Unidades de negocio activas."),
        Accion("divisiones", "Divisiones", "dbo.DIV_ObtieneDivisionesByFilter", "Divisiones por unidad."),
        Accion("crear", "Crear", "dbo.DEP_GuardaDepartamento", "Alta."),
        Accion("editar", "Editar", "dbo.DEP_GuardaDepartamento", "Edición."),
        Accion("eliminar", "Eliminar", "dbo.DEP_EliminaDepartamento", "Baja.")
    ];

    public async Task<EjecucionMid> EjecutarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var bloqueo = AlcanceMid.BloquearSiSinAlcance(sesion);
        if (bloqueo is not null)
            return bloqueo;

        var mineraId = await consulta.ResolverMineraIdAsync(sesion.EmpresaMandanteId, cancellationToken);
        var reglaMinera = ReglasDepartamento.ValidarMinera(mineraId);
        if (reglaMinera is not null)
            return EjecucionMid.Fallo(400, reglaMinera);

        return filtro.Opcion switch
        {
            "listar" => await ListarAsync(filtro, mineraId, cancellationToken),
            "obtener" => await ObtenerAsync(filtro, cancellationToken),
            "catalogo" => await CatalogoAsync(mineraId, cancellationToken),
            "divisiones" => await DivisionesAsync(filtro, mineraId, cancellationToken),
            "crear" => await GuardarAsync(filtro, sesion, esAlta: true, cancellationToken),
            "editar" => await GuardarAsync(filtro, sesion, esAlta: false, cancellationToken),
            "eliminar" => await EliminarAsync(filtro, cancellationToken),
            _ => EjecucionMid.Fallo(400, $"La opción '{filtro.Opcion}' no está implementada en el Mid.")
        };
    }

    private async Task<EjecucionMid> ListarAsync(FiltroPeticion filtro, int mineraId, CancellationToken cancellationToken)
    {
        var unidadNegocioId = LecturaPeticion.EnteroOpcional(filtro, "unidadNegocioId");
        var divisionId = LecturaPeticion.EnteroOpcional(filtro, "divisionId");
        var soloActivos = LecturaPeticion.Bandera(filtro, "incluirInactivas") ? (bool?)null : true;
        var filas = await consulta.ListarAsync(mineraId, unidadNegocioId, divisionId, soloActivos, cancellationToken);
        return EjecucionMid.Ok(filas);
    }

    private async Task<EjecucionMid> ObtenerAsync(FiltroPeticion filtro, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        var regla = ReglasDepartamento.ValidarId(id);
        if (regla is not null)
            return EjecucionMid.Fallo(400, regla);

        var detalle = await consulta.ObtenerAsync(id, cancellationToken);
        if (detalle is null)
            return EjecucionMid.Fallo(404, "El departamento no existe.");
        return EjecucionMid.Ok(detalle);
    }

    private async Task<EjecucionMid> CatalogoAsync(int mineraId, CancellationToken cancellationToken)
    {
        var unidades = await consultaUnidades.ListarAsync(mineraId, true, null, cancellationToken);
        return EjecucionMid.Ok(unidades);
    }

    private async Task<EjecucionMid> DivisionesAsync(FiltroPeticion filtro, int mineraId, CancellationToken cancellationToken)
    {
        var unidadNegocioId = LecturaPeticion.EnteroOpcional(filtro, "unidadNegocioId");
        var soloActivos = LecturaPeticion.Bandera(filtro, "incluirInactivas") ? (bool?)null : true;
        var divisiones = await consultaDivisiones.ListarAsync(
            mineraId,
            unidadNegocioId,
            soloActivos,
            null,
            cancellationToken);
        return EjecucionMid.Ok(divisiones);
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
            var reglaId = ReglasDepartamento.ValidarId(id);
            if (reglaId is not null)
                return EjecucionMid.Fallo(400, reglaId);
        }

        var nombre = LecturaPeticion.Texto(filtro, "nombre");
        var reglaNombre = ReglasDepartamento.ValidarNombre(nombre);
        if (reglaNombre is not null)
            return EjecucionMid.Fallo(400, reglaNombre);

        var divisionId = LecturaPeticion.Entero(filtro, "divisionId");
        var reglaDiv = ReglasDepartamento.ValidarDivision(divisionId);
        if (reglaDiv is not null)
            return EjecucionMid.Fallo(400, reglaDiv);

        var activo = !LecturaPeticion.Bandera(filtro, "inactivo");

        var resultado = await comando.GuardarAsync(new DepartamentoGuardar(
            id,
            nombre!.Trim(),
            activo,
            divisionId,
            sesion.UsuarioId), cancellationToken);

        if (!resultado.Ok)
            return EjecucionMid.Fallo(400, resultado.Mensaje ?? "No se pudo guardar el departamento.");

        return EjecucionMid.Ok(new
        {
            resultado = true,
            mensaje = esAlta ? "Departamento creado." : "Departamento actualizado.",
            id = esAlta ? 0 : id
        });
    }

    private async Task<EjecucionMid> EliminarAsync(FiltroPeticion filtro, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        var regla = ReglasDepartamento.ValidarId(id);
        if (regla is not null)
            return EjecucionMid.Fallo(400, regla);

        var resultado = await comando.EliminarAsync(id, cancellationToken);
        if (!resultado.Ok)
            return EjecucionMid.Fallo(400, resultado.Mensaje ?? "No se pudo eliminar el departamento.");

        return EjecucionMid.Ok(new { resultado = true, mensaje = "Departamento eliminado." });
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