namespace SGH.Domain.Inventario;

public static class ReglasInventario
{
    public const int MaxNombreItem = 50;
    public const int MaxObservacion = 200;

    public static string? ValidarItem(string? nombre) =>
        string.IsNullOrWhiteSpace(nombre) ? "Ingrese el nombre del ítem." :
        nombre.Trim().Length > MaxNombreItem ? "El nombre del ítem no puede superar 50 caracteres." : null;

    public static string? ValidarDetalle(IReadOnlyCollection<DetalleInventario> detalle)
    {
        if (detalle.Count == 0)
            return "Seleccione al menos un ítem de inventario.";
        return detalle.Any(x => x.ItemInventarioId <= 0 || x.Observacion?.Length > MaxObservacion)
            ? "Revise los ítems y observaciones del inventario."
            : null;
    }
}

public sealed record DetalleInventario(int ItemInventarioId, bool Valor, string? Observacion);
