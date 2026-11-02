using System.Data;
using Dapper;
using SGH.Web.Models;

namespace SGH.Web.Data;

/// <summary>Listas para los combos de reservas (solo lectura). Todo vía procedimientos NV_RES_*.</summary>
public interface IReservaCatalogoRepository
{
    Task<IReadOnlyList<AreaContratistaItem>> AreasAsync(int empresaMandanteId);
    Task<IReadOnlyList<PasajeroItem>> PasajerosAsync(int empresaMandanteId, int areaId);
    Task<IReadOnlyList<TurnoItem>> TurnosAsync(int empresaMandanteId);
    Task<IReadOnlyList<ComboItem>> PabellonesAsync(int campamentoId);
    Task<IReadOnlyList<ComboItem>> ModulosAsync(int pabellonId);
    Task<IReadOnlyList<ComboItem>> HabitacionesAsync(int moduloId);
    Task<ConfigBloqueoCheck> ConfigBloqueoCheckAsync();
    Task<IReadOnlyList<ArticuloItem>> ArticulosEntregablesAsync(int campamentoId);
}

public class ReservaCatalogoRepository(IDbConnectionFactory db) : IReservaCatalogoRepository
{
    private async Task<IReadOnlyList<T>> ListaAsync<T>(string sp, object? param = null)
    {
        using var cn = db.Create();
        return (await cn.QueryAsync<T>(sp, param, commandType: CommandType.StoredProcedure)).ToList();
    }

    public Task<IReadOnlyList<AreaContratistaItem>> AreasAsync(int empresaMandanteId) =>
        ListaAsync<AreaContratistaItem>("dbo.NV_RES_ObtieneAreas", new { EmpresaMandanteId = empresaMandanteId });

    public Task<IReadOnlyList<PasajeroItem>> PasajerosAsync(int empresaMandanteId, int areaId) =>
        ListaAsync<PasajeroItem>("dbo.NV_RES_ObtienePasajeros", new { EmpresaMandanteId = empresaMandanteId, AreaId = areaId });

    public Task<IReadOnlyList<TurnoItem>> TurnosAsync(int empresaMandanteId) =>
        ListaAsync<TurnoItem>("dbo.NV_RES_ObtieneTurnos", new { EmpresaMandanteId = empresaMandanteId });

    public Task<IReadOnlyList<ComboItem>> PabellonesAsync(int campamentoId) =>
        ListaAsync<ComboItem>("dbo.NV_RES_ObtienePabellones", new { CampamentoId = campamentoId });

    public Task<IReadOnlyList<ComboItem>> ModulosAsync(int pabellonId) =>
        ListaAsync<ComboItem>("dbo.NV_RES_ObtieneModulos", new { PabellonId = pabellonId });

    public Task<IReadOnlyList<ComboItem>> HabitacionesAsync(int moduloId) =>
        ListaAsync<ComboItem>("dbo.NV_RES_ObtieneHabitaciones", new { ModuloId = moduloId });

    public Task<IReadOnlyList<ArticuloItem>> ArticulosEntregablesAsync(int campamentoId) =>
        ListaAsync<ArticuloItem>("dbo.NV_RES_ObtieneArticulosEntregables", new { CampamentoId = campamentoId });

    public async Task<ConfigBloqueoCheck> ConfigBloqueoCheckAsync()
    {
        // Listas, tabla 32: el valor está en Descripcion. Si falta, rigen los valores por defecto (2 y 3 días).
        var cfg = new ConfigBloqueoCheck();
        foreach (var r in await ListaAsync<ListaRow>("dbo.NV_RES_ObtieneConfigBloqueo"))
        {
            if (!int.TryParse(r.Descripcion, out var dias)) continue;
            if (r.Valor1 == "DiasAntesLlegada") cfg.DiasAntesLlegada = dias;
            else if (r.Valor1 == "DiasAntesSalida") cfg.DiasAntesSalida = dias;
        }
        return cfg;
    }
}

internal class ListaRow
{
    public string Valor1 { get; set; } = "";
    public string Descripcion { get; set; } = "";
}
