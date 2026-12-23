namespace SGH.Domain.Empresa;

public static class ReglasMatrizEmpresas
{
    public static string? ValidarMinera(int mineraId)
    {
        if (mineraId <= 0)
            return "La minera no está configurada en la sesión.";
        return null;
    }

    public static string? ValidarCreacion(int empresaMandanteId, int areaEmpresaContratistaId)
    {
        if (empresaMandanteId <= 0)
            return "Empresa mandante inválida.";
        if (areaEmpresaContratistaId <= 0)
            return "Área de empresa contratista inválida.";
        return null;
    }

    public static string? ValidarEliminacion(int empresaMandanteId, int areaEmpresaContratistaId)
    {
        if (empresaMandanteId <= 0)
            return "Empresa mandante inválida.";
        if (areaEmpresaContratistaId <= 0)
            return "Área de empresa contratista inválida.";
        return null;
    }
}
