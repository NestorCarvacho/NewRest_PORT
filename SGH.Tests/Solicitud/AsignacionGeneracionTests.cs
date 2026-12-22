using SGH.Application.Solicitud.DTOs;
using SGH.Application.Solicitud.UseCases;
using SGH.Domain.Solicitud;

namespace SGH.Tests.Solicitud;

public class AsignacionGeneracionTests
{
    [Fact]
    public void CupoSinPasajeroUsuarioRechazaHabitacionFueraDeListado()
    {
        var pasajeros = new List<PasajeroSolicitudDto>
        {
            new(1, null, null, null, null, null, null,
                "2026-01-01", null, 25, "HAB-25", null, null)
        };
        var disponibles = new List<HabitacionDisponibleSolicitudDto>
        {
            new(1, ".MOD-01", 1, "MOD-1", 2, "HAB-2", 1, "M", null, null, 0, 0, 1)
        };
        var mensaje = GestionSolicitudes.MensajeAsignacionesInvalidasParaGenerar(pasajeros, disponibles);
        Assert.NotNull(mensaje);
        Assert.Contains("HAB-25", mensaje);
    }

    [Theory]
    [InlineData(2, 1, false)]
    [InlineData(1, 1, true)]
    public void CupoSuficienteRespetaDisponiblesLegado(int asignados, int disponibles, bool esperado) =>
        Assert.Equal(esperado, ReglasSolicitudGeneracion.CupoSuficiente(asignados, disponibles));
}