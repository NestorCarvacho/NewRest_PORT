using SGH.Application.Sesion;
using SGH.Domain.Empresa;
using SGH.Domain.Empresa.Interfaces;

namespace SGH.Application.Mid;

public sealed class MidAreasEmpresa(
    IConsultaAreasEmpresaAdmin consulta,
    IComandoAreasEmpresaAdmin comando,
    IConsultaEmpresasAdmin consultaEmpresas)
{
    public const string Ruta = "Mid/MidAreasEmpresa.cs";

    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        Accion("listar", "Listar", "dbo.he_sp_area_empresa_admin_listar", "Listado filtrado."),
        Accion("obtener", "Obtener", "dbo.he_sp_area_empresa_admin_obtener", "Detalle."),
        Accion("catalogo", "Catálogo", null, "Empresas contratistas y turnos del mandante."),
        Accion("crear", "Crear", "dbo.he_sp_area_empresa_admin_guardar", "Alta."),
        Accion("editar", "Editar", "dbo.he_sp_area_empresa_admin_guardar", "Edición."),
        Accion("eliminar", "Eliminar", "dbo.he_sp_area_empresa_admin_eliminar", "Baja lógica.")
    ];

    public async Task<EjecucionMid> EjecutarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var bloqueo = AlcanceMid.BloquearSiSinAlcance(sesion);
        if (bloqueo is not null)
            return bloqueo;

        var mineraId = await consulta.ResolverMineraIdAsync(sesion.EmpresaMandanteId, cancellationToken);
        var reglaMinera = ReglasAreaEmpresa.ValidarMinera(mineraId);
        if (reglaMinera is not null)
            return EjecucionMid.Fallo(400, reglaMinera);

        return filtro.Opcion switch
        {
            "listar" => await ListarAsync(filtro, mineraId, sesion.EmpresaMandanteId, cancellationToken),
            "obtener" => await ObtenerAsync(filtro, mineraId, sesion.EmpresaMandanteId, cancellationToken),
            "catalogo" => await CatalogoAsync(mineraId, sesion.EmpresaMandanteId, cancellationToken),
            "crear" => await GuardarAsync(filtro, sesion, mineraId, esAlta: true, cancellationToken),
            "editar" => await GuardarAsync(filtro, sesion, mineraId, esAlta: false, cancellationToken),
            "eliminar" => await EliminarAsync(filtro, mineraId, sesion, cancellationToken),
            _ => EjecucionMid.Fallo(400, $"La opción '{filtro.Opcion}' no está implementada en el Mid.")
        };
    }

    private async Task<EjecucionMid> ListarAsync(
        FiltroPeticion filtro,
        int mineraId,
        int empresaMandanteId,
        CancellationToken cancellationToken)
    {
        var empresaId = LecturaPeticion.EnteroOpcional(filtro, "empresaId");
        var nombre = LecturaPeticion.Texto(filtro, "nombre");
        var soloActivos = LecturaPeticion.Bandera(filtro, "incluirInactivas") ? (bool?)null : true;
        var filas = await consulta.ListarAsync(
            mineraId,
            empresaMandanteId,
            empresaId,
            nombre,
            soloActivos,
            cancellationToken);
        return EjecucionMid.Ok(filas);
    }

    private async Task<EjecucionMid> ObtenerAsync(
        FiltroPeticion filtro,
        int mineraId,
        int empresaMandanteId,
        CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        var regla = ReglasAreaEmpresa.ValidarId(id);
        if (regla is not null)
            return EjecucionMid.Fallo(400, regla);

        var detalle = await consulta.ObtenerAsync(id, mineraId, empresaMandanteId, cancellationToken);
        if (detalle is null)
            return EjecucionMid.Fallo(404, "El área no existe.");
        return EjecucionMid.Ok(detalle);
    }

    private async Task<EjecucionMid> CatalogoAsync(int mineraId, int empresaMandanteId, CancellationToken cancellationToken)
    {
        var empresas = await consultaEmpresas.ListarAsync(
            mineraId,
            null,
            null,
            null,
            null,
            null,
            true,
            cancellationToken);
        var turnos = await consulta.ListarTurnosAsync(empresaMandanteId, cancellationToken);
        return EjecucionMid.Ok(new
        {
            empresas = empresas.Select(e => new { e.Id, e.Nombre, e.Rut }).ToList(),
            turnos
        });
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
            var reglaId = ReglasAreaEmpresa.ValidarId(id);
            if (reglaId is not null)
                return EjecucionMid.Fallo(400, reglaId);
        }

        var nombre = LecturaPeticion.Texto(filtro, "nombre");
        var reglaNombre = ReglasAreaEmpresa.ValidarNombre(nombre);
        if (reglaNombre is not null)
            return EjecucionMid.Fallo(400, reglaNombre);

        var empresaId = LecturaPeticion.Entero(filtro, "empresaId");
        var reglaEmpresa = ReglasAreaEmpresa.ValidarEmpresa(empresaId);
        if (reglaEmpresa is not null)
            return EjecucionMid.Fallo(400, reglaEmpresa);

        var turnoId = LecturaPeticion.EnteroOpcional(filtro, "turnoId");
        var activo = !LecturaPeticion.Bandera(filtro, "inactivo");
        var asociarMandante = !LecturaPeticion.Bandera(filtro, "sinAsociarMandante");

        var resultado = await comando.GuardarAsync(new AreaEmpresaGuardar(
            id,
            nombre!.Trim(),
            empresaId,
            turnoId,
            activo,
            sesion.EmpresaMandanteId,
            mineraId,
            sesion.UsuarioId,
            asociarMandante), cancellationToken);

        if (!resultado.Ok)
            return EjecucionMid.Fallo(400, resultado.Mensaje ?? "No se pudo guardar el área.");

        return EjecucionMid.Ok(new
        {
            resultado = true,
            mensaje = esAlta ? "Área creada." : "Área actualizada.",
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
        var regla = ReglasAreaEmpresa.ValidarId(id);
        if (regla is not null)
            return EjecucionMid.Fallo(400, regla);

        var resultado = await comando.EliminarAsync(id, mineraId, sesion.UsuarioId, cancellationToken);
        if (!resultado.Ok)
            return EjecucionMid.Fallo(400, resultado.Mensaje ?? "No se pudo eliminar el área.");

        return EjecucionMid.Ok(new { resultado = true, mensaje = "Área eliminada." });
    }

    private static AccionApi Accion(string opcion, string etiqueta, string? procedimiento, string descripcion) => new()
    {
        Id = opcion,
        Opcion = opcion,
        Etiqueta = etiqueta,
        Mid = Ruta,
        Procedimiento = procedimiento ?? "",
        Descripcion = descripcion
    };
}