using SGH.Domain.Seguridad;

namespace SGH.Tests.Seguridad;

public class ReglasUsuarioAdminTests
{
    [Theory]
    [InlineData(0, 25)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public void ValidarListado_rechaza_paginacion_invalida(int pagina, int tamano)
    {
        Assert.NotNull(ReglasUsuarioAdmin.ValidarListado(pagina, tamano));
    }

    [Fact]
    public void ValidarListado_acepta_paginacion_valida()
    {
        Assert.Null(ReglasUsuarioAdmin.ValidarListado(1, 25));
    }

    [Theory]
    [InlineData("rut", "asc", "rut", true)]
    [InlineData("nombre", "desc", "nombre", false)]
    [InlineData("perfil", "ASC", "perfil", true)]
    [InlineData("desconocido", "asc", "apellidos", true)]
    public void ResolverOrden_mapea_columnas_seguras(string columna, string dir, string esperada, bool asc)
    {
        var (col, ascendente) = ReglasUsuarioAdmin.ResolverOrden(columna, dir);
        Assert.Equal(esperada, col);
        Assert.Equal(asc, ascendente);
    }

    [Fact]
    public void ValidarAlta_requiere_contrasena_en_alta()
    {
        var mensaje = ReglasUsuarioAdmin.ValidarAltaEdicion(
            "12.345.678-9", "Juan", "Pérez", 1, null, esAlta: true);
        Assert.NotNull(mensaje);
    }
}