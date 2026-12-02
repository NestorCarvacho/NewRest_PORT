namespace SGH.Domain.Listas;

public static class ReglasListas
{
    public const string DescripcionVacia = "Ingrese el nombre o descripción del ítem.";
    public const string IdTablaInvalido = "Seleccione un catálogo de lista.";
    public const string Valor1Vacio = "Ingrese el código del ítem (Valor1).";
    public const string ItemNoEditable = "Este ítem no permite modificación.";
    public const string MineraInvalida = "No se pudo determinar la minera del mandante en sesión.";

    public static string? ValidarDescripcion(string? descripcion) =>
        string.IsNullOrWhiteSpace(descripcion) ? DescripcionVacia : null;

    public static string? ValidarIdTabla(int idTabla) =>
        idTabla <= 0 ? IdTablaInvalido : null;

    public static string? ValidarValor1(string? valor1) =>
        string.IsNullOrWhiteSpace(valor1) ? Valor1Vacio : null;

    public static string? ValidarMinera(int mineraId) =>
        mineraId <= 0 ? MineraInvalida : null;
}