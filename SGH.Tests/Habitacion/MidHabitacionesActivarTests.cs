using SGH.Application.Habitacion.DTOs;
using SGH.Application.Habitacion.Interfaces;
using SGH.Application.Mid;
using SGH.Application.Sesion;
using SGH.Domain.Habitacion.Interfaces;

namespace SGH.Tests.Habitacion;

public sealed class MidHabitacionesActivarTests
{
    [Fact]
    public async Task Activar_devuelve_ok_y_guarda_con_IsActive()
    {
        var gestion = new GestionHabitacionEspia();
        var mid = new MidHabitaciones(gestion, new PlanillaCamasNula());
        var filtro = new FiltroPeticion
        {
            Opcion = "activar",
            Resto = new Dictionary<string, System.Text.Json.JsonElement>
            {
                ["id"] = System.Text.Json.JsonSerializer.SerializeToElement(42)
            }
        };

        var ejecucion = await mid.EjecutarAsync(filtro, new DatosSesion(1, 10, 99), CancellationToken.None);

        Assert.Equal(200, ejecucion.Status);
        Assert.NotNull(gestion.UltimoGuardado);
        Assert.True(gestion.UltimoGuardado!.IsActive);
        Assert.Equal(42, gestion.UltimoGuardado.Id);
    }

    [Fact]
    public async Task Activar_opcion_esta_en_catalogo_Mid()
    {
        Assert.Contains(MidHabitaciones.Opciones, o => o.Opcion == "activar");
    }

    private sealed class GestionHabitacionEspia : IGestionHabitaciones
    {
        public DatosGuardarHabitacion? UltimoGuardado { get; private set; }

        private static readonly HabitacionDetalle Detalle = new(
            42, "H-101", 5, "M", "D", 2, false, true,
            1, 0, null, null, null, 1, 2, 0, 0, 0,
            false, false, false);

        public Task<HabitacionDetalle?> ObtenerAsync(int id, int campamentoId, CancellationToken cancellationToken) =>
            Task.FromResult<HabitacionDetalle?>(id == 42 ? Detalle : null);

        public Task<ResultadoGuardarHabitacion> GuardarAsync(
            DatosGuardarHabitacion datos, int campamentoId, int empresaMandanteId, CancellationToken cancellationToken)
        {
            UltimoGuardado = datos;
            return Task.FromResult(new ResultadoGuardarHabitacion(true, "", datos.Id));
        }

        public Task<ResultadoGuardarHabitacion> AlternarBloqueoAsync(
            int id, int campamentoId, int empresaMandanteId, int usuarioId, string? observacionBloqueo, CancellationToken cancellationToken) =>
            throw new NotImplementedException();

        public Task<IReadOnlyList<HabitacionListada>> ListarAsync(
            FiltroListadoHabitacion filtro, int usuarioId, CancellationToken cancellationToken) =>
            throw new NotImplementedException();

        public Task<CatalogoHabitacion> CatalogoAsync(int campamentoId, int empresaMandanteId, CancellationToken cancellationToken) =>
            throw new NotImplementedException();

        public Task<IReadOnlyList<BanoListado>> ListarBanosAsync(
            int campamentoId, int soloActivos, int banoId = 0, CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public Task<ResultadoGuardarBano> GuardarBanoAsync(
            DatosGuardarBano datos, int campamentoId, CancellationToken cancellationToken) =>
            throw new NotImplementedException();

        public Task<IReadOnlyList<CamaListada>> ListarCamasAsync(
            int habitacionId, int campamentoId, int soloActivas, CancellationToken cancellationToken) =>
            throw new NotImplementedException();

        public Task<ResultadoGuardarCama> GuardarCamaAsync(
            DatosGuardarCama datos, int campamentoId, CancellationToken cancellationToken) =>
            throw new NotImplementedException();

        public Task<IReadOnlyList<TipoCamaListado>> ListarTiposCamaAsync(
            int campamentoId, int soloActivos, int tipoCamaId = 0, CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public Task<ResultadoGuardarTipoCama> GuardarTipoCamaAsync(
            DatosGuardarTipoCama datos, int campamentoId, CancellationToken cancellationToken) =>
            throw new NotImplementedException();

        public Task<IReadOnlyList<ResultadoCargaCamaDto>> CargarCamasAsync(
            int campamentoId, int usuarioId, IReadOnlyList<FilaCargaCamaDto> filas, CancellationToken cancellationToken) =>
            throw new NotImplementedException();
    }

    private sealed class PlanillaCamasNula : IPlanillaCamas
    {
        public byte[] CrearPlantilla(int campamentoId, IReadOnlyList<TipoCamaListado> tiposCama) =>
            throw new NotImplementedException();

        public IReadOnlyList<FilaCargaCamaDto> Leer(Stream archivo) =>
            throw new NotImplementedException();
    }
}