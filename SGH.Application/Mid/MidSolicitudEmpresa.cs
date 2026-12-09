using SGH.Application.Sesion;
using SGH.Application.Solicitud.Interfaces;
using SGH.Application.SolicitudEmpresa.DTOs;
using SGH.Application.SolicitudEmpresa.Interfaces;
using SGH.Domain.Consulta;

namespace SGH.Application.Mid;

public sealed class MidSolicitudEmpresa(IGestionSolicitudEmpresa gestion, IPlanillaPasajeros planilla)
{
    public const string Ruta = "Mid/MidSolicitudEmpresa.cs";

    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        Accion("listar", "Listar", "dbo.he_sp_solicitud_empresa_buscar", "Listado de solicitudes de empresa."),
        Accion("catalogo", "Catálogo", "dbo.he_sp_solicitud_empresa_listar_catalogo", "Catálogo de la pantalla."),
        Accion("organizacion", "Organización", "dbo.he_sp_solicitud_listar_organizacion", "Unidades, divisiones y departamentos."),
        Accion("detalle", "Detalle", "dbo.SOL_ObtieneSolicitudEmpresa", "Detalle de solicitud de empresa."),
        Accion("pasajeros", "Pasajeros", "dbo.SOL_ObtienePasajerosSolicitudEmpresa", "Pasajeros de la solicitud."),
        Accion("habitaciones", "Habitaciones", "dbo.he_sp_solicitud_empresa_habitaciones_disponibles", "Habitaciones disponibles."),
        Accion("crear", "Crear", "dbo.he_sp_solicitud_empresa_guardar", "Crea una solicitud de empresa."),
        Accion("editar", "Editar", "dbo.he_sp_solicitud_empresa_guardar", "Actualiza una solicitud de empresa."),
        Accion("pasajero", "Pasajero", "dbo.he_sp_solicitud_empresa_guardar_pasajero", "Guarda un pasajero."),
        Accion("eliminar", "Eliminar pasajero", "dbo.he_sp_solicitud_empresa_eliminar_pasajero", "Quita un pasajero."),
        Accion("asignar", "Asignar", "dbo.he_sp_solicitud_empresa_asignar_habitacion", "Asigna habitación."),
        Accion("desasignar", "Desasignar", "dbo.he_sp_solicitud_empresa_desasignar_habitacion", "Quita habitación."),
        Accion("generar", "Generar reservas", "dbo.he_sp_solicitud_empresa_generar_reservas", "Genera reservas."),
        Accion("cargar", "Cargar", "dbo.he_sp_solicitud_empresa_cargar_pasajero", "Carga masiva desde planilla.")
    ];

    public async Task<EjecucionMid> EjecutarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var bloqueo = AlcanceMid.BloquearSiSinAlcance(sesion);
        if (bloqueo is not null)
            return bloqueo;

        return filtro.Opcion switch
        {
            "listar" => await ListarAsync(filtro, sesion, cancellationToken),
            "catalogo" => await CatalogoAsync(sesion, cancellationToken),
            "organizacion" => await OrganizacionAsync(filtro, sesion, cancellationToken),
            "detalle" => await DetalleAsync(filtro, sesion, cancellationToken),
            "pasajeros" => await PasajerosAsync(filtro, sesion, cancellationToken),
            "habitaciones" => await HabitacionesAsync(filtro, sesion, cancellationToken),
            "crear" => await GuardarAsync(filtro, sesion, 0, cancellationToken),
            "editar" => await GuardarAsync(filtro, sesion, LecturaPeticion.Entero(filtro, "id"), cancellationToken),
            "pasajero" => await PasajeroAsync(filtro, sesion, cancellationToken),
            "eliminar" => await EliminarAsync(filtro, sesion, cancellationToken),
            "asignar" => await AsignarAsync(filtro, sesion, cancellationToken),
            "desasignar" => await DesasignarAsync(filtro, sesion, cancellationToken),
            "generar" => await GenerarAsync(filtro, sesion, cancellationToken),
            _ => EjecucionMid.Fallo(400, $"La opción '{filtro.Opcion}' no está implementada en el Mid.")
        };
    }

    public async Task<EjecucionMid> CargarAsync(int id, Stream archivo, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var bloqueo = AlcanceMid.BloquearSiSinAlcance(sesion);
        if (bloqueo is not null)
            return bloqueo;
        if (id <= 0)
            return EjecucionMid.Fallo(400, "Seleccione una solicitud y una planilla .xlsx válida.");

        var filas = planilla.Leer(archivo);
        var resultados = await gestion.CargarPasajerosAsync(id, sesion.EmpresaMandanteId, sesion.CampamentoId, sesion.UsuarioId,
            filas.Select((fila, indice) => new FilaCargaPasajeroEmpresaDto(
                indice + 1, fila.Identificador, fila.Nombres, fila.Apellidos,
                DateTime.Today, DateTime.Today, DateTime.Today, fila.Genero)).ToList(),
            cancellationToken);
        return EjecucionMid.Ok(new { filas = resultados });
    }

    private async Task<EjecucionMid> ListarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var desde = LecturaPeticion.Fecha(LecturaPeticion.Texto(filtro, "desde"));
        var hasta = LecturaPeticion.Fecha(LecturaPeticion.Texto(filtro, "hasta"));
        var rango = ReglasConsultaListado.NormalizarRango(desde, hasta);
        var criterios = new FiltroSolicitudesEmpresaDto(
            sesion.EmpresaMandanteId, sesion.CampamentoId, sesion.PerfilId, sesion.UsuarioId,
            rango.Desde, rango.Hasta, LecturaPeticion.Entero(filtro, "empresaContratistaId"),
            LecturaPeticion.Texto(filtro, "estado") is { Length: > 0 } estado ? estado : "0",
            LecturaPeticion.Entero(filtro, "numero"));
        var filas = await gestion.BuscarAsync(criterios, cancellationToken);
        var (filasRecorte, truncado) = ReglasConsultaListado.AplicarTopeFilas(filas);
        return EjecucionMid.Ok(new { filas = filasRecorte, truncado, maxFilas = ReglasConsultaListado.MaxFilas });
    }

    private async Task<EjecucionMid> CatalogoAsync(DatosSesion sesion, CancellationToken cancellationToken)
    {
        var catalogo = await gestion.CatalogoAsync(sesion.EmpresaMandanteId, sesion.CampamentoId, cancellationToken);
        return EjecucionMid.Ok(catalogo);
    }

    private async Task<EjecucionMid> OrganizacionAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var organizacion = await gestion.OrganizacionAsync(sesion.EmpresaMandanteId, sesion.CampamentoId,
            LecturaPeticion.Entero(filtro, "unidadId"), LecturaPeticion.Entero(filtro, "divisionId"), cancellationToken);
        return EjecucionMid.Ok(organizacion);
    }

    private async Task<EjecucionMid> DetalleAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var detalle = await gestion.ObtenerAsync(LecturaPeticion.Entero(filtro, "id"), sesion.CampamentoId, cancellationToken);
        return detalle is null
            ? EjecucionMid.Fallo(404, "Solicitud no encontrada.")
            : EjecucionMid.Ok(new { detalle });
    }

    private async Task<EjecucionMid> PasajerosAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var pasajeros = await gestion.ListarPasajerosAsync(LecturaPeticion.Entero(filtro, "id"), sesion.CampamentoId, cancellationToken);
        return EjecucionMid.Ok(new { pasajeros });
    }

    private async Task<EjecucionMid> HabitacionesAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var solicitudId = LecturaPeticion.Entero(filtro, "id");
        var habitaciones = await gestion.HabitacionesDisponiblesAsync(
            solicitudId, sesion.EmpresaMandanteId, sesion.CampamentoId,
            LecturaPeticion.Entero(filtro, "pasajeroId"), cancellationToken);
        return EjecucionMid.Ok(new { habitaciones });
    }

    private async Task<EjecucionMid> GuardarAsync(FiltroPeticion filtro, DatosSesion sesion, int id, CancellationToken cancellationToken)
    {
        var resultado = await gestion.GuardarAsync(new DatosSolicitudEmpresaDto(
            id, sesion.EmpresaMandanteId, sesion.CampamentoId, sesion.UsuarioId,
            LecturaPeticion.Fecha(LecturaPeticion.Texto(filtro, "fechaSolicitud")) ?? DateTime.Today,
            LecturaPeticion.Entero(filtro, "empresaContratistaId"),
            LecturaPeticion.Entero(filtro, "turnoId"),
            LecturaPeticion.Entero(filtro, "grupoId"),
            LecturaPeticion.Texto(filtro, "motivoRequerimiento"),
            LecturaPeticion.Texto(filtro, "adc"),
            LecturaPeticion.Texto(filtro, "emailContactoCampamento") ?? "",
            LecturaPeticion.Texto(filtro, "numeroContactoCampamento"),
            LecturaPeticion.Texto(filtro, "nombreContactoCampamento"),
            LecturaPeticion.EnteroOpcional(filtro, "unidadNegocioId"),
            LecturaPeticion.EnteroOpcional(filtro, "divisionId"),
            LecturaPeticion.EnteroOpcional(filtro, "departamentoId"),
            LecturaPeticion.Texto(filtro, "numeroContrato"),
            LecturaPeticion.Bandera(filtro, "reservaVisita"),
            LecturaPeticion.Texto(filtro, "estado"),
            LecturaPeticion.Texto(filtro, "motivoRechazo")), cancellationToken);
        return EjecucionMid.Ok(new { id = resultado });
    }

    private async Task<EjecucionMid> PasajeroAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var inicio = LecturaPeticion.Fecha(LecturaPeticion.Texto(filtro, "fechaInicioTrabajo"));
        var llegada = LecturaPeticion.Fecha(LecturaPeticion.Texto(filtro, "fechaLlegada"));
        var termino = LecturaPeticion.Fecha(LecturaPeticion.Texto(filtro, "fechaTerminoTrabajo"));
        if (inicio is null || llegada is null || termino is null)
            return EjecucionMid.Fallo(400, "Indique las fechas del pasajero.");

        var id = await gestion.GuardarPasajeroAsync(new GuardarPasajeroSolicitudEmpresaDto(
            LecturaPeticion.Entero(filtro, "solicitudId"),
            LecturaPeticion.Entero(filtro, "pasajeroId"),
            LecturaPeticion.Entero(filtro, "usuarioPasajeroId"),
            sesion.EmpresaMandanteId, sesion.CampamentoId, sesion.UsuarioId,
            LecturaPeticion.Texto(filtro, "genero"),
            LecturaPeticion.Entero(filtro, "turnoId"),
            inicio.Value, llegada.Value, termino.Value,
            LecturaPeticion.Texto(filtro, "estado")), cancellationToken);
        return EjecucionMid.Ok(new { id });
    }

    private async Task<EjecucionMid> EliminarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        await gestion.EliminarPasajeroAsync(
            LecturaPeticion.Entero(filtro, "id"), LecturaPeticion.Entero(filtro, "pasajeroId"),
            sesion.CampamentoId, cancellationToken);
        return EjecucionMid.Ok(new { listo = true });
    }

    private async Task<EjecucionMid> AsignarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        await gestion.AsignarHabitacionAsync(
            LecturaPeticion.Entero(filtro, "solicitudId"), LecturaPeticion.Entero(filtro, "pasajeroId"),
            LecturaPeticion.Entero(filtro, "habitacionId"), sesion.EmpresaMandanteId, sesion.CampamentoId,
            sesion.UsuarioId, cancellationToken);
        return EjecucionMid.Ok(new { listo = true });
    }

    private async Task<EjecucionMid> DesasignarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        await gestion.DesasignarHabitacionAsync(
            LecturaPeticion.Entero(filtro, "solicitudId"), LecturaPeticion.Entero(filtro, "pasajeroId"),
            sesion.EmpresaMandanteId, sesion.CampamentoId, sesion.UsuarioId, cancellationToken);
        return EjecucionMid.Ok(new { listo = true });
    }

    private async Task<EjecucionMid> GenerarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        var primera = await gestion.GenerarReservasAsync(id, sesion.EmpresaMandanteId, sesion.CampamentoId, sesion.UsuarioId, cancellationToken);
        return EjecucionMid.Ok(new { primeraReservaId = primera });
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