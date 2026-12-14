using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SGH.Application.Navegacion;

namespace SGH.Web.Pages.Inventario;

public sealed class DatosModel : PageModel
{
    private static readonly HashSet<string> ModulosValidos = new(StringComparer.OrdinalIgnoreCase)
    {
        MenuClaves.InventarioCaptura,
        MenuClaves.InventarioHistorial,
        MenuClaves.InventarioMis,
        MenuClaves.InventarioExportacion,
        MenuClaves.InventarioCatalogo
    };

    public string ModuloId { get; private set; } = MenuClaves.InventarioCaptura;

    public void OnGet([FromQuery(Name = "modulo")] string? modulo)
    {
        if (!string.IsNullOrWhiteSpace(modulo) && ModulosValidos.Contains(modulo.Trim()))
            ModuloId = modulo.Trim();
    }
}