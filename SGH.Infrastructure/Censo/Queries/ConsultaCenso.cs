using System.Data;
using Dapper;
using SGH.Domain.Censo;
using SGH.Domain.Censo.Entities;
using SGH.Domain.Censo.Interfaces;
using SGH.Infrastructure.Persistence;

namespace SGH.Infrastructure.Censo.Queries;

public sealed class ConsultaCenso : IConsultaCenso
{
    private readonly IFabricaConexionSql _fabrica;

    public ConsultaCenso(IFabricaConexionSql fabrica)
    {
        _fabrica = fabrica;
    }

    public async Task<IReadOnlyList<CensoListado>> BuscarAsync(FiltroCenso filtro, CancellationToken cancellationToken)
    {
        using var conexion = _fabrica.Crear();
        var filas = await conexion.QueryAsync<CensoFila>(
            new CommandDefinition(
                "he_sp_censo_buscar",
                new
                {
                    filtro.EmpresaMandanteId,
                    filtro.CampamentoId,
                    filtro.ModuloId,
                    filtro.PisoId,
                    filtro.HabitacionId,
                    FechaCenso = filtro.Fecha,
                    filtro.Turno
                },
                commandType: CommandType.StoredProcedure,
                commandTimeout: 120,
                cancellationToken: cancellationToken));

        var listaFilas = filas.AsList();
        var idsHabitacion = listaFilas
            .Select(f => int.TryParse(f.HabitacionId, out var id) ? id : 0)
            .Where(id => id > 0)
            .Distinct()
            .ToList();
        var habitacionPorId = idsHabitacion.Count == 0
            ? new Dictionary<int, HabitacionCensoMeta>()
            : await CargarMetaHabitacionesAsync(conexion, filtro.CampamentoId, idsHabitacion, cancellationToken);

        return listaFilas
            .Select(fila =>
            {
                var habitacionId = int.TryParse(fila.HabitacionId, out var id) ? id : 0;
                var activa = habitacionId <= 0
                    || !habitacionPorId.TryGetValue(habitacionId, out var meta)
                    || meta.IsActive;
                return new CensoListado(
                    fila.Id ?? string.Empty,
                    fila.FechaCenso ?? string.Empty,
                    fila.PabellonNombre ?? string.Empty,
                    fila.ModuloNombre ?? string.Empty,
                    fila.HabitacionNombre ?? string.Empty,
                    fila.HabitacionId ?? string.Empty,
                    fila.EstadoDesc ?? string.Empty,
                    fila.EstadoHabitacion ?? string.Empty,
                    fila.NumeroCamas ?? string.Empty,
                    fila.CamasOcupadas ?? string.Empty,
                    fila.CamasCheckIn ?? string.Empty,
                    string.IsNullOrWhiteSpace(fila.Turno) ? filtro.Turno : fila.Turno,
                    activa);
            })
            .Where(fila =>
            {
                if (!int.TryParse(fila.HabitacionId, out var habitacionId) || habitacionId <= 0)
                    return true;
                if (!habitacionPorId.TryGetValue(habitacionId, out var meta))
                    return ReglasCenso.IncluirFilaEnListadoCenso(fila.EstadoHabitacion, null, null);
                return ReglasCenso.IncluirFilaEnListadoCenso(
                    fila.EstadoHabitacion,
                    meta.IsActive,
                    meta.Estado);
            })
            .ToList();
    }

    public async Task<IReadOnlyList<CensoUsuarioListado>> BuscarPorUsuarioAsync(
        int empresaMandanteId,
        int campamentoId,
        DateTime fecha,
        int usuarioId,
        CancellationToken cancellationToken)
    {
        using var conexion = _fabrica.Crear();
        var filas = await conexion.QueryAsync<CensoUsuarioFila>(
            new CommandDefinition(
                "he_sp_censo_buscar_por_usuario",
                new
                {
                    EmpresaMandanteId = empresaMandanteId,
                    CampamentoId = campamentoId,
                    Fecha = fecha,
                    UsuarioId = usuarioId
                },
                commandType: CommandType.StoredProcedure,
                commandTimeout: 120,
                cancellationToken: cancellationToken));

        return filas.Select(fila => new CensoUsuarioListado(
            fila.Id,
            fila.FechaCenso ?? string.Empty,
            fila.CampamentoNombre ?? string.Empty,
            fila.PabellonNombre ?? string.Empty,
            fila.ModuloNombre ?? string.Empty,
            fila.HabitacionNombre ?? string.Empty,
            fila.NumeroCamas ?? string.Empty,
            fila.CamasOcupadas ?? string.Empty,
            fila.Turno ?? string.Empty,
            fila.TurnoNombre ?? string.Empty)).ToList();
    }

    public async Task<CatalogoCenso> ObtenerCatalogoAsync(int campamentoId, CancellationToken cancellationToken)
    {
        using var conexion = _fabrica.Crear();
        using var lectura = await conexion.QueryMultipleAsync(
            new CommandDefinition(
                "he_sp_censo_listar_catalogo",
                new { CampamentoId = campamentoId },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken));

        var modulos = (await lectura.ReadAsync<OpcionFila>()).ToList();
        var pisos = (await lectura.ReadAsync<OpcionFila>()).ToList();
        var habitaciones = (await lectura.ReadAsync<OpcionFila>()).ToList();
        var tiposInstalacion = new List<OpcionFila>();
        var habitacionesQr = new List<HabitacionQrFila>();
        if (!lectura.IsConsumed)
        {
            try
            {
                tiposInstalacion = (await lectura.ReadAsync<OpcionFila>()).ToList();
            }
            catch (Exception ex) when (ex is InvalidOperationException or ObjectDisposedException)
            {
                /* SP pre-QR: solo tres grillas (pabellón, piso, habitación) */
            }
        }

        if (!lectura.IsConsumed)
        {
            try
            {
                habitacionesQr = (await lectura.ReadAsync<HabitacionQrFila>()).ToList();
            }
            catch (Exception ex) when (ex is InvalidOperationException or ObjectDisposedException)
            {
                /* SP pre-QR: sin quinta grilla de habitaciones con capacidad */
            }
        }

        if (habitacionesQr.Count == 0 && habitaciones.Count > 0)
        {
            habitacionesQr = habitaciones.Select(h => new HabitacionQrFila
            {
                Id = h.Id,
                Etiqueta = h.Etiqueta,
                PadreId = h.PadreId,
                TipoInstalacionId = 0,
                Capacidad = 0
            }).ToList();
        }

        return new CatalogoCenso(
            ALista(modulos),
            ALista(pisos),
            ALista(habitaciones),
            ALista(tiposInstalacion),
            habitacionesQr.Select(f => new OpcionHabitacionCenso(
                f.Id,
                f.Etiqueta ?? string.Empty,
                f.PadreId,
                f.TipoInstalacionId,
                Math.Clamp(f.Capacidad, 0, ReglasCenso.MaxCamasAbsoluto))).ToList());
    }

    public async Task<HabitacionCensoQr?> ObtenerHabitacionQrAsync(int campamentoId, int habitacionId, CancellationToken cancellationToken)
    {
        using var conexion = _fabrica.Crear();
        var fila = await conexion.QuerySingleOrDefaultAsync<HabitacionDetalleFila>(
            new CommandDefinition(
                "he_sp_censo_obtener_habitacion_qr",
                new { CampamentoId = campamentoId, HabitacionId = habitacionId },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken));

        if (fila is null || fila.HabitacionId <= 0)
            return null;

        return new HabitacionCensoQr(
            fila.HabitacionId,
            fila.Habitacion ?? string.Empty,
            fila.Modulo ?? string.Empty,
            fila.Piso ?? string.Empty,
            Math.Clamp(fila.Capacidad, 0, ReglasCenso.MaxCamasAbsoluto));
    }

    public async Task<bool> HabitacionActivaEnCampamentoAsync(
        int campamentoId, int habitacionId, CancellationToken cancellationToken)
    {
        if (campamentoId <= 0 || habitacionId <= 0)
            return false;
        using var conexion = _fabrica.Crear();
        return await conexion.ExecuteScalarAsync<bool>(new CommandDefinition(
            """
            SELECT CAST(CASE WHEN h.IsActive = 1 THEN 1 ELSE 0 END AS bit)
            FROM dbo.Habitaciones AS h
            INNER JOIN dbo.Modulos AS m ON m.Id = h.ModuloId
            INNER JOIN dbo.Pabellones AS p ON p.Id = m.PabellonId
            WHERE p.CampamentoId = @CampamentoId AND h.Id = @HabitacionId
            """,
            new { CampamentoId = campamentoId, HabitacionId = habitacionId },
            cancellationToken: cancellationToken));
    }

    public async Task<bool> HabitacionCensableEnCampamentoAsync(
        int campamentoId, int habitacionId, CancellationToken cancellationToken)
    {
        if (campamentoId <= 0 || habitacionId <= 0)
            return false;
        using var conexion = _fabrica.Crear();
        var fila = await conexion.QuerySingleOrDefaultAsync<HabitacionCensoMeta>(new CommandDefinition(
            """
            SELECT CAST(CASE WHEN h.IsActive = 1 THEN 1 ELSE 0 END AS bit) AS IsActive,
                   h.Estado
            FROM dbo.Habitaciones AS h
            INNER JOIN dbo.Modulos AS m ON m.Id = h.ModuloId
            INNER JOIN dbo.Pabellones AS p ON p.Id = m.PabellonId
            WHERE p.CampamentoId = @CampamentoId AND h.Id = @HabitacionId
            """,
            new { CampamentoId = campamentoId, HabitacionId = habitacionId },
            cancellationToken: cancellationToken));
        return fila is not null && ReglasCenso.EsHabitacionCensable(fila.IsActive, null, fila.Estado);
    }

    public async Task<bool> FiltroEstaEnCampamentoAsync(int campamentoId, int moduloId, int pisoId, int habitacionId, CancellationToken cancellationToken)
    {
        using var conexion = _fabrica.Crear();
        var marca = await conexion.QuerySingleAsync<MarcaPertenece>(
            new CommandDefinition(
                "he_sp_censo_filtro_pertenece",
                new
                {
                    CampamentoId = campamentoId,
                    ModuloId = moduloId,
                    PisoId = pisoId,
                    HabitacionId = habitacionId
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken));
        return marca.Pertenece;
    }

    private static async Task<Dictionary<int, HabitacionCensoMeta>> CargarMetaHabitacionesAsync(
        System.Data.IDbConnection conexion,
        int campamentoId,
        IReadOnlyList<int> habitacionIds,
        CancellationToken cancellationToken)
    {
        var filas = await conexion.QueryAsync<(int Id, bool IsActive, string? Estado)>(new CommandDefinition(
            """
            SELECT h.Id,
                   CAST(CASE WHEN h.IsActive = 1 THEN 1 ELSE 0 END AS bit) AS IsActive,
                   h.Estado
            FROM dbo.Habitaciones AS h
            INNER JOIN dbo.Modulos AS m ON m.Id = h.ModuloId
            INNER JOIN dbo.Pabellones AS p ON p.Id = m.PabellonId
            WHERE p.CampamentoId = @CampamentoId
              AND h.Id IN @Ids
            """,
            new { CampamentoId = campamentoId, Ids = habitacionIds },
            cancellationToken: cancellationToken));
        return filas.ToDictionary(f => f.Id, f => new HabitacionCensoMeta(f.IsActive, f.Estado));
    }

    private sealed class HabitacionCensoMeta
    {
        public HabitacionCensoMeta(bool isActive, string? estado)
        {
            IsActive = isActive;
            Estado = estado;
        }

        public bool IsActive { get; }
        public string? Estado { get; }
    }

    private static List<OpcionCenso> ALista(IEnumerable<OpcionFila> filas) =>
        filas.Select(fila => new OpcionCenso(fila.Id, fila.Etiqueta ?? string.Empty, fila.PadreId)).ToList();

    private sealed class CensoFila
    {
        public string? Id { get; set; }
        public string? FechaCenso { get; set; }
        public string? PabellonNombre { get; set; }
        public string? ModuloNombre { get; set; }
        public string? HabitacionNombre { get; set; }
        public string? HabitacionId { get; set; }
        public string? EstadoDesc { get; set; }
        public string? EstadoHabitacion { get; set; }
        public string? NumeroCamas { get; set; }
        public string? CamasOcupadas { get; set; }
        public string? CamasCheckIn { get; set; }
        public string? Turno { get; set; }
    }

    private sealed class CensoUsuarioFila
    {
        public int Id { get; set; }
        public string? FechaCenso { get; set; }
        public string? CampamentoNombre { get; set; }
        public string? PabellonNombre { get; set; }
        public string? ModuloNombre { get; set; }
        public string? HabitacionNombre { get; set; }
        public string? NumeroCamas { get; set; }
        public string? CamasOcupadas { get; set; }
        public string? Turno { get; set; }
        public string? TurnoNombre { get; set; }
    }

    private sealed class MarcaPertenece
    {
        public bool Pertenece { get; set; }
    }

    private sealed class OpcionFila
    {
        public int Id { get; set; }
        public string? Etiqueta { get; set; }
        public int PadreId { get; set; }
    }

    private sealed class HabitacionQrFila
    {
        public int Id { get; set; }
        public string? Etiqueta { get; set; }
        public int PadreId { get; set; }
        public int TipoInstalacionId { get; set; }
        public int Capacidad { get; set; }
    }

    private sealed class HabitacionDetalleFila
    {
        public int HabitacionId { get; set; }
        public string? Habitacion { get; set; }
        public string? Modulo { get; set; }
        public string? Piso { get; set; }
        public int Capacidad { get; set; }
    }
}
