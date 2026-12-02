using SGH.Domain.Listas;

namespace SGH.Tests.Listas;

public sealed class ReglasListasTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ValidarDescripcion_rechaza_vacio(string? texto)
    {
        Assert.Equal(ReglasListas.DescripcionVacia, ReglasListas.ValidarDescripcion(texto));
    }

    [Fact]
    public void ValidarDescripcion_acepta_texto()
    {
        Assert.Null(ReglasListas.ValidarDescripcion("Origen reserva"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ValidarIdTabla_rechaza_invalido(int idTabla)
    {
        Assert.Equal(ReglasListas.IdTablaInvalido, ReglasListas.ValidarIdTabla(idTabla));
    }
}