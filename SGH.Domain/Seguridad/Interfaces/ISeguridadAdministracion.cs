namespace SGH.Domain.Seguridad.Interfaces;

public sealed record UsuarioAdminListado(
    int Id,
    string Rut,
    string Nombre,
    string Apellidos,
    int PerfilId,
    string? PerfilNombre,
    int EmpresaMandanteId,
    bool IsActive);

public sealed record UsuarioAdminDetalle(
    int Id,
    string Rut,
    string Nombre,
    string Apellidos,
    int PerfilId,
    int EmpresaMandanteId,
    bool IsActive);

public sealed record UsuarioAdminGuardar(
    int? Id,
    string Rut,
    string Nombre,
    string Apellidos,
    int PerfilId,
    int EmpresaMandanteId,
    bool IsActive,
    string? PasswordHash,
    int UsuarioSesionId);

public sealed record ListadoUsuariosPaginado(
    IReadOnlyList<UsuarioAdminListado> Filas,
    int TotalRegistros,
    int Pagina,
    int TamanoPagina);

public sealed record FiltroListadoUsuariosAdmin(
    int EmpresaMandanteId,
    string? Texto,
    string? Rut,
    bool SoloActivos,
    int Pagina,
    int TamanoPagina,
    int? PerfilId = null,
    int? UsuarioId = null,
    string? OrdenColumna = null,
    bool OrdenAscendente = true);

public sealed record PerfilListado(int Id, string Nombre, string Descripcion, bool IsActive, int? MineraId);

public sealed record PerfilDetalle(int Id, string Nombre, string Descripcion, bool IsActive, int? MineraId);

public sealed record PerfilGuardar(int? Id, string Nombre, string Descripcion, bool IsActive, int? MineraId, int UsuarioSesionId);

public sealed record PerfilUsuarioListado(
    int Id,
    int UsuarioId,
    string UsuarioRut,
    string UsuarioNombre,
    string UsuarioApellidos,
    int PerfilId,
    string PerfilNombre,
    int CampamentoId,
    int EmpresaMandanteId,
    bool IsActive);

public sealed record PerfilUsuarioGuardar(
    int? Id,
    int UsuarioId,
    int PerfilId,
    int CampamentoId,
    int EmpresaMandanteId,
    bool IsActive,
    int UsuarioSesionId);

public sealed record MenuAdminListado(
    int Id,
    string Nombre,
    string Link,
    int? PadreId,
    string Ubicacion,
    int Orden,
    string? Icono,
    bool IsActive);

public sealed record MenuAdminGuardar(
    int? Id,
    string Nombre,
    string Link,
    int? PadreId,
    string Ubicacion,
    int Orden,
    string? Icono,
    bool IsActive,
    int UsuarioSesionId);

public sealed record MenuPerfilFila(int PerfilId, int MenuId, string MenuNombre, string Link);

public sealed record PoliticaListado(int Id, string Nombre, string Version, bool IsActive);

public sealed record PoliticaDetalle(int Id, string Nombre, string Version, string Texto, bool IsActive);

public sealed record PoliticaGuardar(int? Id, string Nombre, string Version, string Texto, bool IsActive, int UsuarioSesionId);

public interface IConsultaUsuariosAdmin
{
    Task<ListadoUsuariosPaginado> ListarAsync(FiltroListadoUsuariosAdmin filtro, CancellationToken cancellationToken);
    Task<UsuarioAdminDetalle?> ObtenerAsync(int id, int empresaMandanteId, CancellationToken cancellationToken);
}

public interface IComandoUsuariosAdmin
{
    Task<int> GuardarAsync(UsuarioAdminGuardar datos, CancellationToken cancellationToken);
}

public interface IConsultaPerfilesAdmin
{
    Task<IReadOnlyList<PerfilListado>> ListarAsync(int empresaMandanteId, bool soloActivos, CancellationToken cancellationToken);
    Task<PerfilDetalle?> ObtenerAsync(int id, CancellationToken cancellationToken);
}

public interface IComandoPerfilesAdmin
{
    Task<int> GuardarAsync(PerfilGuardar datos, CancellationToken cancellationToken);
}

public interface IConsultaPerfilesUsuarioAdmin
{
    Task<IReadOnlyList<PerfilUsuarioListado>> ListarAsync(
        int empresaMandanteId,
        int? usuarioId,
        int? campamentoId,
        bool soloActivos,
        CancellationToken cancellationToken);
}

public interface IComandoPerfilesUsuarioAdmin
{
    Task<int> GuardarAsync(PerfilUsuarioGuardar datos, CancellationToken cancellationToken);
}

public interface IConsultaMenusAdmin
{
    Task<IReadOnlyList<MenuAdminListado>> ListarAsync(bool soloActivos, CancellationToken cancellationToken);
    Task<MenuAdminListado?> ObtenerAsync(int id, CancellationToken cancellationToken);
    Task<IReadOnlyList<MenuPerfilFila>> ListarPorPerfilAsync(int perfilId, CancellationToken cancellationToken);
}

public interface IComandoMenusAdmin
{
    Task<int> GuardarMenuAsync(MenuAdminGuardar datos, CancellationToken cancellationToken);
    Task AgregarMenuPerfilAsync(int perfilId, int menuId, int usuarioId, CancellationToken cancellationToken);
    Task<int> QuitarMenuPerfilAsync(int perfilId, int menuId, CancellationToken cancellationToken);
}

public interface IConsultaPoliticasAdmin
{
    Task<IReadOnlyList<PoliticaListado>> ListarAsync(CancellationToken cancellationToken);
    Task<PoliticaDetalle?> ObtenerAsync(int id, CancellationToken cancellationToken);
}

public interface IComandoPoliticasAdmin
{
    Task<int> GuardarAsync(PoliticaGuardar datos, CancellationToken cancellationToken);
}

public sealed record CampamentoOpcion(int Id, string Nombre, int EmpresaMandanteId);

public interface IConsultaCampamentosAdmin
{
    Task<IReadOnlyList<CampamentoOpcion>> ListarAsync(int empresaMandanteId, CancellationToken cancellationToken);
}