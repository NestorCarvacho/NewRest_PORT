using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SGH.Web.Pages;

// Marcador temporal: las pantallas de cada opción de menú se migran en etapas siguientes.
public class ModuloModel : PageModel
{
    public string? Ruta { get; private set; }
    /// <summary>Nombre de la opción de menú: es el título de la pestaña.</summary>
    public string? Nombre { get; private set; }

    public void OnGet(string? ruta, string? nombre)
    {
        Ruta = ruta;
        Nombre = nombre;
    }
}
