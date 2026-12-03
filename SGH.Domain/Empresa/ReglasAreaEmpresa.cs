namespace SGH.Domain.Empresa;

public static class ReglasAreaEmpresa
{
    public const int NombreMaxLength = 100;
    public const string NombreVacio = "Ingrese el nombre del área.";
    public const string NombreLargo = "El nombre del área no puede superar 100 caracteres.";
    public const string IdInvalido = "Seleccione un área.";
    public const string EmpresaInvalida = "Seleccione la empresa contratista.";
    public const string MineraInvalida = "No se pudo determinar la minera del mandante en sesión.";
    public const string TurnoAjeno = "El turno no corresponde al mandante de la sesión.";

    public static string? ValidarNombre(string? nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            return NombreVacio;
        return nombre.Trim().Length > NombreMaxLength ? NombreLargo : null;
    }

    public static string? ValidarId(int id) =>
        id <= 0 ? IdInvalido : null;

    public static string? ValidarEmpresa(int empresaId) =>
        empresaId <= 0 ? EmpresaInvalida : null;

    public static string? ValidarMinera(int mineraId) =>
        mineraId <= 0 ? MineraInvalida : null;
}