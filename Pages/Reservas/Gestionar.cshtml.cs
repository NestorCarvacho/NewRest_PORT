using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using SGH.Web.Data;
using SGH.Web.Models;
using SGH.Web.Services;

namespace SGH.Web.Pages.Reservas;

public class GuardarReservaInput
{
    public int? PasajeroId { get; set; }
    public int? HabitacionId { get; set; }
    public bool TieneAgua { get; set; }
    public string? Observacion { get; set; }
    /// <summary>"asignar" además de guardar pasa la pre-reserva a asignada.</summary>
    public string? Accion { get; set; }
}

[MenuAccess("/app/gestion/reserva")]
public class GestionarModel(IReservaRepository reservas, IReservaCatalogoRepository catalogo, IStringLocalizer<SharedResource> localizer)
    : ReservasPageBase(reservas, catalogo, localizer)
{
    [BindProperty(SupportsGet = true)] public int Id { get; set; }
    [BindProperty] public GuardarReservaInput Input { get; set; } = new();

    public ReservaDetalle R { get; private set; } = null!;
    public IReadOnlyList<PasajeroItem> Pasajeros { get; private set; } = [];
    public IReadOnlyList<ComboItem> Pabellones { get; private set; } = [];
    public IReadOnlyList<ArticuloItem> ArticulosCatalogo { get; private set; } = [];
    public IReadOnlyList<ArticuloReserva> ArticulosReserva { get; private set; } = [];
    public ConfigBloqueoCheck Config { get; private set; } = new();
    public bool CheckInAnticipado { get; private set; }
    public bool CheckOutAnticipado { get; private set; }

    public async Task<IActionResult> OnGetAsync()
    {
        if (!await CargaAsync()) return NotFound();
        Input = new GuardarReservaInput
        {
            PasajeroId = R.PasajeroId, HabitacionId = R.HabitacionId, TieneAgua = R.TieneAgua, Observacion = R.Observacion
        };
        return Page();
    }

    /// <summary>Habitaciones con cama libre en el período de esta reserva (modal de selección).</summary>
    public async Task<IActionResult> OnGetDisponiblesAsync(int pabellonId, int moduloId)
    {
        var r = await Reservas.ObtenerAsync(Id, CampamentoId);
        if (r is null) return NotFound();
        return new JsonResult(await Reservas.HabitacionesDisponiblesAsync(
            CampamentoId, r.EmpresaMandanteId, pabellonId, moduloId, r.FechaLlegada, r.FechaSalida, r.Id));
    }

    public async Task<IActionResult> OnPostGuardarAsync()
    {
        var res = await Reservas.ActualizarAsync(Id, CampamentoId, new ReservaCambios
        {
            PasajeroId = Input.PasajeroId is > 0 ? Input.PasajeroId : null,
            HabitacionId = Input.HabitacionId is > 0 ? Input.HabitacionId : null,
            TieneAgua = Input.TieneAgua,
            Observacion = Input.Observacion,
            Asignar = Input.Accion == "asignar"
        }, UsuarioId);
        return Resultado(res);
    }

    public async Task<IActionResult> OnPostCheckInAsync(string? fecha) =>
        Resultado(await Reservas.CheckInAsync(Id, CampamentoId, ParseFecha(fecha), UsuarioId));

    public async Task<IActionResult> OnPostCheckOutAsync(string? fecha) =>
        Resultado(await Reservas.CheckOutAsync(Id, CampamentoId, ParseFecha(fecha), UsuarioId));

    public async Task<IActionResult> OnPostRevertirAsync() =>
        Resultado(await Reservas.RevertirAsync(Id, CampamentoId, UsuarioId));

    public async Task<IActionResult> OnPostFinalizarAsync() =>
        Resultado(await Reservas.FinalizarAsync(Id, CampamentoId, UsuarioId));

    public async Task<IActionResult> OnPostAnularAsync() =>
        Resultado(await Reservas.AnularAsync(Id, CampamentoId, UsuarioId));

    public async Task<IActionResult> OnPostRegistrarArticuloAsync(int articuloId, int cantidad) =>
        Resultado(await Reservas.RegistrarArticuloAsync(Id, CampamentoId, articuloId, cantidad, UsuarioId));

    public async Task<IActionResult> OnPostActualizarArticuloAsync(int registroId, int cantidad) =>
        Resultado(await Reservas.ActualizarArticuloAsync(Id, CampamentoId, registroId, cantidad, UsuarioId));

    private IActionResult Resultado(ResultadoOperacion res)
    {
        TempData[res.Ok ? "Ok" : "Error"] = res.Mensaje;
        return RedirectToPage(new { id = Id });
    }

    private static DateTime ParseFecha(string? s) => DateTime.TryParse(s, out var f) ? f : DateTime.Now;

    private async Task<bool> CargaAsync()
    {
        var r = await Reservas.ObtenerAsync(Id, CampamentoId);
        if (r is null) return false;
        R = r;

        Config = await Catalogo.ConfigBloqueoCheckAsync();
        var ahora = DateTime.Now;
        CheckInAnticipado = Math.Truncate((R.FechaLlegada.Date - ahora).TotalDays) + 1 > Config.DiasAntesLlegada;
        CheckOutAnticipado = !R.FechaSalida.HasValue ||
                             Math.Truncate((R.FechaSalida.Value.Date - ahora).TotalDays) + 1 > Config.DiasAntesSalida;

        Pasajeros = await Catalogo.PasajerosAsync(R.EmpresaMandanteId, R.AreaEmpresaContratistaId);
        if (R.Editable) Pabellones = await Catalogo.PabellonesAsync(CampamentoId);
        ArticulosReserva = await Reservas.ArticulosAsync(R.Id, CampamentoId);
        if (R.AceptaArticulos) ArticulosCatalogo = await Catalogo.ArticulosEntregablesAsync(CampamentoId);
        return true;
    }
}
