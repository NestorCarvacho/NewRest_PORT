using System.Globalization;
using System.Text.Json;
using SGH.Application.Censo.DTOs;
using SGH.Application.Censo.Interfaces;
using SGH.Application.Sesion;
using SGH.Application.Transversal;

namespace SGH.Application.Mid;

public sealed class MidCodigosQr(
    IObtenerCatalogoCenso catalogoCenso,
    IGeneradorCodigoQr generadorQr)
{
    public const string Ruta = "Mid/MidCodigosQr.cs";

    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        Accion("catalogo", "Habitaciones habilitadas", "he_sp_censo_listar_catalogo"),
        Accion("generar", "Generar códigos QR", "he_sp_censo_listar_catalogo")
    ];

    public async Task<EjecucionMid> EjecutarAsync(
        FiltroPeticion filtro,
        DatosSesion sesion,
        CancellationToken cancellationToken)
    {
        var bloqueo = AlcanceMid.BloquearSiSinAlcance(sesion);
        if (bloqueo is not null)
            return bloqueo;

        return filtro.Opcion switch
        {
            "catalogo" => await CatalogoAsync(sesion, cancellationToken),
            "generar" => await GenerarAsync(filtro, sesion, cancellationToken),
            _ => EjecucionMid.Fallo(400, $"La opción '{filtro.Opcion}' no está implementada en el Mid.")
        };
    }

    private async Task<EjecucionMid> CatalogoAsync(DatosSesion sesion, CancellationToken cancellationToken)
    {
        var resultado = await catalogoCenso.EjecutarAsync(
            sesion.EmpresaMandanteId, sesion.CampamentoId, cancellationToken);
        return resultado switch
        {
            ResultadoCatalogoCenso.Listo listo => EjecucionMid.Ok(listo.Catalogo),
            ResultadoCatalogoCenso.Rechazado rechazado => EjecucionMid.Fallo(400, rechazado.Mensaje),
            _ => EjecucionMid.Fallo(400, "No se pudo cargar el catálogo de habitaciones.")
        };
    }

    private async Task<EjecucionMid> GenerarAsync(
        FiltroPeticion filtro,
        DatosSesion sesion,
        CancellationToken cancellationToken)
    {
        var pabellonId = LecturaPeticion.Entero(filtro, "moduloId");
        var pisoId = LecturaPeticion.EnteroOpcional(filtro, "pisoId") ?? 0;
        var habitacionId = LecturaPeticion.EnteroOpcional(filtro, "habitacionId") ?? 0;
        var tamano = LecturaPeticion.Entero(filtro, "tamano");
        if (pabellonId <= 0)
            return EjecucionMid.Fallo(400, "Seleccione un módulo.");
        if (tamano is not (128 or 256 or 350))
            return EjecucionMid.Fallo(400, "Seleccione un tamaño de código QR válido.");

        var resultadoCatalogo = await catalogoCenso.EjecutarAsync(
            sesion.EmpresaMandanteId, sesion.CampamentoId, cancellationToken);
        if (resultadoCatalogo is ResultadoCatalogoCenso.Rechazado rechazado)
            return EjecucionMid.Fallo(400, rechazado.Mensaje);

        var catalogo = ((ResultadoCatalogoCenso.Listo)resultadoCatalogo).Catalogo;
        var pabellon = catalogo.Modulos.SingleOrDefault(x => x.Id == pabellonId);
        if (pabellon is null)
            return EjecucionMid.Fallo(400, "El módulo no está habilitado para el campamento de la sesión.");

        var modulos = catalogo.Pisos
            .Where(x => x.PadreId == pabellonId && (pisoId == 0 || x.Id == pisoId))
            .ToDictionary(x => x.Id);
        if (pisoId > 0 && !modulos.ContainsKey(pisoId))
            return EjecucionMid.Fallo(400, "El piso seleccionado no pertenece al módulo.");

        var habitaciones = catalogo.HabitacionesQr
            .Where(x => modulos.ContainsKey(x.PadreId))
            .Where(x => habitacionId == 0 || x.Id == habitacionId)
            .ToList();
        if (habitacionId > 0 && habitaciones.Count == 0)
            return EjecucionMid.Fallo(400, "La habitación no está habilitada para los filtros seleccionados.");
        if (habitaciones.Count == 0)
            return EjecucionMid.Fallo(404, "No hay habitaciones habilitadas para los filtros seleccionados.");

        var codigos = habitaciones.Select(habitacion =>
        {
            var modulo = modulos[habitacion.PadreId];
            var payload = JsonSerializer.Serialize(new
            {
                e = sesion.EmpresaMandanteId.ToString(CultureInfo.InvariantCulture),
                c = sesion.CampamentoId.ToString(CultureInfo.InvariantCulture),
                h = habitacion.Id.ToString(CultureInfo.InvariantCulture),
                mn = pabellon.Etiqueta,
                pn = modulo.Etiqueta,
                hn = habitacion.Etiqueta
            });
            return new
            {
                habitacionId = habitacion.Id,
                etiqueta = habitacion.Etiqueta,
                pabellon = pabellon.Etiqueta,
                modulo = modulo.Etiqueta,
                tamano,
                payload,
                pngBase64 = Convert.ToBase64String(generadorQr.CrearPng(payload))
            };
        }).ToList();

        return EjecucionMid.Ok(new { codigos });
    }

    private static AccionApi Accion(string opcion, string etiqueta, string procedimiento) => new()
    {
        Id = opcion,
        Opcion = opcion,
        Etiqueta = etiqueta,
        Mid = Ruta,
        Procedimiento = procedimiento,
        Descripcion = etiqueta + "."
    };
}
