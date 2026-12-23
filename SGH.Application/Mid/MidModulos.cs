using SGH.Application.Sesion;
using SGH.Domain.EstructuraFisica;
using SGH.Domain.EstructuraFisica.Interfaces;

namespace SGH.Application.Mid;

public sealed class MidModulos(IConsultaModulosMantenimiento consulta, IComandoModulosMantenimiento comando)
{
    public const string Ruta = "Mid/MidModulos.cs";

    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        Accion("listar", "Listar", "dbo.he_sp_modulo_admin_listar", "Listado por minera y jerarquía."),
        Accion("obtener", "Obtener", "dbo.he_sp_modulo_admin_obtener", "Detalle."),
        Accion("catalogo", "Catálogo", null, "Campamentos para filtros."),
        Accion("pabellones", "Pabellones", "dbo.he_sp_modulo_admin_catalogo_pabellones", "Pabellones por campamento."),
        Accion("crear", "Crear", "dbo.he_sp_modulo_admin_guardar", "Alta."),
        Accion("editar", "Editar", "dbo.he_sp_modulo_admin_guardar", "Edición."),
        Accion("eliminar", "Eliminar", "dbo.he_sp_modulo_admin_eliminar", "Baja lógica.")
    ];

    public async Task<EjecucionMid> EjecutarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var bloqueo = AlcanceMid.BloquearSiSinAlcance(sesion);
        if (bloqueo is not null)
            return bloqueo;

        var mineraId = await consulta.ResolverMineraIdAsync(sesion.EmpresaMandanteId, cancellationToken);
        var reglaMinera = ReglasModulo.ValidarMinera(mineraId);
        if (reglaMinera is not null)
            return EjecucionMid.Fallo(400, reglaMinera);

        return filtro.Opcion switch
        {
            "listar" => await ListarAsync(filtro, sesion, mineraId, cancellationToken),
            "obtener" => await ObtenerAsync(filtro, mineraId, cancellationToken),
            "catalogo" => await CatalogoAsync(mineraId, sesion.EmpresaMandanteId, cancellationToken),
            "pabellones" => await PabellonesAsync(filtro, mineraId, cancellationToken),
            "crear" => await GuardarAsync(filtro, sesion, mineraId, esAlta: true, cancellationToken),
            "editar" => await GuardarAsync(filtro, sesion, mineraId, esAlta: false, cancellationToken),
            "eliminar" => await EliminarAsync(filtro, mineraId, sesion, cancellationToken),
            _ => EjecucionMid.Fallo(400, $"La opción '{filtro.Opcion}' no está implementada en el Mid.")
        };
    }

    private async Task<EjecucionMid> ListarAsync(
        FiltroPeticion filtro,
        DatosSesion sesion,
        int mineraId,
        CancellationToken cancellationToken)
    {
        int? campamentoFiltro;
        if (LecturaPeticion.Bandera(filtro, "todosCampamentos"))
            campamentoFiltro = 0;
        else
        {
            campamentoFiltro = LecturaPeticion.EnteroOpcional(filtro, "campamentoId");
            if (campamentoFiltro is null or <= 0)
                campamentoFiltro = sesion.CampamentoId > 0 ? sesion.CampamentoId : 0;
        }

        var pabellonId = LecturaPeticion.EnteroOpcional(filtro, "pabellonId");
        if (pabellonId is null or <= 0)
            pabellonId = 0;

        var soloActivos = LecturaPeticion.Bandera(filtro, "incluirInactivas") ? (bool?)null : true;
        var filas = await consulta.ListarAsync(
            mineraId,
            campamentoFiltro,
            pabellonId,
            LecturaPeticion.EnteroOpcional(filtro, "tipoModuloId"),
            LecturaPeticion.Texto(filtro, "nombre"),
            soloActivos,
            cancellationToken);
        return EjecucionMid.Ok(filas);
    }

    private async Task<EjecucionMid> ObtenerAsync(FiltroPeticion filtro, int mineraId, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        var regla = ReglasModulo.ValidarId(id);
        if (regla is not null)
            return EjecucionMid.Fallo(400, regla);

        var detalle = await consulta.ObtenerAsync(id, mineraId, cancellationToken);
        if (detalle is null)
            return EjecucionMid.Fallo(404, "El módulo no existe.");
        return EjecucionMid.Ok(detalle);
    }

    private async Task<EjecucionMid> CatalogoAsync(
        int mineraId,
        int empresaMandanteId,
        CancellationToken cancellationToken)
    {
        var campamentos = await consulta.ListarCampamentosAsync(mineraId, cancellationToken);
        var tipos = await consulta.ListarTiposModuloAsync(empresaMandanteId, true, cancellationToken);
        return EjecucionMid.Ok(new { campamentos, tiposModulo = tipos });
    }

    private async Task<EjecucionMid> PabellonesAsync(FiltroPeticion filtro, int mineraId, CancellationToken cancellationToken)
    {
        var campamentoId = LecturaPeticion.EnteroOpcional(filtro, "campamentoId") ?? 0;
        var pabellones = await consulta.ListarPabellonesAsync(mineraId, campamentoId, true, cancellationToken);
        return EjecucionMid.Ok(pabellones);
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
            var reglaId = ReglasModulo.ValidarId(id);
            if (reglaId is not null)
                return EjecucionMid.Fallo(400, reglaId);
        }

        var nombre = LecturaPeticion.Texto(filtro, "nombre");
        var reglaNombre = ReglasModulo.ValidarNombre(nombre);
        if (reglaNombre is not null)
            return EjecucionMid.Fallo(400, reglaNombre);

        var pabellonId = LecturaPeticion.Entero(filtro, "pabellonId");
        var reglaPab = ReglasModulo.ValidarPabellon(pabellonId);
        if (reglaPab is not null)
            return EjecucionMid.Fallo(400, reglaPab);

        if (!await consulta.PabellonEstaEnMineraAsync(pabellonId, mineraId, cancellationToken))
            return EjecucionMid.Fallo(400, ReglasModulo.ModuloAjenoPabellon);

        var activo = !LecturaPeticion.Bandera(filtro, "inactivo");

        var resultado = await comando.GuardarAsync(new ModuloGuardar(
            id,
            nombre!.Trim(),
            pabellonId,
            LecturaPeticion.Texto(filtro, "observacion"),
            activo,
            sesion.UsuarioId,
            mineraId), cancellationToken);

        if (!resultado.Ok)
            return EjecucionMid.Fallo(400, resultado.Mensaje ?? "No se pudo guardar el módulo.");

        return EjecucionMid.Ok(new
        {
            resultado = true,
            mensaje = esAlta ? "Módulo creado." : "Módulo actualizado.",
            id = resultado.Id ?? id
        });
    }

    private async Task<EjecucionMid> EliminarAsync(
        FiltroPeticion filtro,
        int mineraId,
        DatosSesion sesion,
        CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        var regla = ReglasModulo.ValidarId(id);
        if (regla is not null)
            return EjecucionMid.Fallo(400, regla);

        var resultado = await comando.EliminarAsync(id, mineraId, sesion.UsuarioId, cancellationToken);
        if (!resultado.Ok)
            return EjecucionMid.Fallo(400, resultado.Mensaje ?? "No se pudo eliminar el módulo.");

        return EjecucionMid.Ok(new { resultado = true, mensaje = "Módulo desactivado." });
    }

    private static AccionApi Accion(string opcion, string etiqueta, string? procedimiento, string descripcion) => new()
    {
        Id = opcion,
        Opcion = opcion,
        Etiqueta = etiqueta,
        Mid = Ruta,
        Procedimiento = procedimiento,
        Descripcion = descripcion
    };
}