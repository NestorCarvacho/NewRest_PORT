namespace SGH.Domain.Solicitud;

/// <summary>Planifica asignación automática de camas en solicitud de alojamiento (mismas reglas que el panel Mid).</summary>
public static class PlanificadorAsignacionAutomatica
{
    public readonly record struct PasajeroLote(int Id, string? Genero, int? HabitacionIdActual);

    public readonly record struct HabitacionInventario(
        int HabitacionId,
        int CantidadCamasDisponibles,
        string? Sexo,
        bool EsPreasignada,
        int AreaEmpresaContratista);

    /// <summary>
    /// <paramref name="seleccionPrevia"/>: habitaciones ya elegidas en el panel (&gt;0 id, 0 omitido).
    /// <paramref name="ocupacionFueraDelLote"/>: camas ocupadas por otros pasajeros de la solicitud (habitacionId → cantidad).
    /// Devuelve, por cada pasajero del lote, el id de habitación o <c>null</c> si queda sin cama.
    /// </summary>
    public static IReadOnlyList<int?> Planificar(
        IReadOnlyList<PasajeroLote> lote,
        IReadOnlyList<int> seleccionPrevia,
        IReadOnlyDictionary<int, int> ocupacionFueraDelLote,
        IReadOnlyList<HabitacionInventario> habitaciones,
        int grupoEmpresaId)
    {
        if (lote.Count == 0)
            return [];

        var porId = habitaciones.ToDictionary(h => h.HabitacionId);
        var resultado = new List<int?>(lote.Count);
        var ocupacion = new Dictionary<int, int>(ocupacionFueraDelLote);

        for (var i = 0; i < seleccionPrevia.Count && i < lote.Count; i++)
        {
            var valor = seleccionPrevia[i];
            if (valor > 0)
            {
                if (!TryAplicarOcupacion(ocupacion, porId, valor, lote[i]))
                    return resultado;
                resultado.Add(valor);
            }
            else
                resultado.Add(null);
        }

        var habitacionesUsadas = resultado
            .Where(id => id is > 0)
            .Select(id => id!.Value)
            .ToHashSet();

        for (var i = resultado.Count; i < lote.Count; i++)
        {
            var pasajero = lote[i];
            var elegida = ElegirHabitacion(
                pasajero, ocupacion, porId, grupoEmpresaId, habitacionesUsadas);
            if (elegida is int id)
            {
                TryAplicarOcupacion(ocupacion, porId, id, pasajero);
                habitacionesUsadas.Add(id);
                resultado.Add(id);
            }
            else
                resultado.Add(null);
        }

        return resultado;
    }

    private static int? ElegirHabitacion(
        PasajeroLote pasajero,
        Dictionary<int, int> ocupacion,
        Dictionary<int, HabitacionInventario> porId,
        int grupoEmpresaId,
        HashSet<int> habitacionesUsadasEnLote)
    {
        var candidatos = new List<int>();
        void AgregarSiValido(int habitacionId)
        {
            if (candidatos.Contains(habitacionId))
                return;
            if (!porId.ContainsKey(habitacionId))
                return;
            var prueba = new Dictionary<int, int>(ocupacion);
            if (TryAplicarOcupacion(prueba, porId, habitacionId, pasajero))
                candidatos.Add(habitacionId);
        }

        if (pasajero.HabitacionIdActual is > 0)
            AgregarSiValido(pasajero.HabitacionIdActual.Value);

        foreach (var usada in habitacionesUsadasEnLote.OrderBy(x => x))
            AgregarSiValido(usada);

        var ordenadas = porId.Values
            .OrderBy(h => ReglasSolicitudAsignacion.PrioridadListado(
                h.EsPreasignada, h.AreaEmpresaContratista, grupoEmpresaId))
            .ThenBy(h => PrioridadGenero(h.Sexo, pasajero.Genero))
            .ThenBy(h => h.HabitacionId);

        foreach (var h in ordenadas)
            AgregarSiValido(h.HabitacionId);

        return candidatos.Count > 0 ? candidatos[0] : null;
    }

    private static int PrioridadGenero(string? sexoHabitacion, string? generoPasajero)
    {
        if (!ReglasSolicitudHabitacion.SexoCompatiblePasajero(generoPasajero, sexoHabitacion))
            return 100;
        var g = generoPasajero;
        var s = sexoHabitacion;
        if (string.IsNullOrWhiteSpace(g))
            return string.Equals(s, "MIXTO", StringComparison.OrdinalIgnoreCase) ? 0 : 3;
        var hg = Habitacion.ReglasHabitacion.NormalizarCodigoSexo(sexoHabitacion) ?? "MIXTO";
        var pg = Habitacion.ReglasHabitacion.NormalizarCodigoSexo(generoPasajero);
        if (pg is not null && hg == pg) return 0;
        if (hg == "MIXTO") return 1;
        return 2;
    }

    private static bool TryAplicarOcupacion(
        Dictionary<int, int> ocupacion,
        Dictionary<int, HabitacionInventario> porId,
        int habitacionId,
        PasajeroLote pasajero)
    {
        if (!porId.TryGetValue(habitacionId, out var habitacion))
            return false;

        var usadas = ocupacion.GetValueOrDefault(habitacionId);
        if (usadas >= habitacion.CantidadCamasDisponibles)
            return false;

        if (!ReglasSolicitudHabitacion.SexoCompatiblePasajero(pasajero.Genero, habitacion.Sexo))
            return false;

        ocupacion[habitacionId] = usadas + 1;
        return true;
    }
}