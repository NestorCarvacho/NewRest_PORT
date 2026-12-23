using System.Data;
using Dapper;
using SGH.Domain.Catalogo;
using SGH.Infrastructure.Persistence;

namespace SGH.Infrastructure.Catalogo;

public sealed class AdministracionCatalogos(IFabricaConexionSql fabrica) : IAdministracionCatalogos
{
    public async Task<IReadOnlyList<GrupoArticulo>> ListarGruposAsync(
        int campamentoId, int mandanteId, int usuarioId, int? activo, CancellationToken ct)
    {
        var filas = await ListarAsync<GrupoArticuloFila>("GRP_GrupoArticulosObtienePorCampamento",
            new { CampamentoId = campamentoId, IsActive = activo }, ct);
        return filas.Select(Mapear).ToArray();
    }

    public async Task<GrupoArticulo?> ObtenerGrupoAsync(int id, int campamentoId, int mandanteId, int usuarioId, CancellationToken ct)
    {
        var fila = await ObtenerAsync<GrupoArticuloFila>("GRP_GrupoArticulosById", new { Id = id }, ct);
        var grupo = fila is null ? null : Mapear(fila);
        return grupo?.CampamentoId == campamentoId ? grupo : null;
    }

    public async Task<IReadOnlyList<Articulo>> ListarArticulosAsync(
        int grupoId, int campamentoId, int mandanteId, int usuarioId, int? activo, CancellationToken ct)
    {
        if (await ObtenerGrupoAsync(grupoId, campamentoId, mandanteId, usuarioId, ct) is null)
            return [];

        var filas = await ListarAsync<ArticuloFila>("ART_ArticulosPorCampamentoAndGrupoArticulos",
            new { CampamentoId = campamentoId, GrupoId = grupoId, IsActive = activo }, ct);
        return filas.Select(Mapear).ToArray();
    }

    public async Task<Articulo?> ObtenerArticuloAsync(int id, int campamentoId, int mandanteId, int usuarioId, CancellationToken ct)
    {
        var fila = await ObtenerAsync<ArticuloFila>("ART_ArticulosById", new { Id = id }, ct);
        var articulo = fila is null ? null : Mapear(fila);
        if (articulo is null)
            return null;

        return await ObtenerGrupoAsync(articulo.GrupoId, campamentoId, mandanteId, usuarioId, ct) is null
            ? null
            : articulo;
    }

    public async Task<IReadOnlyList<EstadoArticulo>> ListarEstadosAsync(
        int articuloId, int campamentoId, int mandanteId, int usuarioId, int? activo, CancellationToken ct)
    {
        if (await ObtenerArticuloAsync(articuloId, campamentoId, mandanteId, usuarioId, ct) is null)
            return [];

        var filas = await ListarAsync<EstadoArticuloFila>("ESTART_EstadosArticuloObtienePorArticulo",
            new { ArticuloId = articuloId, IsActive = activo }, ct);
        return filas.Select(Mapear).ToArray();
    }

    public async Task<EstadoArticulo?> ObtenerEstadoAsync(int id, int campamentoId, int mandanteId, int usuarioId, CancellationToken ct)
    {
        var fila = await ObtenerAsync<EstadoArticuloFila>("ESTART_EstadosArticuloById", new { Id = id }, ct);
        var estado = fila is null ? null : Mapear(fila);
        if (estado is null)
            return null;

        return await ObtenerArticuloAsync(estado.ArticuloId, campamentoId, mandanteId, usuarioId, ct) is null
            ? null
            : estado;
    }

    public async Task<int> GuardarAsync(string entidad, CatalogoGuardar d, CancellationToken ct)
    {
        using var conexion = fabrica.Crear();
        return entidad switch
        {
            "grupos" => await GuardarGrupoAsync(conexion, d, ct),
            "articulos" => await GuardarArticuloAsync(conexion, d, ct),
            "estados" => await GuardarEstadoAsync(conexion, d, ct),
            _ => throw new ArgumentOutOfRangeException(nameof(entidad))
        };
    }

    public async Task EliminarAsync(string entidad, int id, int campamentoId, int mandanteId, int usuarioId, CancellationToken ct)
    {
        var procedimiento = entidad switch
        {
            "grupos" => "GRP_GrupoArticulosElimina",
            "articulos" => "ART_ArticulosElimina",
            "estados" => "ESTART_EstadosArticuloElimina",
            _ => throw new ArgumentOutOfRangeException(nameof(entidad))
        };

        using var conexion = fabrica.Crear();
        await conexion.ExecuteAsync(new CommandDefinition(procedimiento, new { Id = id },
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    private async Task<int> GuardarGrupoAsync(IDbConnection conexion, CatalogoGuardar d, CancellationToken ct)
    {
        if (d.Id == 0)
        {
            var creado = await conexion.QuerySingleOrDefaultAsync<GrupoArticulo>(new CommandDefinition(
                "GRP_GrupoArticulosAgrega",
                new { d.CampamentoId, d.Codigo, d.Nombre, IsActive = d.IsActive, UsuarioCreacionId = d.UsuarioId },
                commandType: CommandType.StoredProcedure, cancellationToken: ct));
            return creado?.Id ?? throw new InvalidOperationException("El procedimiento de alta no devolvió el grupo creado.");
        }

        var actualizado = await conexion.QuerySingleOrDefaultAsync<GrupoArticulo>(new CommandDefinition(
            "GRP_GrupoArticulosModifica",
            new { d.Id, d.Codigo, d.Nombre, IsActive = d.IsActive, UsuarioActualizacionId = d.UsuarioId },
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return actualizado?.Id ?? throw new InvalidOperationException("El procedimiento no devolvió el grupo actualizado.");
    }

    private async Task<int> GuardarArticuloAsync(IDbConnection conexion, CatalogoGuardar d, CancellationToken ct)
    {
        if (d.Id == 0)
        {
            var creado = await conexion.QuerySingleOrDefaultAsync<Articulo>(new CommandDefinition(
                "ART_ArticulosAgrega",
                new
                {
                    GrupoId = d.PadreId, d.Codigo, d.Nombre, IsActive = d.IsActive,
                    DiasProxEntrega = d.DiasProxEntrega, ReqDevolucion = d.ReqDevolucion,
                    UsuarioCreacionId = d.UsuarioId
                },
                commandType: CommandType.StoredProcedure, cancellationToken: ct));
            return creado?.Id ?? throw new InvalidOperationException("El procedimiento de alta no devolvió el artículo creado.");
        }

        var actualizado = await conexion.QuerySingleOrDefaultAsync<Articulo>(new CommandDefinition(
            "ART_ArticulosModifica",
            new
            {
                d.Id, d.Codigo, d.Nombre, IsActive = d.IsActive,
                DiasProxEntrega = d.DiasProxEntrega, ReqDevolucion = d.ReqDevolucion,
                UsuarioActualizacionId = d.UsuarioId
            },
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return actualizado?.Id ?? throw new InvalidOperationException("El procedimiento no devolvió el artículo actualizado.");
    }

    private async Task<int> GuardarEstadoAsync(IDbConnection conexion, CatalogoGuardar d, CancellationToken ct)
    {
        if (d.Id == 0)
        {
            var creado = await conexion.QuerySingleOrDefaultAsync<EstadoArticulo>(new CommandDefinition(
                "ESTART_EstadosArticuloAgrega",
                new
                {
                    ArticuloId = d.PadreId, d.Codigo, d.Nombre, IsActive = d.IsActive,
                    d.Descripcion, UsuarioCreacionId = d.UsuarioId
                },
                commandType: CommandType.StoredProcedure, cancellationToken: ct));
            return creado?.Id ?? throw new InvalidOperationException("El procedimiento de alta no devolvió el estado creado.");
        }

        var actualizado = await conexion.QuerySingleOrDefaultAsync<EstadoArticulo>(new CommandDefinition(
            "ESTART_EstadosArticuloModifica",
            new
            {
                d.Id, d.Codigo, d.Nombre, IsActive = d.IsActive, d.Descripcion,
                UsuarioActualizacionId = d.UsuarioId
            },
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return actualizado?.Id ?? throw new InvalidOperationException("El procedimiento no devolvió el estado actualizado.");
    }

    private async Task<IReadOnlyList<T>> ListarAsync<T>(string procedimiento, object parametros, CancellationToken ct)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<T>(new CommandDefinition(procedimiento, parametros,
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return filas.AsList();
    }

    private async Task<T?> ObtenerAsync<T>(string procedimiento, object parametros, CancellationToken ct)
    {
        using var conexion = fabrica.Crear();
        return await conexion.QuerySingleOrDefaultAsync<T>(new CommandDefinition(procedimiento, parametros,
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    private static GrupoArticulo Mapear(GrupoArticuloFila fila) =>
        new(fila.Id, fila.CampamentoId, fila.Codigo, fila.Nombre, fila.IsActive);

    private static Articulo Mapear(ArticuloFila fila) =>
        new(fila.Id, fila.GrupoId, fila.Codigo, fila.Nombre, fila.IsActive, fila.ReqDevolucion, fila.DiasProxEntrega);

    private static EstadoArticulo Mapear(EstadoArticuloFila fila) =>
        new(fila.Id, fila.ArticuloId, fila.Codigo, fila.Nombre, fila.Descripcion, fila.IsActive);

    private sealed class GrupoArticuloFila
    {
        public int Id { get; set; }
        public int CampamentoId { get; set; }
        public string Codigo { get; set; } = "";
        public string Nombre { get; set; } = "";
        public bool IsActive { get; set; }
    }

    private sealed class ArticuloFila
    {
        public int Id { get; set; }
        public int GrupoId { get; set; }
        public string Codigo { get; set; } = "";
        public string Nombre { get; set; } = "";
        public bool IsActive { get; set; }
        public bool ReqDevolucion { get; set; }
        public int? DiasProxEntrega { get; set; }
    }

    private sealed class EstadoArticuloFila
    {
        public int Id { get; set; }
        public int ArticuloId { get; set; }
        public string Codigo { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string? Descripcion { get; set; }
        public bool IsActive { get; set; }
    }
}
