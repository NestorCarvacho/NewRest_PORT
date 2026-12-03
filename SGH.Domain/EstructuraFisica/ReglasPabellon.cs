namespace SGH.Domain.EstructuraFisica;

public static class ReglasPabellon
{
    public const int NombreMaxLength = 100;

    public const string NombreVacio = "Ingrese el nombre del pabellón.";
    public const string NombreLargo = "El nombre del pabellón no puede superar 100 caracteres.";
    public const string IdInvalido = "Seleccione un pabellón.";
    public const string CampamentoInvalido = "Seleccione el campamento.";
    public const string TipoModuloInvalido = "Seleccione el tipo de módulo.";
    public const string MineraInvalida = "No se pudo determinar la minera del mandante en sesión.";
    public const string PabellonAjenoCampamento = "El pabellón no pertenece al campamento indicado.";

    public static string? ValidarNombre(string? nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            return NombreVacio;
        return nombre.Trim().Length > NombreMaxLength ? NombreLargo : null;
    }

    public static string? ValidarId(int id) =>
        id <= 0 ? IdInvalido : null;

    public static string? ValidarCampamento(int campamentoId) =>
        campamentoId <= 0 ? CampamentoInvalido : null;

    public static string? ValidarTipoModulo(int tipoModuloId) =>
        tipoModuloId <= 0 ? TipoModuloInvalido : null;

    public static string? ValidarMinera(int mineraId) =>
        mineraId <= 0 ? MineraInvalida : null;
}