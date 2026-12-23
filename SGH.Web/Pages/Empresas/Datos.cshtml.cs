using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SGH.Web.Autorizacion;

namespace SGH.Web.Pages.Empresas;

[Authorize(Policy = PoliticasAplicacion.AdministrarUsuarios)]
public sealed class DatosModel : PageModel
{
    public void OnGet()
    {
    }
}