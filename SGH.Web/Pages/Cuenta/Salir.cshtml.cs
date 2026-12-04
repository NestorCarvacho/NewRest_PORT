using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SGH.Web.Cuenta;

namespace SGH.Web.Pages.Cuenta;

[AllowAnonymous]
[IgnoreAntiforgeryToken]
public class SalirModel : PageModel
{
    public Task<IActionResult> OnGetAsync(string? motivo) => CerrarSesionYRedirigirAsync(motivo);

    public Task<IActionResult> OnPostAsync() => CerrarSesionYRedirigirAsync(motivo: null);

    private async Task<IActionResult> CerrarSesionYRedirigirAsync(string? motivo)
    {
        if (User.Identity?.IsAuthenticated == true)
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        if (EsCierrePorInactividad(motivo))
        {
            PilaAvisos.Guardar(
                HttpContext,
                PilaAvisos.Leer(Request),
                [MensajesSesion.CierrePorInactividad]);
        }

        var destino = Url.Page("/Cuenta/Login") ?? "/Cuenta/Login";
        return LocalRedirect(destino);
    }

    private static bool EsCierrePorInactividad(string? motivo) =>
        string.Equals(motivo, "inactividad", StringComparison.OrdinalIgnoreCase);
}
