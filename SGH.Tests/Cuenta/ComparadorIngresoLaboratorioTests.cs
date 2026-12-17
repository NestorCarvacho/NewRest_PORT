using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace SGH.Tests.Cuenta;

/// <summary>
/// Evidencia automatizada para comparar defensas del login SGH (límite por IP tras fallos).
/// El script <c>tools/comparador-seguridad-ingreso</c> cubre legacy + SGH por HTTP real.
/// </summary>
public class ComparadorIngresoLaboratorioTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _fabrica;

    public ComparadorIngresoLaboratorioTests(WebApplicationFactory<Program> fabrica) => _fabrica = fabrica;

    [Fact]
    public async Task TrasVariosFallosIpMarcaEsperaEnLogin()
    {
        var cliente = _fabrica.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var conEspera = false;

        for (var intento = 1; intento <= 10; intento++)
        {
            var pagina = await cliente.GetAsync("/Cuenta/Login");
            var html = await pagina.Content.ReadAsStringAsync();
            var token = ExtraerAntifalsificacion(html);
            Assert.False(string.IsNullOrEmpty(token));

            var formulario = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token!,
                ["Rut"] = "999999999",
                ["Contrasena"] = $"clave-inventada-{intento:00}",
                ["Paso"] = "credenciales"
            });

            var respuesta = await cliente.PostAsync("/Cuenta/Login", formulario);
            var cuerpo = await respuesta.Content.ReadAsStringAsync();

            if (cuerpo.Contains("data-espera-segundos", StringComparison.Ordinal)
                || cuerpo.Contains("Demasiados intentos", StringComparison.OrdinalIgnoreCase))
            {
                conEspera = true;
                break;
            }
        }

        Assert.True(conEspera, "Se esperaba límite por IP (UI de espera) tras ráfaga de claves incorrectas.");
    }

    private static string? ExtraerAntifalsificacion(string html)
    {
        var coincidencia = Regex.Match(
            html,
            "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"",
            RegexOptions.IgnoreCase);
        return coincidencia.Success ? coincidencia.Groups[1].Value : null;
    }
}