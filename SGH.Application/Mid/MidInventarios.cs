using System.Text.Json;
using SGH.Application.Censo.DTOs;
using SGH.Application.Censo.Interfaces;
using SGH.Application.Sesion;
using SGH.Domain.Inventario;
using SGH.Domain.Inventario.Interfaces;
using SGH.Application.Transversal;
using System.Globalization;
using SGH.Domain.EstructuraFisica.Interfaces;

namespace SGH.Application.Mid;

public sealed class MidInventarios(
    IInventarioRepository repositorio,
    IExportadorHojaCalculo exportador,
    IObtenerCatalogoCenso catalogoCenso,
    IConsultaStandardsHabitacionMantenimiento consultaStandards)
{
    public const string Ruta = "Mid/MidInventarios.cs";
    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        Accion("listar", "Listar inventarios", "he_sp_inventario_listar"),
        Accion("obtener", "Detalle", "he_sp_inventario_obtener"),
        Accion("miscinventarios", "Mis inventarios", "he_sp_inventario_mis_listar"),
        Accion("guardar", "Guardar inventario", "he_sp_inventario_guardar"),
        Accion("actualizar", "Actualizar inventario", "he_sp_inventario_guardar"),
        Accion("eliminar", "Eliminar inventario", "he_sp_inventario_eliminar"),
        Accion("catalogoitems", "Catálogo de ítems", "he_sp_item_inventario_listar"),
        Accion("guardaritem", "Guardar ítem", "he_sp_item_inventario_guardar"),
        Accion("eliminaritem", "Eliminar ítem", "he_sp_item_inventario_eliminar"),
        Accion("habitacionqr", "Datos QR habitación", "he_sp_inventario_habitacion_qr"),
        Accion("informe", "Informe inventario", "INF_Inventario"),
        Accion("catalogo", "Catálogo de habitaciones y estándares", "he_sp_censo_listar_catalogo")
    ];

    public async Task<EjecucionMid> EjecutarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken ct)
    {
        var bloqueo = AlcanceMid.BloquearSiSinAlcance(sesion);
        if (bloqueo is not null) return bloqueo;

        switch (filtro.Opcion)
        {
            case "listar":
                return EjecucionMid.Ok(await repositorio.ListarAsync(new FiltroInventario(
                    sesion.CampamentoId, LecturaPeticion.EnteroOpcional(filtro, "moduloId"),
                    LecturaPeticion.EnteroOpcional(filtro, "pisoId"), LecturaPeticion.EnteroOpcional(filtro, "habitacionId"),
                    LecturaPeticion.FechaOpcional(filtro, "fecha")), ct));
            case "miscinventarios":
                return EjecucionMid.Ok(await repositorio.ListarMiosAsync(sesion.CampamentoId, sesion.UsuarioId, ct));
            case "obtener":
            {
                var id = LecturaPeticion.Entero(filtro, "id");
                if (id <= 0) return EjecucionMid.Fallo(400, "Seleccione un inventario válido.");
                var detalle = await repositorio.ObtenerAsync(id, sesion.CampamentoId, ct);
                return detalle is null ? EjecucionMid.Fallo(404, "No se encontró el inventario.") : EjecucionMid.Ok(detalle);
            }
            case "eliminar":
            {
                var id = LecturaPeticion.Entero(filtro, "id");
                if (id <= 0) return EjecucionMid.Fallo(400, "Seleccione un inventario válido.");
                var resultado = await repositorio.EliminarAsync(id, sesion.CampamentoId, ct);
                return resultado.Exito ? EjecucionMid.Ok(new { resultado = true, resultado.Mensaje }) : EjecucionMid.Fallo(400, resultado.Mensaje);
            }
            case "catalogoitems":
            {
                var standardId = LecturaPeticion.Entero(filtro, "standardHabitacionId");
                if (standardId <= 0) return EjecucionMid.Fallo(400, "Seleccione un estándar de habitación.");
                return EjecucionMid.Ok(await repositorio.ListarItemsAsync(
                    sesion.EmpresaMandanteId, standardId, LecturaPeticion.Bandera(filtro, "incluirInactivos"), ct));
            }
            case "catalogo":
            {
                var resultadoCatalogo = await catalogoCenso.EjecutarAsync(
                    sesion.EmpresaMandanteId, sesion.CampamentoId, ct);
                if (resultadoCatalogo is ResultadoCatalogoCenso.Rechazado rechazado)
                    return EjecucionMid.Fallo(400, rechazado.Mensaje);

                var catalogo = ((ResultadoCatalogoCenso.Listo)resultadoCatalogo).Catalogo;
                var mineraId = await consultaStandards.ResolverMineraIdAsync(sesion.EmpresaMandanteId, ct);
                if (mineraId <= 0)
                    return EjecucionMid.Fallo(400, "No se pudo resolver la empresa mandante de la sesión.");

                var standards = await consultaStandards.ListarAsync(
                    mineraId, sesion.EmpresaMandanteId, sesion.CampamentoId, null, true, ct);
                return EjecucionMid.Ok(new
                {
                    pabellones = catalogo.Modulos,
                    modulos = catalogo.Pisos,
                    tiposInstalacion = catalogo.TiposInstalacion,
                    habitaciones = catalogo.HabitacionesQr,
                    standards = standards.Select(x => new { x.Id, x.Nombre })
                });
            }
            case "guardaritem":
            {
                var standardId = LecturaPeticion.Entero(filtro, "standardHabitacionId");
                var nombre = LecturaPeticion.Texto(filtro, "nombre");
                var validacion = ReglasInventario.ValidarItem(nombre);
                if (standardId <= 0) return EjecucionMid.Fallo(400, "Seleccione un estándar de habitación.");
                if (validacion is not null) return EjecucionMid.Fallo(400, validacion);
                var resultado = await repositorio.GuardarItemAsync(LecturaPeticion.Entero(filtro, "id"),
                    nombre!.Trim(), sesion.EmpresaMandanteId, standardId,
                    sesion.UsuarioId,
                    !LecturaPeticion.Campo(filtro, "isActive").HasValue || LecturaPeticion.Bandera(filtro, "isActive"), ct);
                return resultado.Exito ? EjecucionMid.Ok(new { resultado = true, resultado.Mensaje }) : EjecucionMid.Fallo(400, resultado.Mensaje);
            }
            case "eliminaritem":
            {
                var standardId = LecturaPeticion.Entero(filtro, "standardHabitacionId");
                var id = LecturaPeticion.Entero(filtro, "id");
                if (standardId <= 0 || id <= 0) return EjecucionMid.Fallo(400, "Seleccione un ítem válido.");
                var resultado = await repositorio.EliminarItemAsync(id, sesion.EmpresaMandanteId, standardId, ct);
                return resultado.Exito ? EjecucionMid.Ok(new { resultado = true, resultado.Mensaje }) : EjecucionMid.Fallo(400, resultado.Mensaje);
            }
            case "habitacionqr":
            {
                var habitacionId = LecturaPeticion.Entero(filtro, "habitacionId");
                if (habitacionId <= 0)
                    return EjecucionMid.Fallo(400, "Indique una habitación válida.");
                var habitacion = await repositorio.ObtenerHabitacionQrAsync(habitacionId, sesion.CampamentoId, sesion.EmpresaMandanteId, ct);
                if (habitacion is not null)
                    return CrearDetalleHabitacionQr(habitacion);
                var enCampamento = await repositorio.HabitacionActivaEnCampamentoAsync(habitacionId, sesion.CampamentoId, ct);
                return enCampamento
                    ? EjecucionMid.Fallo(400, "La habitación no admite inventario QR: debe ser tipo Alojamiento, estar activa y tener estándar de habitación.")
                    : EjecucionMid.Fallo(404, "La habitación no pertenece al campamento de la sesión.");
            }
            case "informe":
            {
                var standardId = LecturaPeticion.Entero(filtro, "standardHabitacionId");
                var fecha = LecturaPeticion.FechaOpcional(filtro, "fecha");
                if (standardId <= 0) return EjecucionMid.Fallo(400, "Seleccione un estándar de habitación.");
                if (fecha is null) return EjecucionMid.Fallo(400, "Seleccione la fecha del informe.");
                var filas = await repositorio.ObtenerInformeAsync(sesion.EmpresaMandanteId, standardId, fecha, ct);
                if (filas.Count == 0) return EjecucionMid.Fallo(404, "No se encontraron datos para el informe.");
                var nombreArchivo = $"informeinventario_{fecha.Value.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx";
                return EjecucionMid.Ok(new
                {
                    resultado = true,
                    nombreArchivo,
                    contenidoBase64 = Convert.ToBase64String(exportador.CrearXlsx(filas, "Inventario")),
                    filas
                });
            }
            case "guardar":
            case "actualizar":
            {
                var esActualizacion = filtro.Opcion == "actualizar";
                var id = esActualizacion ? LecturaPeticion.Entero(filtro, "id") : 0;
                if (esActualizacion && id <= 0) return EjecucionMid.Fallo(400, "Seleccione un inventario válido.");
                var habitacionId = LecturaPeticion.Entero(filtro, "habitacionId");
                var fecha = LecturaPeticion.Fecha(LecturaPeticion.Texto(filtro, "fecha"));
                var detalle = LeerDetalle(filtro);
                if (habitacionId <= 0 || fecha is null) return EjecucionMid.Fallo(400, "Seleccione habitación y fecha.");
                var validacion = ReglasInventario.ValidarDetalle(detalle);
                if (validacion is not null) return EjecucionMid.Fallo(400, validacion);
                var inventario = new NuevoInventario(
                    sesion.UsuarioId, sesion.CampamentoId, sesion.EmpresaMandanteId, habitacionId, fecha.Value, detalle);
                var guardado = esActualizacion
                    ? await repositorio.ActualizarAsync(id, inventario, ct)
                    : await repositorio.GuardarAsync(inventario, ct);
                return guardado.Exito
                    ? EjecucionMid.Ok(new { resultado = true, id = guardado.Id, mensaje = guardado.Mensaje })
                    : EjecucionMid.Fallo(400, guardado.Mensaje);
            }
            default:
                return EjecucionMid.Fallo(400, $"La opción '{filtro.Opcion}' no está implementada en el Mid.");
        }
    }

    private static IReadOnlyList<DetalleInventario> LeerDetalle(FiltroPeticion filtro)
    {
        var lista = LecturaPeticion.Lista(filtro, "detalle");
        if (lista is null) return [];
        return lista.Value.EnumerateArray().Select(x => new DetalleInventario(
            LeerInt(x, "itemInventarioId"), x.TryGetProperty("valor", out var v) && v.ValueKind == JsonValueKind.True,
            x.TryGetProperty("observacion", out var o) && o.ValueKind == JsonValueKind.String ? o.GetString() : null)).ToList();
    }

    private static int LeerInt(JsonElement e, string key) =>
        e.TryGetProperty(key, out var value) && value.TryGetInt32(out var result) ? result : 0;

    private static EjecucionMid CrearDetalleHabitacionQr(HabitacionInventarioQr habitacion) =>
        EjecucionMid.Ok(new
        {
            habitacionId = habitacion.Id,
            habitacion = habitacion.Habitacion,
            modulo = habitacion.Modulo,
            piso = habitacion.Piso,
            habitacion.StandardHabitacionId
        });

    private static AccionApi Accion(string opcion, string etiqueta, string procedimiento) => new()
    {
        Id = opcion, Opcion = opcion, Etiqueta = etiqueta, Mid = Ruta, Procedimiento = procedimiento,
        Descripcion = etiqueta + " de inventarios de habitación."
    };
}
