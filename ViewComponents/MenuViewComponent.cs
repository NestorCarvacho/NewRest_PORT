using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using SGH.Web.Data;

namespace SGH.Web.ViewComponents;

public class MenuViewComponent(IMenuRepository menus) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var perfil = UserClaimsPrincipal.FindFirstValue("perfilId");
        var usuario = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(perfil, out var perfilId) || !int.TryParse(usuario, out var usuarioId))
            return Content(string.Empty);

        return View(await menus.ObtieneMenusAsync(perfilId, usuarioId));
    }
}
