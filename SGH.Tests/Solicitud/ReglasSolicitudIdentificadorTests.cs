using SGH.Domain.Solicitud;

namespace SGH.Tests.Solicitud;

public sealed class ReglasSolicitudIdentificadorTests
{
    [Theory]
    [InlineData("RUT", "rut")]
    [InlineData("pasaporte", "dni")]
    [InlineData("DNI", "dni")]
    public void NormalizaTipoIdentificador(string entrada, string esperado) =>
        Assert.Equal(esperado, ReglasSolicitudIdentificador.NormalizarTipo(entrada));

    [Fact]
    public void CoincideRutConFormatoDistinto()
    {
        Assert.True(ReglasSolicitudIdentificador.Coincide("rut", "12.345.678-5", "RUT", "123456785"));
        Assert.False(ReglasSolicitudIdentificador.Coincide("rut", "123456785", "dni", "123456785"));
    }
}