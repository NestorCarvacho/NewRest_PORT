namespace SGH.Domain.Inventario.Interfaces;

public interface IInventarioRepository
{
    Task<IReadOnlyList<ItemInventario>> ListarItemsAsync(int empresaMandanteId, int standardHabitacionId, bool incluirInactivos, CancellationToken ct);
    Task<ResultadoInventario> GuardarItemAsync(int id, string nombre, int empresaMandanteId, int standardHabitacionId, int usuarioId, bool activo, CancellationToken ct);
    Task<ResultadoInventario> EliminarItemAsync(int id, int empresaMandanteId, int standardHabitacionId, CancellationToken ct);
    Task<IReadOnlyList<InventarioListado>> ListarAsync(FiltroInventario filtro, CancellationToken ct);
    Task<InventarioDetalle?> ObtenerAsync(int id, int campamentoId, CancellationToken ct);
    Task<IReadOnlyList<InventarioListado>> ListarMiosAsync(int campamentoId, int usuarioId, CancellationToken ct);
    Task<ResultadoInventario> GuardarAsync(NuevoInventario inventario, CancellationToken ct);
    Task<ResultadoInventario> ActualizarAsync(int id, NuevoInventario inventario, CancellationToken ct);
    Task<ResultadoInventario> EliminarAsync(int id, int campamentoId, CancellationToken ct);
    Task<HabitacionInventarioQr?> ObtenerHabitacionQrAsync(int habitacionId, int campamentoId, int empresaMandanteId, CancellationToken ct);
    Task<bool> HabitacionActivaEnCampamentoAsync(int habitacionId, int campamentoId, CancellationToken ct);
    Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> ObtenerInformeAsync(
        int empresaMandanteId, int standardHabitacionId, DateTime? fecha, CancellationToken ct);
}

public sealed record ItemInventario(int Id, string Nombre, bool IsActive);
public sealed record InventarioListado(int Id, int HabitacionId, string Habitacion, DateTime Fecha, string Usuario);
public sealed record DetalleInventarioItem(int ItemInventarioId, string Nombre, bool Valor, string? Observacion);
public sealed record InventarioDetalle(int Id, int HabitacionId, string Habitacion, DateTime Fecha, string Usuario, IReadOnlyList<DetalleInventarioItem> Items);
public sealed record FiltroInventario(int CampamentoId, int? ModuloId, int? PisoId, int? HabitacionId, DateTime? Fecha);
public sealed record NuevoInventario(int UsuarioId, int CampamentoId, int EmpresaMandanteId, int HabitacionId, DateTime Fecha, IReadOnlyList<DetalleInventario> Detalle);
public sealed record ResultadoInventario(bool Exito, string Mensaje, int Id = 0);
public sealed record HabitacionInventarioQr(int Id, string Habitacion, string Modulo, string Piso, int StandardHabitacionId);
