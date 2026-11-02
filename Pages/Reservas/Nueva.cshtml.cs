using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using SGH.Web.Data;
using SGH.Web.Models;
using SGH.Web.Services;

namespace SGH.Web.Pages.Reservas;

public class NuevaReservaInput
{
    public int AreaId { get; set; }
    public DateTime FechaLlegada { get; set; } = DateTime.Today;
    public DateTime? FechaSalida { get; set; }
    public int TurnoId { get; set; }
    public int? PasajeroId { get; set; }
    public bool TieneAgua { get; set; }
    public string? Observacion { get; set; }
}

[MenuAccess("/app/gestion/reserva")]
public class NuevaModel(IReservaRepository reservas, IReservaCatalogoRepository catalogo, IStringLocalizer<SharedResource> localizer)
    : ReservasPageBase(reservas, catalogo, localizer)
{
    [BindProperty] public NuevaReservaInput Input { get; set; } = new();

    public IReadOnlyList<AreaContratistaItem> Areas { get; private set; } = [];
    public IReadOnlyList<TurnoItem> Turnos { get; private set; } = [];
    public IReadOnlyList<PasajeroItem> Pasajeros { get; private set; } = [];
    public string? Error { get; private set; }

    public Task OnGetAsync() => CargaCombosAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        var (id, mensaje) = await Reservas.CrearAsync(new ReservaNueva
        {
            CampamentoId = CampamentoId,
            EmpresaMandanteId = EmpresaMandanteId,
            AreaEmpresaContratistaId = Input.AreaId,
            FechaLlegada = Input.FechaLlegada,
            FechaSalida = Input.FechaSalida,
            TurnoId = Input.TurnoId,
            PasajeroId = Input.PasajeroId is > 0 ? Input.PasajeroId : null,
            Observacion = Input.Observacion,
            TieneAgua = Input.TieneAgua
        }, UsuarioId);

        if (id > 0)
        {
            TempData["Ok"] = L["Res_Created", id].Value;
            return RedirectToPage("Gestionar", new { id });
        }

        Error = mensaje;
        await CargaCombosAsync();
        return Page();
    }

    private async Task CargaCombosAsync()
    {
        Areas = await Catalogo.AreasAsync(EmpresaMandanteId);
        Turnos = await Catalogo.TurnosAsync(EmpresaMandanteId);
        if (Input.AreaId > 0) Pasajeros = await Catalogo.PasajerosAsync(EmpresaMandanteId, Input.AreaId);
    }
}
