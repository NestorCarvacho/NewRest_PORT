using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SGH.Web.Autorizacion;

namespace SGH.Web.Pages.Configuracion;

[Authorize(Policy = PoliticasAplicacion.AdministrarUsuarios)]
public sealed class MatrizEmpresasModel : PageModel
{
    public void OnGet()
    {
        // La página solo carga la estructura; los datos se cargan via AJAX
    }
}
