using System.Data;
using System.Data.Common;
using Dapper;
using SGH.Web.Models;

namespace SGH.Web.Data;

public interface IReservaRepository
{
    Task<(IReadOnlyList<ReservaListItem> Items, bool Truncado)> BuscarAsync(ReservaFiltro filtro, ConfigBloqueoCheck cfg);
    Task<ReservaDetalle?> ObtenerAsync(int id, int campamentoId);
    Task<IReadOnlyList<HabitacionDisponible>> HabitacionesDisponiblesAsync(int campamentoId, int empresaMandanteId, int pabellonId, int moduloId, DateTime llegada, DateTime? salida, int excluirReservaId);

    Task<(int Id, string Mensaje)> CrearAsync(ReservaNueva r, int usuarioId);
    Task<ResultadoOperacion> ActualizarAsync(int id, int campamentoId, ReservaCambios c, int usuarioId);

    Task<ResultadoOperacion> CheckInAsync(int id, int campamentoId, DateTime fecha, int usuarioId);
    Task<ResultadoOperacion> CheckOutAsync(int id, int campamentoId, DateTime fecha, int usuarioId);
    Task<ResultadoOperacion> RevertirAsync(int id, int campamentoId, int usuarioId);
    Task<ResultadoOperacion> FinalizarAsync(int id, int campamentoId, int usuarioId);
    Task<ResultadoOperacion> AnularAsync(int id, int campamentoId, int usuarioId);
    Task<ResultadoOperacion> AguaAsync(int id, int campamentoId, bool asigna, int usuarioId);

    Task<IReadOnlyList<ArticuloReserva>> ArticulosAsync(int reservaId, int campamentoId);
    Task<ResultadoOperacion> RegistrarArticuloAsync(int reservaId, int campamentoId, int articuloId, int cantidad, int usuarioId);
    Task<ResultadoOperacion> ActualizarArticuloAsync(int reservaId, int campamentoId, int registroId, int cantidad, int usuarioId);
}

/// <summary>
/// Reservas, check-in y check-out de la versión nueva. Toda la lógica de datos vive en los procedimientos
/// NV_RES_* (Database/002_sp_reservas.sql); aquí solo se invocan. Cada procedimiento de escritura valida
/// campamento y estado dentro de su propia transacción y devuelve ReservaId | Ok | Mensaje.
/// </summary>
public class ReservaRepository(IDbConnectionFactory db) : IReservaRepository
{
    private const int MaxFilas = 2000;
    private const int TimeoutSegundos = 60;

    private static CommandDefinition Sp(string nombre, object? param) =>
        new(nombre, param, commandType: CommandType.StoredProcedure, commandTimeout: TimeoutSegundos);

    // ───────────────────────── Consultas ─────────────────────────

    public async Task<(IReadOnlyList<ReservaListItem> Items, bool Truncado)> BuscarAsync(ReservaFiltro f, ConfigBloqueoCheck cfg)
    {
        using var cn = db.Create();
        var rows = (await cn.QueryAsync<ReservaListItem>(Sp("dbo.NV_RES_BuscarReservas", new
        {
            f.CampamentoId, f.Id, f.AreaId, f.Origen, f.SolicitudId, f.Estado,
            FechaReserva = f.FechaReserva?.Date, FechaLlegada = f.FechaLlegada?.Date, FechaSalida = f.FechaSalida?.Date,
            CheckIn = f.CheckIn?.Date, CheckOut = f.CheckOut?.Date,
            f.PasajeroId, f.HabitacionId, f.TieneAgua, Top = MaxFilas + 1
        }))).ToList();

        var truncado = rows.Count > MaxFilas;
        if (truncado) rows.RemoveAt(rows.Count - 1);

        var ahora = DateTime.Now;
        foreach (var r in rows)
        {
            r.CheckInAnticipado = DiasHasta(r.FechaLlegada, ahora) > cfg.DiasAntesLlegada;
            // Sin fecha de salida no se puede validar: se trata como anticipado (pide confirmación).
            r.CheckOutAnticipado = !r.FechaSalida.HasValue || DiasHasta(r.FechaSalida.Value, ahora) > cfg.DiasAntesSalida;
        }
        return (rows, truncado);
    }

    // Misma cuenta que la web anterior: días enteros (truncados) entre hoy y la fecha, más uno.
    private static double DiasHasta(DateTime fecha, DateTime ahora) => Math.Truncate((fecha.Date - ahora).TotalDays) + 1;

    public async Task<ReservaDetalle?> ObtenerAsync(int id, int campamentoId)
    {
        using var cn = db.Create();
        return await cn.QueryFirstOrDefaultAsync<ReservaDetalle>(Sp("dbo.NV_RES_ObtieneReserva", new { Id = id, CampamentoId = campamentoId }));
    }

    public async Task<IReadOnlyList<HabitacionDisponible>> HabitacionesDisponiblesAsync(
        int campamentoId, int empresaMandanteId, int pabellonId, int moduloId, DateTime llegada, DateTime? salida, int excluirReservaId)
    {
        using var cn = db.Create();
        return (await cn.QueryAsync<HabitacionDisponible>(Sp("dbo.NV_RES_HabitacionesDisponibles", new
        {
            CampamentoId = campamentoId, EmpresaMandanteId = empresaMandanteId, PabellonId = pabellonId, ModuloId = moduloId,
            FechaLlegada = llegada.Date, FechaSalida = salida?.Date, ExcluirReservaId = excluirReservaId
        }))).ToList();
    }

    // ───────────────────────── Alta y edición ─────────────────────────

    public async Task<(int Id, string Mensaje)> CrearAsync(ReservaNueva r, int usuarioId)
    {
        var res = await EjecutaAsync(Sp("dbo.NV_RES_CreaReserva", new
        {
            r.CampamentoId, r.EmpresaMandanteId, AreaId = r.AreaEmpresaContratistaId,
            FechaLlegada = r.FechaLlegada.Date, FechaSalida = r.FechaSalida?.Date, r.TurnoId, r.PasajeroId,
            r.Observacion, r.TieneAgua, UsuarioId = usuarioId
        }));
        return (res.Ok ? res.ReservaId : 0, res.Mensaje);
    }

    public Task<ResultadoOperacion> ActualizarAsync(int id, int campamentoId, ReservaCambios c, int usuarioId) =>
        EjecutaAsync(Sp("dbo.NV_RES_ActualizaReserva", new
        {
            ReservaId = id, CampamentoId = campamentoId, c.PasajeroId, c.HabitacionId, c.TieneAgua, c.Observacion, c.Asignar, UsuarioId = usuarioId
        }));

    // ───────────────────────── Check-in / check-out y estados ─────────────────────────

    public Task<ResultadoOperacion> CheckInAsync(int id, int campamentoId, DateTime fecha, int usuarioId) =>
        EjecutaAsync(Sp("dbo.NV_RES_RealizaCheck", new { ReservaId = id, CampamentoId = campamentoId, Fecha = fecha, UsuarioId = usuarioId, Operacion = "I" }), id);

    public Task<ResultadoOperacion> CheckOutAsync(int id, int campamentoId, DateTime fecha, int usuarioId) =>
        EjecutaAsync(Sp("dbo.NV_RES_RealizaCheck", new { ReservaId = id, CampamentoId = campamentoId, Fecha = fecha, UsuarioId = usuarioId, Operacion = "O" }), id);

    public Task<ResultadoOperacion> RevertirAsync(int id, int campamentoId, int usuarioId) =>
        EjecutaAsync(Sp("dbo.NV_RES_RevierteCheck", new { ReservaId = id, CampamentoId = campamentoId, UsuarioId = usuarioId }), id);

    public Task<ResultadoOperacion> FinalizarAsync(int id, int campamentoId, int usuarioId) =>
        EjecutaAsync(Sp("dbo.NV_RES_FinalizaReserva", new { ReservaId = id, CampamentoId = campamentoId, UsuarioId = usuarioId }), id);

    public Task<ResultadoOperacion> AnularAsync(int id, int campamentoId, int usuarioId) =>
        EjecutaAsync(Sp("dbo.NV_RES_AnulaReserva", new { ReservaId = id, CampamentoId = campamentoId, UsuarioId = usuarioId }), id);

    public Task<ResultadoOperacion> AguaAsync(int id, int campamentoId, bool asigna, int usuarioId) =>
        EjecutaAsync(Sp("dbo.NV_RES_AsignaAgua", new { ReservaId = id, CampamentoId = campamentoId, Asigna = asigna, UsuarioId = usuarioId }), id);

    // ───────────────────────── Artículos de la reserva ─────────────────────────

    public async Task<IReadOnlyList<ArticuloReserva>> ArticulosAsync(int reservaId, int campamentoId)
    {
        using var cn = db.Create();
        return (await cn.QueryAsync<ArticuloReserva>(Sp("dbo.NV_RES_ObtieneArticulosReserva", new { ReservaId = reservaId, CampamentoId = campamentoId }))).ToList();
    }

    public Task<ResultadoOperacion> RegistrarArticuloAsync(int reservaId, int campamentoId, int articuloId, int cantidad, int usuarioId) =>
        EjecutaAsync(Sp("dbo.NV_RES_RegistraArticuloReserva", new
        {
            ReservaId = reservaId, CampamentoId = campamentoId, ArticuloId = articuloId, Cantidad = cantidad, UsuarioId = usuarioId
        }), reservaId);

    public Task<ResultadoOperacion> ActualizarArticuloAsync(int reservaId, int campamentoId, int registroId, int cantidad, int usuarioId) =>
        EjecutaAsync(Sp("dbo.NV_RES_ActualizaArticuloReserva", new
        {
            ReservaId = reservaId, CampamentoId = campamentoId, RegistroId = registroId, Cantidad = cantidad, UsuarioId = usuarioId
        }), reservaId);

    // ───────────────────────── Utilitarios ─────────────────────────

    private sealed class FilaResultado
    {
        public int ReservaId { get; set; }
        public bool Ok { get; set; }
        public string Mensaje { get; set; } = "";
    }

    /// <summary>Ejecuta un procedimiento de escritura que devuelve ReservaId | Ok | Mensaje.</summary>
    private async Task<ResultadoOperacion> EjecutaAsync(CommandDefinition cmd, int reservaId = 0)
    {
        try
        {
            using var cn = db.Create();
            var fila = await cn.QueryFirstOrDefaultAsync<FilaResultado>(cmd);
            return fila is null
                ? new ResultadoOperacion(reservaId, false, "El procedimiento no devolvió resultado.")
                : new ResultadoOperacion(fila.ReservaId != 0 ? fila.ReservaId : reservaId, fila.Ok, fila.Mensaje);
        }
        catch (DbException ex)
        {
            return new ResultadoOperacion(reservaId, false, "Error de base de datos: " + ex.Message);
        }
    }
}
