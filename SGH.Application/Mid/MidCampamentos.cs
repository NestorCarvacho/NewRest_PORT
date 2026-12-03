using SGH.Application.Sesion;
using SGH.Domain.EstructuraFisica;
using SGH.Domain.EstructuraFisica.Interfaces;

namespace SGH.Application.Mid;

public sealed class MidCampamentos(
    IConsultaCampamentosMantenimiento consulta,
    IComandoCampamentosMantenimiento comando)
{
    public const string Ruta = "Mid/MidCampamentos.cs";

    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        Accion("listar", "Listar", "dbo.he_sp_campamento_admin_listar", "Listado por minera."),
        Accion("obtener", "Obtener", "dbo.he_sp_campamento_admin_obtener", "Detalle."),
        Accion("catalogo", "Catálogo", "dbo.he_sp_campamento_admin_catalogo_mandantes", "Empresas mandantes."),
        Accion("crear", "Crear", "dbo.he_sp_campamento_admin_guardar", "Alta."),
        Accion("editar", "Editar", "dbo.he_sp_campamento_admin_guardar", "Edición."),
        Accion("eliminar", "Eliminar", "dbo.he_sp_campamento_admin_eliminar", "Baja lógica.")
    ];

    public async Task<EjecucionMid> EjecutarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var bloqueo = AlcanceMid.BloquearSiSinAlcance(sesion);
        if (bloqueo is not null)
            return bloqueo;

        var mineraId = await consulta.ResolverMineraIdAsync(sesion.EmpresaMandanteId, cancellationToken);
        var reglaMinera = ReglasCampamento.ValidarMinera(mineraId);
        if (reglaMinera is not null)
            return EjecucionMid.Fallo(400, reglaMinera);

        return filtro.Opcion switch
        {
            "listar" => await ListarAsync(filtro, mineraId, cancellationToken),
            "obtener" => await ObtenerAsync(filtro, mineraId, cancellationToken),
            "catalogo" => await CatalogoAsync(mineraId, cancellationToken),
            "crear" => await GuardarAsync(filtro, sesion, mineraId, esAlta: true, cancellationToken),
            "editar" => await GuardarAsync(filtro, sesion, mineraId, esAlta: false, cancellationToken),
            "eliminar" => await EliminarAsync(filtro, mineraId, sesion, cancellationToken),
            _ => EjecucionMid.Fallo(400, $"La opción '{filtro.Opcion}' no está implementada en el Mid.")
        };
    }

    private async Task<EjecucionMid> ListarAsync(FiltroPeticion filtro, int mineraId, CancellationToken cancellationToken)
    {
        var soloActivos = LecturaPeticion.Bandera(filtro, "incluirInactivas") ? (bool?)null : true;
        var empresaMandanteId = LecturaPeticion.EnteroOpcional(filtro, "empresaMandanteId");
        var filas = await consulta.ListarAsync(
            mineraId,
            empresaMandanteId,
            LecturaPeticion.Texto(filtro, "nombre"),
            soloActivos,
            cancellationToken);
        return EjecucionMid.Ok(filas);
    }

    private async Task<EjecucionMid> ObtenerAsync(FiltroPeticion filtro, int mineraId, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        var regla = ReglasCampamento.ValidarId(id);
        if (regla is not null)
            return EjecucionMid.Fallo(400, regla);

        var detalle = await consulta.ObtenerAsync(id, mineraId, cancellationToken);
        if (detalle is null)
            return EjecucionMid.Fallo(404, "El campamento no existe.");
        return EjecucionMid.Ok(detalle);
    }

    private async Task<EjecucionMid> CatalogoAsync(int mineraId, CancellationToken cancellationToken)
    {
        var mandantes = await consulta.ListarMandantesAsync(mineraId, cancellationToken);
        return EjecucionMid.Ok(mandantes);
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
            var reglaId = ReglasCampamento.ValidarId(id);
            if (reglaId is not null)
                return EjecucionMid.Fallo(400, reglaId);
        }

        var nombre = LecturaPeticion.Texto(filtro, "nombre");
        var reglaNombre = ReglasCampamento.ValidarNombre(nombre);
        if (reglaNombre is not null)
            return EjecucionMid.Fallo(400, reglaNombre);

        var empresaMandanteId = LecturaPeticion.Entero(filtro, "empresaMandanteId");
        var reglaMandante = ReglasCampamento.ValidarMandante(empresaMandanteId);
        if (reglaMandante is not null)
            return EjecucionMid.Fallo(400, reglaMandante);

        var activo = !LecturaPeticion.Bandera(filtro, "inactivo");

        var resultado = await comando.GuardarAsync(new CampamentoGuardar(
            id,
            nombre!.Trim(),
            empresaMandanteId,
            LecturaPeticion.Texto(filtro, "email"),
            LecturaPeticion.Texto(filtro, "observacion"),
            activo,
            sesion.UsuarioId,
            mineraId), cancellationToken);

        if (!resultado.Ok)
            return EjecucionMid.Fallo(400, resultado.Mensaje ?? "No se pudo guardar el campamento.");

        return EjecucionMid.Ok(new
        {
            resultado = true,
            mensaje = esAlta ? "Campamento creado." : "Campamento actualizado.",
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
        var regla = ReglasCampamento.ValidarId(id);
        if (regla is not null)
            return EjecucionMid.Fallo(400, regla);

        var resultado = await comando.EliminarAsync(id, mineraId, sesion.UsuarioId, cancellationToken);
        if (!resultado.Ok)
            return EjecucionMid.Fallo(400, resultado.Mensaje ?? "No se pudo eliminar el campamento.");

        return EjecucionMid.Ok(new { resultado = true, mensaje = "Campamento desactivado." });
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