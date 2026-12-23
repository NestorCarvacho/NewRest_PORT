using System.Globalization;
using System.Text.Json;
using SGH.Application.Sesion;
using SGH.Domain.MaestrosOperativos;

namespace SGH.Application.Mid;

public sealed class MidTurnos(IAdministracionTurnos turnos)
{
    public const string Ruta = "Mid/MidTurnos.cs";
    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        Accion("listar", "Listar", "he_sp_turno_admin_listar"),
        Accion("obtener", "Obtener", "he_sp_turno_admin_obtener"),
        Accion("crear", "Crear", "he_sp_turno_admin_guardar"),
        Accion("editar", "Editar", "he_sp_turno_admin_guardar"),
        Accion("eliminar", "Eliminar", "he_sp_turno_admin_eliminar")
    ];

    public async Task<EjecucionMid> EjecutarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var bloqueo = AlcanceMid.BloquearSiSinAlcance(sesion);
        if (bloqueo is not null) return bloqueo;

        return filtro.Opcion switch
        {
            "listar" => await ListarAsync(filtro, sesion, cancellationToken),
            "obtener" => await ObtenerAsync(filtro, sesion, cancellationToken),
            "crear" => await GuardarAsync(filtro, sesion, 0, cancellationToken),
            "editar" => await GuardarAsync(filtro, sesion, LecturaPeticion.Entero(filtro, "id"), cancellationToken),
            "eliminar" => await EliminarAsync(filtro, sesion, cancellationToken),
            _ => NoImplementada(filtro.Opcion)
        };
    }

    private async Task<EjecucionMid> ListarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var nombre = LecturaPeticion.Texto(filtro, "nombre")?.Trim();
        if (nombre?.Length > 20)
            return EjecucionMid.Fallo(400, "El filtro nombre admite hasta 20 caracteres.");
        var filas = await turnos.ListarAsync(
            sesion.EmpresaMandanteId,
            nombre,
            LecturaPeticion.Bandera(filtro, "incluirInactivas"),
            cancellationToken);
        return EjecucionMid.Ok(filas);
    }

    private async Task<EjecucionMid> ObtenerAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        if (id <= 0) return EjecucionMid.Fallo(400, "Seleccione un turno válido.");
        var turno = await turnos.ObtenerAsync(id, sesion.EmpresaMandanteId, cancellationToken);
        return turno is null ? EjecucionMid.Fallo(404, "El turno no existe.") : EjecucionMid.Ok(turno);
    }

    private async Task<EjecucionMid> GuardarAsync(
        FiltroPeticion filtro,
        DatosSesion sesion,
        int id,
        CancellationToken cancellationToken)
    {
        var editar = id > 0;
        if (filtro.Opcion == "editar" && !editar)
            return EjecucionMid.Fallo(400, "Seleccione un turno válido.");
        if (editar && await turnos.ObtenerAsync(id, sesion.EmpresaMandanteId, cancellationToken) is null)
            return EjecucionMid.Fallo(404, "El turno no existe.");

        var nombre = LecturaPeticion.Texto(filtro, "nombre")?.Trim();
        var tipo = LecturaPeticion.Texto(filtro, "tipoTurno")?.Trim();
        var sabanas = LecturaPeticion.EnteroOpcional(filtro, "sabanasProgramados");
        var diasTrabajados = LecturaPeticion.Entero(filtro, "diasTrabajados");
        var diasLibres = LecturaPeticion.Entero(filtro, "diasLibres");
        var tipoTabla = LecturaPeticion.Entero(filtro, "tipoTurnoTabla");
        if (string.IsNullOrWhiteSpace(nombre) || nombre.Length > 20)
            return EjecucionMid.Fallo(400, "Ingrese nombre de hasta 20 caracteres.");
        if (diasTrabajados <= 0 || diasLibres < 0 || sabanas is null || sabanas < 0)
            return EjecucionMid.Fallo(400, "Ingrese días trabajados, días libres y sábanas programadas válidos.");
        if (tipoTabla <= 0 || string.IsNullOrWhiteSpace(tipo))
            return EjecucionMid.Fallo(400, "Seleccione tipo de turno.");

        var guardado = await turnos.GuardarAsync(new TurnoGuardar(
            id,
            sesion.EmpresaMandanteId,
            sesion.UsuarioId,
            nombre,
            diasTrabajados,
            diasLibres,
            sabanas,
            tipoTabla,
            tipo,
            !LecturaPeticion.Bandera(filtro, "inactivo")), cancellationToken);
        return EjecucionMid.Ok(new { resultado = true, mensaje = editar ? "Turno actualizado." : "Turno creado.", id = guardado });
    }

    private async Task<EjecucionMid> EliminarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        if (id <= 0) return EjecucionMid.Fallo(400, "Seleccione un turno válido.");
        if (await turnos.ObtenerAsync(id, sesion.EmpresaMandanteId, cancellationToken) is null)
            return EjecucionMid.Fallo(404, "El turno no existe.");
        await turnos.EliminarAsync(id, sesion.EmpresaMandanteId, cancellationToken);
        return EjecucionMid.Ok(new { resultado = true, mensaje = "Turno eliminado." });
    }

    internal static EjecucionMid NoImplementada(string? opcion) =>
        EjecucionMid.Fallo(400, $"La opción '{opcion}' no está implementada en el Mid.");

    internal static AccionApi Accion(string opcion, string etiqueta, string procedimiento, string? ruta = null) => new()
    {
        Id = opcion,
        Opcion = opcion,
        Etiqueta = etiqueta,
        Mid = ruta ?? Ruta,
        Procedimiento = procedimiento,
        Descripcion = $"{etiqueta} del maestro operativo."
    };
}

public sealed class MidPrecios(IAdministracionPrecios precios)
{
    public const string Ruta = "Mid/MidPrecios.cs";
    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        MidTurnos.Accion("listar", "Listar", "PRC_ObtienePrecios", Ruta),
        MidTurnos.Accion("obtener", "Obtener", "he_sp_precio_admin_obtener", Ruta),
        MidTurnos.Accion("editar", "Editar", "he_sp_precio_admin_actualizar", Ruta)
    ];

    public async Task<EjecucionMid> EjecutarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var bloqueo = AlcanceMid.BloquearSiSinAlcance(sesion);
        if (bloqueo is not null) return bloqueo;
        return filtro.Opcion switch
        {
            "listar" => EjecucionMid.Ok(await precios.ListarAsync(sesion.EmpresaMandanteId, cancellationToken)),
            "obtener" => await ObtenerAsync(filtro, sesion, cancellationToken),
            "editar" => await EditarAsync(filtro, sesion, cancellationToken),
            _ => MidTurnos.NoImplementada(filtro.Opcion)
        };
    }

    private async Task<EjecucionMid> ObtenerAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        if (id <= 0) return EjecucionMid.Fallo(400, "Seleccione un precio válido.");
        var precio = await precios.ObtenerAsync(id, sesion.EmpresaMandanteId, cancellationToken);
        return precio is null ? EjecucionMid.Fallo(404, "El precio no existe.") : EjecucionMid.Ok(precio);
    }

    private async Task<EjecucionMid> EditarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        if (id <= 0) return EjecucionMid.Fallo(400, "Seleccione un precio válido.");
        if (await precios.ObtenerAsync(id, sesion.EmpresaMandanteId, cancellationToken) is null)
            return EjecucionMid.Fallo(404, "El precio no existe.");

        static bool TryMonto(FiltroPeticion peticion, string nombre, out decimal valor)
        {
            var texto = LecturaPeticion.Texto(peticion, nombre);
            return decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out valor);
        }

        if (!TryMonto(filtro, "precioAlojamiento", out var precioAlojamiento)
            || !TryMonto(filtro, "precioLavadoSabana", out var precioLavadoSabana)
            || !TryMonto(filtro, "precioJabon", out var precioJabon)
            || !TryMonto(filtro, "precioShampoo", out var precioShampoo)
            || !TryMonto(filtro, "precioLavadoToalla", out var precioLavadoToalla))
            return EjecucionMid.Fallo(400, "Ingrese montos válidos para cada concepto.");

        await precios.ActualizarAsync(new Precio(
            id,
            precioAlojamiento,
            LecturaPeticion.Bandera(filtro, "alojamientoActivo"),
            precioLavadoSabana,
            LecturaPeticion.Bandera(filtro, "lavadoSabanasActivo"),
            precioJabon,
            LecturaPeticion.Bandera(filtro, "jabonActivo"),
            precioShampoo,
            LecturaPeticion.Bandera(filtro, "shampooActivo"),
            precioLavadoToalla,
            LecturaPeticion.Bandera(filtro, "lavadoToallaActivo")),
            sesion.EmpresaMandanteId,
            cancellationToken);
        return EjecucionMid.Ok(new { resultado = true, mensaje = "Precios actualizados.", id });
    }
}

public sealed class MidPlantillasUbicacion(IAdministracionPlantillasUbicacion plantillas)
{
    public const string Ruta = "Mid/MidPlantillasUbicacion.cs";
    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        MidTurnos.Accion("listar", "Listar", "he_sp_plantilla_ubicacion_admin_listar", Ruta),
        MidTurnos.Accion("obtener", "Obtener", "he_sp_plantilla_ubicacion_admin_obtener", Ruta),
        MidTurnos.Accion("crear", "Crear", "PLTUBI_GuardaPlantillaUbicacion", Ruta),
        MidTurnos.Accion("editar", "Editar", "PLTUBI_GuardaPlantillaUbicacion", Ruta),
        MidTurnos.Accion("eliminar", "Eliminar", "he_sp_plantilla_ubicacion_admin_eliminar", Ruta),
        MidTurnos.Accion("descargar", "Descargar", "he_sp_plantilla_ubicacion_admin_descargar", Ruta)
    ];

    public async Task<EjecucionMid> EjecutarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var bloqueo = AlcanceMid.BloquearSiSinAlcance(sesion);
        if (bloqueo is not null) return bloqueo;
        return filtro.Opcion switch
        {
            "listar" => await ListarAsync(filtro, sesion, cancellationToken),
            "obtener" => await ObtenerAsync(filtro, sesion, cancellationToken),
            "crear" => await GuardarAsync(filtro, sesion, 0, cancellationToken),
            "editar" => await GuardarAsync(filtro, sesion, LecturaPeticion.Entero(filtro, "id"), cancellationToken),
            "eliminar" => await EliminarAsync(filtro, sesion, cancellationToken),
            "descargar" => await DescargarAsync(filtro, sesion, cancellationToken),
            _ => MidTurnos.NoImplementada(filtro.Opcion)
        };
    }

    private async Task<EjecucionMid> ListarAsync(
        FiltroPeticion filtro,
        DatosSesion sesion,
        CancellationToken cancellationToken)
    {
        var listado = await plantillas.ListarAsync(
            sesion.CampamentoId,
            LecturaPeticion.Bandera(filtro, "incluirInactivas"),
            cancellationToken);
        return EjecucionMid.Ok(new
        {
            filas = listado.Filas,
            adjuntosDisponibles = listado.AdjuntosDisponibles
        });
    }

    private async Task<EjecucionMid> ObtenerAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        if (id <= 0) return EjecucionMid.Fallo(400, "Seleccione una plantilla válida.");
        var plantilla = await plantillas.ObtenerAsync(id, sesion.CampamentoId, cancellationToken);
        return plantilla is null ? EjecucionMid.Fallo(404, "La plantilla no existe.") : EjecucionMid.Ok(plantilla);
    }

    private async Task<EjecucionMid> GuardarAsync(
        FiltroPeticion filtro,
        DatosSesion sesion,
        int id,
        CancellationToken cancellationToken)
    {
        var editar = filtro.Opcion == "editar";
        if (editar && id <= 0) return EjecucionMid.Fallo(400, "Seleccione una plantilla válida.");
        if (editar && await plantillas.ObtenerAsync(id, sesion.CampamentoId, cancellationToken) is null)
            return EjecucionMid.Fallo(404, "La plantilla no existe.");
        var nombre = LecturaPeticion.Texto(filtro, "nombre")?.Trim();
        if (string.IsNullOrWhiteSpace(nombre) || nombre.Length > 50)
            return EjecucionMid.Fallo(400, "La plantilla requiere un nombre de hasta 50 caracteres.");

        if (!await plantillas.AdjuntosDisponiblesAsync(cancellationToken)
            && (TieneContenido(filtro, "archivo", "imagen")
                || LecturaPeticion.Bandera(filtro, "eliminarArchivo")
                || LecturaPeticion.Bandera(filtro, "eliminarImagen")))
            return EjecucionMid.Fallo(503, "Adjuntos e imágenes están deshabilitados hasta configurar HOTELDB_FILES.");

        if (!TryLeerDias(filtro, out var dias, out var error))
            return EjecucionMid.Fallo(400, error!);
        if (!TryLeerArchivo(filtro, "archivo", out var archivo, out error)
            || !TryLeerArchivo(filtro, "imagen", out var imagen, out error))
            return EjecucionMid.Fallo(400, error!);
        if (!EnterosOpcionalesValidos(filtro,
                "personasCantidadMin", "personasCantidadMax", "minutosMin", "minutosMax",
                "reservaDiasAnticipacion", "reservaDiasCancelacion", "reservaTotalEnMes"))
            return EjecucionMid.Fallo(400, "Los límites numéricos de la plantilla deben ser enteros válidos.");
        if (!TryFechaOpcional(filtro, "fechaReservaDesde", out var fechaDesde)
            || !TryFechaOpcional(filtro, "fechaReservaHasta", out var fechaHasta))
            return EjecucionMid.Fallo(400, "Las fechas de reserva no tienen un formato válido.");

        var idGuardado = await plantillas.GuardarAsync(new PlantillaUbicacionGuardar(
            id,
            sesion.CampamentoId,
            sesion.UsuarioId,
            nombre,
            !LecturaPeticion.Bandera(filtro, "inactivo"),
            LecturaPeticion.EnteroOpcional(filtro, "personasCantidadMin"),
            LecturaPeticion.EnteroOpcional(filtro, "personasCantidadMax"),
            LecturaPeticion.EnteroOpcional(filtro, "minutosMin"),
            LecturaPeticion.EnteroOpcional(filtro, "minutosMax"),
            ValorBoolOpcional(filtro, "tieneServiciosAlimentacion"),
            fechaDesde,
            fechaHasta,
            LecturaPeticion.EnteroOpcional(filtro, "reservaDiasAnticipacion"),
            LecturaPeticion.EnteroOpcional(filtro, "reservaDiasCancelacion"),
            LecturaPeticion.EnteroOpcional(filtro, "reservaTotalEnMes"),
            dias,
            archivo,
            LecturaPeticion.Bandera(filtro, "eliminarArchivo"),
            imagen,
            LecturaPeticion.Bandera(filtro, "eliminarImagen")), cancellationToken);
        return EjecucionMid.Ok(new { resultado = true, mensaje = editar ? "Plantilla actualizada." : "Plantilla creada.", id = idGuardado });
    }

    private async Task<EjecucionMid> EliminarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        if (id <= 0) return EjecucionMid.Fallo(400, "Seleccione una plantilla válida.");
        if (!await plantillas.AdjuntosDisponiblesAsync(cancellationToken))
            return EjecucionMid.Fallo(503, "No se puede eliminar la plantilla mientras HOTELDB_FILES no esté disponible; se debe preservar la integridad de sus adjuntos.");
        if (await plantillas.ObtenerAsync(id, sesion.CampamentoId, cancellationToken) is null)
            return EjecucionMid.Fallo(404, "La plantilla no existe.");
        await plantillas.EliminarAsync(id, sesion.CampamentoId, cancellationToken);
        return EjecucionMid.Ok(new { resultado = true, mensaje = "Plantilla eliminada." });
    }

    private async Task<EjecucionMid> DescargarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        var archivoId = LecturaPeticion.Entero(filtro, "archivoId");
        if (id <= 0 || archivoId <= 0) return EjecucionMid.Fallo(400, "Seleccione un archivo válido.");
        if (!await plantillas.AdjuntosDisponiblesAsync(cancellationToken))
            return EjecucionMid.Fallo(503, "La descarga está deshabilitada hasta configurar HOTELDB_FILES.");
        var archivo = await plantillas.DescargarAsync(id, sesion.CampamentoId, archivoId, cancellationToken);
        if (archivo is null) return EjecucionMid.Fallo(404, "El archivo solicitado no existe.");
        return EjecucionMid.Ok(new
        {
            archivo.Nombre,
            archivo.ContentType,
            contenidoBase64 = Convert.ToBase64String(archivo.Contenido)
        });
    }

    private static bool TryLeerDias(FiltroPeticion filtro, out IReadOnlyList<DiaSemanaPlantilla> dias, out string? error)
    {
        error = null;
        var campo = LecturaPeticion.Lista(filtro, "diasSemana");
        if (campo is null)
        {
            dias = [];
            return true;
        }
        try
        {
            dias = campo.Value.Deserialize<List<DiaSemanaPlantilla>>(new JsonSerializerOptions(JsonSerializerDefaults.Web)) ?? [];
            if (dias.Any(dia => dia.DiaNumber is < 1 or > 7))
            {
                error = "El día de semana debe estar entre 1 y 7.";
                return false;
            }
            return true;
        }
        catch (JsonException)
        {
            dias = [];
            error = "El horario semanal no tiene un formato válido.";
            return false;
        }
    }

    private static bool TryLeerArchivo(FiltroPeticion filtro, string nombre, out ArchivoPlantilla? archivo, out string? error)
    {
        archivo = null;
        error = null;
        var valor = LecturaPeticion.Campo(filtro, nombre);
        if (valor is null || valor.Value.ValueKind == JsonValueKind.Null) return true;
        try
        {
            archivo = valor.Value.Deserialize<ArchivoPlantilla>(new JsonSerializerOptions(JsonSerializerDefaults.Web));
            if (archivo is not null && archivo.Contenido is null && valor.Value.TryGetProperty("contenidoBase64", out var contenido))
                archivo = archivo with { Contenido = Convert.FromBase64String(contenido.GetString() ?? string.Empty) };
            if (archivo?.Contenido is null) return true;
            if (string.IsNullOrWhiteSpace(archivo.Nombre) || string.IsNullOrWhiteSpace(archivo.ContentType))
            {
                error = $"El {nombre} requiere nombre y tipo de contenido.";
                return false;
            }
            return true;
        }
        catch (Exception ex) when (ex is JsonException or FormatException)
        {
            error = $"El contenido del {nombre} no tiene un formato válido.";
            return false;
        }
    }

    private static bool TieneContenido(FiltroPeticion filtro, params string[] nombres) =>
        nombres.Any(nombre =>
        {
            var valor = LecturaPeticion.Campo(filtro, nombre);
            return valor is not null && valor.Value.ValueKind != JsonValueKind.Null;
        });

    private static bool? ValorBoolOpcional(FiltroPeticion filtro, string nombre)
    {
        var valor = LecturaPeticion.Campo(filtro, nombre);
        return valor?.ValueKind switch
        {
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            _ => null
        };
    }

    private static bool EnterosOpcionalesValidos(FiltroPeticion filtro, params string[] nombres) =>
        nombres.All(nombre =>
        {
            var campo = LecturaPeticion.Campo(filtro, nombre);
            return campo is null || campo.Value.ValueKind == JsonValueKind.Null
                || LecturaPeticion.EnteroOpcional(filtro, nombre) is not null;
        });

    private static bool TryFechaOpcional(FiltroPeticion filtro, string nombre, out DateTime? fecha)
    {
        var texto = LecturaPeticion.Texto(filtro, nombre);
        if (string.IsNullOrWhiteSpace(texto))
        {
            fecha = null;
            return true;
        }

        if (DateTime.TryParse(texto, CultureInfo.InvariantCulture, DateTimeStyles.None, out var fechaLeida))
        {
            fecha = fechaLeida;
            return true;
        }

        fecha = null;
        return false;
    }
}

public sealed class MidActivos(IAdministracionActivos activos)
{
    public const string Ruta = "Mid/MidActivos.cs";
    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        MidTurnos.Accion("listar", "Listar", "ACT_ActivosByCampamento", Ruta),
        MidTurnos.Accion("obtener", "Obtener", "he_sp_activo_admin_obtener", Ruta),
        MidTurnos.Accion("crear", "Crear", "ACT_ActivoAgrega", Ruta),
        MidTurnos.Accion("editar", "Editar", "ACT_ActivoModifica", Ruta),
        MidTurnos.Accion("eliminar", "Eliminar", "he_sp_activo_admin_eliminar", Ruta)
    ];

    public async Task<EjecucionMid> EjecutarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var bloqueo = AlcanceMid.BloquearSiSinAlcance(sesion);
        if (bloqueo is not null) return bloqueo;
        return filtro.Opcion switch
        {
            "listar" => EjecucionMid.Ok(await activos.ListarAsync(
                sesion.UsuarioId,
                sesion.CampamentoId,
                new FiltroActivos(
                    LecturaPeticion.Texto(filtro, "nombre"),
                    LecturaPeticion.EnteroOpcional(filtro, "pabellonId"),
                    LecturaPeticion.EnteroOpcional(filtro, "moduloId"),
                    LecturaPeticion.EnteroOpcional(filtro, "habitacionId")),
                cancellationToken)),
            "obtener" => await ObtenerAsync(filtro, sesion, cancellationToken),
            "crear" => await GuardarAsync(filtro, sesion, 0, cancellationToken),
            "editar" => await GuardarAsync(filtro, sesion, LecturaPeticion.Entero(filtro, "id"), cancellationToken),
            "eliminar" => await EliminarAsync(filtro, sesion, cancellationToken),
            _ => MidTurnos.NoImplementada(filtro.Opcion)
        };
    }

    private async Task<EjecucionMid> ObtenerAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        if (id <= 0) return EjecucionMid.Fallo(400, "Seleccione un activo válido.");
        var activo = await activos.ObtenerAsync(id, sesion.CampamentoId, cancellationToken);
        return activo is null ? EjecucionMid.Fallo(404, "El activo no existe.") : EjecucionMid.Ok(activo);
    }

    private async Task<EjecucionMid> GuardarAsync(FiltroPeticion filtro, DatosSesion sesion, int id, CancellationToken cancellationToken)
    {
        var editar = filtro.Opcion == "editar";
        if (editar && id <= 0) return EjecucionMid.Fallo(400, "Seleccione un activo válido.");
        if (editar && await activos.ObtenerAsync(id, sesion.CampamentoId, cancellationToken) is null)
            return EjecucionMid.Fallo(404, "El activo no existe.");
        var codigo = LecturaPeticion.Texto(filtro, "codigo")?.Trim();
        var nombre = LecturaPeticion.Texto(filtro, "nombre")?.Trim();
        var habitacionId = LecturaPeticion.Entero(filtro, "habitacionId");
        if (string.IsNullOrWhiteSpace(codigo) || codigo.Length > 50
            || string.IsNullOrWhiteSpace(nombre) || nombre.Length > 50
            || habitacionId <= 0)
            return EjecucionMid.Fallo(400, "Código, nombre y habitación son obligatorios; revise sus longitudes.");
        if (LecturaPeticion.Texto(filtro, "descripcion")?.Length > 255
            || LecturaPeticion.Texto(filtro, "clasificacion")?.Length > 100
            || LecturaPeticion.Texto(filtro, "modelo")?.Length > 30
            || LecturaPeticion.Texto(filtro, "serie")?.Length > 30
            || LecturaPeticion.Texto(filtro, "observacion")?.Length > 500)
            return EjecucionMid.Fallo(400, "Uno o más campos del activo exceden su longitud máxima.");
        if (!TryDecimalOpcional(filtro, "m2", out var m2))
            return EjecucionMid.Fallo(400, "La superficie debe ser un número válido.");

        var idGuardado = await activos.GuardarAsync(new ActivoGuardar(
            id,
            sesion.CampamentoId,
            sesion.UsuarioId,
            codigo,
            nombre,
            LecturaPeticion.Texto(filtro, "descripcion"),
            LecturaPeticion.Texto(filtro, "clasificacion"),
            m2,
            habitacionId,
            LecturaPeticion.Texto(filtro, "modelo"),
            LecturaPeticion.Texto(filtro, "serie"),
            LecturaPeticion.Texto(filtro, "observacion")), cancellationToken);
        return EjecucionMid.Ok(new
        {
            resultado = true,
            mensaje = editar ? "Activo actualizado." : "Activo creado.",
            id = idGuardado,
            limitacionDescripcion = editar ? "El procedimiento legado ACT_ActivoModifica no persiste el campo descripción." : null
        });
    }

    private async Task<EjecucionMid> EliminarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var id = LecturaPeticion.Entero(filtro, "id");
        if (id <= 0) return EjecucionMid.Fallo(400, "Seleccione un activo válido.");
        if (await activos.ObtenerAsync(id, sesion.CampamentoId, cancellationToken) is null)
            return EjecucionMid.Fallo(404, "El activo no existe.");
        await activos.EliminarAsync(id, sesion.CampamentoId, cancellationToken);
        return EjecucionMid.Ok(new { resultado = true, mensaje = "Activo eliminado." });
    }

    private static bool TryDecimalOpcional(FiltroPeticion filtro, string nombre, out decimal? valor)
    {
        var campo = LecturaPeticion.Campo(filtro, nombre);
        if (campo is null || campo.Value.ValueKind == JsonValueKind.Null
            || campo.Value.ValueKind == JsonValueKind.String && string.IsNullOrWhiteSpace(campo.Value.GetString()))
        {
            valor = null;
            return true;
        }

        var texto = campo.Value.ValueKind == JsonValueKind.Number ? campo.Value.GetRawText() : campo.Value.ToString();
        if (decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out var numero))
        {
            valor = numero;
            return true;
        }

        valor = null;
        return false;
    }
}
