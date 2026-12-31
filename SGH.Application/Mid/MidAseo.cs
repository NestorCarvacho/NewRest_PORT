using System.Text.Json;
using SGH.Application.Censo.DTOs;
using SGH.Application.Censo.Interfaces;
using SGH.Application.Sesion;
using SGH.Domain.Aseo;
using SGH.Domain.Aseo.Interfaces;

namespace SGH.Application.Mid;

public sealed class MidAseo(IAseoRepository repositorio, IObtenerCatalogoCenso catalogoCenso)
{
    public const string Ruta = "Mid/MidAseo.cs";

    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        Accion("misaseos", "Mis aseos", "he_sp_aseo_listar_por_usuario", "Listado del usuario por fecha."),
        Accion("obtenerhabitacionqr", "Habitación QR", "he_sp_aseo_obtener_habitacion_qr", "Detalle de habitación para aseo QR."),
        Accion("catalogo", "Catálogo", "he_sp_censo_listar_catalogo", "Módulos, pisos, tipos e habitaciones."),
        Accion("guardarqr", "Guardar QR", "ASO_CreaAseo", "Registra aseo con checklist.")
    ];

    public async Task<EjecucionMid> EjecutarAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var bloqueo = AlcanceMid.BloquearSiSinAlcance(sesion);
        if (bloqueo is not null)
            return bloqueo;

        return filtro.Opcion switch
        {
            "misaseos" => await MisAseosAsync(filtro, sesion, cancellationToken),
            "obtenerhabitacionqr" => await HabitacionQrAsync(filtro, sesion, cancellationToken),
            "catalogo" => await CatalogoAsync(sesion, cancellationToken),
            "guardarqr" => await GuardarQrAsync(filtro, sesion, cancellationToken),
            _ => EjecucionMid.Fallo(400, $"La opción '{filtro.Opcion}' no está implementada en el Mid.")
        };
    }

    private async Task<EjecucionMid> MisAseosAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var fecha = LecturaPeticion.Fecha(LecturaPeticion.Texto(filtro, "fecha"));
        if (fecha is null)
            return EjecucionMid.Fallo(400, "Debe ingresar la fecha de aseo.");

        var filas = await repositorio.ListarPorUsuarioAsync(
            sesion.CampamentoId, sesion.EmpresaMandanteId, sesion.UsuarioId, fecha.Value.Date, cancellationToken);
        return EjecucionMid.Ok(new { filas });
    }

    private async Task<EjecucionMid> HabitacionQrAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var habitacionId = LecturaPeticion.Entero(filtro, "habitacionId");
        if (habitacionId <= 0)
            return EjecucionMid.Fallo(400, "El código QR no contiene una habitación válida.");

        var detalle = await repositorio.ObtenerHabitacionQrAsync(
            sesion.CampamentoId, sesion.EmpresaMandanteId, habitacionId, cancellationToken);
        if (detalle is null)
            return EjecucionMid.Fallo(404, ReglasAseo.HabitacionAjena);

        return EjecucionMid.Ok(new
        {
            habitacionId = detalle.HabitacionId,
            habitacion = detalle.Habitacion,
            modulo = detalle.Modulo,
            piso = detalle.Piso,
            tipoInstalacionId = detalle.TipoInstalacionId,
            grupoServicioPorDefectoId = detalle.GrupoServicioPorDefectoId,
            gruposServicio = detalle.GruposServicio.Select(g => new { id = g.Id, nombre = g.Nombre }),
            checklist = detalle.Checklist.Select(c => new
            {
                itemCheckListAseoId = c.ItemCheckListAseoId,
                nombre = c.Nombre,
                permiteCantidad = c.PermiteCantidad
            })
        });
    }

    private async Task<EjecucionMid> CatalogoAsync(DatosSesion sesion, CancellationToken cancellationToken)
    {
        var resultado = await catalogoCenso.EjecutarAsync(sesion.EmpresaMandanteId, sesion.CampamentoId, cancellationToken);
        if (resultado is ResultadoCatalogoCenso.Rechazado rechazado)
            return EjecucionMid.Fallo(400, rechazado.Mensaje);

        var cat = ((ResultadoCatalogoCenso.Listo)resultado).Catalogo;
        return EjecucionMid.Ok(new
        {
            modulos = cat.Modulos,
            pisos = cat.Pisos,
            habitaciones = cat.Habitaciones,
            tiposInstalacion = cat.TiposInstalacion,
            habitacionesQr = cat.HabitacionesQr
        });
    }

    private async Task<EjecucionMid> GuardarQrAsync(FiltroPeticion filtro, DatosSesion sesion, CancellationToken cancellationToken)
    {
        var habitacionId = LecturaPeticion.Entero(filtro, "habitacionId");
        var grupoServicioId = LecturaPeticion.Entero(filtro, "grupoServicioId");
        var fechaInicio = LecturaPeticion.Fecha(LecturaPeticion.Texto(filtro, "fechaInicio"));
        if (fechaInicio is null)
            fechaInicio = LecturaPeticion.Fecha(LecturaPeticion.Texto(filtro, "fecha")) ?? DateTime.Now;

        var checklist = LeerChecklist(filtro);
        var plantilla = await repositorio.ObtenerHabitacionQrAsync(
            sesion.CampamentoId, sesion.EmpresaMandanteId, habitacionId, cancellationToken);
        if (plantilla is null)
            return EjecucionMid.Fallo(404, ReglasAseo.HabitacionAjena);

        var permiteCantidadPorItem = plantilla.Checklist.ToDictionary(x => x.ItemCheckListAseoId, x => x.PermiteCantidad);
        var checklistValidacion = checklist.Select(item =>
            item with { PermiteCantidad = permiteCantidadPorItem.GetValueOrDefault(item.ItemCheckListAseoId) }).ToList();

        var validacion = ReglasAseo.ValidarGuardarQr(habitacionId, grupoServicioId, checklistValidacion);
        if (validacion is not null)
            return EjecucionMid.Fallo(400, validacion);

        var guardado = await repositorio.GuardarQrAsync(
            new NuevoAseoQr(
                sesion.UsuarioId,
                sesion.CampamentoId,
                sesion.EmpresaMandanteId,
                habitacionId,
                grupoServicioId,
                fechaInicio.Value,
                checklist),
            cancellationToken);

        return guardado.Exito
            ? EjecucionMid.Ok(new { listo = true, id = guardado.Id })
            : EjecucionMid.Fallo(400, guardado.Mensaje);
    }

    private static List<DetalleChecklistAseo> LeerChecklist(FiltroPeticion filtro)
    {
        var lista = LecturaPeticion.Lista(filtro, "checklist");
        if (lista is null)
            return [];

        return lista.Value.EnumerateArray().Select(element =>
        {
            var id = LeerInt(element, "itemCheckListAseoId");
            var valor = element.TryGetProperty("valor", out var v) && v.ValueKind == JsonValueKind.True;
            int? cantidad = null;
            if (element.TryGetProperty("cantidad", out var c) && c.ValueKind == JsonValueKind.Number && c.TryGetInt32(out var n))
                cantidad = n;
            var permite = element.TryGetProperty("permiteCantidad", out var p) && p.ValueKind == JsonValueKind.True;
            return new DetalleChecklistAseo(id, valor, cantidad, permite);
        }).ToList();
    }

    private static int LeerInt(JsonElement element, string nombre) =>
        element.TryGetProperty(nombre, out var valor) && valor.TryGetInt32(out var result) ? result : 0;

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