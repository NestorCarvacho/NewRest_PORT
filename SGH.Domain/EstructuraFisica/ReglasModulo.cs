namespace SGH.Domain.EstructuraFisica;

public static class ReglasModulo
{
    public const int NombreMaxLength = 100;

    public const string NombreVacio = "Ingrese el nombre del módulo.";
    public const string NombreLargo = "El nombre del módulo no puede superar 100 caracteres.";
    public const string IdInvalido = "Seleccione un módulo.";
    public const string PabellonInvalido = "Seleccione el pabellón.";
    public const string MineraInvalida = "No se pudo determinar la minera del mandante en sesión.";
    public const string ModuloAjenoPabellon = "El módulo no pertenece al pabellón indicado.";

    public static string? ValidarNombre(string? nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            return NombreVacio;
        return nombre.Trim().Length > NombreMaxLength ? NombreLargo : null;
    }

    public static string? ValidarId(int id) =>
        id <= 0 ? IdInvalido : null;

    public static string? ValidarPabellon(int pabellonId) =>
        pabellonId <= 0 ? PabellonInvalido : null;

    public static string? ValidarMinera(int mineraId) =>
        mineraId <= 0 ? MineraInvalida : null;
}