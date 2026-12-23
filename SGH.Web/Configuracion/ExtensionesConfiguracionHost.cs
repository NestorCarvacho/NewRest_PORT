using Microsoft.Extensions.Configuration.Json;

namespace SGH.Web.Configuracion;

public static class ExtensionesConfiguracionHost
{
    /// <summary>
    /// Evita mezclar <c>appsettings.Development.json</c> en entornos que no son Development.
    /// <c>appsettings.Production.json</c> (local en el servidor) y variables de entorno
    /// (<c>ConnectionStrings__Hoteldb</c>) siguen cargándose con la precedencia habitual de ASP.NET Core.
    /// </summary>
    public static WebApplicationBuilder UsarSoloAppsettingsPrincipal(this WebApplicationBuilder builder)
    {
        if (builder.Environment.IsDevelopment())
            return builder;

        for (var i = builder.Configuration.Sources.Count - 1; i >= 0; i--)
        {
            if (builder.Configuration.Sources[i] is JsonConfigurationSource { Path: { } path }
                && path.Equals("appsettings.Development.json", StringComparison.OrdinalIgnoreCase))
            {
                builder.Configuration.Sources.RemoveAt(i);
            }
        }

        return builder;
    }
}