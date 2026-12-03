using SGH.Domain.Organizacion;

namespace SGH.Tests.Organizacion;

public sealed class ReglasDepartamentoTests
{
    [Fact]
    public void Nombre_vacio_falla() =>
        Assert.Equal(ReglasDepartamento.NombreVacio, ReglasDepartamento.ValidarNombre("  "));

    [Fact]
    public void Division_cero_falla() =>
        Assert.Equal(ReglasDepartamento.DivisionInvalida, ReglasDepartamento.ValidarDivision(0));
}