namespace SGH.Web.Services;

/// <summary>
/// Relaciona los enlaces de <c>Menus.Link</c> (rutas de la versión React, ej. /app/gestion/reserva)
/// con las páginas Razor ya migradas. Lo que no está aquí abre el marcador /Modulo.
/// Al migrar una pantalla nueva basta con agregarla a este diccionario.
/// </summary>
public static class MenuRoutes
{
    private static readonly Dictionary<string, string> Migradas = new(StringComparer.OrdinalIgnoreCase)
    {
        ["/app/gestion/reserva"] = "/Reservas/Index",
    };

    public static string? PaginaPara(string? link) =>
        link is not null && Migradas.TryGetValue(link.Trim(), out var page) ? page : null;
}
