using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SGH.Web.Autorizacion;

namespace SGH.Web.Pages.Seguridad;

[Authorize(Policy = PoliticasAplicacion.AdministrarUsuarios)]
public sealed class PoliticasModel : PageModel
{
    public void OnGet() { }
}