using System.Net.Mail;
using SGH.Application.Sesion;
using SGH.Application.Solicitud.DTOs;
using SGH.Application.Solicitud.Interfaces;
using SGH.Domain.Alcance;
using SGH.Domain.Solicitud;

namespace SGH.Application.Solicitud.UseCases;

public sealed class GestionSolicitudes(IConsultaSolicitudAlojamiento consulta, IComandoSolicitudAlojamiento comando)
    : IGestionSolicitudes
{
    public async Task<IReadOnlyList<SolicitudListadaDto>> BuscarAsync(FiltroSolicitudesDto filtro, CancellationToken cancellationToken)
    {
        ValidarSesion(filtro.EmpresaMandanteId, filtro.CampamentoId);
        if (filtro.Desde.Date > filtro.Hasta.Date)
            throw new ArgumentException("La fecha desde no puede ser posterior a la fecha hasta.");
        if (filtro.Hasta.Date == DateTime.MaxValue.Date)
            throw new ArgumentException("La fecha hasta está fuera del rango permitido.");
        if (filtro.GrupoId < 0 || filtro.SolicitanteId < 0 || filtro.Numero < 0
            || string.IsNullOrWhiteSpace(filtro.Estado) || filtro.Estado.Length != 1)
            throw new ArgumentException("Los filtros de solicitud no son válidos.");
        return await consulta.BuscarAsync(filtro with { Desde = filtro.Desde.Date, Hasta = filtro.Hasta.Date }, cancellationToken);
    }

    public async Task<SolicitudDetalleDto?> ObtenerAsync(int id, int empresaMandanteId, int campamentoId, CancellationToken cancellationToken)
    {
        ValidarSesion(empresaMandanteId, campamentoId);
        if (id <= 0)
            throw new ArgumentException("Seleccione una solicitud válida.");
        return await consulta.ObtenerAsync(id, empresaMandanteId, campamentoId, cancellationToken);
    }

    public async Task<IReadOnlyList<PasajeroSolicitudDto>> ListarPasajerosAsync(
        int id, int empresaMandanteId, int campamentoId, CancellationToken cancellationToken)
    {
        ValidarSesion(empresaMandanteId, campamentoId);
        if (id <= 0)
            throw new ArgumentException("Seleccione una solicitud válida.");
        return await consulta.ListarPasajerosAsync(id, empresaMandanteId, campamentoId, cancellationToken);
    }

    public async Task<IReadOnlyList<HabitacionDisponibleSolicitudDto>> HabitacionesDisponiblesAsync(
        int id, int empresaMandanteId, int campamentoId, CancellationToken cancellationToken)
    {
        ValidarSesion(empresaMandanteId, campamentoId);
        if (id <= 0)
            throw new ArgumentException("Seleccione una solicitud válida.");
        return await consulta.HabitacionesDisponiblesAsync(id, empresaMandanteId, campamentoId, cancellationToken);
    }

    public async Task AgregarCuposAsync(int id, int empresaMandanteId, int campamentoId, int usuarioId, int cantidad, CancellationToken cancellationToken)
    {
        await ExigirSolicitudDelCampamentoAsync(id, empresaMandanteId, campamentoId, cancellationToken);
        if (usuarioId <= 0 || cantidad is < 1 or > 999)
            throw new ArgumentException("Indique un usuario y una cantidad de cupos válidos.");
        await comando.AgregarCuposAsync(id, empresaMandanteId, campamentoId, usuarioId, cantidad, cancellationToken);
    }

    public async Task EliminarPasajeroAsync(int id, int pasajeroId, int empresaMandanteId, int campamentoId, CancellationToken cancellationToken)
    {
        await EliminarPasajerosEnLoteAsync(id, [pasajeroId], empresaMandanteId, campamentoId, cancellationToken);
    }

    public async Task<int> EliminarPasajerosEnLoteAsync(int id, IReadOnlyList<int> pasajeroIds, int empresaMandanteId, int campamentoId, CancellationToken cancellationToken)
    {
        await ExigirSolicitudDelCampamentoAsync(id, empresaMandanteId, campamentoId, cancellationToken);
        var ids = pasajeroIds.Where(p => p > 0).Distinct().ToList();
        if (ids.Count == 0)
            throw new ArgumentException("Seleccione al menos un pasajero válido.");
        await comando.EliminarPasajerosEnLoteAsync(id, ids, empresaMandanteId, campamentoId, cancellationToken);
        return ids.Count;
    }

    public async Task<int> GuardarPasajeroAsync(GuardarPasajeroSolicitudDto pasajero, CancellationToken cancellationToken)
    {
        await ExigirSolicitudDelCampamentoAsync(pasajero.SolicitudId, pasajero.EmpresaMandanteId, pasajero.CampamentoId, cancellationToken);
        if (pasajero.PasajeroId < 0 ||
            pasajero.UsuarioPasajeroId <= 0 || pasajero.UsuarioId <= 0 || pasajero.FechaCheckIn == default)
            throw new ArgumentException("Indique un pasajero y una fecha de check-in válidos.");
        if (pasajero.FechaCheckOut.HasValue && pasajero.FechaCheckOut.Value.Date < pasajero.FechaCheckIn.Date)
            throw new ArgumentException("La fecha de check-out no puede ser anterior a la de check-in.");
        var pasajerosEnSolicitud = await consulta.ListarPasajerosAsync(
            pasajero.SolicitudId, pasajero.EmpresaMandanteId, pasajero.CampamentoId, cancellationToken);
        var duplicado = ReglasSolicitudIdentificador.MensajeSiUsuarioYaEnSolicitud(
            pasajerosEnSolicitud.Select(p => (p.Id, p.UsuarioPasajeroId)), pasajero.PasajeroId, pasajero.UsuarioPasajeroId);
        if (duplicado is not null)
            throw new ArgumentException(duplicado);
        return await comando.GuardarPasajeroAsync(pasajero with
        {
            FechaCheckIn = pasajero.FechaCheckIn.Date,
            FechaCheckOut = pasajero.FechaCheckOut?.Date
        }, cancellationToken);
    }

    public async Task<int> GenerarReservasAsync(int id, int empresaMandanteId, int campamentoId, int usuarioId, CancellationToken cancellationToken)
    {
        await ExigirSolicitudDelCampamentoAsync(id, empresaMandanteId, campamentoId, cancellationToken);
        if (usuarioId <= 0)
            throw new ArgumentException("Indique un usuario válido.");
        var pasajeros = await consulta.ListarPasajerosAsync(id, empresaMandanteId, campamentoId, cancellationToken);
        if (pasajeros.Count == 0)
            throw new ArgumentException("La solicitud no tiene pasajeros.");
        if (pasajeros.Any(p => p.HabitacionId is null or <= 0))
            throw new ArgumentException("Asigne una habitación a todos los pasajeros antes de generar reservas.");
        var habitaciones = await consulta.HabitacionesDisponiblesAsync(id, empresaMandanteId, campamentoId, cancellationToken);
        var mensajeAsignacion = MensajeAsignacionesInvalidasParaGenerar(pasajeros, habitaciones);
        if (mensajeAsignacion is not null)
            throw new ArgumentException(mensajeAsignacion);
        return await comando.GenerarReservasAsync(id, empresaMandanteId, campamentoId, usuarioId, cancellationToken);
    }

    internal static string? MensajeAsignacionesInvalidasParaGenerar(
        IReadOnlyList<PasajeroSolicitudDto> pasajeros,
        IReadOnlyList<HabitacionDisponibleSolicitudDto> habitaciones)
    {
        var disponiblesPorId = habitaciones.ToDictionary(h => h.HabitacionId);
        foreach (var pasajero in pasajeros.Where(p => p.HabitacionId is > 0))
        {
            if (disponiblesPorId.ContainsKey(pasajero.HabitacionId!.Value))
                continue;
            if (ReglasSolicitudAsignacion.EximeListadoDisponibles(pasajero.UsuarioPasajeroId, pasajero.HabitacionId))
                continue;
            var etiqueta = EtiquetaHabitacionPasajero(pasajero);
            var referencia = ReferenciaPasajero(pasajero);
            return ReglasSolicitudGeneracion.MensajeHabitacionNoDisponible(etiqueta, referencia);
        }

        foreach (var grupo in pasajeros.Where(p => p.HabitacionId is > 0).GroupBy(p => p.HabitacionId))
        {
            if (!disponiblesPorId.TryGetValue(grupo.Key!.Value, out var disp))
            {
                if (grupo.All(p => ReglasSolicitudAsignacion.EximeListadoDisponibles(p.UsuarioPasajeroId, p.HabitacionId)))
                    continue;
                var pasajero = grupo.First();
                return ReglasSolicitudGeneracion.MensajeHabitacionNoDisponible(
                    EtiquetaHabitacionPasajero(pasajero), ReferenciaPasajero(pasajero));
            }
            var cantidad = grupo.Count();
            if (!ReglasSolicitudGeneracion.CupoSuficiente(cantidad, disp.CantidadCamasDisponibles))
            {
                var etiqueta = disp.HabitacionName ?? $"Id {disp.HabitacionId}";
                return ReglasSolicitudGeneracion.MensajeCupoInsuficiente(etiqueta, cantidad, disp.CantidadCamasDisponibles);
            }
        }

        return null;
    }

    private static string EtiquetaHabitacionPasajero(PasajeroSolicitudDto pasajero) =>
        string.IsNullOrWhiteSpace(pasajero.Habitacion)
            ? $"Id {pasajero.HabitacionId}"
            : pasajero.Habitacion.Trim();

    private static string ReferenciaPasajero(PasajeroSolicitudDto pasajero) =>
        string.IsNullOrWhiteSpace(pasajero.NombrePasajero)
            ? (string.IsNullOrWhiteSpace(pasajero.Rut) ? $"cupo {pasajero.Id}" : pasajero.Rut.Trim())
            : pasajero.NombrePasajero.Trim();

    public async Task PrepararImportacionPasajerosAsync(
        int id, int empresaMandanteId, int campamentoId, int usuarioId, CancellationToken cancellationToken)
    {
        await ExigirSolicitudDelCampamentoAsync(id, empresaMandanteId, campamentoId, cancellationToken);
        if (usuarioId <= 0)
            throw new ArgumentException("Indique un usuario válido.");
        await comando.AsegurarPeriodoImportacionAsync(id, empresaMandanteId, campamentoId, usuarioId, cancellationToken);
    }

    public async Task<IReadOnlyList<ResultadoCargaPasajeroDto>> CargarPasajerosAsync(
        int id, int empresaMandanteId, int campamentoId, int usuarioId, IReadOnlyList<FilaCargaPasajeroDto> filas,
        CancellationToken cancellationToken, bool prepararPeriodoImportacion = true)
    {
        await ExigirSolicitudDelCampamentoAsync(id, empresaMandanteId, campamentoId, cancellationToken);
        if (usuarioId <= 0)
            throw new ArgumentException("Indique un usuario válido.");
        if (prepararPeriodoImportacion)
            await comando.AsegurarPeriodoImportacionAsync(id, empresaMandanteId, campamentoId, usuarioId, cancellationToken);
        var detalle = await consulta.ObtenerAsync(id, empresaMandanteId, campamentoId, cancellationToken)
            ?? throw new ArgumentException(ReglasAlcance.RegistroAjenoCampamento);
        var pasajerosEnSolicitud = (await consulta.ListarPasajerosAsync(id, empresaMandanteId, campamentoId, cancellationToken))
            .Select(p => (p.Id, p.UsuarioPasajeroId, p.TipoIdentificador, p.Rut))
            .ToList();
        var porNumeroFila = new Dictionary<int, ResultadoCargaPasajeroDto>();
        var filasParaSql = new List<FilaCargaPasajeroDto>();
        var numerosSql = new List<int>();
        foreach (var fila in filas)
        {
            var tipo = ReglasSolicitudIdentificador.NormalizarTipo(fila.TipoIdentificador);
            var identificador = ReglasSolicitudIdentificador.NormalizarIdentificador(tipo, fila.Identificador);
            var genero = fila.Genero.Trim().ToUpperInvariant();
            var error = ValidarFilaCarga(fila, tipo, identificador, genero);
            if (error is not null)
            {
                porNumeroFila[fila.NumeroFila] = new(fila.NumeroFila, false, error);
                continue;
            }
            var duplicado = ReglasSolicitudIdentificador.MensajeSiIdentificadorYaEnSolicitud(
                pasajerosEnSolicitud, 0, tipo, identificador);
            if (duplicado is not null)
            {
                porNumeroFila[fila.NumeroFila] = new(fila.NumeroFila, false, duplicado);
                continue;
            }
            try
            {
                var usuarioPasajeroId = await consulta.ResolverPasajeroActivoEnGrupoPorIdentificadorAsync(
                    empresaMandanteId, detalle.AreaEmpresaSolicitanteId, tipo, identificador, cancellationToken);
                if (usuarioPasajeroId is int existente)
                {
                    var yaEnSolicitud = ReglasSolicitudIdentificador.MensajeSiUsuarioYaEnSolicitud(
                        pasajerosEnSolicitud.Select(p => (p.Id, p.UsuarioPasajeroId)), 0, existente);
                    if (yaEnSolicitud is not null)
                    {
                        porNumeroFila[fila.NumeroFila] = new(fila.NumeroFila, false, yaEnSolicitud);
                        continue;
                    }
                    await GuardarPasajeroAsync(new GuardarPasajeroSolicitudDto(
                        id, 0, existente, empresaMandanteId, campamentoId, usuarioId,
                        detalle.FechaCheckIn, detalle.FechaCheckOut, genero), cancellationToken);
                    porNumeroFila[fila.NumeroFila] = new(fila.NumeroFila, true, "Pasajero existente vinculado a la solicitud.");
                    pasajerosEnSolicitud.Add((0, existente, tipo, identificador));
                    continue;
                }
            }
            catch (ArgumentException ex)
            {
                porNumeroFila[fila.NumeroFila] = new(fila.NumeroFila, false, ex.Message);
                continue;
            }

            numerosSql.Add(fila.NumeroFila);
            filasParaSql.Add(fila with { TipoIdentificador = tipo, Identificador = identificador, Genero = genero });
        }

        if (filasParaSql.Count > 0)
        {
            var salidasSql = await comando.CargarPasajerosEnLoteAsync(
                id, empresaMandanteId, campamentoId, usuarioId, filasParaSql, periodoYaAsegurado: true, cancellationToken);
            for (var i = 0; i < salidasSql.Count; i++)
            {
                var numero = numerosSql[i];
                var resultado = salidasSql[i];
                porNumeroFila[numero] = new(numero, resultado.Procesada,
                    resultado.Mensaje ?? (resultado.Procesada ? "Procesada" : "El procedimiento rechazó la fila sin indicar el motivo."));
                if (resultado.Procesada)
                {
                    var filaOk = filasParaSql[i];
                    pasajerosEnSolicitud.Add((0, 1, filaOk.TipoIdentificador, filaOk.Identificador));
                }
            }
        }

        return filas.Select(f => porNumeroFila[f.NumeroFila]).ToList();
    }

    private static string? ValidarFilaCarga(FilaCargaPasajeroDto fila, string tipo, string identificador, string genero)
    {
        if (!ReglasSolicitudIdentificador.TipoValido(tipo))
            return "Tipo de identificador inválido (use RUT o Pasaporte).";
        if (tipo == "rut" ? !RutValido(identificador) : identificador.Length is < 2 or > 25)
            return "Identificador inválido.";
        if (string.IsNullOrWhiteSpace(fila.Nombres) || fila.Nombres.Length > 100 ||
            string.IsNullOrWhiteSpace(fila.Apellidos) || fila.Apellidos.Length > 100)
            return "Nombres y apellidos son obligatorios y no pueden superar 100 caracteres.";
        return genero is "M" or "F" ? null : "Género debe ser M o F.";
    }

    private static bool RutValido(string rut)
    {
        if (rut.Length is < 8 or > 9)
            return false;
        var suma = 0;
        var multiplicador = 2;
        for (var i = rut.Length - 2; i >= 0; i--)
        {
            if (rut[i] is < '0' or > '9')
                return false;
            suma += (rut[i] - '0') * multiplicador;
            multiplicador = multiplicador == 7 ? 2 : multiplicador + 1;
        }
        var digito = 11 - suma % 11;
        var esperado = digito == 11 ? '0' : digito == 10 ? 'K' : (char)('0' + digito);
        return char.ToUpperInvariant(rut[^1]) == esperado;
    }

    public async Task AsignarHabitacionAsync(int id, int pasajeroId, int habitacionId, int empresaMandanteId, int campamentoId, int usuarioId, CancellationToken cancellationToken)
    {
        _ = await AsignarHabitacionesLoteAsync(
            id, [new AsignacionHabitacionItemDto(pasajeroId, habitacionId)],
            empresaMandanteId, campamentoId, usuarioId, cancellationToken);
    }

    public async Task<int> AsignarHabitacionesLoteAsync(
        int id,
        IReadOnlyList<AsignacionHabitacionItemDto> asignaciones,
        int empresaMandanteId,
        int campamentoId,
        int usuarioId,
        CancellationToken cancellationToken)
    {
        await ExigirSolicitudDelCampamentoAsync(id, empresaMandanteId, campamentoId, cancellationToken);
        if (usuarioId <= 0)
            throw new ArgumentException("Indique un pasajero y una habitación válidos.");
        if (asignaciones.Count == 0)
            throw new ArgumentException("Indique al menos una asignación.");

        var pasajeros = await consulta.ListarPasajerosAsync(id, empresaMandanteId, campamentoId, cancellationToken);
        var pasajerosPorId = pasajeros.ToDictionary(p => p.Id);
        var habitaciones = await consulta.HabitacionesDisponiblesAsync(id, empresaMandanteId, campamentoId, cancellationToken);
        var habitacionesPorId = habitaciones.ToDictionary(h => h.HabitacionId);

        var realizados = 0;
        foreach (var item in asignaciones)
        {
            if (item.PasajeroId <= 0 || item.HabitacionId <= 0)
                throw new ArgumentException("Indique un pasajero y una habitación válidos.");
            if (!pasajerosPorId.TryGetValue(item.PasajeroId, out var pasajero))
                throw new ArgumentException("El pasajero no pertenece a la solicitud.");
            ExigirHabitacionAsignable(pasajero, item.HabitacionId, habitacionesPorId);
            await comando.AsignarHabitacionAsync(
                id, item.PasajeroId, item.HabitacionId, empresaMandanteId, campamentoId, usuarioId, cancellationToken);
            realizados++;
        }

        return realizados;
    }

    private static void ExigirHabitacionAsignable(
        PasajeroSolicitudDto pasajero,
        int habitacionId,
        IReadOnlyDictionary<int, HabitacionDisponibleSolicitudDto> habitacionesPorId)
    {
        if (!habitacionesPorId.TryGetValue(habitacionId, out var habitacion))
        {
            if (!ReglasSolicitudAsignacion.EximeListadoDisponibles(pasajero.UsuarioPasajeroId, habitacionId))
                throw new ArgumentException("La habitación no está disponible para esta solicitud o no tiene camas disponibles.");
            return;
        }

        var referencia = string.IsNullOrWhiteSpace(pasajero.NombrePasajero)
            ? pasajero.Rut
            : pasajero.NombrePasajero;
        var mensajeGenero = ReglasSolicitudHabitacion.MensajeAsignacionIncompatible(
            pasajero.Genero, habitacion.Sexo, referencia);
        if (mensajeGenero is not null)
            throw new ArgumentException(mensajeGenero);
    }

    public async Task DesasignarHabitacionAsync(int id, int pasajeroId, int empresaMandanteId, int campamentoId, int usuarioId, CancellationToken cancellationToken)
    {
        await ExigirSolicitudDelCampamentoAsync(id, empresaMandanteId, campamentoId, cancellationToken);
        if (pasajeroId <= 0 || usuarioId <= 0)
            throw new ArgumentException("Indique un pasajero válido.");
        await comando.DesasignarHabitacionAsync(id, pasajeroId, empresaMandanteId, campamentoId, usuarioId, cancellationToken);
    }

    public async Task<CatalogoSolicitudDto> CatalogoAsync(
        int empresaMandanteId, int campamentoId, int grupoId, CancellationToken cancellationToken)
    {
        ValidarSesion(empresaMandanteId, campamentoId);
        if (grupoId < 0)
            throw new ArgumentException("Seleccione un grupo válido.");
        return await consulta.CatalogoAsync(empresaMandanteId, campamentoId, grupoId, cancellationToken);
    }

    public async Task<CatalogoOrganizacionSolicitudDto> OrganizacionAsync(
        int empresaMandanteId, int campamentoId, int unidadId, int divisionId, CancellationToken cancellationToken)
    {
        ValidarSesion(empresaMandanteId, campamentoId);
        if (unidadId < 0 || divisionId < 0 || (divisionId > 0 && unidadId == 0))
            throw new ArgumentException("Seleccione una unidad de negocio y división válidas.");
        return await consulta.OrganizacionAsync(empresaMandanteId, unidadId, divisionId, cancellationToken);
    }

    public async Task<int> GuardarAsync(DatosSolicitudDto solicitud, CancellationToken cancellationToken)
    {
        ValidarSesion(solicitud.EmpresaMandanteId, solicitud.CampamentoId);
        if (solicitud.Id < 0 || solicitud.UsuarioId <= 0)
            throw new ArgumentException("La solicitud no tiene datos de sesión válidos.");
        if (solicitud.Id > 0)
            await ExigirSolicitudDelCampamentoAsync(solicitud.Id, solicitud.EmpresaMandanteId, solicitud.CampamentoId, cancellationToken);
        if (solicitud.SolicitanteId < 0 || solicitud.TurnoRotacionId < 0
            || solicitud.UnidadNegocioId < 0 || solicitud.DivisionId < 0 || solicitud.DepartamentoId < 0)
            throw new ArgumentException("Los identificadores de la solicitud no son válidos.");
        if (solicitud.Id == 0)
        {
            if (solicitud.GrupoId <= 0)
                throw new ArgumentException("Seleccione el grupo de la empresa solicitante.");
            if (solicitud.TurnoId is null or <= 0)
                throw new ArgumentException("Seleccione el turno principal del grupo.");
            if (!solicitud.FechaSolicitud.HasValue)
                throw new ArgumentException("Ingrese la fecha de solicitud.");
            if (solicitud.FechaSolicitud.Value.Date < DateTime.Today)
                throw new ArgumentException("La fecha de solicitud no puede ser anterior a hoy.");
            if (solicitud.FechaCheckIn.HasValue && solicitud.FechaCheckOut.HasValue
                && solicitud.FechaCheckOut.Value.Date < solicitud.FechaCheckIn.Value.Date)
                throw new ArgumentException("La fecha de check-out no puede ser anterior a la de check-in.");
            if (solicitud.ConSistemaTurno && solicitud.FechaCheckIn.HasValue && !solicitud.FechaCheckOut.HasValue)
                throw new ArgumentException("Para generar reservas con turnos debe indicar fecha de check-out.");
        }
        var correo = solicitud.EmailContactoCampamento?.Trim() ?? "";
        if (correo.Length > 0 && !MailAddress.TryCreate(correo, out _))
            throw new ArgumentException("Ingrese un correo de contacto válido.");
        if (correo.Length > 100 || solicitud.Adc?.Length > 100
            || solicitud.NumeroContactoCampamento?.Length > 20 || solicitud.NumeroContrato?.Length > 100
            || solicitud.Observacion?.Length > 200)
            throw new ArgumentException("Un campo supera la longitud permitida.");

        var fechaCheckOut = solicitud.FechaCheckOut;
        if (!fechaCheckOut.HasValue && solicitud.FechaCheckIn.HasValue)
            fechaCheckOut = solicitud.FechaCheckIn.Value.Date;

        return await comando.GuardarAsync(solicitud with
        {
            EmailContactoCampamento = correo,
            FechaCheckOut = fechaCheckOut,
            SolicitanteId = solicitud.SolicitanteId == 0 ? null : solicitud.SolicitanteId,
            TurnoRotacionId = solicitud.TurnoRotacionId == 0 ? null : solicitud.TurnoRotacionId,
            UnidadNegocioId = solicitud.UnidadNegocioId == 0 ? null : solicitud.UnidadNegocioId,
            DivisionId = solicitud.DivisionId == 0 ? null : solicitud.DivisionId,
            DepartamentoId = solicitud.DepartamentoId == 0 ? null : solicitud.DepartamentoId
        }, cancellationToken);
    }

    public async Task AnularAsync(int id, int empresaMandanteId, int campamentoId, int usuarioId, CancellationToken cancellationToken)
    {
        await ExigirSolicitudDelCampamentoAsync(id, empresaMandanteId, campamentoId, cancellationToken);
        if (usuarioId <= 0)
            throw new ArgumentException("La solicitud no tiene datos de sesión válidos.");
        await comando.AnularAsync(id, empresaMandanteId, campamentoId, usuarioId, cancellationToken);
    }

    private static void ValidarSesion(int empresaMandanteId, int campamentoId)
    {
        var mensaje = AlcanceSesion.ValidarAlcance(empresaMandanteId, campamentoId);
        if (mensaje is not null)
            throw new ArgumentException(mensaje);
    }

    private async Task ExigirSolicitudDelCampamentoAsync(
        int id, int empresaMandanteId, int campamentoId, CancellationToken cancellationToken)
    {
        ValidarSesion(empresaMandanteId, campamentoId);
        if (id <= 0)
            throw new ArgumentException("Seleccione una solicitud válida.");
        if (await consulta.ObtenerAsync(id, empresaMandanteId, campamentoId, cancellationToken) is null)
            throw new ArgumentException(ReglasAlcance.RegistroAjenoCampamento);
    }
}
