using System.Reflection;
using SGH.Application.DependencyInjection;
using SGH.Domain.Reserva;
using SGH.Infrastructure.DependencyInjection;
using SGH.Web.Composition;

namespace SGH.Tests.Architecture;

/// <summary>
/// Fija la regla de dependencias de Clean Architecture entre ensamblados de la solución.
/// </summary>
public sealed class ReglasCleanArchitectureTests
{
    [Fact]
    public void Domain_no_referencia_otros_proyectos_SGH()
    {
        var referenciados = NombresReferenciados("SGH.Domain");
        Assert.DoesNotContain(referenciados, nombre =>
            nombre.StartsWith("SGH.", StringComparison.Ordinal) && !nombre.Equals("SGH.Domain", StringComparison.Ordinal));
    }

    [Fact]
    public void Application_no_referencia_Infrastructure_ni_Web()
    {
        var referenciados = NombresReferenciados(typeof(ApplicationServiceCollectionExtensions).Assembly.GetName().Name!);
        Assert.DoesNotContain("SGH.Infrastructure", referenciados);
        Assert.DoesNotContain("SGH.Web", referenciados);
    }

    [Fact]
    public void Infrastructure_no_referencia_Web()
    {
        var referenciados = NombresReferenciados(typeof(InfrastructureServiceCollectionExtensions).Assembly.GetName().Name!);
        Assert.DoesNotContain("SGH.Web", referenciados);
    }

    [Fact]
    public void Infrastructure_referencia_Application_y_Domain_para_implementar_puertos()
    {
        var referenciados = NombresReferenciados(typeof(InfrastructureServiceCollectionExtensions).Assembly.GetName().Name!);
        Assert.Contains("SGH.Application", referenciados);
        Assert.Contains("SGH.Domain", referenciados);
    }

    [Fact]
    public void Composicion_capas_ensamblada_en_Web()
    {
        Assert.Equal("SGH.Web", typeof(ComposicionCapas).Assembly.GetName().Name);
        Assert.Equal("SGH.Application", typeof(ApplicationServiceCollectionExtensions).Assembly.GetName().Name);
        Assert.Equal("SGH.Infrastructure", typeof(InfrastructureServiceCollectionExtensions).Assembly.GetName().Name);
        Assert.Equal("SGH.Domain", typeof(ReglasReserva).Assembly.GetName().Name);
    }

    private static IReadOnlyList<string> NombresReferenciados(string ensambladoInicio)
    {
        var cargado = Assembly.Load(ensambladoInicio);
        return cargado.GetReferencedAssemblies().Select(a => a.Name ?? string.Empty).ToList();
    }
}