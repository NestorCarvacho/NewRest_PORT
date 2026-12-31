using System.Data;
using System.Text.Json;
using Dapper;
using SGH.Domain.Inventario;
using SGH.Domain.Inventario.Interfaces;
using SGH.Infrastructure.Persistence;

namespace SGH.Infrastructure.Inventario;

public sealed class InventarioRepository(IFabricaConexionSql fabrica) : IInventarioRepository
{
    public async Task<IReadOnlyList<ItemInventario>> ListarItemsAsync(int empresaMandanteId, int standardHabitacionId, bool incluirInactivos, CancellationToken ct)
    {
        using var db = fabrica.Crear();
        return (await db.QueryAsync<ItemInventario>(
            new CommandDefinition("he_sp_item_inventario_listar", new { EmpresaMandanteId = empresaMandanteId, StandardHabitacionId = standardHabitacionId, IncluirInactivos = incluirInactivos },
                commandType: CommandType.StoredProcedure, cancellationToken: ct))).AsList();
    }

    public async Task<ResultadoInventario> GuardarItemAsync(int id, string nombre, int empresaMandanteId, int standardHabitacionId, int usuarioId, bool activo, CancellationToken ct)
    {
        using var db = fabrica.Crear();
        var fila = await db.QuerySingleOrDefaultAsync<ResultadoFila>(new CommandDefinition(
            "he_sp_item_inventario_guardar",
            new { Id = id, Nombre = nombre, EmpresaMandanteId = empresaMandanteId, StandardHabitacionId = standardHabitacionId, UsuarioId = usuarioId, IsActive = activo },
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return fila is null ? new(false, "No se pudo guardar el ítem.") : new(fila.Resultado, fila.Mensaje ?? string.Empty, fila.Id);
    }

    public async Task<ResultadoInventario> EliminarItemAsync(int id, int empresaMandanteId, int standardHabitacionId, CancellationToken ct)
    {
        using var db = fabrica.Crear();
        var fila = await db.QuerySingleOrDefaultAsync<ResultadoFila>(new CommandDefinition(
            "he_sp_item_inventario_eliminar",
            new { Id = id, EmpresaMandanteId = empresaMandanteId, StandardHabitacionId = standardHabitacionId },
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return fila is null ? new(false, "No se encontró el ítem.") : new(fila.Resultado, fila.Mensaje ?? string.Empty, fila.Id);
    }

    public async Task<IReadOnlyList<InventarioListado>> ListarAsync(FiltroInventario filtro, CancellationToken ct)
    {
        using var db = fabrica.Crear();
        return (await db.QueryAsync<InventarioListado>(
            new CommandDefinition("he_sp_inventario_listar", new
            {
                filtro.CampamentoId, filtro.ModuloId, filtro.PisoId, filtro.HabitacionId, filtro.Fecha
            }, commandType: CommandType.StoredProcedure, cancellationToken: ct))).AsList();
    }

    public async Task<InventarioDetalle?> ObtenerAsync(int id, int campamentoId, CancellationToken ct)
    {
        using var db = fabrica.Crear();
        using var resultados = await db.QueryMultipleAsync(new CommandDefinition(
            "he_sp_inventario_obtener", new { Id = id, CampamentoId = campamentoId },
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
        var cabecera = await resultados.ReadSingleOrDefaultAsync<Cabecera>();
        if (cabecera is null) return null;
        var items = (await resultados.ReadAsync<DetalleInventarioItem>()).AsList();
        return new InventarioDetalle(cabecera.Id, cabecera.HabitacionId, cabecera.Habitacion,
            cabecera.Fecha, cabecera.Usuario, items);
    }

    public async Task<IReadOnlyList<InventarioListado>> ListarMiosAsync(int campamentoId, int usuarioId, CancellationToken ct)
    {
        using var db = fabrica.Crear();
        return (await db.QueryAsync<InventarioListado>(new CommandDefinition(
            "he_sp_inventario_mis_listar", new { CampamentoId = campamentoId, UsuarioId = usuarioId },
            commandType: CommandType.StoredProcedure, cancellationToken: ct))).AsList();
    }

    public Task<ResultadoInventario> GuardarAsync(NuevoInventario inventario, CancellationToken ct) =>
        GuardarAsync(0, inventario, ct);

    public Task<ResultadoInventario> ActualizarAsync(int id, NuevoInventario inventario, CancellationToken ct) =>
        GuardarAsync(id, inventario, ct);

    private async Task<ResultadoInventario> GuardarAsync(int id, NuevoInventario inventario, CancellationToken ct)
    {
        using var db = fabrica.Crear();
        var fila = await db.QuerySingleOrDefaultAsync<ResultadoFila>(new CommandDefinition(
            "he_sp_inventario_guardar", new
            {
                Id = id, inventario.UsuarioId, inventario.CampamentoId, inventario.EmpresaMandanteId,
                inventario.HabitacionId, inventario.Fecha,
                DetalleJson = JsonSerializer.Serialize(inventario.Detalle)
            }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return fila is null ? new(false, "No se pudo guardar el inventario.") : new(fila.Resultado, fila.Mensaje ?? string.Empty, fila.Id);
    }

    public async Task<ResultadoInventario> EliminarAsync(int id, int campamentoId, CancellationToken ct)
    {
        using var db = fabrica.Crear();
        var fila = await db.QuerySingleOrDefaultAsync<ResultadoFila>(new CommandDefinition(
            "he_sp_inventario_eliminar", new { Id = id, CampamentoId = campamentoId },
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return fila is null ? new(false, "No se encontró el inventario.") : new(fila.Resultado, fila.Mensaje ?? string.Empty, fila.Id);
    }

    public async Task<HabitacionInventarioQr?> ObtenerHabitacionQrAsync(int habitacionId, int campamentoId, int empresaMandanteId, CancellationToken ct)
    {
        using var db = fabrica.Crear();
        return await db.QuerySingleOrDefaultAsync<HabitacionInventarioQr>(new CommandDefinition(
            "he_sp_inventario_habitacion_qr", new { HabitacionId = habitacionId, CampamentoId = campamentoId, EmpresaMandanteId = empresaMandanteId },
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<bool> HabitacionActivaEnCampamentoAsync(int habitacionId, int campamentoId, CancellationToken ct)
    {
        using var db = fabrica.Crear();
        const string sql = """
            SELECT TOP (1) 1
            FROM dbo.Habitaciones h WITH (NOLOCK)
            INNER JOIN dbo.Modulos m WITH (NOLOCK) ON m.Id = h.ModuloId
            INNER JOIN dbo.Pabellones p WITH (NOLOCK) ON p.Id = m.PabellonId
            WHERE h.Id = @HabitacionId AND h.IsActive = 1 AND p.CampamentoId = @CampamentoId
            """;
        return await db.ExecuteScalarAsync<int?>(new CommandDefinition(
            sql, new { HabitacionId = habitacionId, CampamentoId = campamentoId }, cancellationToken: ct)) == 1;
    }

    public async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> ObtenerInformeAsync(
        int empresaMandanteId, int standardHabitacionId, DateTime? fecha, CancellationToken ct)
    {
        using var db = fabrica.Crear();
        var filas = await db.QueryAsync(new CommandDefinition(
            "INF_Inventario",
            new
            {
                Fecha = fecha,
                StandardHabitacion = standardHabitacionId,
                EmpresaMandante = empresaMandanteId
            },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
        return filas.Select(fila =>
            (IReadOnlyDictionary<string, object?>)((IDictionary<string, object>)fila)
            .ToDictionary(par => par.Key, par => (object?)par.Value, StringComparer.OrdinalIgnoreCase))
            .ToArray();
    }

    private sealed record ResultadoFila(bool Resultado, string? Mensaje, int Id);
    private sealed record Cabecera(int Id, int HabitacionId, string Habitacion, DateTime Fecha, string Usuario);
}
