using SGH.Application.Cuenta.DTOs;
using SGH.Application.Cuenta.Interfaces;
using SGH.Application.Cuenta.Opciones;
using SGH.Domain.Cuenta;
using SGH.Domain.Cuenta.Interfaces;

namespace SGH.Application.Cuenta.UseCases;

public sealed class CambiarCampamentoSesion(IConsultaAutenticacion consulta, OpcionesSesion sesion)
    : ICambiarCampamentoSesion
{
    public async Task<ResultadoCambiarCampamentoSesion> EjecutarAsync(
        SolicitudCambiarCampamentoSesion solicitud, CancellationToken cancellationToken)
    {
        if (!ReglasCuenta.PuedeCambiarCampamentoEnSesion(solicitud.PerfilIdActual))
            return new ResultadoCambiarCampamentoSesion.Rechazado(ReglasCuenta.CambioCampamentoNoPermitido);

        if (solicitud.AsignacionPerfilId <= 0)
            return new ResultadoCambiarCampamentoSesion.Rechazado(ReglasCuenta.SeleccionePerfil);

        var perfiles = await consulta.ObtenerCampamentosYPerfilesAsync(solicitud.Rut, cancellationToken);
        var elegido = perfiles.FirstOrDefault(perfil => perfil.Id == solicitud.AsignacionPerfilId);
        if (elegido is null)
            return new ResultadoCambiarCampamentoSesion.Rechazado(ReglasCuenta.PerfilNoPermitido);

        if (elegido.PerfilId != MatrizPerfiles.GestionTi)
            return new ResultadoCambiarCampamentoSesion.Rechazado(ReglasCuenta.PerfilNoPermitido);

        var usuario = await consulta.ObtenerParaLoginAsync(solicitud.Rut, 0, cancellationToken);
        if (usuario is null)
            return new ResultadoCambiarCampamentoSesion.Rechazado(ReglasCuenta.CredencialesInvalidas);

        var estado = await consulta.ObtenerEstadoAsync(solicitud.Rut, cancellationToken);
        if (estado != CodigoEstadoUsuario.Vigente)
            return new ResultadoCambiarCampamentoSesion.Rechazado(ReglasCuenta.ErrorEstado);

        var dto = new UsuarioSesionDto(
            elegido.UsuarioId > 0 ? elegido.UsuarioId : usuario.Id,
            usuario.Rut,
            string.IsNullOrWhiteSpace(elegido.UsuarioNombre) ? usuario.NombreParaMostrar : elegido.UsuarioNombre,
            elegido.PerfilId,
            elegido.CampamentoId,
            elegido.EmpresaMandanteId,
            elegido.EmpresaMandanteNombre,
            elegido.Id,
            ReglasCuenta.RolGeneral,
            ReglasCuenta.Sistema,
            false,
            sesion.MinutosPara(elegido.PerfilId));

        return new ResultadoCambiarCampamentoSesion.Aceptado(dto);
    }
}