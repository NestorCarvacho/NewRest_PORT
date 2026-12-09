using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGH.Application.Mid;
using SGH.Application.Sesion;
using SGH.Web.Autorizacion;
using SGH.Web.Cuenta;
using SGH.Web.Mid;

namespace SGH.Web.Controllers;

[Authorize(Policy = PoliticasAplicacion.GestionarInventarios)]
public sealed class InventariosController(MidInventarios mid, EjecutorPeticionMid ejecutor) : Controller
{
    public const string MidRuta = "/Inventario/Mid/MidInventarios.cs";

    [HttpPost(MidRuta)]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Ejecutar([FromBody] FiltroPeticion? filtro, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(filtro?.Opcion))
            return Task.FromResult(RespuestaDeMid.De(EjecucionMid.Fallo(400, "El Mid requiere la propiedad opcion.")));
        if (MidInventarios.Opciones.All(x => x.Opcion != filtro.Opcion))
            return Task.FromResult(RespuestaDeMid.De(EjecucionMid.Fallo(400, $"La opción '{filtro.Opcion}' no está en Mid/MidInventarios.cs.")));
        var sesion = LectorSesion.Leer(User);
        return ejecutor.EjecutarAsync(
            async () => RespuestaDeMid.De(await mid.EjecutarAsync(
                filtro, new DatosSesion(sesion.UsuarioId, sesion.CampamentoId, sesion.EmpresaMandanteId), ct)),
            "Inventario", filtro.Opcion, sesion.UsuarioId, ct);
    }
}
