using SGH.Application.Solicitud.DTOs;
using SGH.Application.Solicitud.UseCases;
using SGH.Domain.Solicitud;

namespace SGH.Tests.Solicitud;

public class ReglasSolicitudAsignacionTests
{
    [Fact]
    public void FiltrarEmpresaPriorizaHabitacionesDelGrupo()
    {
        var todas = new List<HabitacionDisponibleSolicitudDto>
        {
            new(1, "P1", 1, "M1", 10, "H10", 2, "M", null, null, 5, 0, 2),
            new(1, "P1", 1, "M1", 11, "H11", 2, "M", null, null, 0, 0, 2)
        };
        var filtradas = ReglasSolicitudAsignacion.FiltrarEmpresaOCampamento(todas, 5, h => h.AreaEmpresaContratista);
        Assert.Single(filtradas);
        Assert.Equal(10, filtradas[0].HabitacionId);
    }

    [Fact]
    public void FiltrarSinEmpresaUsaCampamento()
    {
        var todas = new List<HabitacionDisponibleSolicitudDto>
        {
            new(1, "P1", 1, "M1", 10, "H10", 2, "M", null, null, 5, 0, 2),
            new(1, "P1", 1, "M1", 11, "H11", 2, "M", null, null, 0, 0, 2)
        };
        var filtradas = ReglasSolicitudAsignacion.FiltrarEmpresaOCampamento(todas, 99, h => h.AreaEmpresaContratista);
        Assert.Single(filtradas);
        Assert.Equal(11, filtradas[0].HabitacionId);
    }

    [Fact]
    public void HabitacionPreasignadaFueraDeDisponiblesPermiteGenerar()
    {
        var pasajeros = new List<PasajeroSolicitudDto>
        {
            new(1, 99, "Nombre19001 Apellido91905", "100076683", "RUT", null, null,
                "2026-01-01", null, 25, ".MOD-10 | HAB-25", null, "M")
        };
        var disponibles = new List<HabitacionDisponibleSolicitudDto>
        {
            new(1, ".MOD-01", 1, "MOD-1-PISO 1", 2, "HAB-2", 1, "Masculino", null, null, 0, 0, 1)
        };
        Assert.Null(GestionSolicitudes.MensajeAsignacionesInvalidasParaGenerar(pasajeros, disponibles));
    }
}