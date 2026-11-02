using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using SGH.Web.Data;
using SGH.Web.Localization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLocalization(o => o.ResourcesPath = "Resources");

builder.Services.AddRazorPages(o =>
{
    o.Conventions.AuthorizeFolder("/");
    o.Conventions.AllowAnonymousToFolder("/Account");
    o.Conventions.AllowAnonymousToPage("/Error");
    o.Conventions.AllowAnonymousToPage("/Culture");
}).AddViewLocalization();

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.Cookie.Name = "SGH.Auth";
        o.Cookie.HttpOnly = true;
        o.LoginPath = "/Account/Login";
        o.LogoutPath = "/Account/Logout";
        o.AccessDeniedPath = "/Account/Login";
        o.ExpireTimeSpan = TimeSpan.FromHours(8);
        o.SlidingExpiration = true;
    });

builder.Services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IMenuRepository, MenuRepository>();
builder.Services.AddScoped<IReservaRepository, ReservaRepository>();
builder.Services.AddScoped<IReservaCatalogoRepository, ReservaCatalogoRepository>();
builder.Services.AddMemoryCache();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Idioma: lo elige el usuario (cookie, ver /Culture); sin elección se usa el predeterminado, no el del navegador.
app.UseRequestLocalization(o =>
{
    o.DefaultRequestCulture = new RequestCulture(AppCultures.Default);
    o.SupportedCultures = AppCultures.Cultures.ToList();
    o.SupportedUICultures = AppCultures.Cultures.ToList();
    o.RequestCultureProviders = [new CookieRequestCultureProvider()];
});

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Dentro de una pestaña (?_tab=1) las redirecciones locales del servidor conservan el marcador,
// para que el iframe siga usando el layout sin menú.
app.Use(async (ctx, next) =>
{
    if (ctx.Request.Query.ContainsKey("_tab"))
    {
        ctx.Response.OnStarting(() =>
        {
            if (ctx.Response.StatusCode is >= 300 and < 400 && ctx.Response.Headers.Location.Count > 0)
            {
                var loc = ctx.Response.Headers.Location.ToString();
                if (loc.StartsWith('/') && !loc.StartsWith("//") && !loc.Contains("_tab="))
                    ctx.Response.Headers.Location = loc + (loc.Contains('?') ? "&" : "?") + "_tab=1";
            }
            return Task.CompletedTask;
        });
    }
    await next();
});

app.MapRazorPages();

app.Run();
