namespace SGH.Domain.MaestrosOperativos;

public sealed record Precio(
    int Id,
    decimal PrecioAlojamiento,
    bool AlojamientoActivo,
    decimal PrecioLavadoSabana,
    bool LavadoSabanasActivo,
    decimal PrecioJabon,
    bool JabonActivo,
    decimal PrecioShampoo,
    bool ShampooActivo,
    decimal PrecioLavadoToalla,
    bool LavadoToallaActivo);

public interface IAdministracionPrecios
{
    Task<IReadOnlyList<Precio>> ListarAsync(int empresaMandanteId, CancellationToken cancellationToken);
    Task<Precio?> ObtenerAsync(int id, int empresaMandanteId, CancellationToken cancellationToken);
    Task ActualizarAsync(Precio precio, int empresaMandanteId, CancellationToken cancellationToken);
}
