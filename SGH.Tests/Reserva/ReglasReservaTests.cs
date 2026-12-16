using SGH.Domain.Reserva;

namespace SGH.Tests.Reserva;

public class ReglasReservaTests
{
    [Fact]
    public void AltaExigeAreaTurnoYSalidaPosterior()
    {
        var llegada = new DateTime(2026, 11, 7);

        Assert.Equal("Seleccione Área", ReglasReserva.ValidarAlta(0, 1, llegada, null));
        Assert.Equal("Seleccione Turno", ReglasReserva.ValidarAlta(3, 0, llegada, null));
        Assert.Equal(
            "Fecha Salida debe ser mayor o igual a la fecha de Llegada",
            ReglasReserva.ValidarAlta(3, 1, llegada, llegada.AddDays(-1)));
        Assert.Null(ReglasReserva.ValidarAlta(3, 1, llegada, llegada));
    }

    [Fact]
    public void MovimientoSoloAceptaCheckInYO()
    {
        var fecha = new DateTime(2026, 11, 7, 15, 0, 0);

        Assert.Null(ReglasReserva.ValidarMovimiento(8, fecha, ReglasReserva.CheckIn));
        Assert.Null(ReglasReserva.ValidarMovimiento(8, fecha, ReglasReserva.CheckOut));
        Assert.NotNull(ReglasReserva.ValidarMovimiento(0, fecha, ReglasReserva.CheckIn));
        Assert.NotNull(ReglasReserva.ValidarMovimiento(8, null, ReglasReserva.CheckOut));
        Assert.NotNull(ReglasReserva.ValidarMovimiento(8, fecha, "X"));
    }

    [Fact]
    public void MovimientoRespetaFechasDeEstadia()
    {
        var salida = "18/12/2026";
        var checkIn = "14/12/2026 08:00";

        Assert.Null(ReglasReserva.ValidarFechaMovimientoConEstadia(
            new DateTime(2026, 12, 14, 10, 0, 0),
            ReglasReserva.CheckIn,
            "14/12/2026",
            salida,
            null));

        Assert.Equal(
            "La fecha de check-in no puede ser posterior a la fecha de salida.",
            ReglasReserva.ValidarFechaMovimientoConEstadia(
                new DateTime(2026, 12, 19, 10, 0, 0),
                ReglasReserva.CheckIn,
                "14/12/2026",
                salida,
                null));

        Assert.Null(ReglasReserva.ValidarFechaMovimientoConEstadia(
            new DateTime(2026, 12, 17, 10, 0, 0),
            ReglasReserva.CheckOut,
            "14/12/2026",
            salida,
            checkIn));

        Assert.Equal(
            "La fecha de check-out no puede ser anterior al check-in.",
            ReglasReserva.ValidarFechaMovimientoConEstadia(
                new DateTime(2026, 12, 13, 10, 0, 0),
                ReglasReserva.CheckOut,
                "14/12/2026",
                salida,
                checkIn));
    }

    [Fact]
    public void AnularRechazaReservasCerradas()
    {
        Assert.Null(ReglasReserva.ValidarAnular(5, ReglasReserva.EstadoAsignada));
        Assert.NotNull(ReglasReserva.ValidarAnular(0, "A"));
        Assert.NotNull(ReglasReserva.ValidarAnular(5, ReglasReserva.EstadoAnulada));
        Assert.Null(ReglasReserva.ValidarAnular(5, ReglasReserva.EstadoFinalizada));
    }

    [Fact]
    public void EditarRechazaReservasCerradas()
    {
        Assert.Null(ReglasReserva.ValidarEditar(ReglasReserva.EstadoAsignada));
        Assert.Null(ReglasReserva.ValidarEditar(ReglasReserva.EstadoPendiente));
        Assert.NotNull(ReglasReserva.ValidarEditar(ReglasReserva.EstadoAnulada));
        Assert.NotNull(ReglasReserva.ValidarEditar(ReglasReserva.EstadoFinalizada));
    }

    [Fact]
    public void FinalizarExigeAsignadaConCheckOut()
    {
        Assert.Null(ReglasReserva.ValidarFinalizar(9, ReglasReserva.EstadoAsignada, "11/11/2026 13:00"));
        Assert.NotNull(ReglasReserva.ValidarFinalizar(9, "P", "11/11/2026 13:00"));
        Assert.NotNull(ReglasReserva.ValidarFinalizar(9, ReglasReserva.EstadoAsignada, null));
    }

    [Fact]
    public void AlargarEstadiaExigeHabitacionCuandoExtiendeSalida()
    {
        var llegada = new DateTime(2026, 12, 10);
        var salidaAnterior = new DateTime(2026, 12, 15);
        var salidaNueva = new DateTime(2026, 12, 20);

        Assert.Null(ReglasReserva.ValidarAlargarEstadia(salidaAnterior, salidaNueva, llegada, 100));
        Assert.Equal(
            "Seleccione habitación para validar disponibilidad al alargar la estadía.",
            ReglasReserva.ValidarAlargarEstadia(salidaAnterior, salidaNueva, llegada, null));
        Assert.Null(ReglasReserva.ValidarAlargarEstadia(salidaAnterior, salidaAnterior, llegada, null));
    }

    [Fact]
    public void PeriodosEstadiaSeSolapanCorrectamente()
    {
        var baseLlegada = new DateTime(2026, 12, 10);
        var baseSalida = new DateTime(2026, 12, 15);

        Assert.True(ReglasReserva.PeriodosEstadiaSeSolapan(
            baseLlegada, baseSalida, baseLlegada.AddDays(2), baseSalida.AddDays(2)));
        Assert.False(ReglasReserva.PeriodosEstadiaSeSolapan(
            baseLlegada, baseSalida, baseSalida.AddDays(1), baseSalida.AddDays(5)));
    }

    [Fact]
    public void ConflictoPasajeroHabitacionInformaReserva()
    {
        Assert.Null(ReglasReserva.ValidarConflictoPasajeroHabitacion(null));
        Assert.Contains(
            "Reserva N° 77",
            ReglasReserva.ValidarConflictoPasajeroHabitacion(77));
    }

    [Fact]
    public void ReversarExigeAsignadaConCheckInOCheckOut()
    {
        Assert.Null(ReglasReserva.ValidarReversarMovimiento(9, ReglasReserva.EstadoAsignada, "10/11/2026 08:00", null));
        Assert.Null(ReglasReserva.ValidarReversarMovimiento(9, ReglasReserva.EstadoAsignada, "10/11/2026 08:00", "11/11/2026 13:00"));
        Assert.NotNull(ReglasReserva.ValidarReversarMovimiento(0, ReglasReserva.EstadoAsignada, "10/11/2026 08:00", null));
        Assert.NotNull(ReglasReserva.ValidarReversarMovimiento(9, ReglasReserva.EstadoFinalizada, "10/11/2026 08:00", null));
        Assert.NotNull(ReglasReserva.ValidarReversarMovimiento(9, ReglasReserva.EstadoAsignada, null, null));
    }
}
