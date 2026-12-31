namespace SGH.Application.Navegacion;

public sealed record EnlaceMenuMapeado(
    string ClaveModulo,
    string? RutaPagina,
    string? Politica,
    bool PermitirPasajero);

public static class MapeoEnlacesMenu
{
    /// <summary>
    /// Rutas SPA (<c>/app/...</c>) por sufijo exacto; las más largas primero.
    /// </summary>
    private static readonly (string SufijoRuta, EnlaceMenuMapeado Mapeo)[] RutasApp =
    [
        ("/app/gestion/solicitudalojamiento", new(MenuClaves.Solicitud, "/Solicitud/Datos", "GestionarReservas", true)),
        ("/app/gestion/solicitud", new(MenuClaves.Solicitud, "/Solicitud/Datos", "GestionarReservas", true)),
        ("/app/gestion/miscensos", new(MenuClaves.CensoQr, null, "GestionarCensos", false)),
        ("/app/gestion/misaseos", new(MenuClaves.AseoQr, null, "GestionarAseo", false)),
        ("/app/gestion/aseoqr", new(MenuClaves.AseoQr, null, "GestionarAseo", false)),
        ("/app/gestion/censo", new(MenuClaves.Censo, "/Censo/Datos", "GestionarCensos", false)),
        ("/app/gestion/reserva", new(MenuClaves.Reserva, "/Reserva/Datos", "GestionarReservas", true)),
        ("/app/config/habitaciones", new(MenuClaves.Habitaciones, "/Habitacion/Datos", "GestionarHabitaciones", false)),
        ("/app/config/habitacion", new(MenuClaves.Habitaciones, "/Habitacion/Datos", "GestionarHabitaciones", false)),
        ("/app/config/banos", new(MenuClaves.Banos, "/Habitacion/Banos", "GestionarHabitaciones", false)),
        ("/app/config/bano", new(MenuClaves.Banos, "/Habitacion/Banos", "GestionarHabitaciones", false)),
        ("/app/config/tiposcama", new(MenuClaves.TiposCama, "/Habitacion/TiposCama", "GestionarHabitaciones", false)),
        ("/app/config/tipocama", new(MenuClaves.TiposCama, "/Habitacion/TiposCama", "GestionarHabitaciones", false)),
        ("/app/config/usuario", new(MenuClaves.Usuarios, "/Cuenta/Usuarios", "AdministrarUsuarios", false)),
        ("/app/config/usuarios", new(MenuClaves.Usuarios, "/Cuenta/Usuarios", "AdministrarUsuarios", false)),
        ("/app/gestion/usuarios", new(MenuClaves.Usuarios, "/Cuenta/Usuarios", "AdministrarUsuarios", false)),
        ("/app/config/perfiles", new(MenuClaves.PerfilesAdmin, "/Seguridad/Perfiles", "AdministrarUsuarios", false)),
        ("/app/config/perfil", new(MenuClaves.PerfilesAdmin, "/Seguridad/Perfiles", "AdministrarUsuarios", false)),
        ("/app/config/perfilesusuario", new(MenuClaves.PerfilesUsuario, "/Seguridad/PerfilesUsuario", "AdministrarUsuarios", false)),
        ("/app/config/menus", new(MenuClaves.MenusAdmin, "/Seguridad/Menus", "AdministrarUsuarios", false)),
        ("/app/config/politicas", new(MenuClaves.PoliticasAdmin, "/Seguridad/Politicas", "AdministrarUsuarios", false)),
        ("/app/config/lista", new(MenuClaves.ListasMaestras, "/Configuracion/Listas", "AdministrarUsuarios", false)),
        ("/app/config/unidadesNegocio", new(MenuClaves.UnidadesNegocio, "/Configuracion/UnidadesNegocio", "AdministrarUsuarios", false)),
        ("/app/config/empresa", new(MenuClaves.Empresas, "/Empresas/Datos", "AdministrarUsuarios", false)),
        ("/app/config/divisiones", new(MenuClaves.Divisiones, "/Configuracion/Divisiones", "AdministrarUsuarios", false)),
        ("/app/config/departamentos", new(MenuClaves.Departamentos, "/Configuracion/Departamentos", "AdministrarUsuarios", false)),
        ("/app/config/areasempresa", new(MenuClaves.AreasEmpresa, "/Configuracion/AreasEmpresa", "AdministrarUsuarios", false)),
        ("/app/config/matrizempresas", new(MenuClaves.MatrizEmpresas, "/Configuracion/MatrizEmpresas", "AdministrarUsuarios", false)),
        ("/app/config/campamento", new(MenuClaves.Campamentos, "/Configuracion/Campamentos", "AdministrarUsuarios", false)),
        ("/app/config/pabellones", new(MenuClaves.Pabellones, "/Configuracion/Pabellones", "AdministrarUsuarios", false)),
        ("/app/config/pabellon", new(MenuClaves.Pabellones, "/Configuracion/Pabellones", "AdministrarUsuarios", false)),
        ("/app/config/tipomodulo", new(MenuClaves.TiposModulo, "/Configuracion/TiposModulo", "AdministrarUsuarios", false)),
        ("/app/config/standardhabitacion", new(MenuClaves.StandardsHabitacion, "/Configuracion/StandardsHabitacion", "AdministrarUsuarios", false)),
        ("/app/config/modulo", new(MenuClaves.Modulos, "/Configuracion/Modulos", "AdministrarUsuarios", false)),
        ("/app/config/modulos", new(MenuClaves.Modulos, "/Configuracion/Modulos", "AdministrarUsuarios", false)),
        ("/app/config/turnos", new(MenuClaves.Turnos, "/Configuracion/Turnos", "AdministrarUsuarios", false)),
        ("/app/config/precios", new(MenuClaves.Precios, "/Configuracion/Precios", "AdministrarUsuarios", false)),
        ("/app/config/plantillaubicacion", new(MenuClaves.PlantillasUbicacion, "/Configuracion/PlantillasUbicacion", "AdministrarUsuarios", false)),
        ("/app/config/activos", new(MenuClaves.Activos, "/Configuracion/Activos", "AdministrarUsuarios", false)),
        ("/app/config/grupoarticulos", new(MenuClaves.GruposArticulos, "/Configuracion/GruposArticulos", "AdministrarUsuarios", false)),
        ("/app/config/articulos", new(MenuClaves.Articulos, "/Configuracion/Articulos", "AdministrarUsuarios", false)),
        ("/app/config/articuloestado", new(MenuClaves.EstadosArticulo, "/Configuracion/EstadosArticulo", "AdministrarUsuarios", false)),
        ("/app/config/articuloestados", new(MenuClaves.EstadosArticulo, "/Configuracion/EstadosArticulo", "AdministrarUsuarios", false)),
        ("/app/config/codigoqr", new(MenuClaves.CodigosQr, "/Configuracion/CodigosQr", "GestionarCodigosQr", false)),
        ("/app/config/qr", new(MenuClaves.CodigosQr, "/Configuracion/CodigosQr", "GestionarCodigosQr", false)),
        ("/app/config/registroinventario", new(MenuClaves.InventarioHistorial, null, "GestionarInventarios", false)),
        ("/app/config/itemsinventario", new(MenuClaves.InventarioCatalogo, null, "GestionarInventarios", false)),
        ("/app/gestion/inventarioqr", new(MenuClaves.InventarioCaptura, "/Inventario/Datos", "GestionarInventarios", false)),
        ("/app/gestion/misinventarios", new(MenuClaves.InventarioMis, null, "GestionarInventarios", false)),
        ("/app/config/turno", new(MenuClaves.Turnos, "/Configuracion/Turnos", "AdministrarUsuarios", false)),
        ("/app/config/precio", new(MenuClaves.Precios, "/Configuracion/Precios", "AdministrarUsuarios", false)),
    ];

    /// <summary>Rutas API u otros orígenes sin prefijo <c>/app</c>.</summary>
    private static readonly (string Fragmento, EnlaceMenuMapeado Mapeo)[] FragmentosLegado =
    [
        ("solicitudalojamiento", new(MenuClaves.Solicitud, "/Solicitud/Datos", "GestionarReservas", true)),
        ("miscensos", new(MenuClaves.CensoQr, null, "GestionarCensos", false)),
        ("misaseos", new(MenuClaves.AseoQr, null, "GestionarAseo", false)),
        ("aseoqr", new(MenuClaves.AseoQr, null, "GestionarAseo", false)),
    ];

    public static bool TryMapear(string linkLegado, out EnlaceMenuMapeado mapeo)
    {
        mapeo = default!;
        if (string.IsNullOrWhiteSpace(linkLegado) || linkLegado is "#")
            return false;

        var normalizado = Normalizar(linkLegado);
        if (normalizado.Contains("/app/config/grupoarticulos/", StringComparison.OrdinalIgnoreCase))
        {
            if (normalizado.EndsWith("/estados", StringComparison.OrdinalIgnoreCase)
                || normalizado.EndsWith("/articuloestados", StringComparison.OrdinalIgnoreCase))
            {
                mapeo = new(MenuClaves.EstadosArticulo, "/Configuracion/EstadosArticulo", "AdministrarUsuarios", false);
                return true;
            }
            if (normalizado.EndsWith("/articulos", StringComparison.OrdinalIgnoreCase))
            {
                mapeo = new(MenuClaves.Articulos, "/Configuracion/Articulos", "AdministrarUsuarios", false);
                return true;
            }
        }

        foreach (var (sufijo, regla) in RutasApp)
        {
            if (CoincideSufijoRuta(normalizado, sufijo))
            {
                mapeo = regla;
                return true;
            }
        }

        foreach (var (fragmento, regla) in FragmentosLegado)
        {
            if (normalizado.Contains(fragmento, StringComparison.OrdinalIgnoreCase)
                && !ExcluirFragmento(normalizado, fragmento))
            {
                mapeo = regla;
                return true;
            }
        }

        return false;
    }

    public static IReadOnlyCollection<string> ClavesDesdeRutaPagina(string rutaPagina)
    {
        if (string.IsNullOrWhiteSpace(rutaPagina))
            return Array.Empty<string>();

        var comparer = StringComparison.OrdinalIgnoreCase;
        var claves = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var (_, regla) in RutasApp)
        {
            if (!string.IsNullOrEmpty(regla.RutaPagina) && rutaPagina.StartsWith(regla.RutaPagina, comparer))
                claves.Add(regla.ClaveModulo);
        }

        foreach (var (_, regla) in FragmentosLegado)
        {
            if (!string.IsNullOrEmpty(regla.RutaPagina) && rutaPagina.StartsWith(regla.RutaPagina, comparer))
                claves.Add(regla.ClaveModulo);
        }

        return claves;
    }

    private static bool ExcluirFragmento(string normalizado, string fragmento)
    {
        if (normalizado.Contains("/informe/", StringComparison.OrdinalIgnoreCase))
            return true;

        if (fragmento.Contains("solicitud", StringComparison.OrdinalIgnoreCase)
            && normalizado.Contains("solicitudempresa", StringComparison.OrdinalIgnoreCase))
            return true;

        return false;
    }

    private static bool CoincideSufijoRuta(string normalizado, string sufijo)
    {
        if (!normalizado.EndsWith(sufijo, StringComparison.OrdinalIgnoreCase))
            return false;

        var indice = normalizado.Length - sufijo.Length;
        return indice == 0 || normalizado[indice - 1] == '/';
    }

    private static string Normalizar(string link)
    {
        var sinQuery = link.Split('?', '#')[0];
        return sinQuery
            .Replace('\\', '/')
            .Trim()
            .TrimEnd('/');
    }
}