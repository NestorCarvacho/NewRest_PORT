using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGH.Application.Mid;
using SGH.Application.Sesion;
using SGH.Web.Autorizacion;
using SGH.Web.Cuenta;
using SGH.Web.Mid;

namespace SGH.Web.Controllers;

[Authorize(Policy = PoliticasAplicacion.AdministrarUsuarios)]
public sealed class SeguridadAdminController(
    MidPerfilesAdmin perfiles,
    MidPerfilesUsuario perfilesUsuario,
    MidMenusAdmin menus,
    MidPoliticasAdmin politicas,
    EjecutorPeticionMid ejecutor) : Controller
{
    private const string Modulo = "SeguridadAdmin";

    [HttpPost("/Seguridad/Mid/MidPerfilesAdmin.cs")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Perfiles(CancellationToken cancellationToken) =>
        EjecutarMidAsync(perfiles, MidPerfilesAdmin.Ruta, MidPerfilesAdmin.Opciones, cancellationToken);

    [HttpPost("/Seguridad/Mid/MidPerfilesUsuario.cs")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> PerfilesUsuario(CancellationToken cancellationToken) =>
        EjecutarMidAsync(perfilesUsuario, MidPerfilesUsuario.Ruta, MidPerfilesUsuario.Opciones, cancellationToken);

    [HttpPost("/Seguridad/Mid/MidMenusAdmin.cs")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Menus(CancellationToken cancellationToken) =>
        EjecutarMidAsync(menus, MidMenusAdmin.Ruta, MidMenusAdmin.Opciones, cancellationToken);

    [HttpPost("/Seguridad/Mid/MidPoliticasAdmin.cs")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Politicas(CancellationToken cancellationToken) =>
        EjecutarMidAsync(politicas, MidPoliticasAdmin.Ruta, MidPoliticasAdmin.Opciones, cancellationToken);

    private async Task<IActionResult> EjecutarMidAsync(
        object mid,
        string ruta,
        IReadOnlyList<AccionApi> opciones,
        CancellationToken cancellationToken)
    {
        FiltroPeticion? filtro;
        try
        {
            filtro = await Request.ReadFromJsonAsync<FiltroPeticion>(cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return RespuestaDeMid.De(EjecucionMid.Fallo(400, "El Mid no pudo leer la petición."));
        }

        if (string.IsNullOrWhiteSpace(filtro?.Opcion))
            return RespuestaDeMid.De(EjecucionMid.Fallo(400, "El Mid requiere la propiedad opcion."));
        if (opciones.All(item => item.Opcion != filtro.Opcion))
            return RespuestaDeMid.De(EjecucionMid.Fallo(400, $"La opción '{filtro.Opcion}' no está en {ruta}."));

        var sesion = LectorSesion.Leer(User);
        var datosSesion = new DatosSesion(sesion.UsuarioId, sesion.CampamentoId, sesion.EmpresaMandanteId);

        EjecucionMid ejecucion = mid switch
        {
            MidPerfilesAdmin m => await m.EjecutarAsync(filtro, datosSesion, cancellationToken),
            MidPerfilesUsuario m => await m.EjecutarAsync(filtro, datosSesion, cancellationToken),
            MidMenusAdmin m => await m.EjecutarAsync(filtro, datosSesion, cancellationToken),
            MidPoliticasAdmin m => await m.EjecutarAsync(filtro, datosSesion, cancellationToken),
            _ => EjecucionMid.Fallo(400, "Mid no configurado.")
        };

        return await ejecutor.EjecutarAsync(
            () => Task.FromResult(RespuestaDeMid.De(ejecucion)),
            Modulo,
            filtro.Opcion,
            sesion.UsuarioId,
            cancellationToken);
    }
}