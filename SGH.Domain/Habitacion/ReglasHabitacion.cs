using SGH.Domain.Habitacion.Interfaces;

namespace SGH.Domain.Habitacion;

/// <summary>
/// Validaciones de infraestructura alineadas a CU-HAB-01 en la medida del modelo HOTELDB
/// (habitación + CantidadCamas; sin entidad Baño).
/// </summary>
public static class ReglasHabitacion
{
    public const string NombreRequerido = "Ingrese el código o nombre de la habitación.";
    public const string ModuloRequerido = "Seleccione el módulo (ubicación física) de la habitación.";
    public const string CantidadCamasInvalida = "La habitación debe tener al menos 1 cama (capacidad física).";
    public const string CantidadCamasMaxima = "La habitación no puede tener más de 4 camas.";
    public const string ObservacionBloqueoRequerida = "Ingrese el motivo del bloqueo de la habitación.";
    public const string ObservacionBloqueoLarga = "El comentario de bloqueo no puede superar 255 caracteres.";
    public const string EstadoBloqueado = "BL";
    public const int MaxCaracteresObservacionBloqueo = 255;
    public const string SexoInvalido = "Seleccione un sexo válido (M, F, O o MIXTO).";
    public const string TipoInstalacionRequerido = "Seleccione el tipo de alojamiento.";
    public const string CapacidadPersonasInvalida = "La capacidad máxima de personas no puede ser menor que la mínima.";
    public const string UsoExclusivoCapacidad = "Para uso exclusivo, la capacidad máxima de personas debe cubrir todas las camas habilitadas.";
    public const string MinutosHigienizacion = "Los minutos de higienización entre turnos no pueden ser negativos.";

    private static readonly HashSet<string> SexosPermitidos =
        new(StringComparer.OrdinalIgnoreCase) { "M", "F", "O", "MIXTO", "HOMBRE", "MUJER" };

    public static string? ValidarAlta(
        string? nombre,
        int moduloId,
        int cantidadCamas,
        string? sexo,
        int tipoInstalacionId,
        int personasMin,
        int personasMax,
        bool usoExclusivo,
        int minutosHigienizacion)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            return NombreRequerido;
        if (moduloId <= 0)
            return ModuloRequerido;
        if (tipoInstalacionId <= 0)
            return TipoInstalacionRequerido;
        if (cantidadCamas < 1)
            return CantidadCamasInvalida;
        if (cantidadCamas > 4)
            return CantidadCamasMaxima;
        if (string.IsNullOrWhiteSpace(sexo) || !SexosPermitidos.Contains(sexo.Trim()))
            return SexoInvalido;
        if (personasMax > 0 && personasMin > personasMax)
            return CapacidadPersonasInvalida;
        if (usoExclusivo && personasMax > 0 && personasMax < cantidadCamas)
            return UsoExclusivoCapacidad;
        if (minutosHigienizacion < 0)
            return MinutosHigienizacion;
        return null;
    }

    public static bool EstaBloqueada(string? estadoHabitacion) =>
        SGH.Domain.Censo.ReglasCenso.EsHabitacionBloqueadaParaCenso(estadoHabitacion);

    /// <summary>Resuelve el código de estado bloqueado según dbo.Listas (IdTabla 8), p. ej. B o BL.</summary>
    public static string ResolverCodigoEstadoBloqueado(IReadOnlyList<OpcionLista>? estados)
    {
        if (estados is { Count: > 0 })
        {
            foreach (var estado in estados)
            {
                var codigo = (estado.Codigo ?? "").Trim();
                if (codigo.Length == 0) continue;
                var u = codigo.ToUpperInvariant();
                if (u is "BL" or "B")
                    return codigo;
                var etiqueta = (estado.Etiqueta ?? "").Trim();
                if (etiqueta.Contains("bloq", StringComparison.OrdinalIgnoreCase))
                    return codigo;
            }
        }
        return EstadoBloqueado;
    }

    /// <summary>Resuelve el código de disponible al desbloquear (por defecto D).</summary>
    public static string ResolverCodigoEstadoDisponible(IReadOnlyList<OpcionLista>? estados)
    {
        if (estados is { Count: > 0 })
        {
            foreach (var estado in estados)
            {
                var codigo = (estado.Codigo ?? "").Trim();
                if (codigo.Length == 0) continue;
                var u = codigo.ToUpperInvariant();
                if (u == "D")
                    return codigo;
                var etiqueta = (estado.Etiqueta ?? "").Trim();
                if (etiqueta.Contains("dispon", StringComparison.OrdinalIgnoreCase))
                    return codigo;
            }
        }
        return "D";
    }

    public static string? ValidarObservacionBloqueo(string? observacion)
    {
        if (string.IsNullOrWhiteSpace(observacion))
            return ObservacionBloqueoRequerida;
        if (observacion.Trim().Length > MaxCaracteresObservacionBloqueo)
            return ObservacionBloqueoLarga;
        return null;
    }

    private static bool EsCategoriaMixta(string codigo) =>
        codigo is "MIXTO" or "O";

    /// <summary>RN-02A: compatibilidad sexo habitación con tipo de sexo del baño (listado y guardado).</summary>
    public static bool SexoCompatibleBano(string? sexoHabitacion, string? tipoSexoBano)
    {
        if (string.IsNullOrWhiteSpace(tipoSexoBano))
            return false;
        var h = NormalizarCodigoSexo(sexoHabitacion);
        var b = NormalizarCodigoSexo(tipoSexoBano);
        if (EsCategoriaMixta(b))
            return h is "M" or "F" or "MIXTO" or "O";
        if (EsCategoriaMixta(h))
            return EsCategoriaMixta(b);
        if (b == "M")
            return h is "M" or "MIXTO";
        if (b == "F")
            return h is "F" or "MIXTO";
        return string.Equals(h, b, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>RN-02 simplificado entre dos códigos de sexo.</summary>
    public static bool SexoCompatible(string? sexoHabitacion, string? sexoComparar)
    {
        if (string.IsNullOrWhiteSpace(sexoComparar))
            return true;
        var h = NormalizarCodigoSexo(sexoHabitacion);
        var c = NormalizarCodigoSexo(sexoComparar);
        if (EsCategoriaMixta(h) && EsCategoriaMixta(c))
            return true;
        if (h == "MIXTO" || c == "MIXTO")
            return true;
        return string.Equals(h, c, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Normaliza el código de sexo a un formato estándar.</summary>
    public static string NormalizarCodigoSexo(string? sexo)
    {
        if (string.IsNullOrWhiteSpace(sexo))
            return "MIXTO";
        var s = sexo.Trim().ToUpperInvariant();
        return s switch
        {
            "HOMBRE" => "M",
            "MUJER" => "F",
            "MASCULINO" => "M",
            "FEMENINO" => "F",
            "OTROS" => "O",
            _ => s
        };
    }
}