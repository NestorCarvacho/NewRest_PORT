using SGH.Application.Sesion;
using SGH.Domain.Alcance;

namespace SGH.Application.Mid;

/// <summary>Administración de seguridad: exige mandante de sesión, no campamento.</summary>
public static class AlcanceSeguridadAdmin
{
    public static EjecucionMid? BloquearSiSinMandante(DatosSesion sesion) =>
        sesion.EmpresaMandanteId <= 0
            ? EjecucionMid.Fallo(400, ReglasAlcance.SinEmpresaMandante)
            : null;
}