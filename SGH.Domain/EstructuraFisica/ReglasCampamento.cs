namespace SGH.Domain.EstructuraFisica;

public static class ReglasCampamento
{
    public const int NombreMaxLength = 100;
    public const int EmailMaxLength = 100;

    public const string NombreVacio = "Ingrese el nombre del campamento.";
    public const string NombreLargo = "El nombre del campamento no puede superar 100 caracteres.";
    public const string IdInvalido = "Seleccione un campamento.";
    public const string MandanteInvalido = "Seleccione la empresa mandante.";
    public const string MineraInvalida = "No se pudo determinar la minera del mandante en sesión.";
    public const string CampamentoAjenoMinera = "El campamento no pertenece a la minera de su sesión.";

    public static string? ValidarNombre(string? nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            return NombreVacio;
        return nombre.Trim().Length > NombreMaxLength ? NombreLargo : null;
    }

    public static string? ValidarId(int id) =>
        id <= 0 ? IdInvalido : null;

    public static string? ValidarMandante(int empresaMandanteId) =>
        empresaMandanteId <= 0 ? MandanteInvalido : null;

    public static string? ValidarMinera(int mineraId) =>
        mineraId <= 0 ? MineraInvalida : null;
}