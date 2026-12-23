using SGH.Domain.Empresa;

namespace SGH.Tests.Empresa;

public sealed class ReglasEmpresaTests
{
    [Fact]
    public void Nombre_largo_falla()
    {
        var texto = new string('x', ReglasEmpresa.NombreMaxLength + 1);
        Assert.Equal(ReglasEmpresa.NombreLargo, ReglasEmpresa.ValidarNombre(texto));
    }

    [Fact]
    public void Tipo_vacio_falla() =>
        Assert.Equal(ReglasEmpresa.TipoVacio, ReglasEmpresa.ValidarTipo(null));
}