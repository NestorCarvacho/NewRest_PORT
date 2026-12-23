using SGH.Application.Sesion;
using SGH.Domain.EstructuraFisica;
using SGH.Domain.EstructuraFisica.Interfaces;

namespace SGH.Application.Mid;

public sealed class MidPabellones(IConsultaPabellonesMantenimiento consulta, IComandoPabellonesMantenimiento comando)
{
    public const string Ruta = "Mid/MidPabellones.cs";

    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        Accion("listar", "Listar", "dbo.he_sp_pabellon_admin_listar", "Listado por minera y campamento."),
        Accion("obtener", "Obtener", "dbo.he_sp_pabellon_admin_obtener", "Detalle."),
        Accion("catalogo", "Catálogo", null, "Campamentos y tipos de módulo."),
        Accion("crear", "Crear", "dbo.he_sp_pabellon_admin_guardar", "Alta."),
        Accion("editar", "Editar", "dbo.he_sp_pabellon_admin_guardar", "Edición."),
        Accion("eliminar", "Eliminar", "dbo.he_sp_pabellon_admin_eliminar", "Baja lógica.")
    ];

    public async Task<EjecucionMid> EjecutarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var bloqueo = AlcanceMid.BloquearSiSinAlcance(sesion);
        if (bloqueo is not null)
            return bloqueo;

        var mineraId = await consulta.ResolverMineraIdAsync(sesion.EmpresaMandanteId, cancellationToken);
        var reglaMinera = ReglasPabellon.ValidarMinera(mineraId);
        if (reglaMinera is not null)
            return EjecucionMid.Fallo(400, reglaMinera);

        return filtro.Opcion switch
        {
            "listar" => await ListarAsync(filtro, sesion, mineraId, cancellationToken),
            "obtener" => await ObtenerAsync(filtro, mineraId, cancellationToken),
            "catalogo" => await CatalogoAsync(mineraId, sesion.EmpresaMandanteId, cancellationToken),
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

        var soloActivos = LecturaPeticion.Bandera(filtro, "incluirInactivas") ? (bool?)null : true;
        var filas = await consulta.ListarAsync(
            mineraId,
            campamentoFiltro,
            LecturaPeticion.EnteroOpcional(filtro, "tipoModuloId"),
            LecturaPeticion.Texto(filtro, "nombre"),
            soloActivos,
            cancellationToken);
        return EjecucionMid.Ok(filas);
    }

    private async Task<EjecucionMid> ObtenerAsync(FiltroPeticion filtro, int mineraId, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        var regla = ReglasPabellon.ValidarId(id);
        if (regla is not null)
            return EjecucionMid.Fallo(400, regla);

        var detalle = await consulta.ObtenerAsync(id, mineraId, cancellationToken);
        if (detalle is null)
            return EjecucionMid.Fallo(404, "El pabellón no existe.");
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
            var reglaId = ReglasPabellon.ValidarId(id);
            if (reglaId is not null)
                return EjecucionMid.Fallo(400, reglaId);
        }

        var nombre = LecturaPeticion.Texto(filtro, "nombre");
        var reglaNombre = ReglasPabellon.ValidarNombre(nombre);
        if (reglaNombre is not null)
            return EjecucionMid.Fallo(400, reglaNombre);

        var campamentoId = LecturaPeticion.Entero(filtro, "campamentoId");
        var reglaCamp = ReglasPabellon.ValidarCampamento(campamentoId);
        if (reglaCamp is not null)
            return EjecucionMid.Fallo(400, reglaCamp);

        if (!await consulta.CampamentoEstaEnMineraAsync(campamentoId, mineraId, cancellationToken))
            return EjecucionMid.Fallo(400, ReglasPabellon.PabellonAjenoCampamento);

        var tipoModuloId = LecturaPeticion.Entero(filtro, "tipoModuloId");
        var reglaTipo = ReglasPabellon.ValidarTipoModulo(tipoModuloId);
        if (reglaTipo is not null)
            return EjecucionMid.Fallo(400, reglaTipo);

        var activo = !LecturaPeticion.Bandera(filtro, "inactivo");

        var resultado = await comando.GuardarAsync(new PabellonGuardar(
            id,
            nombre!.Trim(),
            campamentoId,
            tipoModuloId,
            LecturaPeticion.Texto(filtro, "observacion"),
            activo,
            sesion.UsuarioId,
            mineraId), cancellationToken);

        if (!resultado.Ok)
            return EjecucionMid.Fallo(400, resultado.Mensaje ?? "No se pudo guardar el pabellón.");

        return EjecucionMid.Ok(new
        {
            resultado = true,
            mensaje = esAlta ? "Pabellón creado." : "Pabellón actualizado.",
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
        var regla = ReglasPabellon.ValidarId(id);
        if (regla is not null)
            return EjecucionMid.Fallo(400, regla);

        var resultado = await comando.EliminarAsync(id, mineraId, sesion.UsuarioId, cancellationToken);
        if (!resultado.Ok)
            return EjecucionMid.Fallo(400, resultado.Mensaje ?? "No se pudo eliminar el pabellón.");

        return EjecucionMid.Ok(new { resultado = true, mensaje = "Pabellón desactivado." });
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