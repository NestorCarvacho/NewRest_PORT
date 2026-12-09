using Microsoft.Extensions.DependencyInjection;
using SGH.Application.Mid;
using SGH.Domain.Inventario.Interfaces;

namespace SGH.Infrastructure.Inventario;

public static class InventarioServiceCollectionExtensions
{
    public static IServiceCollection AddInventarios(this IServiceCollection services)
    {
        services.AddScoped<IInventarioRepository, InventarioRepository>();
        services.AddScoped<MidInventarios>();
        services.AddScoped<MidCodigosQr>();
        return services;
    }
}
