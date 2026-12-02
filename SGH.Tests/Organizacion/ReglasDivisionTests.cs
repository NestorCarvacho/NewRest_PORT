using SGH.Domain.Organizacion;

namespace SGH.Tests.Organizacion;

public sealed class ReglasDivisionTests
{
    [Fact]
    public void Nombre_vacio_falla() =>
        Assert.Equal(ReglasDivision.NombreVacio, ReglasDivision.ValidarNombre("  "));

    [Fact]
    public void Unidad_cero_falla() =>
        Assert.Equal(ReglasDivision.UnidadInvalida, ReglasDivision.ValidarUnidadNegocio(0));
}