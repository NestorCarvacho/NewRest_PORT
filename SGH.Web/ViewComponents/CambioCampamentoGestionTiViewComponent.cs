using System.ComponentModel;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SGH.Application.Cuenta.DTOs;
using SGH.Domain.Cuenta;
using SGH.Domain.Cuenta.Entities;
using SGH.Domain.Cuenta.Interfaces;
using SGH.Web.Cuenta;

namespace SGH.Web.ViewComponents;

public sealed class CambioCampamentoGestionTiViewComponent(
    IConsultaAutenticacion consulta,
    ILogger<CambioCampamentoGestionTiViewComponent> logger) : ViewComponent
{
    public sealed record Modelo(
        int AsignacionActualId,
        IReadOnlyList<OpcionPerfilDto> Opciones);

    public async Task<IViewComponentResult> InvokeAsync()
    {
        if (!User.Identity?.IsAuthenticated ?? true)
            return Content(string.Empty);

        if (!int.TryParse(UserClaimsPrincipal.FindFirstValue(ClaimsSesion.PerfilId), out var perfilId)
            || !ReglasCuenta.PuedeCambiarCampamentoEnSesion(perfilId))
            return Content(string.Empty);

        var rut = UserClaimsPrincipal.FindFirstValue(ClaimsSesion.Rut);
        if (string.IsNullOrWhiteSpace(rut))
            return Content(string.Empty);

        if (!int.TryParse(UserClaimsPrincipal.FindFirstValue(ClaimsSesion.AsignacionPerfilId), out var asignacionActual))
            asignacionActual = 0;

        IReadOnlyList<PerfilCampamentoUsuario> perfiles;
        try
        {
            perfiles = await consulta.ObtenerCampamentosYPerfilesAsync(rut, HttpContext.RequestAborted);
        }
        catch (SqlException ex)
        {
            logger.LogWarning(ex, "No se pudo cargar campamentos para cambio de sesión Gestion TI.");
            return Content(string.Empty);
        }
        catch (Win32Exception ex)
        {
            logger.LogWarning(ex, "No se pudo conectar a HOTELDB para cambio de campamento Gestion TI.");
            return Content(string.Empty);
        }
        var opciones = perfiles
            .Where(perfil => perfil.PerfilId == MatrizPerfiles.GestionTi)
            .Select(perfil => new OpcionPerfilDto(
                perfil.Id,
                perfil.PerfilId,
                perfil.PerfilNombre,
                perfil.CampamentoId,
                perfil.CampamentoNombre,
                perfil.EmpresaMandanteId,
                perfil.EmpresaMandanteNombre,
                perfil.Etiqueta))
            .ToList();

        if (opciones.Count < 2)
            return Content(string.Empty);

        return View(
            "~/Pages/Shared/Components/CambioCampamentoGestionTi/Default.cshtml",
            new Modelo(asignacionActual, opciones));
    }
}