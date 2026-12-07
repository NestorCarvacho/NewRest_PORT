namespace SGH.Domain.Empresa.Interfaces;

public sealed record MatrizEmpresaFila(
    int EmpresaMandanteId,
    string EmpresaMandanteNombre,
    int AreaEmpresaContratistaId,
    string AreaNombre,
    string EmpresaContratatista,
    DateTime FechaCreacion,
    int UsuarioCreacionId);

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
