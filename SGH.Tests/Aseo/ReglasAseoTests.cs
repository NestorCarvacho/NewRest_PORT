using SGH.Domain.Aseo;

namespace SGH.Tests.Aseo;

public sealed class ReglasAseoTests
{
    [Fact]
    public void ValidarGuardarQr_rechaza_checklist_incompleto()
    {
        var checklist = new List<DetalleChecklistAseo>
        {
            new(1, false, null, false)
        };

        Assert.Equal("Complete todos los ítems del checklist.", ReglasAseo.ValidarGuardarQr(10, 3, checklist));
    }

    [Fact]
    public void ValidarGuardarQr_acepta_checklist_completo()
    {
        var checklist = new List<DetalleChecklistAseo>
        {
            new(1, true, null, false),
            new(2, true, 1, true)
        };

        Assert.Null(ReglasAseo.ValidarGuardarQr(10, 3, checklist));
    }
}