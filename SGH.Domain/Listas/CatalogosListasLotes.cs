namespace SGH.Domain.Listas;

/// <summary>
/// Agrupación de <c>IdTabla</c> para tickets SGH 2.1.1 (ver <c>maestros-listas-inventario.md</c>).
/// </summary>
public static class CatalogosListasLotes
{
    public static readonly int[] Lote2_1_1a = [1, 5, 6, 7, 8, 17];

    public static readonly IReadOnlyDictionary<int, string> NombresCortos = new Dictionary<int, string>
    {
        [1] = "Estados solicitud alojamiento",
        [5] = "Origen reserva",
        [6] = "Estados reserva",
        [7] = "Estados cama",
        [8] = "Estados habitación",
        [17] = "Estados solicitud empresa"
    };

    public static string? NombreCorto(int idTabla) =>
        NombresCortos.TryGetValue(idTabla, out var nombre) ? nombre : null;
}