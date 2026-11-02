using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;
using SGH.Web.Data;
using SGH.Web.Services;

namespace SGH.Web.Pages.Reservas;

/// <summary>Datos de sesión y handlers JSON de combos dependientes compartidos por las páginas de reservas.</summary>
public abstract class ReservasPageBase(IReservaRepository reservas, IReservaCatalogoRepository catalogo, IStringLocalizer<SharedResource> localizer) : PageModel
{
    protected IStringLocalizer<SharedResource> L => localizer;
    protected IReservaRepository Reservas => reservas;
    protected IReservaCatalogoRepository Catalogo => catalogo;

    protected int CampamentoId => User.CampamentoId();
    protected int EmpresaMandanteId => User.EmpresaMandanteId();
    protected int UsuarioId => User.UsuarioId();

    // Combos dependientes (se llaman con fetch desde los formularios).
    public async Task<IActionResult> OnGetPasajerosAsync(int areaId) =>
        new JsonResult(areaId > 0 ? await catalogo.PasajerosAsync(EmpresaMandanteId, areaId) : []);

    public async Task<IActionResult> OnGetModulosAsync(int pabellonId) =>
        new JsonResult(pabellonId > 0 ? await catalogo.ModulosAsync(pabellonId) : []);

    public async Task<IActionResult> OnGetHabitacionesAsync(int moduloId) =>
        new JsonResult(moduloId > 0 ? await catalogo.HabitacionesAsync(moduloId) : []);
}
