namespace SGH.Domain.EstructuraFisica;

public static class ReglasStandardHabitacion
{
    public const int NombreMaxLength = 100;

    public const string NombreVacio = "Ingrese el nombre del estándar de habitación.";
    public const string NombreLargo = "El nombre del estándar no puede superar 100 caracteres.";
    public const string IdInvalido = "Seleccione un estándar de habitación.";
    public const string MandanteInvalido = "Seleccione la empresa mandante.";
    public const string MineraInvalida = "No se pudo determinar la minera del mandante en sesión.";
    public const string StandardAjenoMinera = "El estándar no pertenece a la minera de su sesión.";
    public const string ConReferencias = "El estándar tiene datos relacionados y no puede eliminarse.";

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