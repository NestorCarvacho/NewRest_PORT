using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace SGH.Tests.Cuenta;

public class RedirigirIngresoTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _fabrica;

    public RedirigirIngresoTests(WebApplicationFactory<Program> fabrica) => _fabrica = fabrica;

    [Fact]
    public async Task IndexSinSesionRedirigeAlLogin()
    {
        var cliente = _fabrica.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var respuesta = await cliente.GetAsync("/Index");

        Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
        var destino = respuesta.Headers.Location;
        Assert.NotNull(destino);
        Assert.EndsWith("/Cuenta/Login", destino.AbsolutePath, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task MidSinSesionIndicaRequiereIngreso()
    {
        var cliente = _fabrica.CreateClient();
        var contenido = new StringContent("{\"opcion\":\"catalogo\"}", Encoding.UTF8, "application/json");
        var respuesta = await cliente.PostAsync("/Configuracion/Mid/MidCatalogos.cs", contenido);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var json = await respuesta.Content.ReadAsStringAsync();
        using var documento = JsonDocument.Parse(json);
        var registros = documento.RootElement.GetProperty("registros");
        Assert.True(registros.GetProperty("requiereIngreso").GetBoolean());
        Assert.False(registros.GetProperty("resultado").GetBoolean());
    }
}