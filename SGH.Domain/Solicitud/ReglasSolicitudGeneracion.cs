namespace SGH.Domain.Solicitud;

/// <summary>Validaciones de asignación de habitación antes de generar reservas.</summary>
public static class ReglasSolicitudGeneracion
{
    public const string PlantillaHabitacionNoDisponible =
        "La habitación {0} asignada a {1} no está disponible para el período o grupo de esta solicitud. Desasígnela y elija una habitación del listado de asignación (Asignar habitaciones).";

    public const string PlantillaCupoInsuficiente =
        "La habitación {0} no tiene cupo suficiente: hay {1} pasajero(s) asignados y el sistema reporta {2} cama(s) disponibles para esta solicitud.";

    public static string MensajeHabitacionNoDisponible(string habitacionEtiqueta, string pasajeroReferencia) =>
        string.Format(PlantillaHabitacionNoDisponible, habitacionEtiqueta, pasajeroReferencia);

    public static string MensajeCupoInsuficiente(string habitacionEtiqueta, int pasajerosAsignados, int camasDisponibles) =>
        string.Format(PlantillaCupoInsuficiente, habitacionEtiqueta, pasajerosAsignados, camasDisponibles);

    public static bool CupoSuficiente(int pasajerosAsignados, int camasDisponibles) =>
        pasajerosAsignados <= camasDisponibles;
}