using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;
using SGH.Web.Data;
using SGH.Web.Models;
using SGH.Web.Services;

namespace SGH.Web.Pages.Account;

public class LoginModel(IUsuarioRepository usuarios, ILogger<LoginModel> logger, IStringLocalizer<SharedResource> L) : PageModel
{
    [BindProperty] public string Rut { get; set; } = "";
    [BindProperty] public string Password { get; set; } = "";
    [BindProperty] public int PerfilUsuarioId { get; set; }
    [BindProperty(SupportsGet = true)] public string? ReturnUrl { get; set; }

    public IReadOnlyList<PerfilLoginDto> Perfiles { get; private set; } = [];
    public string? Error { get; private set; }

    public IActionResult OnGet() =>
        User.Identity?.IsAuthenticated == true ? LocalRedirect("/") : Page();

    public async Task<IActionResult> OnPostAsync()
    {
        var rut = NormalizaRut(Rut);
        if (rut.Length == 0 || string.IsNullOrEmpty(Password))
            return Fallo(L["Login_ErrRequired"]);

        var hash = CryptoService.Md5Legacy(Password);

        try
        {
            if (PerfilUsuarioId == 0)
            {
                var perfiles = await usuarios.ObtienePerfilesLoginAsync(rut, hash);
                if (perfiles.Count == 0) return Fallo(L["Login_ErrInvalid"]);
                if (perfiles.Count > 1)
                {
                    Perfiles = perfiles;
                    PerfilUsuarioId = perfiles[0].PerfilUsuarioId;
                    ModelState.Clear();   // para que el select tome el valor asignado
                    return Page();        // paso 2: elegir campamento / perfil
                }
                PerfilUsuarioId = perfiles[0].PerfilUsuarioId;
            }

            var u = await usuarios.ObtieneUsuarioAuthAsync(rut, hash, PerfilUsuarioId);
            if (u is null) return Fallo(L["Login_ErrInvalid"]);

            await SignInAsync(u);
            logger.LogInformation("Login usuario {UsuarioId} perfil {PerfilId} campamento {CampamentoId}", u.UsuarioId, u.PerfilId, u.CampamentoId);
            return LocalRedirect(Url.IsLocalUrl(ReturnUrl) ? ReturnUrl! : "/");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error en login");
            return Fallo(L["Login_ErrServer"]);
        }
    }

    private IActionResult Fallo(string msg)
    {
        Error = msg;
        PerfilUsuarioId = 0;
        return Page();
    }

    private static string NormalizaRut(string? rut) =>
        (rut ?? "").Replace("-", "").Replace(".", "").Trim().ToUpperInvariant();

    private Task SignInAsync(UsuarioAuthDto u)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, u.UsuarioId.ToString()),
            new(ClaimTypes.Name, $"{u.Nombre} {u.Apellidos}".Trim()),
            new("rut", u.Rut),
            new("perfilId", u.PerfilId.ToString()),
            new("perfilNombre", u.PerfilNombre),
            new("campamentoId", u.CampamentoId.ToString()),
            new("campamentoNombre", u.CampamentoNombre),
            new("empresaMandanteId", u.EmpresaMandanteId.ToString()),
            new("empresaMandanteNombre", u.EmpresaMandanteNombre),
        };
        if (!string.IsNullOrEmpty(u.Email)) claims.Add(new Claim(ClaimTypes.Email, u.Email));

        var id = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(id), new AuthenticationProperties { IsPersistent = false });
    }
}
