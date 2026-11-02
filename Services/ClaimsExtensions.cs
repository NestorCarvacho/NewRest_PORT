using System.Security.Claims;

namespace SGH.Web.Services;

/// <summary>Datos de sesión (cookie de login) usados por las pantallas.</summary>
public static class ClaimsExtensions
{
    public static int UsuarioId(this ClaimsPrincipal u) => Entero(u, ClaimTypes.NameIdentifier);
    public static int CampamentoId(this ClaimsPrincipal u) => Entero(u, "campamentoId");
    public static int EmpresaMandanteId(this ClaimsPrincipal u) => Entero(u, "empresaMandanteId");

    private static int Entero(ClaimsPrincipal u, string tipo) => int.TryParse(u.FindFirstValue(tipo), out var v) ? v : 0;
}
