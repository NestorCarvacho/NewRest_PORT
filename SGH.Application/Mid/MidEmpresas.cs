using SGH.Application.Sesion;
using SGH.Domain.Cuenta;
using SGH.Domain.Empresa;
using SGH.Domain.Empresa.Interfaces;
using SGH.Domain.Listas.Interfaces;
using SGH.Domain.Organizacion.Interfaces;

namespace SGH.Application.Mid;

public sealed class MidEmpresas(
    IConsultaEmpresasAdmin consulta,
    IComandoEmpresasAdmin comando,
    IConsultaListasMaestras listas,
    IConsultaUnidadesNegocio consultaUnidades)
{
    public const string Ruta = "Mid/MidEmpresas.cs";

    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        Accion("listar", "Listar", "dbo.he_sp_empresa_admin_listar", "Listado filtrado."),
        Accion("obtener", "Obtener", "dbo.he_sp_empresa_admin_obtener", "Detalle."),
        Accion("catalogo", "Catálogo", null, "Tipos de empresa y unidades de negocio."),
        Accion("crear", "Crear", "dbo.he_sp_empresa_admin_guardar", "Alta."),
        Accion("editar", "Editar", "dbo.he_sp_empresa_admin_guardar", "Edición."),
        Accion("eliminar", "Eliminar", "dbo.he_sp_empresa_admin_eliminar", "Baja lógica.")
    ];

    public async Task<EjecucionMid> EjecutarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var bloqueo = AlcanceMid.BloquearSiSinAlcance(sesion);
        if (bloqueo is not null)
            return bloqueo;

        var mineraId = await consulta.ResolverMineraIdAsync(sesion.EmpresaMandanteId, cancellationToken);
        var reglaMinera = ReglasEmpresa.ValidarMinera(mineraId);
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
        var filas = await consulta.ListarAsync(
            mineraId,
            RutChileno.FiltroBusqueda(LecturaPeticion.Texto(filtro, "rut")),
            LecturaPeticion.Texto(filtro, "nombre"),
            LecturaPeticion.Texto(filtro, "tipoEmpresa"),
            LecturaPeticion.Texto(filtro, "email"),
            LecturaPeticion.Texto(filtro, "telefono"),
            soloActivos,
            cancellationToken);
        var pintadas = filas.Select(e => e with { Rut = RutChileno.Formatear(e.Rut) }).ToList();
        return EjecucionMid.Ok(pintadas);
    }

    private async Task<EjecucionMid> ObtenerAsync(FiltroPeticion filtro, int mineraId, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        var regla = ReglasEmpresa.ValidarId(id);
        if (regla is not null)
            return EjecucionMid.Fallo(400, regla);

        var detalle = await consulta.ObtenerAsync(id, mineraId, cancellationToken);
        if (detalle is null)
            return EjecucionMid.Fallo(404, "La empresa no existe.");
        return EjecucionMid.Ok(detalle with { Rut = RutChileno.Formatear(detalle.Rut) });
    }

    private async Task<EjecucionMid> CatalogoAsync(int mineraId, CancellationToken cancellationToken)
    {
        var tipos = await listas.ListarItemsAsync(mineraId, ReglasEmpresa.TipoEmpresaTabla, cancellationToken);
        var tiposDetalle = tipos
            .Where(t => !string.Equals(t.Tipo, "Cabecera", StringComparison.OrdinalIgnoreCase))
            .Where(t => !string.IsNullOrWhiteSpace(t.Valor1))
            .Where(t => !string.Equals(t.Valor1, "0", StringComparison.Ordinal));
        var unidades = await consultaUnidades.ListarAsync(mineraId, true, null, cancellationToken);
        return EjecucionMid.Ok(new
        {
            tipos = tiposDetalle.Select(t => new { valor1 = t.Valor1, descripcion = t.Descripcion }),
            unidades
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
            var reglaId = ReglasEmpresa.ValidarId(id);
            if (reglaId is not null)
                return EjecucionMid.Fallo(400, reglaId);
        }

        var nombre = LecturaPeticion.Texto(filtro, "nombre");
        var reglaNombre = ReglasEmpresa.ValidarNombre(nombre);
        if (reglaNombre is not null)
            return EjecucionMid.Fallo(400, reglaNombre);

        var rut = LecturaPeticion.Texto(filtro, "rut");
        var reglaRut = ReglasEmpresa.ValidarRut(rut);
        if (reglaRut is not null)
            return EjecucionMid.Fallo(400, reglaRut);

        var tipoEmpresa = LecturaPeticion.Texto(filtro, "tipoEmpresa");
        var reglaTipo = ReglasEmpresa.ValidarTipo(tipoEmpresa);
        if (reglaTipo is not null)
            return EjecucionMid.Fallo(400, reglaTipo);

        var unidadNegocioId = LecturaPeticion.EnteroOpcional(filtro, "unidadNegocioId");
        var activo = !LecturaPeticion.Bandera(filtro, "inactivo");

        var resultado = await comando.GuardarAsync(new EmpresaGuardar(
            id,
            RutChileno.Formatear(rut),
            nombre!.Trim(),
            ReglasEmpresa.TipoEmpresaTabla,
            tipoEmpresa!.Trim(),
            unidadNegocioId is > 0 ? unidadNegocioId : null,
            sesion.EmpresaMandanteId,
            mineraId,
            LecturaPeticion.Texto(filtro, "email"),
            LecturaPeticion.Texto(filtro, "telefono"),
            LecturaPeticion.Texto(filtro, "contrato"),
            activo,
            sesion.UsuarioId), cancellationToken);

        if (!resultado.Ok)
            return EjecucionMid.Fallo(400, resultado.Mensaje ?? "No se pudo guardar la empresa.");

        return EjecucionMid.Ok(new
        {
            resultado = true,
            mensaje = esAlta ? "Empresa creada." : "Empresa actualizada.",
            id = resultado.Id
        });
    }

    private async Task<EjecucionMid> EliminarAsync(
        FiltroPeticion filtro,
        int mineraId,
        DatosSesion sesion,
        CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        var regla = ReglasEmpresa.ValidarId(id);
        if (regla is not null)
            return EjecucionMid.Fallo(400, regla);

        var resultado = await comando.EliminarAsync(id, mineraId, sesion.UsuarioId, cancellationToken);
        if (!resultado.Ok)
            return EjecucionMid.Fallo(400, resultado.Mensaje ?? "No se pudo eliminar la empresa.");

        return EjecucionMid.Ok(new { resultado = true, mensaje = "Empresa desactivada." });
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