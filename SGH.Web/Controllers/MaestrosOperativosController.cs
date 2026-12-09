using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGH.Application.Mid;
using SGH.Application.Sesion;
using SGH.Web.Autorizacion;
using SGH.Web.Cuenta;
using SGH.Web.Mid;

namespace SGH.Web.Controllers;

[Authorize(Policy = PoliticasAplicacion.AdministrarUsuarios)]
public sealed class MaestrosOperativosController(
    MidTurnos midTurnos,
    MidPrecios midPrecios,
    MidPlantillasUbicacion midPlantillas,
    MidActivos midActivos,
    EjecutorPeticionMid ejecutor) : Controller
{
    public const string TurnosRuta = "/Configuracion/Mid/MidTurnos.cs";
    public const string PreciosRuta = "/Configuracion/Mid/MidPrecios.cs";
    public const string PlantillasRuta = "/Configuracion/Mid/MidPlantillasUbicacion.cs";
    public const string ActivosRuta = "/Configuracion/Mid/MidActivos.cs";

    [HttpPost(TurnosRuta)]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> EjecutarTurnos(CancellationToken cancellationToken) =>
        EjecutarAsync(MidTurnos.Opciones, midTurnos.EjecutarAsync, "Turnos", cancellationToken);

    [HttpPost(PreciosRuta)]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> EjecutarPrecios(CancellationToken cancellationToken) =>
        EjecutarAsync(MidPrecios.Opciones, midPrecios.EjecutarAsync, "Precios", cancellationToken);

    [HttpPost(PlantillasRuta)]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> EjecutarPlantillas(CancellationToken cancellationToken) =>
        EjecutarAsync(MidPlantillasUbicacion.Opciones, midPlantillas.EjecutarAsync, "PlantillasUbicacion", cancellationToken);

    [HttpPost(ActivosRuta)]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> EjecutarActivos(CancellationToken cancellationToken) =>
        EjecutarAsync(MidActivos.Opciones, midActivos.EjecutarAsync, "Activos", cancellationToken);

    private async Task<IActionResult> EjecutarAsync(
        IReadOnlyList<AccionApi> opciones,
        Func<FiltroPeticion, DatosSesion, CancellationToken, Task<EjecucionMid>> ejecutar,
        string modulo,
        CancellationToken cancellationToken)
    {
        FiltroPeticion? filtro;
        try
        {
            filtro = await Request.ReadFromJsonAsync<FiltroPeticion>(cancellationToken);
        }
        catch (JsonException)
        {
            return RespuestaDeMid.De(EjecucionMid.Fallo(400, "El Mid no pudo leer la petición."));
        }

        if (string.IsNullOrWhiteSpace(filtro?.Opcion))
            return RespuestaDeMid.De(EjecucionMid.Fallo(400, "El Mid requiere la propiedad opcion."));
        if (opciones.All(accion => accion.Opcion != filtro.Opcion))
            return RespuestaDeMid.De(EjecucionMid.Fallo(400, $"La opción '{filtro.Opcion}' no está en el catálogo del Mid."));

        var sesion = LectorSesion.Leer(User);
        var datosSesion = new DatosSesion(sesion.UsuarioId, sesion.CampamentoId, sesion.EmpresaMandanteId);
        return await ejecutor.EjecutarAsync(
            async () => RespuestaDeMid.De(await ejecutar(filtro, datosSesion, cancellationToken)),
            modulo,
            filtro.Opcion,
            sesion.UsuarioId,
            cancellationToken);
    }
}
