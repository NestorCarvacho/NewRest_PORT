namespace SGH.Domain.Organizacion;

public static class ReglasDivision
{
    public const int NombreMaxLength = 50;
    public const string NombreVacio = "Ingrese el nombre de la división.";
    public const string NombreLargo = "El nombre de la división no puede superar 50 caracteres.";
    public const string IdInvalido = "Seleccione una división.";
    public const string UnidadInvalida = "Seleccione una unidad de negocio.";
    public const string MineraInvalida = "No se pudo determinar la minera del mandante en sesión.";

    public static string? ValidarNombre(string? nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            return NombreVacio;
        return nombre.Trim().Length > NombreMaxLength ? NombreLargo : null;
    }

    public static string? ValidarId(int id) =>
        id <= 0 ? IdInvalido : null;

    public static string? ValidarUnidadNegocio(int unidadNegocioId) =>
        unidadNegocioId <= 0 ? UnidadInvalida : null;

    public static string? ValidarMinera(int mineraId) =>
        mineraId <= 0 ? MineraInvalida : null;
}