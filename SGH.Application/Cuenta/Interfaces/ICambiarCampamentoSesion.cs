using SGH.Application.Cuenta.DTOs;

namespace SGH.Application.Cuenta.Interfaces;

public sealed record SolicitudCambiarCampamentoSesion(string Rut, int PerfilIdActual, int AsignacionPerfilId);

public abstract record ResultadoCambiarCampamentoSesion
{
    private ResultadoCambiarCampamentoSesion() { }

    public sealed record Aceptado(UsuarioSesionDto Sesion) : ResultadoCambiarCampamentoSesion;

    public sealed record Rechazado(string Mensaje) : ResultadoCambiarCampamentoSesion;
}

public interface ICambiarCampamentoSesion
{
    Task<ResultadoCambiarCampamentoSesion> EjecutarAsync(SolicitudCambiarCampamentoSesion solicitud, CancellationToken cancellationToken);
}