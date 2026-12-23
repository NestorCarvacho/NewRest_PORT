using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SGH.Web.Autorizacion;

namespace SGH.Web.Pages.Cuenta;

[Authorize(Policy = PoliticasAplicacion.AdministrarUsuarios)]
public sealed class UsuariosModel : PageModel
{
    public void OnGet()
    {
    }
}