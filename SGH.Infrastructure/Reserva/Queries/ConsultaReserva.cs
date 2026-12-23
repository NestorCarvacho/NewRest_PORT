using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using SGH.Domain.Reserva;
using SGH.Domain.Reserva.Entities;
using SGH.Domain.Reserva.Interfaces;
using SGH.Infrastructure.Persistence;

namespace SGH.Infrastructure.Reserva.Queries;

public sealed class ConsultaReserva : IConsultaReserva
{
    private readonly IFabricaConexionSql _fabrica;
    
    public ConsultaReserva(IFabricaConexionSql fabrica)
    {
        _fabrica = fabrica;    }

    public async Task<IReadOnlyList<ReservaListada>> BuscarAsync(FiltroReserva filtro, CancellationToken cancellationToken)
    {
        using var conexion = _fabrica.Crear();
        var filas = await conexion.QueryAsync<ReservaFila>(
            new CommandDefinition(
                "he_sp_reserva_buscar",
                new
                {
                    filtro.CampamentoId,
                    filtro.Id,
                    filtro.AreaId,
                    filtro.Origen,
                    filtro.SolicitudId,
                    filtro.Estado,
                    filtro.FechaReserva,
                    filtro.FechaReservaDesde,
                    filtro.FechaReservaHasta,
                    filtro.FechaLlegada,
                    filtro.FechaSalida,
                    filtro.CheckIn,
                    filtro.CheckOut,
                    filtro.PasajeroId,
                    filtro.HabitacionId,
                    filtro.TieneAgua
                },
                commandType: CommandType.StoredProcedure,
                commandTimeout: 120,
                cancellationToken: cancellationToken));

        return filas.Select(fila => new ReservaListada(
            fila.Id,
            fila.AreaId,
            fila.PasajeroId ?? 0,
            fila.HabitacionId ?? 0,
            fila.TurnoId,
            fila.GrupoEmpresa ?? string.Empty,
            fila.Pasajero ?? string.Empty,
            fila.Habitacion ?? string.Empty,
            fila.Estado ?? string.Empty,
            fila.EstadoNumero ?? string.Empty,
            fila.FechaReserva ?? string.Empty,
            fila.Llegada ?? string.Empty,
            fila.Salida ?? string.Empty,
            fila.CheckIn,
            fila.CheckOut)).ToList();
    }

    public async Task<CatalogoReserva> ObtenerCatalogoAsync(int empresaMandanteId, int campamentoId, CancellationToken cancellationToken)
    {
        using var conexion = _fabrica.Crear();
        using var lectura = await conexion.QueryMultipleAsync(
            new CommandDefinition(
                "he_sp_reserva_listar_catalogo",
                new { EmpresaMandanteId = empresaMandanteId, CampamentoId = campamentoId },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken));

        var grupos = (await lectura.ReadAsync<OpcionNumeroFila>()).ToList();
        var origenes = (await lectura.ReadAsync<OpcionTextoFila>()).ToList();
        var pasajeros = (await lectura.ReadAsync<OpcionNumeroFila>()).ToList();
        var habitaciones = (await lectura.ReadAsync<OpcionNumeroFila>()).ToList();
        var turnos = (await lectura.ReadAsync<TurnoFila>()).ToList();

        return new CatalogoReserva(
            grupos.Select(fila => new OpcionNumero(fila.Id, fila.Etiqueta ?? string.Empty)).ToList(),
            origenes.Select(fila => new OpcionTexto(fila.Id ?? string.Empty, fila.Etiqueta ?? string.Empty)).ToList(),
            pasajeros.Select(fila => new OpcionNumero(fila.Id, fila.Etiqueta ?? string.Empty)).ToList(),
            habitaciones.Select(fila => new OpcionNumero(fila.Id, fila.Etiqueta ?? string.Empty)).ToList(),
            turnos.Select(fila => new TurnoDisponible(fila.Id, fila.Nombre ?? string.Empty, fila.TipoTurno ?? string.Empty)).ToList());
    }

    public async Task<bool> ReservaEstaEnCampamentoAsync(int reservaId, int campamentoId, CancellationToken cancellationToken)
    {
        using var conexion = _fabrica.Crear();
        var marca = await conexion.QuerySingleAsync<MarcaPertenece>(
            new CommandDefinition(
                "he_sp_reserva_esta_en_campamento",
                new { ReservaId = reservaId, CampamentoId = campamentoId },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken));
        return marca.Pertenece;
    }

// para el error de "El registro no pertenece al campamento de su sesión. No puede consultarlo ni modificarlo."
// el cual se da ahora porque se está verificando si la reserva pertenece al campamento de la sesión antes de permitir cualquier operación sobre ella.
// Para evitar este error, se debe verificar si la reserva pertenece al campamento de la sesión antes de realizar cualquier operación sobre ella.
// ya se revisa mediante los métodos ReservaEstaEnCampamentoAsync y ReservaEstaEnCampamentoMasivoAsync


    public async Task<bool> ReservaEstaEnCampamentoMasivoAsync(object reservaId, int campamentoId, CancellationToken cancellationToken)
    {
        using var conexion = _fabrica.Crear();
        var marca = await conexion.QuerySingleAsync<MarcaPertenece>(
            new CommandDefinition(
                "he_sp_reserva_esta_en_campamento",
                new { ReservaId = reservaId, CampamentoId = campamentoId },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken));
        return marca.Pertenece;
    }

    public async Task<string?> ValidarCupoHabitacionAsync(
        int reservaId,
        int habitacionId,
        DateTime fechaLlegada,
        DateTime? fechaSalida,
        int turnoId,
        int empresaMandanteId,
        int campamentoId,
        CancellationToken cancellationToken)
    {
        using var conexion = _fabrica.Crear();
        try
        {
            await conexion.ExecuteAsync(new CommandDefinition(
                "he_sp_reserva_validar_cupo_habitacion",
                new
                {
                    ReservaId = reservaId,
                    HabitacionId = habitacionId,
                    FechaLlegada = fechaLlegada,
                    FechaSalida = fechaSalida,
                    TurnoId = turnoId,
                    EmpresaMandanteId = empresaMandanteId,
                    CampamentoId = campamentoId
                },
                commandType: CommandType.StoredProcedure,
                commandTimeout: 120,
                cancellationToken: cancellationToken));
            return null;
        }
        catch (SqlException ex) when (ex.Number is 51023 or 51024)
        {
            return string.IsNullOrWhiteSpace(ex.Message)
                ? "La habitación no tiene camas disponibles para el periodo indicado."
                : ex.Message;
        }
        catch (SqlException ex) when (ex.Number == 2812)
        {
            return await ValidarCupoHabitacionSimpleAsync(
                conexion, reservaId, habitacionId, fechaLlegada, fechaSalida, cancellationToken);
        }
    }

    public async Task<int?> BuscarConflictoPasajeroHabitacionAsync(
        int reservaId,
        int pasajeroId,
        int habitacionId,
        DateTime fechaLlegada,
        DateTime? fechaSalida,
        int campamentoId,
        CancellationToken cancellationToken)
    {
        using var conexion = _fabrica.Crear();
        try
        {
            var fila = await conexion.QueryFirstOrDefaultAsync<ConflictoPasajeroFila>(new CommandDefinition(
                "he_sp_reserva_buscar_conflicto_pasajero",
                new
                {
                    ReservaId = reservaId,
                    PasajeroId = pasajeroId,
                    HabitacionId = habitacionId,
                    FechaLlegada = fechaLlegada,
                    FechaSalida = fechaSalida,
                    CampamentoId = campamentoId
                },
                commandType: CommandType.StoredProcedure,
                commandTimeout: 60,
                cancellationToken: cancellationToken));
            return fila?.ReservaConflicto;
        }
        catch (SqlException ex) when (ex.Number == 2812)
        {
            var fila = await conexion.QueryFirstOrDefaultAsync<ConflictoPasajeroFila>(new CommandDefinition(
                """
                SELECT TOP 1 r.Id AS ReservaConflicto
                FROM dbo.Reservas AS r WITH (NOLOCK)
                WHERE r.CampamentoId = @CampamentoId
                  AND r.PasajeroId = @PasajeroId
                  AND r.HabitacionId = @HabitacionId
                  AND r.Id <> @ReservaId
                  AND r.Estado NOT IN ('N', 'F')
                  AND CAST(@FechaLlegada AS date) <= CAST(ISNULL(r.FechaSalida, r.FechaLlegada) AS date)
                  AND CAST(ISNULL(@FechaSalida, @FechaLlegada) AS date) >= CAST(r.FechaLlegada AS date)
                """,
                new
                {
                    ReservaId = reservaId,
                    PasajeroId = pasajeroId,
                    HabitacionId = habitacionId,
                    FechaLlegada = fechaLlegada,
                    FechaSalida = fechaSalida,
                    CampamentoId = campamentoId
                },
                cancellationToken: cancellationToken));
            return fila?.ReservaConflicto;
        }
    }

    private static async Task<string?> ValidarCupoHabitacionSimpleAsync(
        IDbConnection conexion,
        int reservaId,
        int habitacionId,
        DateTime fechaLlegada,
        DateTime? fechaSalida,
        CancellationToken cancellationToken)
    {
        var conflicto = await conexion.ExecuteScalarAsync<int?>(new CommandDefinition(
            """
            SELECT CASE WHEN EXISTS (
                SELECT 1
                FROM dbo.Habitaciones AS h WITH (NOLOCK)
                WHERE h.Id = @HabitacionId
                  AND h.CantidadCamas IS NOT NULL
                  AND (
                      SELECT COUNT_BIG(1)
                      FROM dbo.Reservas AS r2 WITH (NOLOCK)
                      WHERE r2.HabitacionId = @HabitacionId
                        AND r2.Id <> @ReservaId
                        AND r2.Estado NOT IN ('N', 'F')
                        AND r2.FechaLlegada <= ISNULL(@FechaSalida, @FechaLlegada)
                        AND ISNULL(r2.FechaSalida, r2.FechaLlegada) >= @FechaLlegada
                  ) >= h.CantidadCamas
            ) THEN 1 ELSE 0 END
            """,
            new
            {
                HabitacionId = habitacionId,
                ReservaId = reservaId,
                FechaLlegada = fechaLlegada,
                FechaSalida = fechaSalida
            },
            cancellationToken: cancellationToken));

        return conflicto == 1
            ? "La habitacion no tiene camas disponibles para el periodo indicado."
            : null;
    }

    private sealed class ReservaFila
    {
        public int Id { get; set; }
        public int AreaId { get; set; }
        public int? PasajeroId { get; set; }
        public int? HabitacionId { get; set; }
        public int TurnoId { get; set; }
        public string? GrupoEmpresa { get; set; }
        public string? Pasajero { get; set; }
        public string? Habitacion { get; set; }
        public string? Estado { get; set; }
        public string? EstadoNumero { get; set; }
        public string? FechaReserva { get; set; }
        public string? Llegada { get; set; }
        public string? Salida { get; set; }
        public string? CheckIn { get; set; }
        public string? CheckOut { get; set; }
    }

    private sealed class OpcionNumeroFila
    {
        public int Id { get; set; }
        public string? Etiqueta { get; set; }
    }

    private sealed class OpcionTextoFila
    {
        public string? Id { get; set; }
        public string? Etiqueta { get; set; }
    }

    private sealed class MarcaPertenece
    {
        public bool Pertenece { get; set; }
    }

    private sealed class TurnoFila
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public string? TipoTurno { get; set; }
    }

    private sealed class ConflictoPasajeroFila
    {
        public int? ReservaConflicto { get; set; }
    }
}
