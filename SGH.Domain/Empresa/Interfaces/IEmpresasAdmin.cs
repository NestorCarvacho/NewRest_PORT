namespace SGH.Domain.Empresa.Interfaces;

public sealed record EmpresaFila(
    int Id,
    string? Rut,
    string Nombre,
    int TipoEmpresaTabla,
    string? TipoEmpresa,
    string? TipoNombre,
    int? UnidadNegocioId,
    string? UnidadNegocioNombre,
    int? EmpresaMandanteId,
    string? Email,
    string? Telefono,
    string? Contrato,
    bool IsActive,
    int MineraId);

public sealed record EmpresaDetalle(
    int Id,
    string? Rut,
    string Nombre,
    int TipoEmpresaTabla,
    string? TipoEmpresa,
    string? TipoNombre,
    int? UnidadNegocioId,
    string? UnidadNegocioNombre,
    int? EmpresaMandanteId,
    string? Email,
    string? Telefono,
    string? Contrato,
    bool IsActive,
    int MineraId);

public sealed record EmpresaGuardar(
    int Id,
    string Rut,
    string Nombre,
    int TipoEmpresaTabla,
    string TipoEmpresa,
    int? UnidadNegocioId,
    int EmpresaMandanteId,
    int MineraId,
    string? Email,
    string? Telefono,
    string? Contrato,
    bool IsActive,
    int UsuarioId);

public interface IConsultaEmpresasAdmin
{
    Task<int> ResolverMineraIdAsync(int empresaMandanteId, CancellationToken cancellationToken);

    Task<IReadOnlyList<EmpresaFila>> ListarAsync(
        int mineraId,
        string? rut,
        string? nombre,
        string? tipoEmpresa,
        string? email,
        string? telefono,
        bool? soloActivos,
        CancellationToken cancellationToken);

    Task<EmpresaDetalle?> ObtenerAsync(int id, int mineraId, CancellationToken cancellationToken);
}

public interface IComandoEmpresasAdmin
{
    Task<(bool Ok, string? Mensaje, int? Id)> GuardarAsync(EmpresaGuardar datos, CancellationToken cancellationToken);

    Task<(bool Ok, string? Mensaje)> EliminarAsync(int id, int mineraId, int usuarioId, CancellationToken cancellationToken);
}