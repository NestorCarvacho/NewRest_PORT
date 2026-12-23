namespace SGH.Domain.Cuenta;

/// <summary>RUT chileno: módulo 11, formato visual y búsqueda sin puntuación.</summary>
public static class RutChileno
{
    public const int MinimoDigitosCuerpo = 7;
    public const int MaximoDigitosCuerpo = 9;

    public const string RutVacio = "Ingrese el RUT.";
    public const string RutInvalido = "Ingrese un RUT válido.";

    public static string? Validar(string? entrada)
    {
        if (string.IsNullOrWhiteSpace(entrada))
            return RutVacio;

        if (!TryDividir(entrada, out var cuerpo, out var dv))
            return RutInvalido;

        if (cuerpo.Length < MinimoDigitosCuerpo || cuerpo.Length > MaximoDigitosCuerpo)
            return RutInvalido;

        var esperado = CalcularDigitoVerificador(cuerpo);
        if (dv != esperado)
            return RutInvalido;

        return null;
    }

    public static string SinFormato(string? entrada)
    {
        if (!TryDividir(entrada, out var cuerpo, out var dv))
            return LimpiarEntrada(entrada);

        return cuerpo + dv;
    }

    /// <summary>Quita puntos, guiones y espacios conservando letras (búsqueda nombre o RUT).</summary>
    public static string? TextoBusquedaUsuario(string? entrada)
    {
        if (string.IsNullOrWhiteSpace(entrada))
            return null;

        var buffer = new char[entrada.Length];
        var n = 0;
        foreach (var ch in entrada.Trim())
        {
            if (ch is '.' or '-' or ' ')
                continue;
            buffer[n++] = ch;
        }

        return n == 0 ? null : new string(buffer, 0, n);
    }

    /// <summary>Texto parcial para LIKE: solo dígitos y K, sin puntos ni guion.</summary>
    public static string? FiltroBusqueda(string? entrada)
    {
        if (string.IsNullOrWhiteSpace(entrada))
            return null;

        var limpio = LimpiarEntrada(entrada);
        return limpio.Length == 0 ? null : limpio;
    }

    public static string Formatear(string? entrada)
    {
        if (!TryDividir(entrada, out var cuerpo, out var dv))
            return entrada?.Trim() ?? string.Empty;

        return FormatearCuerpo(cuerpo) + "-" + dv;
    }

    private static string LimpiarEntrada(string? entrada)
    {
        if (string.IsNullOrWhiteSpace(entrada))
            return string.Empty;

        Span<char> buffer = stackalloc char[entrada.Length];
        var n = 0;
        foreach (var ch in entrada)
        {
            if (ch is >= '0' and <= '9')
                buffer[n++] = ch;
            else if (ch is 'k' or 'K')
                buffer[n++] = 'K';
        }

        return n == 0 ? string.Empty : new string(buffer[..n]);
    }

    private static bool TryDividir(string? entrada, out string cuerpo, out char dv)
    {
        cuerpo = string.Empty;
        dv = default;
        var limpio = LimpiarEntrada(entrada);
        if (limpio.Length < 2)
            return false;

        dv = limpio[^1];
        cuerpo = limpio[..^1];
        if (dv is >= '0' and <= '9')
        {
            // ok
        }
        else if (dv != 'K')
            return false;

        for (var i = 0; i < cuerpo.Length; i++)
        {
            if (cuerpo[i] is not (>= '0' and <= '9'))
                return false;
        }
        if (cuerpo.Length == 0)
            return false;

        return true;
    }

    private static char CalcularDigitoVerificador(string cuerpo)
    {
        var suma = 0;
        var factor = 2;
        for (var i = cuerpo.Length - 1; i >= 0; i--)
        {
            suma += (cuerpo[i] - '0') * factor;
            factor = factor == 7 ? 2 : factor + 1;
        }

        var resto = 11 - suma % 11;
        return resto switch
        {
            11 => '0',
            10 => 'K',
            var d => (char)('0' + d)
        };
    }

    private static string FormatearCuerpo(string cuerpo)
    {
        if (cuerpo.Length <= 3)
            return cuerpo;

        var partes = new List<string>();
        var resto = cuerpo;
        while (resto.Length > 3)
        {
            partes.Add(resto[^3..]);
            resto = resto[..^3];
        }

        partes.Add(resto);
        partes.Reverse();
        return string.Join('.', partes);
    }
}