using SGH.Domain.EstructuraFisica;

namespace SGH.Tests.EstructuraFisica;

public sealed class ReglasPabellonTests
{
    [Fact]
    public void ValidarTipoModulo_invalido()
    {
        Assert.Equal(ReglasPabellon.TipoModuloInvalido, ReglasPabellon.ValidarTipoModulo(0));
    }

    [Fact]
    public void ValidarCampamento_invalido()
    {
        Assert.Equal(ReglasPabellon.CampamentoInvalido, ReglasPabellon.ValidarCampamento(0));
    }
}