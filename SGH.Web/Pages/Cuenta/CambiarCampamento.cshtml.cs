using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SGH.Application.Cuenta.DTOs;
using SGH.Application.Cuenta.Interfaces;
using SGH.Domain.Cuenta;
using SGH.Web.Cuenta;

namespace SGH.Web.Pages.Cuenta;

[Authorize]
public sealed class CambiarCampamentoModel(
    ICambiarCampamentoSesion cambiar,
    EmisorCookieSesion emisor) : PageModel
{
    [BindProperty]
    public int AsignacionPerfilId { get; set; }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        var rut = User.FindFirstValue(ClaimsSesion.Rut);
        if (string.IsNullOrWhiteSpace(rut))
            return RedirectToPage("/Cuenta/Login");

        if (!int.TryParse(User.FindFirstValue(ClaimsSesion.PerfilId), out var perfilId))
            return RedirectToPage("/Index");

        var resultado = await cambiar.EjecutarAsync(
            new SolicitudCambiarCampamentoSesion(rut, perfilId, AsignacionPerfilId),
            cancellationToken);

        if (resultado is ResultadoCambiarCampamentoSesion.Rechazado rechazado)
        {
            TempData["AvisoError"] = rechazado.Mensaje;
            return RedirectToPage("/Index");
        }

        await emisor.EmitirAsync(HttpContext, ((ResultadoCambiarCampamentoSesion.Aceptado)resultado).Sesion);
        TempData["AvisoExito"] = "Campamento actualizado.";
        return RedirectToPage("/Index");
    }
}