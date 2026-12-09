namespace SGH.Domain.SolicitudEmpresa;

public static class ReglasSolicitudEmpresa
{
    public const string GrupoInvalido = "Seleccione el grupo empresa.";
    public const string TurnoInvalido = "Seleccione el turno.";
    public const string EmailVacio = "Ingrese el correo de contacto en campamento.";

    public static string? ValidarAlta(int grupoId, int turnoId, string? emailContacto)
    {
        if (grupoId <= 0)
            return GrupoInvalido;
        if (turnoId <= 0)
            return TurnoInvalido;
        if (string.IsNullOrWhiteSpace(emailContacto))
            return EmailVacio;
        return null;
    }

    public static string? ValidarRechazo(string? motivoRechazo) =>
        string.IsNullOrWhiteSpace(motivoRechazo) ? "Ingrese el motivo de rechazo." : null;
}