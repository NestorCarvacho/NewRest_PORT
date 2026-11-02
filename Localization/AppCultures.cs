using System.Globalization;

namespace SGH.Web.Localization;

/// <summary>
/// Idiomas que el usuario puede elegir. Para agregar uno: sumarlo aquí y crear Resources/SharedResource.{código}.resx.
/// El resx sin sufijo (SharedResource.resx) es el español y sirve de respaldo para cualquier clave faltante.
/// </summary>
public static class AppCultures
{
    public const string Default = "es-CL";

    /// <summary>Código de cultura y nombre del idioma escrito en ese mismo idioma (no se traduce).</summary>
    public static readonly IReadOnlyList<(string Code, string Name)> All =
    [
        ("es-CL", "Español"),
        ("en-US", "English"),
        ("fr-FR", "Français"),
        ("pt-BR", "Português"),
    ];

    public static readonly IReadOnlyList<CultureInfo> Cultures = All.Select(c => new CultureInfo(c.Code)).ToList();

    public static bool IsSupported(string? code) =>
        All.Any(c => string.Equals(c.Code, code, StringComparison.OrdinalIgnoreCase));
}
