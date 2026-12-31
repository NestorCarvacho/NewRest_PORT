using SGH.Application.Navegacion;

namespace SGH.Tests.Navegacion;

public sealed class MapeoEnlacesMenuTests
{
    [Theory]
    [InlineData("/app/gestion/censo", MenuClaves.Censo)]
    [InlineData("/app/gestion/miscensos", MenuClaves.CensoQr)]
    [InlineData("/app/gestion/misaseos", MenuClaves.AseoQr)]
    [InlineData("/app/gestion/aseoqr", MenuClaves.AseoQr)]
    [InlineData("/app/gestion/solicitud", MenuClaves.Solicitud)]
    [InlineData("/api/solicitudAlojamiento/list", MenuClaves.Solicitud)]
    public void TryMapear_reconoce_rutas_app(string link, string claveEsperada)
    {
        Assert.True(MapeoEnlacesMenu.TryMapear(link, out var mapeo));
        Assert.Equal(claveEsperada, mapeo.ClaveModulo);
    }

    [Fact]
    public void TryMapear_informe_censo_no_abre_modulo_censo()
    {
        Assert.False(MapeoEnlacesMenu.TryMapear("/app/gestion/informe/censo", out _));
    }

    [Theory]
    [InlineData("/app/gestion/informe/reserva")]
    [InlineData("/app/gestion/solicitudempresa")]
    [InlineData("/app/gestion/informe/solicitudempresa")]
    [InlineData("#")]
    public void TryMapear_rutas_no_migradas_sin_mapeo(string link)
    {
        Assert.False(MapeoEnlacesMenu.TryMapear(link, out _));
    }

    [Theory]
    [InlineData("/app/config/usuario")]
    [InlineData("/app/config/usuarios")]
    [InlineData("/app/gestion/usuarios")]
    public void TryMapear_usuarios_migrados(string link)
    {
        Assert.True(MapeoEnlacesMenu.TryMapear(link, out var mapeo));
        Assert.Equal(MenuClaves.Usuarios, mapeo.ClaveModulo);
        Assert.Equal("/Cuenta/Usuarios", mapeo.RutaPagina);
    }

    [Fact]
    public void TryMapear_lista_maestra_config()
    {
        Assert.True(MapeoEnlacesMenu.TryMapear("/app/config/lista", out var mapeo));
        Assert.Equal(MenuClaves.ListasMaestras, mapeo.ClaveModulo);
        Assert.Equal("/Configuracion/Listas", mapeo.RutaPagina);
    }

    [Fact]
    public void TryMapear_unidades_negocio_config()
    {
        Assert.True(MapeoEnlacesMenu.TryMapear("/app/config/unidadesNegocio", out var mapeo));
        Assert.Equal(MenuClaves.UnidadesNegocio, mapeo.ClaveModulo);
        Assert.Equal("/Configuracion/UnidadesNegocio", mapeo.RutaPagina);
    }

    [Fact]
    public void TryMapear_empresas_config()
    {
        Assert.True(MapeoEnlacesMenu.TryMapear("/app/config/empresa", out var mapeo));
        Assert.Equal(MenuClaves.Empresas, mapeo.ClaveModulo);
        Assert.Equal("/Empresas/Datos", mapeo.RutaPagina);
    }

    [Theory]
    [InlineData("/app/config/grupoarticulos/14/articulos", MenuClaves.Articulos, "/Configuracion/Articulos")]
    [InlineData("/app/config/grupoarticulos/14/articulos/8/estados", MenuClaves.EstadosArticulo, "/Configuracion/EstadosArticulo")]
    public void TryMapear_catalogos_anidados(string link, string clave, string ruta)
    {
        Assert.True(MapeoEnlacesMenu.TryMapear(link, out var mapeo));
        Assert.Equal(clave, mapeo.ClaveModulo);
        Assert.Equal(ruta, mapeo.RutaPagina);
    }

    [Theory]
    [InlineData("/app/config/registroinventario", MenuClaves.InventarioHistorial)]
    [InlineData("/app/config/itemsinventario", MenuClaves.InventarioCatalogo)]
    [InlineData("/app/gestion/inventarioqr", MenuClaves.InventarioCaptura)]
    [InlineData("/app/gestion/misinventarios", MenuClaves.InventarioMis)]
    public void TryMapear_inventario_config_legado(string ruta, string claveEsperada)
    {
        Assert.True(MapeoEnlacesMenu.TryMapear(ruta, out var mapeo));
        Assert.Equal(claveEsperada, mapeo.ClaveModulo);
        Assert.Equal("GestionarInventarios", mapeo.Politica);
    }

    [Fact]
    public void TryMapear_inventario_captura_tiene_ruta_pagina()
    {
        Assert.True(MapeoEnlacesMenu.TryMapear("/app/gestion/inventarioqr", out var mapeo));
        Assert.Equal("/Inventario/Datos", mapeo.RutaPagina);
    }

    [Theory]
    [InlineData("/app/config/codigoqr")]
    [InlineData("/app/config/qr")]
    public void TryMapear_codigos_qr_config_legado(string ruta)
    {
        Assert.True(MapeoEnlacesMenu.TryMapear(ruta, out var mapeo));
        Assert.Equal(MenuClaves.CodigosQr, mapeo.ClaveModulo);
        Assert.Equal("/Configuracion/CodigosQr", mapeo.RutaPagina);
        Assert.Equal("GestionarCodigosQr", mapeo.Politica);
    }

    [Fact]
    public void TryMapear_divisiones_config()
    {
        Assert.True(MapeoEnlacesMenu.TryMapear("/app/config/divisiones", out var mapeo));
        Assert.Equal(MenuClaves.Divisiones, mapeo.ClaveModulo);
        Assert.Equal("/Configuracion/Divisiones", mapeo.RutaPagina);
    }

    [Fact]
    public void TryMapear_departamentos_config()
    {
        Assert.True(MapeoEnlacesMenu.TryMapear("/app/config/departamentos", out var mapeo));
        Assert.Equal(MenuClaves.Departamentos, mapeo.ClaveModulo);
        Assert.Equal("/Configuracion/Departamentos", mapeo.RutaPagina);
    }

    [Fact]
    public void TryMapear_areas_empresa_config()
    {
        Assert.True(MapeoEnlacesMenu.TryMapear("/app/config/areasempresa", out var mapeo));
        Assert.Equal(MenuClaves.AreasEmpresa, mapeo.ClaveModulo);
        Assert.Equal("/Configuracion/AreasEmpresa", mapeo.RutaPagina);
    }

    [Fact]
    public void TryMapear_campamentos_config()
    {
        Assert.True(MapeoEnlacesMenu.TryMapear("/app/config/campamento", out var mapeo));
        Assert.Equal(MenuClaves.Campamentos, mapeo.ClaveModulo);
        Assert.Equal("/Configuracion/Campamentos", mapeo.RutaPagina);
    }

    [Fact]
    public void TryMapear_pabellones_config()
    {
        Assert.True(MapeoEnlacesMenu.TryMapear("/app/config/pabellones", out var mapeo));
        Assert.Equal(MenuClaves.Pabellones, mapeo.ClaveModulo);
        Assert.Equal("/Configuracion/Pabellones", mapeo.RutaPagina);
    }

    [Fact]
    public void TryMapear_tipos_modulo_config()
    {
        Assert.True(MapeoEnlacesMenu.TryMapear("/app/config/tipomodulo", out var mapeo));
        Assert.Equal(MenuClaves.TiposModulo, mapeo.ClaveModulo);
        Assert.Equal("/Configuracion/TiposModulo", mapeo.RutaPagina);
    }

    [Fact]
    public void TryMapear_standards_habitacion_config()
    {
        Assert.True(MapeoEnlacesMenu.TryMapear("/app/config/standardhabitacion", out var mapeo));
        Assert.Equal(MenuClaves.StandardsHabitacion, mapeo.ClaveModulo);
        Assert.Equal("/Configuracion/StandardsHabitacion", mapeo.RutaPagina);
    }

    [Fact]
    public void TryMapear_modulos_fisicos_config()
    {
        Assert.True(MapeoEnlacesMenu.TryMapear("/app/config/modulo", out var mapeo));
        Assert.Equal(MenuClaves.Modulos, mapeo.ClaveModulo);
        Assert.Equal("/Configuracion/Modulos", mapeo.RutaPagina);
    }

    [Theory]
    [InlineData("/app/config/perfil")]
    [InlineData("/app/config/perfiles")]
    public void TryMapear_perfiles_config_link_legado(string link)
    {
        Assert.True(MapeoEnlacesMenu.TryMapear(link, out var mapeo));
        Assert.Equal(MenuClaves.PerfilesAdmin, mapeo.ClaveModulo);
        Assert.Equal("/Seguridad/Perfiles", mapeo.RutaPagina);
    }

    [Theory]
    [InlineData("/app/config/habitaciones", MenuClaves.Habitaciones, "/Habitacion/Datos")]
    [InlineData("/app/config/banos", MenuClaves.Banos, "/Habitacion/Banos")]
    [InlineData("/app/config/tiposcama", MenuClaves.TiposCama, "/Habitacion/TiposCama")]
    public void TryMapear_config_habitacion_y_banos(string link, string clave, string ruta)
    {
        Assert.True(MapeoEnlacesMenu.TryMapear(link, out var mapeo));
        Assert.Equal(clave, mapeo.ClaveModulo);
        Assert.Equal(ruta, mapeo.RutaPagina);
    }

    [Fact]
    public void ClavesDesdeRutaPagina_devuelve_modulos_de_la_pagina()
    {
        var claves = MapeoEnlacesMenu.ClavesDesdeRutaPagina("/Reserva/Datos");
        Assert.Contains(MenuClaves.Reserva, claves);
    }
}