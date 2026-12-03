using SGH.Domain.EstructuraFisica;

namespace SGH.Tests.EstructuraFisica;

public sealed class ReglasTipoModuloTests
{
    [Fact]
    public void ValidarNombre_rechaza_vacio() =>
        Assert.Equal(ReglasTipoModulo.NombreVacio, ReglasTipoModulo.ValidarNombre("  "));

    [Fact]
    public void ValidarNombre_acepta_nombre_valido() =>
        Assert.Null(ReglasTipoModulo.ValidarNombre("Modular A"));
}