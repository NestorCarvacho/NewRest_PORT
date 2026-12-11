namespace SGH.Domain.Reserva;

public static class ReglasTurno
{
    public static string EtiquetaLista(string nombre, string? tipoTurno)
    {
        var patron = (nombre ?? "").Trim();
        if (patron.Length == 0)
            patron = "—";

        var tipo = (tipoTurno ?? "").Trim().ToUpperInvariant();
        var diaNoche = tipo switch
        {
            "D" or "DIA" or "DÍA" => "día",
            "N" or "NOCHE" => "turno noche",
            _ => ""
        };

        if (diaNoche.Length == 0 && tipo.Length > 0)
            diaNoche = tipo.ToLowerInvariant();

        return diaNoche.Length == 0 ? patron : $"{patron} - {diaNoche}";
    }

    /// <summary>
    /// Longitud del ciclo turno (días trabajados + libres). QA: 4x3 → 7, 10x10 → 20.
    /// </summary>
    public static int LongitudCiclo(int diasTrabajados, int diasLibres) =>
        Math.Max(0, diasTrabajados) + Math.Max(0, diasLibres);

    /// <summary>
    /// Indica si un día cae en tramo bloqueado del patrón, anclado en la fecha de llegada (día 0).
    /// Si el ciclo no es válido, se trata como bloqueo continuo (paridad conservadora con cupo).
    /// </summary>
    public static bool DiaEnTramoBloqueado(DateTime ancla, DateTime dia, int diasTrabajados, int diasLibres)
    {
        var ciclo = LongitudCiclo(diasTrabajados, diasLibres);
        if (ciclo <= 0 || diasTrabajados <= 0)
            return true;

        var offset = (dia.Date - ancla.Date).Days;
        if (offset < 0)
            return false;

        var posicion = offset % ciclo;
        return posicion < diasTrabajados;
    }

    /// <summary>
    /// Con sistema de turno desactivado, toda la estadía cuenta como bloqueo continuo.
    /// </summary>
    public static bool DiaCuentaParaCupo(bool conSistemaTurno, DateTime ancla, DateTime dia, int diasTrabajados, int diasLibres) =>
        !conSistemaTurno || DiaEnTramoBloqueado(ancla, dia, diasTrabajados, diasLibres);
}