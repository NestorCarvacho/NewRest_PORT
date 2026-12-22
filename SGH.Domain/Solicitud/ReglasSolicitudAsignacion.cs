using System;
using System.Collections.Generic;
using System.Linq;

namespace SGH.Domain.Solicitud;

/// <summary>Prioridad de listado y exenciones de preasignación en solicitud.</summary>
public static class ReglasSolicitudAsignacion
{
    /// <summary>Pasajero con usuario y habitación: la preasignación puede omitir el listado de disponibles.</summary>
    public static bool EximeListadoDisponibles(int? usuarioPasajeroId, int? habitacionId) =>
        usuarioPasajeroId is > 0 && habitacionId is > 0;

    public static IReadOnlyList<T> FiltrarEmpresaOCampamento<T>(
        IReadOnlyList<T> habitaciones,
        int grupoEmpresaId,
        Func<T, int> areaEmpresaContratista)
    {
        if (habitaciones.Count == 0)
            return habitaciones;
        var deEmpresa = habitaciones.Where(h => areaEmpresaContratista(h) == grupoEmpresaId).ToList();
        if (deEmpresa.Count > 0)
            return deEmpresa;
        var deCampamento = habitaciones.Where(h => areaEmpresaContratista(h) == 0).ToList();
        return deCampamento.Count > 0 ? deCampamento : habitaciones;
    }

    public static int PrioridadListado(bool esPreasignada, int areaEmpresaContratista, int grupoEmpresaId)
    {
        if (esPreasignada)
            return 0;
        if (areaEmpresaContratista == grupoEmpresaId)
            return 1;
        return 2;
    }
}