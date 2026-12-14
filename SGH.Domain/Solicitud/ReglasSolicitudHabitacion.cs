using SGH.Domain.Habitacion;

namespace SGH.Domain.Solicitud;

/// <summary>RN-03: compatibilidad género pasajero ↔ sexo de habitación (asignación manual y automática).</summary>
public static class ReglasSolicitudHabitacion
{
    public const string SinGeneroSoloMixto =
        "El pasajero no tiene género registrado; solo puede asignarse a habitación mixta.";
    public const string PrefijoIncompatible =
        "No hay habitación compatible con el género del pasajero";

    /// <summary>Indica si el pasajero puede ocupar una cama en la habitación según su género.</summary>
    public static bool SexoCompatiblePasajero(string? generoPasajero, string? sexoHabitacion)
    {
        var habitacion = ReglasHabitacion.NormalizarCodigoSexo(sexoHabitacion);
        var pasajero = NormalizarGeneroPasajero(generoPasajero);
        if (pasajero is null)
            return habitacion == "MIXTO";
        if (pasajero is "O" or "MIXTO")
            return habitacion is "MIXTO" or "O";
        if (habitacion is "MIXTO" or "O")
            return pasajero is "M" or "F" or "O" or "MIXTO";
        return habitacion == pasajero;
    }

    public static string? MensajeAsignacionIncompatible(
        string? generoPasajero, string? sexoHabitacion, string? nombreOIdentificadorPasajero)
    {
        var habitacion = ReglasHabitacion.NormalizarCodigoSexo(sexoHabitacion);
        if (NormalizarGeneroPasajero(generoPasajero) is null)
        {
            if (habitacion is "MIXTO" or "O")
                return null;
            return SinGeneroSoloMixto;
        }
        if (SexoCompatiblePasajero(generoPasajero, sexoHabitacion))
            return null;
        var referencia = string.IsNullOrWhiteSpace(nombreOIdentificadorPasajero)
            ? "seleccionado"
            : nombreOIdentificadorPasajero.Trim();
        return $"{PrefijoIncompatible} {referencia}.";
    }

    private static string? NormalizarGeneroPasajero(string? genero)
    {
        if (string.IsNullOrWhiteSpace(genero))
            return null;
        var codigo = ReglasHabitacion.NormalizarCodigoSexo(genero);
        return codigo switch
        {
            "M" or "F" => codigo,
            "O" or "MIXTO" => "O",
            _ => null
        };
    }
}