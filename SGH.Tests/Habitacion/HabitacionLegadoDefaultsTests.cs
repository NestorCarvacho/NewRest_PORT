using SGH.Application.Habitacion;
using SGH.Domain.Habitacion.Interfaces;

namespace SGH.Tests.Habitacion;

public sealed class HabitacionLegadoDefaultsTests
{
    [Fact]
    public async Task AltaFuerzaEstadoDisponibleAunqueUiEnvieModificable()
    {
        var consulta = new ConsultaHabitacionFalsa
        {
            Catalogo = new CatalogoHabitacion(
                [], [], [],
                [new OpcionLista("M", "Modificable"), new OpcionLista("D", "Disponible")],
                [], [], [], [])
        };
        var desdeUi = new DatosGuardarHabitacion(
            0, 10, "H-01", true, 2, "M", 1, 0, "M", null, null, true,
            0, 0, 0, 0, false, false, false, null, 0, 1);

        var completado = await HabitacionLegadoDefaults.CompletarAsync(
            desdeUi, 20, 1, consulta, CancellationToken.None);

        Assert.Equal("D", completado.Estado);
    }

    [Fact]
    public void EdicionUsaIsActiveDelDtoYPreservaEstadoOperativo()
    {
        var actual = new HabitacionDetalle(
            31643, "Cabinas P-10", 3407, "M", "R", 10, false, false,
            5, 7, null, null, 1,
            2, 10, 0, 0, 0, false, false, false);

        var inactivar = new DatosGuardarHabitacion(
            31643, 3407, "Cabinas P-10", false, 10, "M", 124, 0, "R", null, null, false,
            0, 0, 0, 0, false, false, false, null, 0, 99);

        var fusionado = HabitacionLegadoDefaults.FusionarEdicion(inactivar, actual);

        Assert.False(fusionado.IsActive);
        Assert.False(fusionado.IsReservable);
        Assert.Equal("Cabinas P-10", fusionado.Nombre);
        Assert.Equal("R", fusionado.Estado);
    }

    [Fact]
    public void FusionarEdicion_aplica_estado_y_observacion_de_bloqueo()
    {
        var actual = new HabitacionDetalle(
            1, "TEST_TEST", 10, "F", "D", 4, true, true,
            1, 0, null, null, 1,
            1, 4, 0, 0, 0, false, false, false);

        var bloquear = new DatosGuardarHabitacion(
            1, 10, "TEST_TEST", true, 4, "F", 1, 0, "B", "Mantenimiento", null, true,
            1, 4, 0, 0, false, false, false, 1, 0, 7);

        var fusionado = HabitacionLegadoDefaults.FusionarEdicion(bloquear, actual);

        Assert.Equal("B", fusionado.Estado);
        Assert.Equal("Mantenimiento", fusionado.ObservacionBloqueo);
    }

    [Fact]
    public void FusionarEdicion_respeta_observacion_vacia_para_limpiar_bloqueo()
    {
        var actual = new HabitacionDetalle(
            1, "H-01", 10, "M", "B", 4, true, true,
            1, 0, "Comentario previo", null, 1,
            1, 4, 0, 0, 0, false, false, false);

        var desbloqueo = new DatosGuardarHabitacion(
            1, 10, "H-01", true, 4, "M", 1, 0, "D", string.Empty, null, true,
            1, 4, 0, 0, false, false, false, 1, 0, 7);

        var fusionado = HabitacionLegadoDefaults.FusionarEdicion(desbloqueo, actual);

        Assert.Equal(string.Empty, fusionado.ObservacionBloqueo);
    }

    [Fact]
    public void EdicionConservaCapacidadYCompletaPersonas()
    {
        var actual = new HabitacionDetalle(
            31643, "Cabinas P-10", 3407, "M", "R", 10, true, true,
            5, 7, null, null, 1,
            2, 10, 0, 0, 0, false, false, false);

        var desdeUi = new DatosGuardarHabitacion(
            31643, 3407, "Cabinas P-10", true, 10, "M", 0, 0, "R", null, null, true,
            0, 0, 0, 0, false, false, false, 2, 0, 99);

        var fusionado = HabitacionLegadoDefaults.FusionarEdicion(desdeUi, actual);

        Assert.Equal(5, fusionado.TipoInstalacionId);
        Assert.Equal(7, fusionado.StandardHabitacionId);
        Assert.Equal(10, fusionado.PersonasCantidadMax);
        Assert.Equal(2, fusionado.BanoId);
    }

    private sealed class ConsultaHabitacionFalsa : IConsultaHabitacion
    {
        public CatalogoHabitacion Catalogo { get; init; } = new([], [], [], [], [], [], [], []);

        public Task<CatalogoHabitacion> CatalogoAsync(int campamentoId, int empresaMandanteId, CancellationToken cancellationToken) =>
            Task.FromResult(Catalogo);

        public Task<IReadOnlyList<HabitacionListada>> ListarAsync(
            FiltroListadoHabitacion filtro, int usuarioId, CancellationToken cancellationToken) =>
            throw new NotImplementedException();

        public Task<HabitacionDetalle?> ObtenerAsync(int id, int campamentoId, CancellationToken cancellationToken) =>
            Task.FromResult<HabitacionDetalle?>(null);

        public Task<int?> ObtenerIdPorNombreEnCampamentoAsync(int campamentoId, string nombre, CancellationToken cancellationToken) =>
            Task.FromResult<int?>(null);
    }
}