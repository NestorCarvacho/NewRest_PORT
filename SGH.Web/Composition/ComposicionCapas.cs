using SGH.Application.DependencyInjection;
using SGH.Infrastructure.DependencyInjection;

namespace SGH.Web.Composition;

/// <summary>
/// Punto único de composición (composition root) para las capas de Clean Architecture.
/// Solo <see cref="Program"/> debe invocar este método; las capas internas no se registran entre sí.
/// </summary>
public static class ComposicionCapas
{
    public static IServiceCollection AddCapasSgh(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAplicacion();
        services.AddInfraestructura(configuration);
        return services;
    }
}