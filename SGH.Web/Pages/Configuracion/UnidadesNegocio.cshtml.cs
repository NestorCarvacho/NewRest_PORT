using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SGH.Web.Autorizacion;

namespace SGH.Web.Pages.Configuracion;

[Authorize(Policy = PoliticasAplicacion.AdministrarUsuarios)]
public sealed class UnidadesNegocioModel : PageModel
{
    public void OnGet()
    {
    }
}