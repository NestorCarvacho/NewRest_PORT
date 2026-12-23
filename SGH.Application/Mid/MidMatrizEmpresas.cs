using SGH.Application.Sesion;
using SGH.Domain.Empresa;
using SGH.Domain.Empresa.Interfaces;

namespace SGH.Application.Mid;

public sealed class MidMatrizEmpresas(
    IConsultaMatrizEmpresasAdmin consulta,
    IComandoMatrizEmpresasAdmin comando)
{
    public const string Ruta = "Mid/MidMatrizEmpresas.cs";

    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        Accion("listar", "Listar", "dbo.he_sp_matriz_empresa_mandante_listar", "Listado de relaciones."),
        Accion("obtener", "Obtener", "dbo.he_sp_matriz_empresa_mandante_obtener", "Detalle de relación."),
        Accion("catalogo", "Catálogo", null, "Empresas mandantes y áreas disponibles."),
        Accion("crear", "Crear", "dbo.he_sp_matriz_empresa_mandante_guardar", "Alta de relación."),
        Accion("eliminar", "Eliminar", "dbo.he_sp_matriz_empresa_mandante_eliminar", "Eliminar relación.")
    ];

    public async Task<EjecucionMid> EjecutarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var bloqueo = AlcanceMid.BloquearSiSinAlcance(sesion);
        if (bloqueo is not null)
            return bloqueo;

        var mineraId = await consulta.ResolverMineraIdAsync(sesion.EmpresaMandanteId, cancellationToken);
        var reglaMinera = ReglasMatrizEmpresas.ValidarMinera(mineraId);
        if (reglaMinera is not null)
            return EjecucionMid.Fallo(400, reglaMinera);

        return filtro.Opcion switch
        {
            "listar" => await ListarAsync(filtro, mineraId, cancellationToken),
            "obtener" => await ObtenerAsync(filtro, mineraId, cancellationToken),
            "catalogo" => await CatalogoAsync(mineraId, cancellationToken),
            "crear" => await CrearAsync(filtro, sesion, mineraId, cancellationToken),
            "eliminar" => await EliminarAsync(filtro, mineraId, cancellationToken),
            _ => EjecucionMid.Fallo(400, $"La opción '{filtro.Opcion}' no está implementada en el Mid.")
        };
    }

    private async Task<EjecucionMid> ListarAsync(FiltroPeticion filtro, int mineraId, CancellationToken cancellationToken)
    {
        var empresaMandanteId = LecturaPeticion.EnteroOpcional(filtro, "empresaMandanteId");
        var filas = await consulta.ListarAsync(mineraId, empresaMandanteId, cancellationToken);
        return EjecucionMid.Ok(filas);
    }

    private async Task<EjecucionMid> ObtenerAsync(FiltroPeticion filtro, int mineraId, CancellationToken cancellationToken)
    {
        var empresaMandanteId = LecturaPeticion.Entero(filtro, "empresaMandanteId");
        var areaId = LecturaPeticion.Entero(filtro, "areaEmpresaContratistaId");

        var regla = ReglasMatrizEmpresas.ValidarCreacion(empresaMandanteId, areaId);
        if (regla is not null)
            return EjecucionMid.Fallo(400, regla);

        var detalle = await consulta.ObtenerAsync(empresaMandanteId, areaId, mineraId, cancellationToken);
        if (detalle is null)
            return EjecucionMid.Fallo(404, "La relación no existe.");

        return EjecucionMid.Ok(detalle);
    }

    private async Task<EjecucionMid> CatalogoAsync(int mineraId, CancellationToken cancellationToken)
    {
        var empresasMandante = await consulta.ListarEmpresasMandanteAsync(mineraId, cancellationToken);
        var areas = await consulta.ListarAreasAsync(mineraId, cancellationToken);
        return EjecucionMid.Ok(new
        {
            empresasMandante,
            areas
        });
    }

    private async Task<EjecucionMid> CrearAsync(FiltroPeticion filtro, DatosSesion sesion, int mineraId, CancellationToken cancellationToken)
    {
        var empresaMandanteId = LecturaPeticion.Entero(filtro, "empresaMandanteId");
        var areaId = LecturaPeticion.Entero(filtro, "areaEmpresaContratistaId");

        var regla = ReglasMatrizEmpresas.ValidarCreacion(empresaMandanteId, areaId);
        if (regla is not null)
            return EjecucionMid.Fallo(400, regla);

        var resultado = await comando.CrearAsync(new MatrizEmpresaGuardar(
            empresaMandanteId,
            areaId,
            mineraId,
            sesion.UsuarioId), cancellationToken);

        if (!resultado.Ok)
            return EjecucionMid.Fallo(400, resultado.Mensaje ?? "No se pudo crear la relación.");

        return EjecucionMid.Ok(new { resultado = true, mensaje = "Relación creada exitosamente.", id = resultado.Id });
    }

    private async Task<EjecucionMid> EliminarAsync(FiltroPeticion filtro, int mineraId, CancellationToken cancellationToken)
    {
        var empresaMandanteId = LecturaPeticion.Entero(filtro, "empresaMandanteId");
        var areaId = LecturaPeticion.Entero(filtro, "areaEmpresaContratistaId");

        var regla = ReglasMatrizEmpresas.ValidarEliminacion(empresaMandanteId, areaId);
        if (regla is not null)
            return EjecucionMid.Fallo(400, regla);

        var resultado = await comando.EliminarAsync(empresaMandanteId, areaId, mineraId, cancellationToken);
        if (!resultado.Ok)
            return EjecucionMid.Fallo(400, resultado.Mensaje ?? "No se pudo eliminar la relación.");

        return EjecucionMid.Ok(new { resultado = true, mensaje = "Relación eliminada exitosamente." });
    }

    private static AccionApi Accion(string opcion, string etiqueta, string? procedimiento, string descripcion) => new()
    {
        Id = opcion,
        Opcion = opcion,
        Etiqueta = etiqueta,
        Mid = Ruta,
        Procedimiento = procedimiento ?? string.Empty,
        Descripcion = descripcion
    };
}
