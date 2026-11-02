using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using SGH.Web.Data;
using SGH.Web.Models;
using SGH.Web.Services;

namespace SGH.Web.Pages.Reservas;

public class FiltroVm
{
    public bool Buscar { get; set; }
    public int Id { get; set; }
    public int AreaId { get; set; }
    public string? Origen { get; set; }
    public int SolicitudId { get; set; }
    public string? Estado { get; set; }
    public DateTime? FechaReserva { get; set; }
    public DateTime? FechaLlegada { get; set; }
    public DateTime? FechaSalida { get; set; }
    public DateTime? CheckIn { get; set; }
    public DateTime? CheckOut { get; set; }
    public int PasajeroId { get; set; }
    public int PabellonId { get; set; }
    public int ModuloId { get; set; }
    public int HabitacionId { get; set; }
    public string? TieneAgua { get; set; }
}

/// <param name="Operacion">checkin, checkout, revertir, finalizar, anular, aguaAsigna, aguaQuita, articulo.</param>
public record OperacionRequest(string Operacion, int[] Ids, string? Fecha, int ArticuloId, int Cantidad);

[MenuAccess("/app/gestion/reserva")]
public class IndexModel(IReservaRepository reservas, IReservaCatalogoRepository catalogo, IStringLocalizer<SharedResource> localizer)
    : ReservasPageBase(reservas, catalogo, localizer)
{
    private const int MaxIdsPorOperacion = 500;
    private static readonly HashSet<string> Operaciones =
        ["checkin", "checkout", "revertir", "finalizar", "anular", "aguaAsigna", "aguaQuita", "articulo"];

    [BindProperty(SupportsGet = true, Name = "f")]
    public FiltroVm F { get; set; } = new();

    public IReadOnlyList<AreaContratistaItem> Areas { get; private set; } = [];
    public IReadOnlyList<ComboItem> Pabellones { get; private set; } = [];
    public IReadOnlyList<ComboItem> Modulos { get; private set; } = [];
    public IReadOnlyList<ComboItem> Habitaciones { get; private set; } = [];
    public IReadOnlyList<PasajeroItem> Pasajeros { get; private set; } = [];
    public IReadOnlyList<ArticuloItem> Articulos { get; private set; } = [];
    public IReadOnlyList<ReservaListItem> Resultados { get; private set; } = [];
    public bool Truncado { get; private set; }
    public ConfigBloqueoCheck Config { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Areas = await Catalogo.AreasAsync(EmpresaMandanteId);
        Pabellones = await Catalogo.PabellonesAsync(CampamentoId);
        Articulos = await Catalogo.ArticulosEntregablesAsync(CampamentoId);
        if (F.AreaId > 0) Pasajeros = await Catalogo.PasajerosAsync(EmpresaMandanteId, F.AreaId);
        if (F.PabellonId > 0) Modulos = await Catalogo.ModulosAsync(F.PabellonId);
        if (F.ModuloId > 0) Habitaciones = await Catalogo.HabitacionesAsync(F.ModuloId);
        Config = await Catalogo.ConfigBloqueoCheckAsync();

        // No se busca al abrir la pantalla: Reservas tiene más de un millón de filas.
        if (!F.Buscar) return;

        var filtro = new ReservaFiltro
        {
            CampamentoId = CampamentoId, Id = F.Id, AreaId = F.AreaId, Origen = F.Origen ?? "", SolicitudId = F.SolicitudId,
            Estado = F.Estado ?? "", FechaReserva = F.FechaReserva, FechaLlegada = F.FechaLlegada, FechaSalida = F.FechaSalida,
            CheckIn = F.CheckIn, CheckOut = F.CheckOut, PasajeroId = F.PasajeroId, HabitacionId = F.HabitacionId,
            TieneAgua = F.TieneAgua ?? ""
        };
        (Resultados, Truncado) = await Reservas.BuscarAsync(filtro, Config);
    }

    /// <summary>Operación individual o masiva sobre reservas. Devuelve un resultado por reserva.</summary>
    public async Task<IActionResult> OnPostOperacionAsync([FromBody] OperacionRequest req)
    {
        if (req is null || !Operaciones.Contains(req.Operacion) || req.Ids is null || req.Ids.Length == 0)
            return BadRequest(L["Res_ErrInvalidRequest"].Value);
        if (req.Ids.Length > MaxIdsPorOperacion)
            return BadRequest(L["Res_ErrMaxIds", MaxIdsPorOperacion].Value);

        DateTime fecha = DateTime.Now;
        if (req.Operacion is "checkin" or "checkout")
        {
            if (!string.IsNullOrWhiteSpace(req.Fecha) && !DateTime.TryParse(req.Fecha, out fecha))
                return BadRequest(L["Res_ErrInvalidDate"].Value);
        }

        var resultados = new List<ResultadoOperacion>();
        foreach (var id in req.Ids.Distinct())
        {
            resultados.Add(req.Operacion switch
            {
                "checkin" => await Reservas.CheckInAsync(id, CampamentoId, fecha, UsuarioId),
                "checkout" => await Reservas.CheckOutAsync(id, CampamentoId, fecha, UsuarioId),
                "revertir" => await Reservas.RevertirAsync(id, CampamentoId, UsuarioId),
                "finalizar" => await Reservas.FinalizarAsync(id, CampamentoId, UsuarioId),
                "anular" => await Reservas.AnularAsync(id, CampamentoId, UsuarioId),
                "aguaAsigna" => await Reservas.AguaAsync(id, CampamentoId, true, UsuarioId),
                "aguaQuita" => await Reservas.AguaAsync(id, CampamentoId, false, UsuarioId),
                _ => await Reservas.RegistrarArticuloAsync(id, CampamentoId, req.ArticuloId, req.Cantidad, UsuarioId),
            });
        }
        return new JsonResult(resultados);
    }
}
