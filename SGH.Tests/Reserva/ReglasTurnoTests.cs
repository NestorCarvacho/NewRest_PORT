using SGH.Domain.Reserva;

namespace SGH.Tests.Reserva;

public sealed class ReglasTurnoTests
{
  [Fact]
  public void Patron4x3_bloquea_primeros_cuatro_dias_y_libera_tres()
  {
    var ancla = new DateTime(2026, 1, 1);
    Assert.Equal(7, ReglasTurno.LongitudCiclo(4, 3));
    for (var i = 0; i < 4; i++)
      Assert.True(ReglasTurno.DiaEnTramoBloqueado(ancla, ancla.AddDays(i), 4, 3));
    for (var i = 4; i < 7; i++)
      Assert.False(ReglasTurno.DiaEnTramoBloqueado(ancla, ancla.AddDays(i), 4, 3));
    Assert.True(ReglasTurno.DiaEnTramoBloqueado(ancla, ancla.AddDays(7), 4, 3));
  }

  [Fact]
  public void Sin_sistema_turno_todo_el_rango_cuenta_para_cupo()
  {
    var ancla = new DateTime(2026, 6, 1);
    Assert.True(ReglasTurno.DiaCuentaParaCupo(false, ancla, ancla.AddDays(5), 4, 3));
  }

  [Fact]
  public void Etiqueta_lista_incluye_dia_o_noche()
  {
    Assert.Equal("10x10 - día", ReglasTurno.EtiquetaLista("10x10", "D"));
    Assert.Equal("10x10 - turno noche", ReglasTurno.EtiquetaLista("10x10", "N"));
  }
}