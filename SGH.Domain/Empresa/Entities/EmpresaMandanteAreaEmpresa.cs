namespace SGH.Domain.Empresa.Entities;

public sealed class EmpresaMandanteAreaEmpresa
{
    public int EmpresaMandanteId { get; set; }
    public int AreaEmpresaContratistaId { get; set; }
    public DateTime FechaCreacion { get; set; }
    public int UsuarioCreacionId { get; set; }
}
