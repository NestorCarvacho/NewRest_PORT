using SGH.Domain.Solicitud;

namespace SGH.Tests.Solicitud;

public class PlanificadorAsignacionAutomaticaTests
{
  private const int Grupo = 5;

  private static PlanificadorAsignacionAutomatica.HabitacionInventario Hab(
      int id, int camas, string sexo, int empresa = Grupo, bool pre = false) =>
      new(id, camas, sexo, pre, empresa);

  [Fact]
  public void RespetaSeleccionPreviaYCompletaRestantes()
  {
    var lote = new[]
    {
            new PlanificadorAsignacionAutomatica.PasajeroLote(1, "M", null),
            new PlanificadorAsignacionAutomatica.PasajeroLote(2, "M", null),
            new PlanificadorAsignacionAutomatica.PasajeroLote(3, "F", null)
        };
    var habs = new[] { Hab(10, 2, "M"), Hab(11, 1, "F") };
    var plan = PlanificadorAsignacionAutomatica.Planificar(
        lote, [10], new Dictionary<int, int>(), habs, Grupo);
    Assert.Equal(3, plan.Count);
    Assert.Equal(10, plan[0]);
    Assert.Equal(10, plan[1]);
    Assert.Equal(11, plan[2]);
  }

  [Fact]
  public void PrefiereHabitacionAnteriorDelPasajeroSiDisponible()
  {
    var lote = new[]
    {
            new PlanificadorAsignacionAutomatica.PasajeroLote(1, "M", 20),
            new PlanificadorAsignacionAutomatica.PasajeroLote(2, "M", null)
        };
    var habs = new[] { Hab(20, 1, "M"), Hab(21, 2, "M") };
    var plan = PlanificadorAsignacionAutomatica.Planificar(
        lote, [], new Dictionary<int, int>(), habs, Grupo);
    Assert.Equal(20, plan[0]);
    Assert.Equal(21, plan[1]);
  }

  [Fact]
  public void SinCamasDejaPasajerosSinAsignar()
  {
    var lote = new[]
    {
            new PlanificadorAsignacionAutomatica.PasajeroLote(1, "M", null),
            new PlanificadorAsignacionAutomatica.PasajeroLote(2, "M", null)
        };
    var habs = new[] { Hab(10, 1, "M") };
    var plan = PlanificadorAsignacionAutomatica.Planificar(
        lote, [], new Dictionary<int, int>(), habs, Grupo);
    Assert.Equal(10, plan[0]);
    Assert.Null(plan[1]);
  }

  [Fact]
  public void SinGeneroSoloMixto()
  {
    var lote = new[] { new PlanificadorAsignacionAutomatica.PasajeroLote(1, null, null) };
    var habs = new[] { Hab(10, 1, "M"), Hab(11, 1, "MIXTO") };
    var plan = PlanificadorAsignacionAutomatica.Planificar(
        lote, [], new Dictionary<int, int>(), habs, Grupo);
    Assert.Equal(11, plan[0]);
  }

  [Fact]
  public void ReutilizaHabitacionYaUsadaEnElLote()
  {
    var lote = new[]
    {
            new PlanificadorAsignacionAutomatica.PasajeroLote(1, "M", null),
            new PlanificadorAsignacionAutomatica.PasajeroLote(2, "M", null)
        };
    var habs = new[] { Hab(10, 2, "M"), Hab(11, 2, "M") };
    var plan = PlanificadorAsignacionAutomatica.Planificar(
        lote, [], new Dictionary<int, int>(), habs, Grupo);
    Assert.Equal(10, plan[0]);
    Assert.Equal(10, plan[1]);
  }
}