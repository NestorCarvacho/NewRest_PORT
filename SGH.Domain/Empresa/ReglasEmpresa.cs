using SGH.Domain.Cuenta;

namespace SGH.Domain.Empresa;

public static class ReglasEmpresa
{
    public const int TipoEmpresaTabla = 3;
    public const int RutMaxLength = 25;
    public const int NombreMaxLength = 100;
    public const int EmailMaxLength = 100;
    public const int TelefonoMaxLength = 50;

    public const string NombreVacio = "Ingrese el nombre de la empresa.";
    public const string NombreLargo = "El nombre de la empresa no puede superar 100 caracteres.";
    public const string RutVacio = "Ingrese el RUT de la empresa.";
    public const string RutLargo = "El RUT no puede superar 25 caracteres.";
    public const string TipoVacio = "Seleccione el tipo de empresa.";
    public const string IdInvalido = "Seleccione una empresa.";
    public const string MineraInvalida = "No se pudo determinar la minera del mandante en sesión.";

    public static string? ValidarNombre(string? nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            return NombreVacio;
        return nombre.Trim().Length > NombreMaxLength ? NombreLargo : null;
    }

    public static string? ValidarRut(string? rut)
    {
        if (string.IsNullOrWhiteSpace(rut))
            return RutVacio;

        var regla = RutChileno.Validar(rut);
        if (regla is not null)
            return regla;

        return rut.Trim().Length > RutMaxLength ? RutLargo : null;
    }

    public static string? ValidarTipo(string? tipoEmpresa) =>
        string.IsNullOrWhiteSpace(tipoEmpresa) ? TipoVacio : null;

    public static string? ValidarId(int id) =>
        id <= 0 ? IdInvalido : null;

    public static string? ValidarMinera(int mineraId) =>
        mineraId <= 0 ? MineraInvalida : null;
}