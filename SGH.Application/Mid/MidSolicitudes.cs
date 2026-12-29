using System.Text.Json;
using SGH.Application.Sesion;
using SGH.Application.Solicitud.DTOs;
using SGH.Application.Solicitud.Interfaces;
using SGH.Domain.Consulta;

namespace SGH.Application.Mid;

public sealed class MidSolicitudes(IGestionSolicitudes gestion, INotificadorSolicitud notificador, IPlanillaPasajeros planilla)
{
    public const string Ruta = "Mid/MidSolicitudes.cs";

    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        Accion("listar", "Listar", "solicitud", "Devuelve las solicitudes del período."),
        Accion("catalogo", "Catálogo", "solicitud", "Devuelve el catálogo de la solicitud."),
        Accion("organizacion", "Organización", "solicitud", "Devuelve unidades, divisiones y departamentos."),
        Accion("detalle", "Detalle", "solicitud", "Devuelve una solicitud."),
        Accion("pasajeros", "Pasajeros", "solicitud", "Devuelve los pasajeros de la solicitud."),
        Accion("habitaciones", "Habitaciones", "solicitud", "Devuelve las habitaciones disponibles."),
        Accion("crear", "Crear", "dbo.he_sp_solicitud_guardar", "Crea una solicitud."),
        Accion("editar", "Editar", "dbo.he_sp_solicitud_guardar", "Actualiza una solicitud."),
        Accion("anular", "Anular", "dbo.he_sp_solicitud_anular", "Anula una solicitud."),
        Accion("cupos", "Cupos", "dbo.he_sp_solicitud_agregar_cupos", "Agrega cupos."),
        Accion("pasajero", "Pasajero", "dbo.he_sp_solicitud_guardar_pasajero", "Guarda un pasajero."),
        Accion("pasajerorut", "Pasajero por RUT", "dbo.he_sp_solicitud_cargar_pasajero", "Alta o vinculación por RUT y agrega a la solicitud."),
        Accion("eliminar", "Eliminar pasajero", "dbo.he_sp_solicitud_eliminar_pasajero", "Quita un pasajero."),
        Accion("eliminarlote", "Eliminar pasajeros", "dbo.he_sp_solicitud_eliminar_pasajeros_bulk", "Quita varios pasajeros en una petición."),
        Accion("asignar", "Asignar", "dbo.he_sp_solicitud_asignar_habitacion", "Asigna una habitación."),
        Accion("asignarlote", "Asignar lote", "dbo.he_sp_solicitud_asignar_habitacion", "Asigna varias habitaciones en una sola petición."),
        Accion("desasignar", "Desasignar", "dbo.he_sp_solicitud_desasignar_habitacion", "Quita la habitación preasignada."),
        Accion("generar", "Generar reservas", "dbo.he_sp_solicitud_generar_reservas", "Genera las reservas de la solicitud."),
        Accion("notificar", "Notificar", "correo", "Reenvía el correo de reservas generadas."),
        Accion("plantilla", "Plantilla", "planilla", "Devuelve la planilla de pasajeros."),
        Accion("cargar", "Cargar", "dbo.he_sp_solicitud_cargar_pasajero", "Importa pasajeros desde la planilla."),
        Accion("prepararimportacion", "Preparar importación", "dbo.he_sp_solicitud_asegurar_periodo", "Prepara la solicitud para importar pasajeros."),
        Accion("cargarfilas", "Cargar filas", "dbo.he_sp_solicitud_cargar_pasajero", "Importa un lote de filas de la planilla.")
    ];

    public async Task<EjecucionMid> EjecutarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var bloqueo = AlcanceMid.BloquearSiSinAlcance(sesion);
        if (bloqueo is not null)
            return bloqueo;

        return filtro.Opcion switch
        {
            "listar" => await ListarAsync(filtro, sesion, cancellationToken),
            "catalogo" => await CatalogoAsync(filtro, sesion, cancellationToken),
            "organizacion" => await OrganizacionAsync(filtro, sesion, cancellationToken),
            "detalle" => await DetalleAsync(filtro, sesion, cancellationToken),
            "pasajeros" => await PasajerosAsync(filtro, sesion, cancellationToken),
            "habitaciones" => await HabitacionesAsync(filtro, sesion, cancellationToken),
            "crear" => await GuardarAsync(filtro, sesion, 0, cancellationToken),
            "editar" => await GuardarAsync(filtro, sesion, LecturaPeticion.Entero(filtro, "id"), cancellationToken),
            "anular" => await AnularAsync(filtro, sesion, cancellationToken),
            "cupos" => await CuposAsync(filtro, sesion, cancellationToken),
            "pasajero" => await PasajeroAsync(filtro, sesion, cancellationToken),
            "pasajerorut" => await PasajeroRutAsync(filtro, sesion, cancellationToken),
            "eliminar" => await EliminarAsync(filtro, sesion, cancellationToken),
            "eliminarlote" => await EliminarLoteAsync(filtro, sesion, cancellationToken),
            "asignar" => await AsignarAsync(filtro, sesion, cancellationToken),
            "asignarlote" => await AsignarLoteAsync(filtro, sesion, cancellationToken),
            "desasignar" => await DesasignarAsync(filtro, sesion, cancellationToken),
            "generar" => await GenerarAsync(filtro, sesion, cancellationToken),
            "notificar" => await NotificarOpcionAsync(filtro, sesion, cancellationToken),
            "plantilla" => EjecucionMid.Descarga(planilla.CrearPlantilla(), "PlantillaPasajeros.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"),
            "prepararimportacion" => await PrepararImportacionAsync(filtro, sesion, cancellationToken),
            "cargarfilas" => await CargarFilasAsync(filtro, sesion, cancellationToken),
            _ => EjecucionMid.Fallo(400, $"La opción '{filtro.Opcion}' no está implementada en el Mid.")
        };
    }

    /// <summary>
    /// Ejecuta la opción seleccionada en el Mid de Solicitudes.
    /// </summary>
    /// <param name="filtro">El filtro con los parámetros de la solicitud.</param>
    /// <param name="sesion">Los datos de la sesión del usuario.</param>
    /// <param name="cancellationToken">El token de cancelación.</param>
    /// <returns>El resultado de la ejecución del Mid.</returns>
    /// <summary>
    /// Carga los pasajeros desde un archivo Excel para una solicitud específica.
    /// </summary>
    /// <param name="id">El ID de la solicitud.</param>
    /// <param name="archivo">El archivo Excel con los datos de los pasajeros.</param>
    /// <param name="sesion">Los datos de la sesión del usuario.</param>
    /// <param name="cancellationToken">El token de cancelación.</param>
    /// <returns>El resultado de la carga de pasajeros.</returns>
    private async Task<EjecucionMid> PrepararImportacionAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        if (id <= 0)
            return EjecucionMid.Fallo(400, "Seleccione una solicitud válida.");
        await gestion.PrepararImportacionPasajerosAsync(
            id, sesion.EmpresaMandanteId, sesion.CampamentoId, sesion.UsuarioId, cancellationToken);
        return EjecucionMid.Ok(new { listo = true });
    }

    private async Task<EjecucionMid> CargarFilasAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        if (id <= 0)
            return EjecucionMid.Fallo(400, "Seleccione una solicitud válida.");
        var filas = LeerFilasCarga(filtro);
        if (filas.Count == 0)
            return EjecucionMid.Fallo(400, "Indique al menos una fila en el arreglo filas.");
        var preparar = !string.Equals(LecturaPeticion.Texto(filtro, "prepararPeriodo"), "0", StringComparison.Ordinal);
        var resultados = await gestion.CargarPasajerosAsync(
            id, sesion.EmpresaMandanteId, sesion.CampamentoId, sesion.UsuarioId, filas, cancellationToken, preparar);
        return EjecucionMid.Ok(new { filas = resultados });
    }

    private static List<FilaCargaPasajeroDto> LeerFilasCarga(FiltroPeticion filtro)
    {
        var lista = LecturaPeticion.Lista(filtro, "filas");
        if (lista is null)
            return [];

        var filas = new List<FilaCargaPasajeroDto>();
        foreach (var elemento in lista.Value.EnumerateArray())
        {
            var numeroFila = EnteroEn(elemento, "numeroFila");
            if (numeroFila <= 0)
                numeroFila = EnteroEn(elemento, "numero");
            var identificador = TextoEn(elemento, "identificador") ?? "";
            var tipo = TextoEn(elemento, "tipoIdentificador") ?? "";
            var nombres = TextoEn(elemento, "nombres") ?? "";
            var apellidos = TextoEn(elemento, "apellidos") ?? "";
            var genero = TextoEn(elemento, "genero") ?? "";
            if (numeroFila > 0 && !string.IsNullOrWhiteSpace(identificador))
                filas.Add(new FilaCargaPasajeroDto(numeroFila, identificador, tipo, nombres, apellidos, genero));
        }

        return filas;
    }

    private static string? TextoEn(JsonElement item, string nombre) =>
        item.TryGetProperty(nombre, out var valor) && valor.ValueKind == JsonValueKind.String ? valor.GetString() : null;

    public async Task<EjecucionMid> CargarAsync(int id, Stream archivo, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var bloqueo = AlcanceMid.BloquearSiSinAlcance(sesion);
        if (bloqueo is not null)
            return bloqueo;

        if (id <= 0)
            return EjecucionMid.Fallo(400, "Seleccione una solicitud y una planilla .xlsx válida.");

        var filas = planilla.Leer(archivo);
        var resultados = await gestion.CargarPasajerosAsync(id, sesion.EmpresaMandanteId, sesion.CampamentoId, sesion.UsuarioId, filas, cancellationToken);
        return EjecucionMid.Ok(new { filas = resultados });
    }

    /// <summary>
    /// Lista las solicitudes según los criterios proporcionados en el filtro.
    /// </summary>
    /// <param name="filtro">El filtro con los parámetros de la solicitud.</param>
    /// <param name="sesion">Los datos de la sesión del usuario.</param>
    /// <param name="cancellationToken">El token de cancelación.</param>
    /// <returns>El resultado de la consulta de solicitudes.</returns>
    private async Task<EjecucionMid> ListarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var desde = LecturaPeticion.Fecha(LecturaPeticion.Texto(filtro, "desde"));
        var hasta = LecturaPeticion.Fecha(LecturaPeticion.Texto(filtro, "hasta"));
        var rango = ReglasConsultaListado.NormalizarRango(desde, hasta);

        var criterios = new FiltroSolicitudesDto(
            sesion.EmpresaMandanteId, sesion.CampamentoId, rango.Desde, rango.Hasta,
            LecturaPeticion.Entero(filtro, "grupoId"), LecturaPeticion.Entero(filtro, "solicitanteId"),
            LecturaPeticion.Texto(filtro, "estado") is { Length: > 0 } estado ? estado : "0",
            LecturaPeticion.Entero(filtro, "numero"));
        var filas = await gestion.BuscarAsync(criterios, cancellationToken);
        var (filasRecorte, truncado) = ReglasConsultaListado.AplicarTopeFilas(filas);
        return EjecucionMid.Ok(new
        {
            filas = filasRecorte,
            truncado,
            maxFilas = ReglasConsultaListado.MaxFilas,
            depuracion = RegistrosDepuracion.Invocacion("dbo.he_sp_solicitud_buscar", new
            {
                empresaMandanteId = criterios.EmpresaMandanteId,
                campamentoId = criterios.CampamentoId,
                criterios.Desde,
                criterios.Hasta,
                grupoId = criterios.GrupoId,
                solicitanteId = criterios.SolicitanteId,
                criterios.Estado,
                numero = criterios.Numero
            })
        });
    }

    /// <summary>
    /// Obtiene el catálogo de solicitudes según el grupo proporcionado en el filtro.
    /// </summary>
    /// <param name="filtro">El filtro con los parámetros de la solicitud.</param>
    /// <param name="sesion">Los datos de la sesión del usuario.</param>
    /// <param name="cancellationToken">El token de cancelación.</param>
    /// <returns>El resultado de la consulta del catálogo de solicitudes.</returns>
    private async Task<EjecucionMid> CatalogoAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken) =>
        EjecucionMid.Ok(await gestion.CatalogoAsync(sesion.EmpresaMandanteId, sesion.CampamentoId, LecturaPeticion.Entero(filtro, "grupoId"), cancellationToken));

    /// <summary>
    /// Obtiene la organización según la unidad y división proporcionadas en el filtro.
    /// </summary>
    /// <param name="filtro">El filtro con los parámetros de la solicitud.</param>
    /// <param name="sesion">Los datos de la sesión del usuario.</param>
    /// <param name="cancellationToken">El token de cancelación.</param>
    /// <returns>El resultado de la consulta de la organización.</returns>
    private async Task<EjecucionMid> OrganizacionAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken) =>
        EjecucionMid.Ok(await gestion.OrganizacionAsync(
            sesion.EmpresaMandanteId, sesion.CampamentoId,
            LecturaPeticion.Entero(filtro, "unidadId"), LecturaPeticion.Entero(filtro, "divisionId"), cancellationToken));

    /// <summary>
    /// Obtiene el detalle de una solicitud específica.
    /// </summary>
    /// <param name="filtro">El filtro con los parámetros de la solicitud.</param>
    /// <param name="sesion">Los datos de la sesión del usuario.</param>
    /// <param name="cancellationToken">El token de cancelación.</param>
    /// <returns>El resultado de la consulta del detalle de la solicitud.</returns>
    private async Task<EjecucionMid> DetalleAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var detalle = await gestion.ObtenerAsync(LecturaPeticion.Entero(filtro, "id"), sesion.EmpresaMandanteId, sesion.CampamentoId, cancellationToken);
        if (detalle is null)
            return EjecucionMid.Fallo(404, "Solicitud no encontrada.");
        var id = LecturaPeticion.Entero(filtro, "id");
        return EjecucionMid.Ok(new
        {
            detalle,
            depuracion = RegistrosDepuracion.Invocacion("dbo.SOL_ObtieneSolicitudAlojamiento", new { id })
        });
    }

    /// <summary>
    /// Obtiene la lista de pasajeros de una solicitud específica.
    /// </summary>
    /// <param name="filtro">El filtro con los parámetros de la solicitud.</param>
    /// <param name="sesion">Los datos de la sesión del usuario.</param>
    /// <param name="cancellationToken">El token de cancelación.</param>
    /// <returns>El resultado de la consulta de pasajeros.</returns>
    private async Task<EjecucionMid> PasajerosAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var solicitudId = LecturaPeticion.Entero(filtro, "id");
        var pasajeros = await gestion.ListarPasajerosAsync(solicitudId, sesion.EmpresaMandanteId, sesion.CampamentoId, cancellationToken);
        return EjecucionMid.Ok(new
        {
            pasajeros,
            depuracion = RegistrosDepuracion.Invocacion("dbo.he_sp_solicitud_listar_pasajeros", new
            {
                solicitudId,
                empresaMandanteId = sesion.EmpresaMandanteId,
                campamentoId = sesion.CampamentoId
            })
        });
    }

    /// <summary>
    /// Obtiene las habitaciones disponibles para una solicitud específica.
    /// </summary>
    /// <param name="filtro">El filtro con los parámetros de la solicitud.</param>
    /// <param name="sesion">Los datos de la sesión del usuario.</param>
    /// <param name="cancellationToken">El token de cancelación.</param>
    /// <returns>El resultado de la consulta de habitaciones disponibles.</returns>
    private async Task<EjecucionMid> HabitacionesAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var solicitudId = LecturaPeticion.Entero(filtro, "id");
        var detalle = await gestion.ObtenerAsync(solicitudId, sesion.EmpresaMandanteId, sesion.CampamentoId, cancellationToken);
        if (detalle is null)
            return EjecucionMid.Fallo(404, "Solicitud no encontrada.");
        var habitaciones = await gestion.HabitacionesDisponiblesAsync(solicitudId, sesion.EmpresaMandanteId, sesion.CampamentoId, cancellationToken);
        return EjecucionMid.Ok(new { habitaciones });
    }

    /// <summary>
    /// Guarda una solicitud con los datos proporcionados en el filtro.
    /// </summary>
    /// <param name="filtro">El filtro con los parámetros de la solicitud.</param>
    /// <param name="sesion">Los datos de la sesión del usuario.</param>
    /// <param name="id">El identificador de la solicitud.</param>
    /// <param name="cancellationToken">El token de cancelación.</param>
    /// <returns>El resultado de la operación de guardado.</returns>

    private async Task<EjecucionMid> GuardarAsync(FiltroPeticion filtro, DatosSesion sesion, int id, CancellationToken cancellationToken)
    {
        if (filtro.Opcion == "editar" && id <= 0)
            return EjecucionMid.Fallo(400, "La solicitud no llegó completa o contiene datos inválidos.");

        var resultado = await gestion.GuardarAsync(new DatosSolicitudDto(
            id, sesion.EmpresaMandanteId, sesion.CampamentoId, sesion.UsuarioId,
            LecturaPeticion.Fecha(LecturaPeticion.Texto(filtro, "fechaSolicitud")),
            LecturaPeticion.Fecha(LecturaPeticion.Texto(filtro, "fechaCheckIn")),
            LecturaPeticion.Fecha(LecturaPeticion.Texto(filtro, "fechaCheckOut")),
            LecturaPeticion.Entero(filtro, "grupoId"),
            LecturaPeticion.EnteroOpcional(filtro, "solicitanteId"),
            LecturaPeticion.Bandera(filtro, "conSistemaTurno"),
            LecturaPeticion.EnteroOpcional(filtro, "turnoId"),
            LecturaPeticion.EnteroOpcional(filtro, "turnoRotacionId"),
            LecturaPeticion.Texto(filtro, "observacion"),
            LecturaPeticion.Texto(filtro, "adc"),
            LecturaPeticion.Texto(filtro, "emailContactoCampamento") ?? "",
            LecturaPeticion.Texto(filtro, "numeroContactoCampamento"),
            LecturaPeticion.EnteroOpcional(filtro, "unidadNegocioId"),
            LecturaPeticion.EnteroOpcional(filtro, "divisionId"),
            LecturaPeticion.EnteroOpcional(filtro, "departamentoId"),
            LecturaPeticion.Texto(filtro, "numeroContrato"),
            LecturaPeticion.Bandera(filtro, "reservaVisita")), cancellationToken);
        return EjecucionMid.Ok(new { id = resultado });
    }

    /// <summary>
    /// Anula una solicitud específica.
    /// </summary>
    /// <param name="filtro">El filtro con los parámetros de la solicitud.</param>
    /// <param name="sesion">Los datos de la sesión del usuario.</param>
    /// <param name="cancellationToken">El token de cancelación.</param>
    /// <returns>El resultado de la operación de anulación.</returns>

    private async Task<EjecucionMid> AnularAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        if (id <= 0)
            return EjecucionMid.Fallo(400, "Seleccione una solicitud válida.");

        await gestion.AnularAsync(id, sesion.EmpresaMandanteId, sesion.CampamentoId, sesion.UsuarioId, cancellationToken);
        return EjecucionMid.Ok(new { listo = true });
    }
    
    /// <summary>
    /// Agrega cupos a una solicitud específica.
    /// </summary>
    /// <param name="filtro">El filtro con los parámetros de la solicitud.</param>
    /// <param name="sesion">Los datos de la sesión del usuario.</param>
    /// <param name="cancellationToken">El token de cancelación.</param>
    /// <returns>El resultado de la operación de agregar cupos.</returns>

    private async Task<EjecucionMid> CuposAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        await gestion.AgregarCuposAsync(
            LecturaPeticion.Entero(filtro, "id"), sesion.EmpresaMandanteId, sesion.CampamentoId,
            sesion.UsuarioId, LecturaPeticion.Entero(filtro, "cantidad"), cancellationToken);
        return EjecucionMid.Ok(new { listo = true });
    }
    
    /// <summary>
    /// Guarda la información de un pasajero en una solicitud específica.
    /// </summary>
    /// <param name="filtro">El filtro con los parámetros de la solicitud.</param>
    /// <param name="sesion">Los datos de la sesión del usuario.</param>
    /// <param name="cancellationToken">El token de cancelación.</param>
    /// <returns>El resultado de la operación de guardado del pasajero.</returns>

    private async Task<EjecucionMid> PasajeroRutAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var solicitudId = LecturaPeticion.Entero(filtro, "solicitudId");
        if (solicitudId <= 0)
            return EjecucionMid.Fallo(400, "Seleccione una solicitud.");
        var identificador = LecturaPeticion.Texto(filtro, "identificador") ?? LecturaPeticion.Texto(filtro, "rut");
        var tipoIdentificador = LecturaPeticion.Texto(filtro, "tipoIdentificador") ?? "rut";
        var nombres = LecturaPeticion.Texto(filtro, "nombres");
        var apellidos = LecturaPeticion.Texto(filtro, "apellidos");
        var genero = LecturaPeticion.Texto(filtro, "genero");
        if (string.IsNullOrWhiteSpace(identificador) || string.IsNullOrWhiteSpace(nombres) || string.IsNullOrWhiteSpace(apellidos))
            return EjecucionMid.Fallo(400, "Indique tipo e identificador, nombres y apellidos.");
        if (string.IsNullOrWhiteSpace(genero))
            return EjecucionMid.Fallo(400, "Seleccione el género.");
        genero = genero.Trim().ToUpperInvariant();
        if (genero is not ("M" or "F"))
            return EjecucionMid.Fallo(400, "Seleccione un género válido (M o F).");

        var fila = new FilaCargaPasajeroDto(1, identificador.Trim(), tipoIdentificador.Trim(), nombres.Trim(), apellidos.Trim(), genero);
        var resultados = await gestion.CargarPasajerosAsync(
            solicitudId, sesion.EmpresaMandanteId, sesion.CampamentoId, sesion.UsuarioId,
            [fila], cancellationToken);
        var primero = resultados.FirstOrDefault();
        if (primero is null || !primero.Procesada)
            return EjecucionMid.Fallo(400, primero?.Mensaje ?? "No se pudo agregar el pasajero.");
        var mensajeExito = primero.Mensaje;
        if (string.Equals(mensajeExito?.Trim(), "OK", StringComparison.OrdinalIgnoreCase))
            mensajeExito = "Pasajero creado correctamente.";
        return EjecucionMid.Ok(new { listo = true, mensaje = mensajeExito });
    }

    private async Task<EjecucionMid> PasajeroAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var llegada = LecturaPeticion.Fecha(LecturaPeticion.Texto(filtro, "fechaCheckIn"));
        if (llegada is null)
            return EjecucionMid.Fallo(400, "Ingrese la fecha de check-in del pasajero.");

        var genero = LecturaPeticion.Texto(filtro, "genero");
        if (!string.IsNullOrWhiteSpace(genero))
        {
            genero = genero.Trim().ToUpperInvariant();
            if (genero is not ("M" or "F"))
                return EjecucionMid.Fallo(400, "Seleccione un género válido (M o F).");
        }

        var id = await gestion.GuardarPasajeroAsync(new GuardarPasajeroSolicitudDto(
            LecturaPeticion.Entero(filtro, "solicitudId"),
            LecturaPeticion.Entero(filtro, "pasajeroId"),
            LecturaPeticion.Entero(filtro, "usuarioPasajeroId"),
            sesion.EmpresaMandanteId, sesion.CampamentoId, sesion.UsuarioId,
            llegada.Value, LecturaPeticion.Fecha(LecturaPeticion.Texto(filtro, "fechaCheckOut")),
            genero), cancellationToken);
        return EjecucionMid.Ok(new { id });
    }

    /// <summary>
    /// Elimina un pasajero de una solicitud específica.
    /// </summary>
    /// <param name="filtro">El filtro con los parámetros de la solicitud.</param>
    /// <param name="sesion">Los datos de la sesión del usuario.</param>
    /// <param name="cancellationToken">El token de cancelación.</param>
    /// <returns>El resultado de la operación de eliminación del pasajero.</returns>
    private async Task<EjecucionMid> EliminarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        await gestion.EliminarPasajeroAsync(
            LecturaPeticion.Entero(filtro, "id"), LecturaPeticion.Entero(filtro, "pasajeroId"),
            sesion.EmpresaMandanteId, sesion.CampamentoId, cancellationToken);
        return EjecucionMid.Ok(new { listo = true });
    }

    private async Task<EjecucionMid> EliminarLoteAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var solicitudId = LecturaPeticion.Entero(filtro, "id");
        var ids = LecturaPeticion.Enteros(filtro, "pasajeroIds");
        if (ids.Count == 0)
            return EjecucionMid.Fallo(400, "Indique al menos un pasajero en pasajeroIds.");

        var eliminados = await gestion.EliminarPasajerosEnLoteAsync(
            solicitudId, ids, sesion.EmpresaMandanteId, sesion.CampamentoId, cancellationToken);
        return EjecucionMid.Ok(new { eliminados });
    }

    /// <summary>
    /// Asigna una habitación a un pasajero en una solicitud específica.
    /// </summary>
    /// <param name="filtro">El filtro con los parámetros de la solicitud.</param>
    /// <param name="sesion">Los datos de la sesión del usuario.</param>
    /// <param name="cancellationToken">El token de cancelación.</param>
    /// <returns>El resultado de la operación de asignación de habitación.</returns>
    private async Task<EjecucionMid> AsignarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        await gestion.AsignarHabitacionAsync(
            LecturaPeticion.Entero(filtro, "solicitudId"), LecturaPeticion.Entero(filtro, "pasajeroId"),
            LecturaPeticion.Entero(filtro, "habitacionId"), sesion.EmpresaMandanteId, sesion.CampamentoId,
            sesion.UsuarioId, cancellationToken);
        return EjecucionMid.Ok(new { listo = true });
    }

    private async Task<EjecucionMid> AsignarLoteAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var solicitudId = LecturaPeticion.Entero(filtro, "solicitudId");
        var asignaciones = LeerAsignacionesLote(filtro);
        if (asignaciones.Count == 0)
            return EjecucionMid.Fallo(400, "Indique al menos una asignación en el arreglo asignaciones.");

        var realizados = await gestion.AsignarHabitacionesLoteAsync(
            solicitudId, asignaciones, sesion.EmpresaMandanteId, sesion.CampamentoId,
            sesion.UsuarioId, cancellationToken);
        return EjecucionMid.Ok(new { realizados });
    }

    private static List<AsignacionHabitacionItemDto> LeerAsignacionesLote(FiltroPeticion filtro)
    {
        var lista = LecturaPeticion.Lista(filtro, "asignaciones");
        if (lista is null)
            return [];

        var items = new List<AsignacionHabitacionItemDto>();
        foreach (var elemento in lista.Value.EnumerateArray())
        {
            var pasajeroId = EnteroEn(elemento, "pasajeroId");
            var habitacionId = EnteroEn(elemento, "habitacionId");
            if (pasajeroId > 0 && habitacionId > 0)
                items.Add(new AsignacionHabitacionItemDto(pasajeroId, habitacionId));
        }

        return items;
    }

    private static int EnteroEn(JsonElement item, string nombre) =>
        item.TryGetProperty(nombre, out var valor) && valor.TryGetInt32(out var numero) ? numero : 0;

    /// <summary>
    /// Desasigna una habitación de un pasajero en una solicitud específica.
    /// </summary>
    /// <param name="filtro">El filtro con los parámetros de la solicitud.</param>
    /// <param name="sesion">Los datos de la sesión del usuario.</param>
    /// <param name="cancellationToken">El token de cancelación.</param>
    /// <returns>El resultado de la operación de desasignación de habitación.</returns>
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
        if (id <= 0)
            return EjecucionMid.Fallo(400, "Seleccione una solicitud válida.");

        var pasajeros = await gestion.ListarPasajerosAsync(id, sesion.EmpresaMandanteId, sesion.CampamentoId, cancellationToken);
        if (pasajeros.Count == 0)
            return EjecucionMid.Fallo(400, "La solicitud no tiene pasajeros.");
        if (pasajeros.Any(p => p.HabitacionId is null or <= 0))
            return EjecucionMid.Fallo(400, "Asigne una habitación a todos los pasajeros antes de generar reservas.");

        var primera = await gestion.GenerarReservasAsync(id, sesion.EmpresaMandanteId, sesion.CampamentoId, sesion.UsuarioId, cancellationToken);
        var advertencia = await NotificarAsync(id, sesion, cancellationToken);
        return EjecucionMid.Ok(new { primeraReservaId = primera, advertenciaCorreo = advertencia });
    }

    /// <summary>
    /// Genera reservas para una solicitud específica.
    /// </summary>
    /// <param name="filtro">El filtro con los parámetros de la solicitud.</param>
    /// <param name="sesion">Los datos de la sesión del usuario.</param>
    /// <param name="cancellationToken">El token de cancelación.</param>
    /// <returns>El resultado de la operación de generación de reservas.</returns>
    private async Task<EjecucionMid> NotificarOpcionAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        if (id <= 0)
            return EjecucionMid.Fallo(400, "Seleccione una solicitud válida.");

        var error = await NotificarAsync(id, sesion, cancellationToken);
        return error is null ? EjecucionMid.Ok(new { listo = true }) : EjecucionMid.Fallo(400, error);
    }

    /// <summary>
    /// Notifica a los pasajeros sobre las reservas generadas para una solicitud específica.
    /// </summary>
    /// <param name="filtro">El filtro con los parámetros de la solicitud.</param>
    /// <param name="sesion">Los datos de la sesión del usuario.</param>
    /// <param name="cancellationToken">El token de cancelación.</param>
    /// <returns>El resultado de la operación de notificación.</returns>
    private async Task<string?> NotificarAsync(int id, DatosSesion sesion, CancellationToken cancellationToken)
    {
        try
        {
            var solicitud = await gestion.ObtenerAsync(id, sesion.EmpresaMandanteId, sesion.CampamentoId, cancellationToken);
            if (solicitud is null || solicitud.Estado != "R")
                return "La solicitud no existe en la sesión o no tiene reservas generadas.";

            var pasajeros = await gestion.ListarPasajerosAsync(id, sesion.EmpresaMandanteId, sesion.CampamentoId, cancellationToken);
            await notificador.EnviarReservasGeneradasAsync(solicitud, pasajeros, cancellationToken);
            return null;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return "Las reservas están generadas, pero no se pudo enviar el correo. Revise la configuración y vuelva a intentarlo.";
        }
    }

    /// <summary>
    /// Crea una acción de API para la interfaz de usuario.
    /// </summary>
    /// <param name="opcion">La opción de la acción.</param>
    /// <param name="etiqueta">La etiqueta de la acción.</param>
    /// <param name="procedimiento">El procedimiento asociado a la acción.</param>
    /// <param name="descripcion">La descripción de la acción.</param>
    /// <returns>La acción de API creada.</returns>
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
