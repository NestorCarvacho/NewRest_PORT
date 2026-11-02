namespace SGH.Web.Models;

public class PerfilLoginDto
{
    public int PerfilUsuarioId { get; set; }
    public int UsuarioId { get; set; }
    public int PerfilId { get; set; }
    public string PerfilNombre { get; set; } = "";
    public int CampamentoId { get; set; }
    public string CampamentoNombre { get; set; } = "";
    public int EmpresaMandanteId { get; set; }
    public string CampamentoPerfil { get; set; } = "";
}

public class UsuarioAuthDto
{
    public int UsuarioId { get; set; }
    public string Rut { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public string? Email { get; set; }
    public int PerfilId { get; set; }
    public string PerfilNombre { get; set; } = "";
    public int CampamentoId { get; set; }
    public string CampamentoNombre { get; set; } = "";
    public int EmpresaMandanteId { get; set; }
    public string EmpresaMandanteNombre { get; set; } = "";
    public int? EmpresaContratistaId { get; set; }
}

public class MenuItem
{
    public int Id { get; set; }
    public int? Padre { get; set; }
    public string Ubicacion { get; set; } = "";
    public int Orden { get; set; }
    public string Nombre { get; set; } = "";
    public string Link { get; set; } = "";
    public string? Icono { get; set; }
    public List<MenuItem> Children { get; set; } = new();
}
