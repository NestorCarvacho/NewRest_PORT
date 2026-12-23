using SGH.Domain.EstructuraFisica;

namespace SGH.Tests.EstructuraFisica;

public sealed class ReglasCampamentoTests
{
    [Fact]
    public void ValidarNombre_vacio()
    {
        Assert.Equal(ReglasCampamento.NombreVacio, ReglasCampamento.ValidarNombre("  "));
    }

    [Fact]
    public void ValidarMandante_invalido()
    {
        Assert.Equal(ReglasCampamento.MandanteInvalido, ReglasCampamento.ValidarMandante(0));
    }
}