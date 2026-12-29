using SGH.Application.Sesion;
using SGH.Application.Solicitud.DTOs;
using SGH.Application.Solicitud.UseCases;
using SGH.Application.Solicitud.Interfaces;
using SGH.Domain.Alcance;

namespace SGH.Tests.Solicitud;

public class GestionSolicitudesTests
{
    private readonly Falso _falso = new();
    private GestionSolicitudes Caso => new(_falso, _falso);

    [Fact]
    public async Task BusquedaConservaFiltrosYAcotaSesion()
    {
        var fecha = new DateTime(2026, 11, 10, 15, 30, 0);
        var filtros = new FiltroSolicitudesDto(2, 3, fecha, fecha.AddDays(1), 4, 5, "P", 6);
        await Caso.BuscarAsync(filtros, CancellationToken.None);
        Assert.Equal(new FiltroSolicitudesDto(2, 3, fecha.Date, fecha.AddDays(1).Date, 4, 5, "P", 6), _falso.Filtro);
        var sinCampamento = await Assert.ThrowsAsync<ArgumentException>(() => Caso.BuscarAsync(filtros with { CampamentoId = 0 }, CancellationToken.None));
        Assert.Equal(AlcanceSesion.SinCampamento, sinCampamento.Message);
        await Assert.ThrowsAsync<ArgumentException>(() => Caso.BuscarAsync(filtros with { Hasta = fecha.AddDays(-1) }, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => Caso.BuscarAsync(filtros with { Estado = "invalid" }, CancellationToken.None));
        Assert.Equal(1, _falso.Busquedas);
    }

    [Fact]
    public async Task CreacionValidaFechasCorreoYTurnoAntesDeGuardar()
    {
        var datos = Crear();
        await Assert.ThrowsAsync<ArgumentException>(() => Caso.GuardarAsync(datos with { GrupoId = 0 }, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => Caso.GuardarAsync(datos with { TurnoId = null }, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => Caso.GuardarAsync(
            datos with { FechaSolicitud = new DateTime(2020, 1, 1) }, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => Caso.GuardarAsync(datos with { FechaCheckOut = datos.FechaCheckIn!.Value.AddDays(-1) }, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => Caso.GuardarAsync(
            datos with { ConSistemaTurno = true, FechaCheckIn = new DateTime(2026, 11, 11), FechaCheckOut = null }, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => Caso.GuardarAsync(datos with { EmailContactoCampamento = "incorrecto" }, CancellationToken.None));
        Assert.Equal(0, _falso.Guardados);
        Assert.Equal(42, await Caso.GuardarAsync(datos, CancellationToken.None));
        Assert.Equal(1, _falso.Guardados);
        Assert.Equal(datos.GrupoId, _falso.Datos!.GrupoId);
        Assert.Equal(datos.FechaCheckIn, _falso.Datos.FechaCheckIn);
        Assert.Equal(datos.FechaCheckIn, _falso.Datos.FechaCheckOut);
    }

    [Fact]
    public async Task MutacionRechazaSolicitudDeOtroCampamento()
    {
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => Caso.AnularAsync(99, 2, 3, 7, CancellationToken.None));
        Assert.Equal(ReglasAlcance.RegistroAjenoCampamento, ex.Message);
        Assert.Equal(0, _falso.Anulaciones);
    }

    [Fact]
    public async Task ActualizacionNoExigeCamposInmutablesYAnulacionExigeSesion()
    {
        var datos = Crear() with { Id = 42, GrupoId = 0, FechaSolicitud = null, FechaCheckIn = null };
        Assert.Equal(42, await Caso.GuardarAsync(datos, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => Caso.AnularAsync(42, 2, 3, 0, CancellationToken.None));
        await Caso.AnularAsync(42, 2, 3, 7, CancellationToken.None);
        Assert.Equal((42, 2, 3, 7), _falso.Anulacion);
    }

    [Fact]
    public async Task IdentificadoresOpcionalesCeroSeGuardanComoNull()
    {
        await Caso.GuardarAsync(Crear() with
        {
            SolicitanteId = 0, TurnoRotacionId = 0, UnidadNegocioId = 0, DivisionId = 0, DepartamentoId = 0
        }, CancellationToken.None);
        Assert.Null(_falso.Datos!.SolicitanteId);
        Assert.Null(_falso.Datos.TurnoRotacionId);
        Assert.Null(_falso.Datos.UnidadNegocioId);
        Assert.Null(_falso.Datos.DivisionId);
        Assert.Null(_falso.Datos.DepartamentoId);
    }

    [Fact]
    public async Task ListadoPasajerosValidaYTransmiteAlcance()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => Caso.ListarPasajerosAsync(0, 2, 3, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => Caso.ListarPasajerosAsync(42, 2, 0, CancellationToken.None));
        await Caso.ListarPasajerosAsync(42, 2, 3, CancellationToken.None);
        Assert.Equal((42, 2, 3), _falso.ListadoPasajeros);
    }

    [Fact]
    public async Task CuposYEliminacionValidanEntradaYTransfierenAlcance()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => Caso.AgregarCuposAsync(42, 2, 3, 7, 0, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => Caso.AgregarCuposAsync(42, 2, 3, 7, 1000, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => Caso.EliminarPasajeroAsync(42, 0, 2, 3, CancellationToken.None));
        await Caso.AgregarCuposAsync(42, 2, 3, 7, 3, CancellationToken.None);
        await Caso.EliminarPasajeroAsync(42, 9, 2, 3, CancellationToken.None);
        await Assert.ThrowsAsync<ArgumentException>(() => Caso.EliminarPasajerosEnLoteAsync(42, [], 2, 3, CancellationToken.None));
        Assert.Equal(2, await Caso.EliminarPasajerosEnLoteAsync(42, [9, 10], 2, 3, CancellationToken.None));
        Assert.Equal((42, 2, 3, 7, 3), _falso.Cupos);
        Assert.Equal(42, _falso.PasajerosEliminados.SolicitudId);
        Assert.Equal([9, 10], _falso.PasajerosEliminados.PasajeroIds);
        Assert.Equal(2, _falso.PasajerosEliminados.Empresa);
        Assert.Equal(3, _falso.PasajerosEliminados.Campamento);
    }

    [Fact]
    public async Task GuardarPasajeroValidaYNormalizaFechas()
    {
        var datos = new GuardarPasajeroSolicitudDto(42, 0, 9, 2, 3, 7,
            new DateTime(2026, 11, 10, 12, 0, 0), new DateTime(2026, 11, 11, 13, 0, 0));
        await Assert.ThrowsAsync<ArgumentException>(() => Caso.GuardarPasajeroAsync(datos with { UsuarioPasajeroId = 0 }, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => Caso.GuardarPasajeroAsync(datos with { FechaCheckOut = datos.FechaCheckIn.AddDays(-1) }, CancellationToken.None));
        Assert.Equal(9, await Caso.GuardarPasajeroAsync(datos, CancellationToken.None));
        Assert.Equal(datos.FechaCheckIn.Date, _falso.PasajeroGuardado!.FechaCheckIn);
        Assert.Equal(datos.FechaCheckOut!.Value.Date, _falso.PasajeroGuardado.FechaCheckOut);
    }

    [Fact]
    public async Task GuardarPasajeroRechazaUsuarioDuplicadoEnSolicitud()
    {
        _falso.Pasajeros =
        [
            new PasajeroSolicitudDto(1, 9, "Ana", "123456785", "rut", null, null, null, null, null, null, null, "F")
        ];
        var datos = new GuardarPasajeroSolicitudDto(42, 0, 9, 2, 3, 7, DateTime.Today, null);
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => Caso.GuardarPasajeroAsync(datos, CancellationToken.None));
        Assert.Contains("ya se encuentra", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task CargaVinculaPasajeroExistenteEnGrupoSinLlamarMasivo()
    {
        _falso.PasajeroResueltoEnGrupo = 88;
        var filas = new[] { new FilaCargaPasajeroDto(1, "12.345.678-5", "RUT", "Ana", "Pérez", "F") };
        var resultado = await Caso.CargarPasajerosAsync(42, 2, 3, 7, filas, CancellationToken.None);
        Assert.True(resultado[0].Procesada);
        Assert.Contains("vinculado", resultado[0].Mensaje, StringComparison.OrdinalIgnoreCase);
        Assert.Empty(_falso.FilasCargadas);
        Assert.Equal(88, _falso.PasajeroGuardado!.UsuarioPasajeroId);
    }

    [Fact]
    public async Task CargaRechazaIdentificadorDuplicadoEnSolicitud()
    {
        _falso.PasajeroResueltoEnGrupo = null;
        _falso.Pasajeros =
        [
            new PasajeroSolicitudDto(1, 5, "Ana", "123456785", "rut", null, null, null, null, null, null, null, "F")
        ];
        var filas = new[] { new FilaCargaPasajeroDto(1, "12.345.678-5", "RUT", "Luis", "Pérez", "M") };
        var resultado = await Caso.CargarPasajerosAsync(42, 2, 3, 7, filas, CancellationToken.None);
        Assert.False(resultado[0].Procesada);
        Assert.Contains("identificador", resultado[0].Mensaje, StringComparison.OrdinalIgnoreCase);
        Assert.Empty(_falso.FilasCargadas);
    }

    [Fact]
    public async Task GeneracionValidaSesionYTransmiteAlcance()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => Caso.GenerarReservasAsync(42, 2, 0, 7, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => Caso.GenerarReservasAsync(0, 2, 3, 7, CancellationToken.None));
        var falsoSinHabitacion = new Falso();
        falsoSinHabitacion.Pasajeros = [new PasajeroSolicitudDto(1, 2, "A", null, null, null, null, null, null, null, null, null, "M")];
        await Assert.ThrowsAsync<ArgumentException>(() =>
            new GestionSolicitudes(falsoSinHabitacion, falsoSinHabitacion).GenerarReservasAsync(42, 2, 3, 7, CancellationToken.None));
        _falso.Pasajeros = [new PasajeroSolicitudDto(1, 2, "A", null, null, null, null, null, null, 10, "101", null, "M")];
        Assert.Equal(99, await Caso.GenerarReservasAsync(42, 2, 3, 7, CancellationToken.None));
        Assert.Equal((42, 2, 3, 7), _falso.Generacion);
    }

    [Fact]
    public async Task AsignarLoteCargaInventarioUnaVezYPersisteTodas()
    {
        _falso.Pasajeros =
        [
            new PasajeroSolicitudDto(9, 2, "Ana", null, null, null, null, null, null, null, null, null, "F"),
            new PasajeroSolicitudDto(10, 2, "Luis", null, null, null, null, null, null, null, null, null, "M")
        ];
        _falso.HabitacionesDisponibles =
        [
            new(1, "P", 1, "M", 10, "101", 4, "MIXTO", null, null, 0, 0, 4)
        ];
        _falso.ReiniciarContadoresConsulta();
        var items = new[]
        {
            new AsignacionHabitacionItemDto(9, 10),
            new AsignacionHabitacionItemDto(10, 10)
        };
        var total = await Caso.AsignarHabitacionesLoteAsync(42, items, 2, 3, 7, CancellationToken.None);
        Assert.Equal(2, total);
        Assert.Equal(1, _falso.LecturasPasajeros);
        Assert.Equal(1, _falso.LecturasHabitaciones);
        Assert.Equal(2, _falso.Asignaciones.Count);
    }

    [Fact]
    public async Task AsignacionValidaIdentificadoresYTransmiteAlcance()
    {
        _falso.Pasajeros = [new PasajeroSolicitudDto(9, 2, "Ana", null, null, null, null, null, null, null, null, null, "F")];
        _falso.HabitacionesDisponibles =
        [
            new(1, "P", 1, "M", 10, "101", 2, "F", null, null, 0, 0, 2)
        ];
        await Assert.ThrowsAsync<ArgumentException>(() => Caso.AsignarHabitacionAsync(42, 9, 0, 2, 3, 7, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => Caso.AsignarHabitacionAsync(42, 9, 10, 2, 0, 7, CancellationToken.None));
        await Caso.AsignarHabitacionAsync(42, 9, 10, 2, 3, 7, CancellationToken.None);
        Assert.Equal((42, 9, 10, 2, 3, 7), _falso.Asignacion);
    }

    [Fact]
    public async Task AsignacionRechazaGeneroIncompatibleConSexoHabitacion()
    {
        _falso.Pasajeros = [new PasajeroSolicitudDto(9, 2, "Luis", "1-9", null, null, null, null, null, null, null, null, "M")];
        _falso.HabitacionesDisponibles =
        [
            new(1, "P", 1, "M", 10, "102", 2, "F", null, null, 0, 0, 2)
        ];
        var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
            Caso.AsignarHabitacionAsync(42, 9, 10, 2, 3, 7, CancellationToken.None));
        Assert.Contains("género", ex.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(default, _falso.Asignacion);
    }

    [Fact]
    public async Task DesasignacionValidaPasajeroYTransmiteAlcance()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => Caso.DesasignarHabitacionAsync(42, 0, 2, 3, 7, CancellationToken.None));
        await Caso.DesasignarHabitacionAsync(42, 9, 2, 3, 7, CancellationToken.None);
        Assert.Equal((42, 9, 2, 3, 7), _falso.Desasignacion);
    }

    [Fact]
    public async Task CargaNormalizaRutYReportaRechazoPorFila()
    {
        _falso.PasajeroResueltoEnGrupo = null;
        var filas = new[]
        {
            new FilaCargaPasajeroDto(2, "12.345.678-5", "RUT", "Ana", "Pérez", "f"),
            new FilaCargaPasajeroDto(3, "12.345.678-0", "RUT", "Ana", "Pérez", "F"),
            new FilaCargaPasajeroDto(4, "AB12", "dni", "Luis", "Pérez", "M")
        };
        var resultado = await Caso.CargarPasajerosAsync(42, 2, 3, 7, filas, CancellationToken.None);
        Assert.True(resultado[0].Procesada);
        Assert.False(resultado[1].Procesada);
        Assert.True(resultado[2].Procesada);
        Assert.Equal("123456785", _falso.FilasCargadas[0].Identificador);
        Assert.Equal("rut", _falso.FilasCargadas[0].TipoIdentificador);
        Assert.Equal("F", _falso.FilasCargadas[0].Genero);
        Assert.Equal(2, _falso.FilasCargadas.Count);
        Assert.Equal((42, 2, 3, 7), _falso.PeriodoImportacion);
    }

    private static DatosSolicitudDto Crear() => new(
        0, 2, 3, 7, DateTime.Today, new DateTime(2026, 11, 11),
        null, 4, null, false, 8, null, null, null, "contacto@example.com",
        null, null, null, null, null, false);

    private sealed class Falso : IConsultaSolicitudAlojamiento, IComandoSolicitudAlojamiento
    {
        public FiltroSolicitudesDto? Filtro { get; private set; }
        public DatosSolicitudDto? Datos { get; private set; }
        public int Busquedas { get; private set; }
        public int Guardados { get; private set; }
        public int Anulaciones { get; private set; }
        public (int, int, int, int) Anulacion { get; private set; }
        public (int, int, int) ListadoPasajeros { get; private set; }
        public IReadOnlyList<PasajeroSolicitudDto> Pasajeros { get; set; } = [];
        public IReadOnlyList<HabitacionDisponibleSolicitudDto> HabitacionesDisponibles { get; set; } = [];
        public (int, int, int, int, int) Cupos { get; private set; }
        public (int SolicitudId, IReadOnlyList<int> PasajeroIds, int Empresa, int Campamento) PasajerosEliminados { get; private set; }
        public GuardarPasajeroSolicitudDto? PasajeroGuardado { get; private set; }
        public (int, int, int, int) Generacion { get; private set; }
        public (int, int, int, int, int, int) Asignacion { get; private set; }
        public List<(int, int, int, int, int, int)> Asignaciones { get; } = [];
        public int LecturasPasajeros { get; private set; }
        public int LecturasHabitaciones { get; private set; }
        public (int, int, int, int, int) Desasignacion { get; private set; }

        public void ReiniciarContadoresConsulta()
        {
            LecturasPasajeros = 0;
            LecturasHabitaciones = 0;
        }
        public List<FilaCargaPasajeroDto> FilasCargadas { get; } = [];
        public (int, int, int, int)? PeriodoImportacion { get; private set; }

        public Task<IReadOnlyList<SolicitudListadaDto>> BuscarAsync(FiltroSolicitudesDto filtro, CancellationToken cancellationToken)
        {
            Busquedas++;
            Filtro = filtro;
            return Task.FromResult<IReadOnlyList<SolicitudListadaDto>>([]);
        }

        public Task<SolicitudDetalleDto?> ObtenerAsync(int id, int empresaMandanteId, int campamentoId, CancellationToken cancellationToken)
        {
            if (id == 42 && empresaMandanteId == 2 && campamentoId == 3)
                return Task.FromResult<SolicitudDetalleDto?>(DetalleDePrueba);
            return Task.FromResult<SolicitudDetalleDto?>(null);
        }

        private static readonly SolicitudDetalleDto DetalleDePrueba = new(
            42, DateTime.Today, null, null, 2, null, 0, null, 99, null,
            false, null, null, null, null, 3, null, null, null,
            DateTime.Today, DateTime.Today.AddDays(7), "P", null, 7, null, null, null,
            null, null, null, null, null, null, null, null, false);

        public int? PasajeroResueltoEnGrupo { get; set; }

        public Task<IReadOnlyList<PasajeroSolicitudDto>> ListarPasajerosAsync(
            int id, int empresaMandanteId, int campamentoId, CancellationToken cancellationToken)
        {
            ListadoPasajeros = (id, empresaMandanteId, campamentoId);
            LecturasPasajeros++;
            return Task.FromResult(Pasajeros);
        }

        public Task<int?> ResolverPasajeroActivoEnGrupoPorIdentificadorAsync(
            int empresaMandanteId, int grupoId, string tipo, string identificador, CancellationToken cancellationToken) =>
            Task.FromResult(PasajeroResueltoEnGrupo);

        public Task<IReadOnlyList<HabitacionDisponibleSolicitudDto>> HabitacionesDisponiblesAsync(
            int id, int empresaMandanteId, int campamentoId, CancellationToken cancellationToken)
        {
            LecturasHabitaciones++;
            return Task.FromResult(HabitacionesDisponibles);
        }

        public Task<CatalogoSolicitudDto> CatalogoAsync(
            int empresaMandanteId, int campamentoId, int grupoId, CancellationToken cancellationToken) =>
            Task.FromResult(new CatalogoSolicitudDto([], [], [], [], null, null));

        public Task<CatalogoOrganizacionSolicitudDto> OrganizacionAsync(int empresaMandanteId, int unidadId, int divisionId, CancellationToken cancellationToken) =>
            Task.FromResult(new CatalogoOrganizacionSolicitudDto([], [], []));

        public Task<int> GuardarAsync(DatosSolicitudDto solicitud, CancellationToken cancellationToken)
        {
            Guardados++;
            Datos = solicitud;
            return Task.FromResult(42);
        }

        public Task AgregarCuposAsync(int id, int empresa, int campamento, int usuario, int cantidad, CancellationToken cancellationToken)
        {
            Cupos = (id, empresa, campamento, usuario, cantidad);
            return Task.CompletedTask;
        }

        public Task<int> GuardarPasajeroAsync(GuardarPasajeroSolicitudDto pasajero, CancellationToken cancellationToken)
        {
            PasajeroGuardado = pasajero;
            return Task.FromResult(9);
        }

        public Task AsegurarPeriodoImportacionAsync(int solicitudId, int empresaMandanteId, int campamentoId, int usuarioId, CancellationToken cancellationToken)
        {
            PeriodoImportacion = (solicitudId, empresaMandanteId, campamentoId, usuarioId);
            return Task.CompletedTask;
        }

        public Task<ResultadoProcedimientoCargaDto> CargarPasajeroAsync(int id, int empresa, int campamento,
            int usuario, FilaCargaPasajeroDto fila, CancellationToken cancellationToken, bool periodoYaAsegurado = false)
        {
            FilasCargadas.Add(fila);
            return Task.FromResult(new ResultadoProcedimientoCargaDto(true, "OK"));
        }

        public Task<IReadOnlyList<ResultadoProcedimientoCargaDto>> CargarPasajerosEnLoteAsync(int id, int empresa, int campamento,
            int usuario, IReadOnlyList<FilaCargaPasajeroDto> filas, bool periodoYaAsegurado, CancellationToken cancellationToken)
        {
            foreach (var fila in filas)
                FilasCargadas.Add(fila);
            var salidas = filas.Select(_ => new ResultadoProcedimientoCargaDto(true, "OK")).ToList();
            return Task.FromResult<IReadOnlyList<ResultadoProcedimientoCargaDto>>(salidas);
        }

        public Task<int> GenerarReservasAsync(int id, int empresa, int campamento, int usuario, CancellationToken cancellationToken)
        {
            Generacion = (id, empresa, campamento, usuario);
            return Task.FromResult(99);
        }

        public Task AsignarHabitacionAsync(int id, int pasajero, int habitacion, int empresa, int campamento, int usuario, CancellationToken cancellationToken)
        {
            Asignacion = (id, pasajero, habitacion, empresa, campamento, usuario);
            Asignaciones.Add(Asignacion);
            return Task.CompletedTask;
        }

        public Task DesasignarHabitacionAsync(int id, int pasajero, int empresa, int campamento, int usuario, CancellationToken cancellationToken)
        {
            Desasignacion = (id, pasajero, empresa, campamento, usuario);
            return Task.CompletedTask;
        }

        public Task EliminarPasajeroAsync(int id, int pasajero, int empresa, int campamento, CancellationToken cancellationToken) =>
            EliminarPasajerosEnLoteAsync(id, [pasajero], empresa, campamento, cancellationToken);

        public Task EliminarPasajerosEnLoteAsync(int id, IReadOnlyList<int> pasajeros, int empresa, int campamento, CancellationToken cancellationToken)
        {
            PasajerosEliminados = (id, pasajeros.ToList(), empresa, campamento);
            return Task.CompletedTask;
        }

        public Task AnularAsync(int id, int empresaMandanteId, int campamentoId, int usuarioId, CancellationToken cancellationToken)
        {
            Anulaciones++;
            Anulacion = (id, empresaMandanteId, campamentoId, usuarioId);
            return Task.CompletedTask;
        }
    }
}
