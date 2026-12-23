namespace SGH.Domain.Empresa.Interfaces;

public sealed class MatrizEmpresaFila
{
    public int EmpresaMandanteId { get; set; }
    public string EmpresaMandanteNombre { get; set; } = string.Empty;
    public int AreaEmpresaContratistaId { get; set; }
    public string AreaNombre { get; set; } = string.Empty;
    public string EmpresaContratatista { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public int UsuarioCreacionId { get; set; }
}

public sealed record MatrizEmpresaGuardar(
    int EmpresaMandanteId,
    int AreaEmpresaContratistaId,
    int MineraId,
    int UsuarioId);

public interface IConsultaMatrizEmpresasAdmin
{
    Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatrizEmpresaFila>> ListarAsync(
        int mineraId,
        int? empresaMandanteId = null,
        CancellationToken cancellationToken = default);

    Task<MatrizEmpresaFila?> ObtenerAsync(
        int empresaMandanteId,
        int areaEmpresaContratistaId,
        int mineraId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<dynamic>> ListarEmpresasMandanteAsync(int mineraId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<dynamic>> ListarAreasAsync(int mineraId, CancellationToken cancellationToken = default);
}

public interface IComandoMatrizEmpresasAdmin
{
    Task<(bool Ok, string? Mensaje, int? Id)> CrearAsync(
        MatrizEmpresaGuardar datos,
        CancellationToken cancellationToken = default);

    Task<(bool Ok, string? Mensaje)> EliminarAsync(
        int empresaMandanteId,
        int areaEmpresaContratistaId,
        int mineraId,
        CancellationToken cancellationToken = default);
}
