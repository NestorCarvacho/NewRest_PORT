using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;
using SGH.Web.Data;

namespace SGH.Web.Services;

/// <summary>
/// Restringe una página al perfil que tiene asignada la opción de menú indicada (Menus.Link).
/// Sin esto bastaría conocer la URL para entrar; el menú solo oculta la opción.
/// Uso: [MenuAccess("/app/gestion/reserva")] sobre el PageModel.
/// </summary>
public class MenuAccessAttribute : TypeFilterAttribute
{
    public MenuAccessAttribute(string link) : base(typeof(MenuAccessFilter)) => Arguments = [link];
}

public class MenuAccessFilter(string link, IMenuRepository menus, IMemoryCache cache) : IAsyncPageFilter
{
    private static readonly ContentResult SinAcceso = new()
    {
        StatusCode = StatusCodes.Status403Forbidden,
        ContentType = "text/html; charset=utf-8",
        Content = "<div style=\"font-family:sans-serif;margin:1rem;padding:1rem;background:#fff3cd;border:1px solid #ffe69c\">No tiene acceso a esta opción.</div>"
    };

    public Task OnPageHandlerSelectionAsync(PageHandlerSelectedContext context) => Task.CompletedTask;

    public async Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
    {
        var user = context.HttpContext.User;
        if (!int.TryParse(user.FindFirstValue("perfilId"), out var perfilId) ||
            !int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var usuarioId))
        {
            context.Result = SinAcceso;
            return;
        }

        var permitidos = await cache.GetOrCreateAsync($"menu-links:{perfilId}", async e =>
        {
            e.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
            var raices = await menus.ObtieneMenusAsync(perfilId, usuarioId);
            return Aplana(raices).Select(m => m.Link.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        });

        if (permitidos is null || !permitidos.Contains(link))
        {
            context.Result = SinAcceso;
            return;
        }
        await next();
    }

    private static IEnumerable<Models.MenuItem> Aplana(IEnumerable<Models.MenuItem> items) =>
        items.SelectMany(i => new[] { i }.Concat(Aplana(i.Children)));
}
