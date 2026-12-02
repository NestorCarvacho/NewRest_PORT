namespace SGH.Domain.Organizacion;

public static class ReglasUnidadNegocio
{
    public const int NombreMaxLength = 9;
    public const string NombreVacio = "Ingrese el nombre de la unidad de negocio.";
    public const string NombreLargo = "El nombre de la unidad de negocio no puede superar 9 caracteres.";
    public const string IdInvalido = "Seleccione una unidad de negocio.";
    public const string MineraInvalida = "No se pudo determinar la minera del mandante en sesión.";

    public static string? ValidarNombre(string? nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            return NombreVacio;
        return nombre.Trim().Length > NombreMaxLength ? NombreLargo : null;
    }

    public static string? ValidarId(int id) =>
        id <= 0 ? IdInvalido : null;

    public static string? ValidarMinera(int mineraId) =>
        mineraId <= 0 ? MineraInvalida : null;
}