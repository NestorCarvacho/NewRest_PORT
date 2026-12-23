namespace SGH.Domain.Listas.Interfaces;

public sealed record ListaCatalogoCabecera(int IdTabla, string? Tipo, string? Descripcion, string? Valor1);

public sealed record ListaItemFila(
    int IdTabla,
    string Tipo,
    string Descripcion,
    string Valor1,
    int Orden,
    bool IsEditable,
    int? MineraId);

public sealed record ListaItemGuardar(
    int Id,
    int IdTabla,
    string Descripcion,
    string Valor1,
    int Orden,
    int MineraId,
    int UsuarioId);

public sealed record ListaItemEliminar(
    int IdTabla,
    string Valor1,
    int MineraId,
    int UsuarioId);

public interface IConsultaListasMaestras
{
    Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ListaCatalogoCabecera>> ListarCatalogosAsync(
        int mineraId,
        bool soloConDetalleEditable,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<ListaItemFila>> ListarItemsAsync(int mineraId, int idTabla, CancellationToken cancellationToken);

    Task<ListaItemFila?> ObtenerItemAsync(
        int mineraId,
        int idTabla,
        string tipo,
        string valor1,
        CancellationToken cancellationToken);
}

public interface IComandoListasMaestras
{
    Task<(bool Ok, string? Mensaje)> GuardarItemAsync(ListaItemGuardar datos, CancellationToken cancellationToken);

    Task<(bool Ok, string? Mensaje)> EliminarItemAsync(ListaItemEliminar datos, CancellationToken cancellationToken);
}