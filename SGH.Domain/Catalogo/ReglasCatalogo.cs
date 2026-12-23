namespace SGH.Domain.Catalogo;

public static class ReglasCatalogo
{
    public static string? ValidarGuardar(CatalogoGuardar datos, string entidad)
    {
        if (string.IsNullOrWhiteSpace(datos.Codigo) || string.IsNullOrWhiteSpace(datos.Nombre))
            return "Ingrese código y nombre.";
        if (entidad == "articulos" && datos.DiasProxEntrega < 0)
            return "Ingrese días para próxima entrega válidos.";
        return null;
    }
}
