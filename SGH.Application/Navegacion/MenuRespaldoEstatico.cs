using SGH.Domain.Cuenta;

namespace SGH.Application.Navegacion;

/// <summary>
/// Respaldo cuando la BD no devuelve filas (entorno sin HOTELDB o perfil sin MenusPerfil cargado).
/// Aproxima el menú fijo previo filtrado por tipo de perfil.
/// </summary>
internal static class MenuRespaldoEstatico
{
    public static MenuEscritorioVm ParaPerfil(int perfilId)
    {
        var esPasajero = MatrizPerfiles.EsPasajero(perfilId);
        var gestion = new List<MenuItemVm>
        {
            Item("Solicitud", MenuClaves.Solicitud, "/Solicitud/Datos"),
            Item("Reserva", MenuClaves.Reserva, "/Reserva/Datos"),
        };

        if (!esPasajero)
        {
            gestion.Add(Item("Censo", MenuClaves.Censo, "/Censo/Datos"));
            gestion.Add(Item("Captura inventario QR", MenuClaves.InventarioCaptura, "/Inventario/Datos"));
            gestion.Add(Item("Historial inventarios", MenuClaves.InventarioHistorial, null));
            gestion.Add(Item("Mis inventarios", MenuClaves.InventarioMis, null));
            gestion.Add(Item("Ítems de inventario", MenuClaves.InventarioCatalogo, null));
            gestion.Add(Item("Exportar inventario", MenuClaves.InventarioExportacion, null));
        }

        var grupos = new List<MenuGrupoVm>
        {
            new(
                "Gestión",
                esConfiguracion: false,
                new[]
                {
                    new MenuColumnaVm("Gestión", gestion)
                })
        };

        if (!esPasajero)
        {
            var configOrganizacion = new List<MenuItemVm>
            {
                Item("Usuarios", MenuClaves.Usuarios, "/Cuenta/Usuarios"),
                Item("Listas", MenuClaves.ListasMaestras, "/Configuracion/Listas"),
                Item("Unidades de negocio", MenuClaves.UnidadesNegocio, "/Configuracion/UnidadesNegocio"),
                Item("Empresas", MenuClaves.Empresas, "/Empresas/Datos"),
                Item("Matriz de empresas", MenuClaves.MatrizEmpresas, "/Configuracion/MatrizEmpresas"),
                Item("Divisiones", MenuClaves.Divisiones, "/Configuracion/Divisiones"),
                Item("Departamentos", MenuClaves.Departamentos, "/Configuracion/Departamentos"),
                Item("Áreas de empresa", MenuClaves.AreasEmpresa, "/Configuracion/AreasEmpresa"),
            };
            var configEstructura = new List<MenuItemVm>
            {
                Item("Habitaciones", MenuClaves.Habitaciones, "/Habitacion/Datos"),
                Item("Baños", MenuClaves.Banos, "/Habitacion/Banos"),
                Item("Campamentos", MenuClaves.Campamentos, "/Configuracion/Campamentos"),
                Item("Pabellones", MenuClaves.Pabellones, "/Configuracion/Pabellones"),
                Item("Turnos", MenuClaves.Turnos, "/Configuracion/Turnos"),
                Item("Precios", MenuClaves.Precios, "/Configuracion/Precios"),
                Item("Plantillas de ubicación", MenuClaves.PlantillasUbicacion, "/Configuracion/PlantillasUbicacion"),
                Item("Activos", MenuClaves.Activos, "/Configuracion/Activos"),
                Item("Grupos de artículos", MenuClaves.GruposArticulos, "/Configuracion/GruposArticulos"),
                Item("Artículos", MenuClaves.Articulos, "/Configuracion/Articulos"),
                Item("Estados de artículo", MenuClaves.EstadosArticulo, "/Configuracion/EstadosArticulo"),
            };
            grupos.Add(new MenuGrupoVm(
                "Configuración",
                esConfiguracion: true,
                new[]
                {
                    new MenuColumnaVm("Organización y acceso", configOrganizacion),
                    new MenuColumnaVm("Campamento y habitación", configEstructura)
                }));
        }

        return new MenuEscritorioVm(grupos, desdeBaseDeDatos: false);
    }

    private static MenuItemVm Item(string nombre, string clave, string? ruta) =>
        new(nombre, clave, ruta, disponible: true, tituloDeshabilitado: null);
}