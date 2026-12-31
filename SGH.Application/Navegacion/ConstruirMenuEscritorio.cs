using SGH.Domain.Navegacion;

namespace SGH.Application.Navegacion;

/// <summary>
/// Arma grupos desde BD: raíz <c>nav</c> → título del desplegable; hijos <c>side</c> → ítems del panel bajo la barra (no panel lateral).
/// </summary>
public static class ConstruirMenuEscritorio
{
    private const string TituloColumnaOrganizacion = "Organización y acceso";
    private const string TituloColumnaEstructura = "Campamento y habitación";
    private const string TituloColumnaInformesOperativos = "Informes operativos";
    private const string TituloColumnaInformesGestion = "Informes de gestión";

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
        MenuClaves.Turnos,
        MenuClaves.Precios,
        MenuClaves.PlantillasUbicacion,
        MenuClaves.Activos,
        MenuClaves.GruposArticulos,
        MenuClaves.Articulos,
        MenuClaves.EstadosArticulo,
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
                .Where(f => CrearItem(f).Disponible)
                .ToList();

            if (hijosFilas.Count == 0)
                continue;

            var esConfig = EsGrupoConfiguracionRaiz(raiz);
            IReadOnlyList<MenuColumnaVm> columnas = esConfig
                ? ArmarColumnasConfiguracion(hijosFilas)
                : EsGrupoInformesRaiz(raiz)
                    ? ArmarColumnasInformes(hijosFilas)
                    : new[] { new MenuColumnaVm(raiz.Nombre, hijosFilas.Select(CrearItem).Where(i => i.Disponible).ToList()) };
            columnas = OmitirColumnasSinItems(columnas);
            if (columnas.Count == 0 || columnas.All(c => c.Items.Count == 0))
                continue;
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
                var items = grupo.OrderBy(f => f.Orden).Select(CrearItem).Where(i => i.Disponible).ToList();
                if (items.Count == 0)
                    return null;
                var titulo = grupo.Key;
                var esConfig = titulo.Contains("config", StringComparison.OrdinalIgnoreCase);
                return new MenuGrupoVm(titulo, esConfig, new[] { new MenuColumnaVm(titulo, items) });
            })
            .Where(g => g is not null)
            .Cast<MenuGrupoVm>()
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

    private static bool EsGrupoInformesRaiz(MenuPerfilItem raiz) =>
        raiz.Nombre.Contains("informe", StringComparison.OrdinalIgnoreCase)
        || raiz.Link.Contains("/informe", StringComparison.OrdinalIgnoreCase);

    private static IReadOnlyList<MenuColumnaVm> ArmarColumnasConfiguracion(IReadOnlyList<MenuPerfilItem> hijosFilas) =>
        DividirEnDosColumnas(
            hijosFilas,
            TituloColumnaOrganizacion,
            TituloColumnaEstructura,
            "Configuración",
            VaEnColumnaEstructuraConfig);

    private static IReadOnlyList<MenuColumnaVm> ArmarColumnasInformes(IReadOnlyList<MenuPerfilItem> hijosFilas) =>
        DividirEnDosColumnas(
            hijosFilas,
            TituloColumnaInformesOperativos,
            TituloColumnaInformesGestion,
            "Informes",
            VaEnSegundaColumnaInforme);

    private static IReadOnlyList<MenuColumnaVm> DividirEnDosColumnas(
        IReadOnlyList<MenuPerfilItem> hijosFilas,
        string tituloPrimera,
        string tituloSegunda,
        string tituloUnicaColumna,
        Func<MenuPerfilItem, MenuItemVm, bool> vaEnSegundaColumna)
    {
        var primera = new List<MenuItemVm>();
        var segunda = new List<MenuItemVm>();

        foreach (var fila in hijosFilas)
        {
            var item = CrearItem(fila);
            if (!item.Disponible)
                continue;
            if (vaEnSegundaColumna(fila, item))
                segunda.Add(item);
            else
                primera.Add(item);
        }

        var columnas = new List<MenuColumnaVm>();
        if (primera.Count > 0)
            columnas.Add(new MenuColumnaVm(tituloPrimera, primera));
        if (segunda.Count > 0)
            columnas.Add(new MenuColumnaVm(tituloSegunda, segunda));

        if (columnas.Count >= 2)
            return columnas;

        if (hijosFilas.Count < 2)
            return new[] { new MenuColumnaVm(tituloUnicaColumna, hijosFilas.Select(CrearItem).Where(i => i.Disponible).ToList()) };

        var ordenados = hijosFilas.Select(CrearItem).Where(i => i.Disponible).ToList();
        var mitad = (ordenados.Count + 1) / 2;
        return
        [
            new MenuColumnaVm(tituloPrimera, ordenados.Take(mitad).ToList()),
            new MenuColumnaVm(tituloSegunda, ordenados.Skip(mitad).ToList())
        ];
    }

    private static bool VaEnSegundaColumnaInforme(MenuPerfilItem fila, MenuItemVm item)
    {
        var texto = $"{fila.Link} {fila.Nombre}";
        if (texto.Contains("usuario", StringComparison.OrdinalIgnoreCase)
            || texto.Contains("aseo", StringComparison.OrdinalIgnoreCase)
            || texto.Contains("mantencion", StringComparison.OrdinalIgnoreCase)
            || texto.Contains("inventario", StringComparison.OrdinalIgnoreCase)
            || texto.Contains("valija", StringComparison.OrdinalIgnoreCase)
            || texto.Contains("epp", StringComparison.OrdinalIgnoreCase)
            || texto.Contains("desviacion", StringComparison.OrdinalIgnoreCase)
            || texto.Contains("validacion", StringComparison.OrdinalIgnoreCase)
            || texto.Contains("control", StringComparison.OrdinalIgnoreCase)
            || texto.Contains("bitacora", StringComparison.OrdinalIgnoreCase)
            || texto.Contains("powerbi", StringComparison.OrdinalIgnoreCase)
            || texto.Contains("ocupabilidad", StringComparison.OrdinalIgnoreCase))
            return true;

        return fila.Orden >= 50;
    }

    private static IReadOnlyList<MenuColumnaVm> OmitirColumnasSinItems(IReadOnlyList<MenuColumnaVm> columnas) =>
        columnas
            .Select(c => new MenuColumnaVm(c.Titulo, c.Items.Where(i => i.Disponible).ToList()))
            .Where(c => c.Items.Count > 0)
            .ToList();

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