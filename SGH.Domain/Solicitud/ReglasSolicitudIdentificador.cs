namespace SGH.Domain.Solicitud;

public static class ReglasSolicitudIdentificador
{
    public static string NormalizarTipo(string? tipo)
    {
        var normalizado = (tipo ?? string.Empty).Trim().ToLowerInvariant();
        return normalizado switch
        {
            "rut" => "rut",
            "dni" or "pasaporte" or "passport" => "dni",
            _ => normalizado
        };
    }

    public static string NormalizarIdentificador(string tipo, string identificador)
    {
        var valor = identificador.Trim();
        if (NormalizarTipo(tipo) == "rut")
            return valor.Replace(".", string.Empty).Replace("-", string.Empty).TrimStart('0');
        return valor.ToUpperInvariant();
    }

    public static bool TipoValido(string? tipo) => NormalizarTipo(tipo) is "rut" or "dni";

    public static bool Coincide(string? tipoA, string? identificadorA, string tipoB, string identificadorB)
    {
        var tipoNormalizado = NormalizarTipo(tipoA);
        if (tipoNormalizado != NormalizarTipo(tipoB) || tipoNormalizado is not ("rut" or "dni"))
            return false;
        return string.Equals(
            NormalizarIdentificador(tipoNormalizado, identificadorA ?? string.Empty),
            NormalizarIdentificador(tipoNormalizado, identificadorB),
            StringComparison.OrdinalIgnoreCase);
    }

    public static string? MensajeSiUsuarioYaEnSolicitud(
        IEnumerable<(int PasajeroId, int? UsuarioPasajeroId)> pasajeros,
        int excluirPasajeroId,
        int usuarioPasajeroId)
    {
        if (usuarioPasajeroId <= 0)
            return null;
        return pasajeros.Any(p => p.UsuarioPasajeroId == usuarioPasajeroId && p.PasajeroId != excluirPasajeroId)
            ? "El pasajero ya se encuentra en la solicitud."
            : null;
    }

    public static string? MensajeSiIdentificadorYaEnSolicitud(
        IEnumerable<(int PasajeroId, int? UsuarioPasajeroId, string? TipoIdentificador, string? Rut)> pasajeros,
        int excluirPasajeroId,
        string tipo,
        string identificador)
    {
        if (string.IsNullOrWhiteSpace(identificador))
            return null;
        var duplicado = pasajeros.Any(p =>
            p.PasajeroId != excluirPasajeroId
            && p.UsuarioPasajeroId is > 0
            && !string.IsNullOrWhiteSpace(p.Rut)
            && Coincide(p.TipoIdentificador, p.Rut, tipo, identificador));
        return duplicado ? "El identificador ya se encuentra en la solicitud." : null;
    }
}