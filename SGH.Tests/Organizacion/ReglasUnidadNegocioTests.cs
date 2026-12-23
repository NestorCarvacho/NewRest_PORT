using SGH.Domain.Organizacion;

namespace SGH.Tests.Organizacion;

public sealed class ReglasUnidadNegocioTests
{
    [Fact]
    public void ValidarNombre_rechaza_mas_de_9_caracteres()
    {
        Assert.Equal(ReglasUnidadNegocio.NombreLargo, ReglasUnidadNegocio.ValidarNombre("1234567890"));
    }

    [Fact]
    public void ValidarNombre_acepta_9()
    {
        Assert.Null(ReglasUnidadNegocio.ValidarNombre("123456789"));
    }
}