using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SGH.Domain.Listas;
using SGH.Web.Autorizacion;

namespace SGH.Web.Pages.Configuracion;

[Authorize(Policy = PoliticasAplicacion.AdministrarUsuarios)]
public sealed class ListasModel : PageModel
{
    [BindProperty(SupportsGet = true)]
    public int IdTabla { get; set; } = 5;

    public IReadOnlyList<int> Lote211a { get; } = CatalogosListasLotes.Lote2_1_1a;

    public void OnGet()
    {
        if (IdTabla <= 0)
            IdTabla = 5;
    }

    public string NombreCorto(int idTabla) => CatalogosListasLotes.NombreCorto(idTabla) ?? $"IdTabla {idTabla}";
}