using SGH.Domain.Alcance;
using SGH.Domain.Cuenta;
using SGH.Domain.Cuenta.ValueObjects;

namespace SGH.Domain.Seguridad;

public static class ReglasUsuarioAdmin
{
    public const int TamanoPaginaMinimo = 1;
    public const int TamanoPaginaMaximo = 100;
    public const int TamanoPaginaPorDefecto = 10;
    public const int TamanoCatalogoFiltro = 30;

    public const string RutRequerido = "Ingrese el RUT del usuario.";
    public const string NombreRequerido = "Ingrese el nombre del usuario.";
    public const string ApellidosRequeridos = "Ingrese los apellidos del usuario.";
    public const string PerfilRequerido = "Seleccione un perfil.";
    public const string PaginaInvalida = "La página solicitada no es válida.";
    public const string TamanoPaginaInvalido = "El tamaño de página no es válido.";

    public static string? ValidarListado(int pagina, int tamanoPagina)
    {
        if (pagina < 1)
            return PaginaInvalida;
        if (tamanoPagina < TamanoPaginaMinimo || tamanoPagina > TamanoPaginaMaximo)
            return TamanoPaginaInvalido;
        return null;
    }

    public static (string Columna, bool Ascendente) ResolverOrden(string? columna, string? direccion)
    {
        var col = columna?.Trim().ToLowerInvariant();
        var nombre = col switch
        {
            "rut" => "rut",
            "nombre" => "nombre",
            "apellidos" => "apellidos",
            "perfil" => "perfil",
            "activo" => "activo",
            _ => "apellidos"
        };
        var asc = !string.Equals(direccion, "desc", StringComparison.OrdinalIgnoreCase);
        return (nombre, asc);
    }

    public static string? ValidarAltaEdicion(string? rut, string? nombre, string? apellidos, int perfilId, string? contrasenaNueva, bool esAlta)
    {
        if (string.IsNullOrWhiteSpace(rut))
            return RutRequerido;
        if (string.IsNullOrWhiteSpace(nombre))
            return NombreRequerido;
        if (string.IsNullOrWhiteSpace(apellidos))
            return ApellidosRequeridos;
        if (perfilId <= 0)
            return PerfilRequerido;

        var rutRegla = RutChileno.Validar(rut);
        if (rutRegla is not null)
            return rutRegla;

        if (esAlta)
        {
            var politica = PoliticaContrasena.Evaluar(contrasenaNueva);
            if (!politica.EsValida)
                return politica.Descripcion;
        }
        else if (!string.IsNullOrWhiteSpace(contrasenaNueva))
        {
            var politica = PoliticaContrasena.Evaluar(contrasenaNueva);
            if (!politica.EsValida)
                return politica.Descripcion;
        }

        return null;
    }
}

public static class ReglasPerfilAdmin
{
    public const string NombreRequerido = "Ingrese el nombre del perfil.";

    public static string? ValidarGuardar(string? nombre) =>
        string.IsNullOrWhiteSpace(nombre) ? NombreRequerido : null;
}

public static class ReglasPerfilUsuarioAdmin
{
    public const string UsuarioRequerido = "Seleccione el usuario.";
    public const string PerfilRequerido = "Seleccione el perfil.";
    public const string CampamentoRequerido = "Seleccione el campamento.";

    public static string? ValidarGuardar(int usuarioId, int perfilId, int campamentoId, int empresaMandanteId)
    {
        if (usuarioId <= 0)
            return UsuarioRequerido;
        if (perfilId <= 0)
            return PerfilRequerido;
        if (campamentoId <= 0)
            return CampamentoRequerido;
        if (empresaMandanteId <= 0)
            return ReglasAlcance.SinEmpresaMandante;
        return null;
    }
}

public static class ReglasMenuAdmin
{
    public const string NombreRequerido = "Ingrese el nombre del menú.";
    public const string LinkRequerido = "Ingrese el enlace del menú.";

    public static string? ValidarGuardar(string? nombre, string? link) =>
        string.IsNullOrWhiteSpace(nombre) ? NombreRequerido
        : string.IsNullOrWhiteSpace(link) ? LinkRequerido
        : null;
}

public static class ReglasPoliticaAdmin
{
    public const string NombreRequerido = "Ingrese el nombre de la política.";
    public const string VersionRequerida = "Ingrese la versión.";
    public const string TextoRequerido = "Ingrese el texto de la política.";
    public const string TablaAusente = "La tabla de políticas no está disponible en esta base de datos.";

    public static string? ValidarGuardar(string? nombre, string? version, string? texto)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            return NombreRequerido;
        if (string.IsNullOrWhiteSpace(version))
            return VersionRequerida;
        if (string.IsNullOrWhiteSpace(texto))
            return TextoRequerido;
        return null;
    }
}