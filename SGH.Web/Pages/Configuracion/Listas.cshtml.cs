using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SGH.Web.Autorizacion;

namespace SGH.Web.Pages.Configuracion;

[Authorize(Policy = PoliticasAplicacion.AdministrarUsuarios)]
public sealed class ListasModel : PageModel
{
    [BindProperty(SupportsGet = true)]
    public int IdTabla { get; set; } = 5;

    public void OnGet()
    {
        if (IdTabla <= 0)
            IdTabla = 5;
    }
}