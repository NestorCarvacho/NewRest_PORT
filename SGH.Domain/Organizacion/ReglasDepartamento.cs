namespace SGH.Domain.Organizacion;

public static class ReglasDepartamento
{
    public const int NombreMaxLength = 50;
    public const string NombreVacio = "Ingrese el nombre del departamento.";
    public const string NombreLargo = "El nombre del departamento no puede superar 50 caracteres.";
    public const string IdInvalido = "Seleccione un departamento.";
    public const string DivisionInvalida = "Seleccione una división.";
    public const string MineraInvalida = "No se pudo determinar la minera del mandante en sesión.";

    public static string? ValidarNombre(string? nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            return NombreVacio;
        return nombre.Trim().Length > NombreMaxLength ? NombreLargo : null;
    }

    public static string? ValidarId(int id) =>
        id <= 0 ? IdInvalido : null;

    public static string? ValidarDivision(int divisionId) =>
        divisionId <= 0 ? DivisionInvalida : null;

    public static string? ValidarMinera(int mineraId) =>
        mineraId <= 0 ? MineraInvalida : null;
}