using SGH.Domain.Empresa;

namespace SGH.Tests.Empresa;

public sealed class ReglasAreaEmpresaTests
{
    [Fact]
    public void Nombre_vacio_falla() =>
        Assert.Equal(ReglasAreaEmpresa.NombreVacio, ReglasAreaEmpresa.ValidarNombre("  "));

    [Fact]
    public void Empresa_cero_falla() =>
        Assert.Equal(ReglasAreaEmpresa.EmpresaInvalida, ReglasAreaEmpresa.ValidarEmpresa(0));
}