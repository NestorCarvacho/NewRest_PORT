using SGH.Domain.Navegacion;

namespace SGH.Application.Navegacion;

/// <summary>
/// Arma grupos desde BD: raíz <c>nav</c> → título del desplegable; hijos <c>side</c> → ítems del panel bajo la barra (no panel lateral).
/// </summary>
public static class ConstruirMenuEscritorio
{
    private const string TituloColumnaOrganizacion = "Organización y acceso";
    private const string TituloColumnaEstructura = "Campamento y habitación";

    private static readonly StringComparer Comparador = StringComparer.OrdinalIgnoreCase;

    private static readonly HashSet<string> ClavesConfigOrganizacion = new(Comparador)
    {
        MenuClaves.Usuarios,
        MenuClaves.PerfilesAdmin,
        MenuClaves.PerfilesUsuario,
        MenuClaves.MenusAdmin,
        MenuClaves.PoliticasAdmin,
        MenuClaves.ListasMaestras,
        MenuClaves.UnidadesNegocio,
        MenuClaves.Empresas,
        MenuClaves.Divisiones,
        MenuClaves.Departamentos,
        MenuClaves.AreasEmpresa,
    };

    private static readonly HashSet<string> ClavesConfigEstructura = new(Comparador)
    {
        MenuClaves.Habitaciones,
        MenuClaves.Banos,
        MenuClaves.TiposCama,
        MenuClaves.Campamentos,
        MenuClaves.Pabellones,
        MenuClaves.TiposModulo,
        MenuClaves.StandardsHabitacion,
        MenuClaves.Modulos,
    };

    public static MenuEscritorioVm DesdeFilas(IReadOnlyList<MenuPerfilItem> filas, bool desdeBaseDeDatos)
    {
        if (filas.Count == 0)
            return new MenuEscritorioVm(Array.Empty<MenuGrupoVm>(), desdeBaseDeDatos);

        var raices = filas
            .Where(EsRaizBarra)
            .OrderBy(f => f.Orden)
            .ThenBy(f => f.Nombre, Comparador)
            .ToList();

        if (raices.Count == 0)
            return DesdeFilasPlano(filas, desdeBaseDeDatos);

        var grupos = new List<MenuGrupoVm>();
        foreach (var raiz in raices)
        {
            var hijosFilas = filas
                .Where(f => f.PadreId == raiz.Id)
                .OrderBy(f => f.Orden)
                .ThenBy(f => f.Nombre, Comparador)
                .ToList();

            if (hijosFilas.Count == 0)
                continue;

            var esConfig = EsGrupoConfiguracionRaiz(raiz);
            var columnas = esConfig
                ? ArmarColumnasConfiguracion(hijosFilas)
                : new[] { new MenuColumnaVm(raiz.Nombre, hijosFilas.Select(CrearItem).ToList()) };
            grupos.Add(new MenuGrupoVm(raiz.Nombre, esConfig, columnas, MenuIcono.NormalizarClase(raiz.Icono)));
        }

        return new MenuEscritorioVm(grupos, desdeBaseDeDatos);
    }

    /// <summary>Formato legado sin filas <c>nav</c> (solo <c>side</c> u otras ubicaciones).</summary>
    private static MenuEscritorioVm DesdeFilasPlano(IReadOnlyList<MenuPerfilItem> filas, bool desdeBaseDeDatos)
    {
        var grupos = filas
            .GroupBy(f => string.IsNullOrWhiteSpace(f.Ubicacion) ? "Otros" : f.Ubicacion.Trim(), Comparador)
            .OrderBy(g => g.Key, Comparador)
            .Select(grupo =>
            {
                var items = grupo.OrderBy(f => f.Orden).Select(CrearItem).ToList();
                var titulo = grupo.Key;
                var esConfig = titulo.Contains("config", StringComparison.OrdinalIgnoreCase);
                return new MenuGrupoVm(titulo, esConfig, new[] { new MenuColumnaVm(titulo, items) });
            })
            .ToList();

        return new MenuEscritorioVm(grupos, desdeBaseDeDatos);
    }

    private static bool EsRaizBarra(MenuPerfilItem fila) =>
        string.Equals(fila.Ubicacion, "nav", StringComparison.OrdinalIgnoreCase)
        || fila.PadreId is null or 0;

    private static bool EsGrupoConfiguracionRaiz(MenuPerfilItem raiz) =>
        raiz.Nombre.Contains("configuración", StringComparison.OrdinalIgnoreCase)
        || raiz.Nombre.Contains("configuracion", StringComparison.OrdinalIgnoreCase)
        || raiz.Link.Contains("/config", StringComparison.OrdinalIgnoreCase);

    private static IReadOnlyList<MenuColumnaVm> ArmarColumnasConfiguracion(IReadOnlyList<MenuPerfilItem> hijosFilas)
    {
        var organizacion = new List<MenuItemVm>();
        var estructura = new List<MenuItemVm>();

        foreach (var fila in hijosFilas)
        {
            var item = CrearItem(fila);
            if (VaEnColumnaEstructuraConfig(fila, item))
                estructura.Add(item);
            else
                organizacion.Add(item);
        }

        var columnas = new List<MenuColumnaVm>();
        if (organizacion.Count > 0)
            columnas.Add(new MenuColumnaVm(TituloColumnaOrganizacion, organizacion));
        if (estructura.Count > 0)
            columnas.Add(new MenuColumnaVm(TituloColumnaEstructura, estructura));

        if (columnas.Count >= 2)
            return columnas;

        if (hijosFilas.Count < 2)
            return new[] { new MenuColumnaVm("Configuración", hijosFilas.Select(CrearItem).ToList()) };

        var ordenados = hijosFilas.Select(CrearItem).ToList();
        var mitad = (ordenados.Count + 1) / 2;
        return
        [
            new MenuColumnaVm(TituloColumnaOrganizacion, ordenados.Take(mitad).ToList()),
            new MenuColumnaVm(TituloColumnaEstructura, ordenados.Skip(mitad).ToList())
        ];
    }

    private static bool VaEnColumnaEstructuraConfig(MenuPerfilItem fila, MenuItemVm item)
    {
        if (!string.IsNullOrEmpty(item.ClaveModulo))
        {
            if (ClavesConfigEstructura.Contains(item.ClaveModulo))
                return true;
            if (ClavesConfigOrganizacion.Contains(item.ClaveModulo))
                return false;
        }

        var link = fila.Link ?? "";
        if (link.Contains("codigoqr", StringComparison.OrdinalIgnoreCase)
            || link.Contains("habitacion", StringComparison.OrdinalIgnoreCase)
            || link.Contains("bano", StringComparison.OrdinalIgnoreCase)
            || link.Contains("campamento", StringComparison.OrdinalIgnoreCase)
            || link.Contains("pabellon", StringComparison.OrdinalIgnoreCase)
            || link.Contains("modulo", StringComparison.OrdinalIgnoreCase)
            || link.Contains("standard", StringComparison.OrdinalIgnoreCase))
            return true;

        return fila.Orden is > 0 and < 20;
    }

    private static MenuItemVm CrearItem(MenuPerfilItem fila)
    {
        if (MapeoEnlacesMenu.TryMapear(fila.Link, out var mapeo))
        {
            return new MenuItemVm(
                fila.Nombre,
                mapeo.ClaveModulo,
                mapeo.RutaPagina,
                disponible: true,
                tituloDeshabilitado: null);
        }

        return new MenuItemVm(
            fila.Nombre,
            claveModulo: null,
            rutaPagina: null,
            disponible: false,
            tituloDeshabilitado: "No disponible");
    }
}