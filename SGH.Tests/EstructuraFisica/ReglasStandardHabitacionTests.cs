using SGH.Domain.EstructuraFisica;

namespace SGH.Tests.EstructuraFisica;

public sealed class ReglasStandardHabitacionTests
{
    [Fact]
    public void ValidarNombre_rechaza_vacio() =>
        Assert.Equal(ReglasStandardHabitacion.NombreVacio, ReglasStandardHabitacion.ValidarNombre(null));

    [Fact]
    public void ValidarNombre_acepta_nombre_valido() =>
        Assert.Null(ReglasStandardHabitacion.ValidarNombre("Suite ejecutiva"));
}