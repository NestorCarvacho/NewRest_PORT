using SGH.Domain.Inventario;

namespace SGH.Tests.Inventario;

public sealed class ReglasInventarioTests
{
    [Theory]
    [InlineData(null, "Ingrese el nombre del ítem.")]
    [InlineData("  ", "Ingrese el nombre del ítem.")]
    public void ValidarItem_RechazaNombreVacio(string? nombre, string esperado) =>
        Assert.Equal(esperado, ReglasInventario.ValidarItem(nombre));

    [Fact]
    public void ValidarItem_AceptaMaximoYRechazaExceso()
    {
        Assert.Null(ReglasInventario.ValidarItem(new string('x', 50)));
        Assert.Equal("El nombre del ítem no puede superar 50 caracteres.", ReglasInventario.ValidarItem(new string('x', 51)));
    }

    [Fact]
    public void ValidarDetalle_RechazaObservacionSobreLimite()
    {
        var detalle = new[] { new DetalleInventario(1, true, new string('x', 201)) };
        Assert.Equal("Revise los ítems y observaciones del inventario.", ReglasInventario.ValidarDetalle(detalle));
    }

    [Fact]
    public void ValidarDetalle_AceptaObservacionAlLimite()
    {
        var detalle = new[] { new DetalleInventario(1, false, new string('x', 200)) };
        Assert.Null(ReglasInventario.ValidarDetalle(detalle));
    }
}
