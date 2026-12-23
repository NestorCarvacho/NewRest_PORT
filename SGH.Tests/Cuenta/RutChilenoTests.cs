using SGH.Domain.Cuenta;

namespace SGH.Tests.Cuenta;

public sealed class RutChilenoTests
{
    [Theory]
    [InlineData("12.345.678-5", "123456785")]
    [InlineData("76.709.530-9", "767095309")]
    [InlineData("12345678-K", "12345678K")]
    public void SinFormato_quita_puntuacion(string entrada, string esperado) =>
        Assert.Equal(esperado, RutChileno.SinFormato(entrada));

    [Theory]
    [InlineData("12.345.678-5", "12.345.678-5")]
    [InlineData("767095309", "76.709.530-9")]
    [InlineData("12345678K", "12.345.678-K")]
  [InlineData("111111111", "11.111.111-1")]
    public void Formatear_aplica_miles_y_guion(string entrada, string esperado) =>
        Assert.Equal(esperado, RutChileno.Formatear(entrada));

    [Theory]
    [InlineData("12.345.678-5")]
    [InlineData("76.709.530-9")]
    [InlineData("123456785")]
    public void Validar_modulo11_acepta_rut_validos(string rut) =>
        Assert.Null(RutChileno.Validar(rut));

    [Theory]
    [InlineData("12.345.678-9")]
    [InlineData("1234567")]
    public void Validar_modulo11_rechaza_invalidos(string rut) =>
        Assert.NotNull(RutChileno.Validar(rut));

    [Fact]
    public void FiltroBusqueda_acepta_parcial_sin_formato()
    {
        Assert.Equal("76709530", RutChileno.FiltroBusqueda("76.709.530"));
        Assert.Equal("9", RutChileno.FiltroBusqueda("9"));
    }
}