using SGH.Domain.EstructuraFisica;

namespace SGH.Tests.EstructuraFisica;

public sealed class ReglasModuloTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ValidarNombre_vacio(string? nombre)
    {
        Assert.Equal(ReglasModulo.NombreVacio, ReglasModulo.ValidarNombre(nombre));
    }

    [Fact]
    public void ValidarPabellon_invalido()
    {
        Assert.Equal(ReglasModulo.PabellonInvalido, ReglasModulo.ValidarPabellon(0));
    }
}