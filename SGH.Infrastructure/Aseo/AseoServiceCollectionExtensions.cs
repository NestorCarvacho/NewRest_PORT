using Microsoft.Extensions.DependencyInjection;
using SGH.Application.Mid;
using SGH.Domain.Aseo.Interfaces;

namespace SGH.Infrastructure.Aseo;

public static class AseoServiceCollectionExtensions
{
    public static IServiceCollection AddAseo(this IServiceCollection services)
    {
        services.AddScoped<IAseoRepository, AseoRepository>();
        services.AddScoped<MidAseo>();
        return services;
    }
}