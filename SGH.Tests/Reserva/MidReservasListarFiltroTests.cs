using System.Text.Json;
using SGH.Application.Mid;
using SGH.Application.Reserva.DTOs;
using SGH.Application.Reserva.Interfaces;
using SGH.Application.Sesion;

namespace SGH.Tests.Reserva;

public class MidReservasListarFiltroTests
{
    [Fact]
    public async Task ListarPorNumeroSolicitudOmiteRangoFechaReserva()
    {
        var buscar = new BuscarReservasEspia();
        var mid = new MidReservas(
            buscar,
            new CatalogoReservaNulo(),
            new CrearReservaNulo(),
            new ImportarReservasNulo(),
            new PlanillaReservaNulo(),
            new MovimientoReservaNulo(),
            new ActualizarReservaNulo(),
            new AnularReservaNulo(),
            new FinalizarReservaNulo(),
            new ReversarMovimientoNulo(),
            new FinalizarMasivoNulo());

        var filtro = new FiltroPeticion
        {
            Opcion = "listar",
            Resto = new Dictionary<string, JsonElement>
            {
                ["solicitudId"] = JsonSerializer.SerializeToElement("1358277"),
                ["fechaReservaDesde"] = JsonSerializer.SerializeToElement("2026-09-18"),
                ["fechaReservaHasta"] = JsonSerializer.SerializeToElement("2026-12-17")
            }
        };

        var ejecucion = await mid.EjecutarAsync(filtro, new DatosSesion(1, 10, 20), CancellationToken.None);

        Assert.Equal(200, ejecucion.Status);
        Assert.NotNull(buscar.Ultima);
        Assert.Equal(1358277, buscar.Ultima.SolicitudId);
        Assert.Null(buscar.Ultima.FechaReservaDesde);
        Assert.Null(buscar.Ultima.FechaReservaHasta);
        Assert.Null(buscar.Ultima.FechaReserva);
    }

    private sealed class BuscarReservasEspia : IBuscarReservas
    {
        public SolicitudBuscarReservas? Ultima { get; private set; }

        public Task<ResultadoBusquedaReservas> EjecutarAsync(SolicitudBuscarReservas solicitud, CancellationToken cancellationToken)
        {
            Ultima = solicitud;
            return Task.FromResult<ResultadoBusquedaReservas>(new ResultadoBusquedaReservas.Lista([]));
        }
    }

    private sealed class CatalogoReservaNulo : IObtenerCatalogoReserva
    {
        public Task<ResultadoCatalogoReserva> EjecutarAsync(int empresaMandanteId, int campamentoId, CancellationToken cancellationToken) =>
            throw new NotImplementedException();
    }

    private sealed class CrearReservaNulo : ICrearReserva
    {
        public Task<ResultadoAltaReserva> EjecutarAsync(SolicitudCrearReserva solicitud, CancellationToken cancellationToken) =>
            throw new NotImplementedException();
    }

    private sealed class ImportarReservasNulo : IImportarReservas
    {
        public Task<ResultadoImportacionReservas> EjecutarAsync(Stream archivo, int empresaMandanteId, int campamentoId, int usuarioId, CancellationToken cancellationToken) =>
            throw new NotImplementedException();
    }

    private sealed class PlanillaReservaNulo : IPlanillaReservaExcel
    {
        public byte[] CrearPlantilla() => throw new NotImplementedException();
        public IReadOnlyList<FilaPlanillaReserva> Leer(Stream archivo) => throw new NotImplementedException();
    }

    private sealed class MovimientoReservaNulo : IRegistrarMovimientoReserva
    {
        public Task<ResultadoMovimientoReserva> EjecutarAsync(SolicitudMovimientoReserva solicitud, CancellationToken cancellationToken) =>
            throw new NotImplementedException();
    }

    private sealed class ActualizarReservaNulo : IActualizarReserva
    {
        public Task<ResultadoActualizacionReserva> EjecutarAsync(SolicitudActualizarReserva solicitud, CancellationToken cancellationToken) =>
            throw new NotImplementedException();
    }

    private sealed class AnularReservaNulo : IAnularReserva
    {
        public Task<ResultadoAnularReserva> EjecutarAsync(SolicitudAnularReserva solicitud, CancellationToken cancellationToken) =>
            throw new NotImplementedException();
    }

    private sealed class FinalizarReservaNulo : IFinalizarReserva
    {
        public Task<ResultadoFinalizarReserva> EjecutarAsync(SolicitudFinalizarReserva solicitud, CancellationToken cancellationToken) =>
            throw new NotImplementedException();
    }

    private sealed class ReversarMovimientoNulo : IReversarMovimientoReserva
    {
        public Task<ResultadoReversarMovimientoReserva> EjecutarAsync(SolicitudReversarMovimientoReserva solicitud, CancellationToken cancellationToken) =>
            throw new NotImplementedException();
    }

    private sealed class FinalizarMasivoNulo : IFinalizarMasivoReserva
    {
        public Task<ResultadoFinalizarMasivoReserva> EjecutarAsync(SolicitudFinalizarMasivoReserva solicitud, CancellationToken cancellationToken) =>
            throw new NotImplementedException();
    }
}