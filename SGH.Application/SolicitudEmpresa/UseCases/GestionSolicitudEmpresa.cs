using SGH.Application.Sesion;
using SGH.Application.Solicitud.DTOs;
using SGH.Application.SolicitudEmpresa.DTOs;
using SGH.Application.SolicitudEmpresa.Interfaces;
using SGH.Domain.Alcance;
using SGH.Domain.Solicitud;
using SGH.Domain.SolicitudEmpresa;

namespace SGH.Application.SolicitudEmpresa.UseCases;

public sealed class GestionSolicitudEmpresa(IConsultaSolicitudEmpresa consulta, IComandoSolicitudEmpresa comando)
    : IGestionSolicitudEmpresa
{
    public async Task<IReadOnlyList<SolicitudEmpresaListadaDto>> BuscarAsync(
        FiltroSolicitudesEmpresaDto filtro, CancellationToken cancellationToken)
    {
        ValidarSesion(filtro.EmpresaMandanteId, filtro.CampamentoId);
        if (filtro.Desde.Date > filtro.Hasta.Date)
            throw new ArgumentException("La fecha desde no puede ser posterior a la fecha hasta.");
        if (string.IsNullOrWhiteSpace(filtro.Estado) || filtro.Estado.Length != 1)
            throw new ArgumentException("Los filtros de solicitud no son válidos.");
        return await consulta.BuscarAsync(filtro with { Desde = filtro.Desde.Date, Hasta = filtro.Hasta.Date }, cancellationToken);
    }

    public Task<SolicitudEmpresaDetalleDto?> ObtenerAsync(int id, int campamentoId, CancellationToken cancellationToken)
    {
        if (id <= 0)
            throw new ArgumentException("Seleccione una solicitud válida.");
        return consulta.ObtenerAsync(id, campamentoId, cancellationToken);
    }

    public async Task<IReadOnlyList<PasajeroSolicitudEmpresaDto>> ListarPasajerosAsync(
        int id, int campamentoId, CancellationToken cancellationToken)
    {
        if (id <= 0)
            throw new ArgumentException("Seleccione una solicitud válida.");
        await ExigirSolicitudAsync(id, campamentoId, cancellationToken);
        return await consulta.ListarPasajerosAsync(id, campamentoId, cancellationToken);
    }

    public async Task<IReadOnlyList<HabitacionDisponibleSolicitudEmpresaDto>> HabitacionesDisponiblesAsync(
        int id, int empresaMandanteId, int campamentoId, int pasajeroId, CancellationToken cancellationToken)
    {
        await ExigirSolicitudAsync(id, campamentoId, cancellationToken);
        return await consulta.HabitacionesDisponiblesAsync(id, empresaMandanteId, campamentoId, pasajeroId, cancellationToken);
    }

    public Task<CatalogoSolicitudEmpresaDto> CatalogoAsync(int empresaMandanteId, int campamentoId, CancellationToken cancellationToken)
    {
        ValidarSesion(empresaMandanteId, campamentoId);
        return consulta.CatalogoAsync(empresaMandanteId, campamentoId, cancellationToken);
    }

    public Task<CatalogoOrganizacionSolicitudDto> OrganizacionAsync(
        int empresaMandanteId, int campamentoId, int unidadId, int divisionId, CancellationToken cancellationToken)
    {
        ValidarSesion(empresaMandanteId, campamentoId);
        _ = campamentoId;
        return consulta.OrganizacionAsync(empresaMandanteId, unidadId, divisionId, cancellationToken);
    }

    public async Task<int> GuardarAsync(DatosSolicitudEmpresaDto datos, CancellationToken cancellationToken)
    {
        ValidarSesion(datos.EmpresaMandanteId, datos.CampamentoId);
        if (datos.Id > 0)
            await ExigirSolicitudAsync(datos.Id, datos.CampamentoId, cancellationToken);
        if (datos.Id == 0)
        {
            var alta = ReglasSolicitudEmpresa.ValidarAlta(datos.GrupoId, datos.TurnoId, datos.EmailContactoCampamento);
            if (alta is not null)
                throw new ArgumentException(alta);
        }
        if (datos.Estado == "X")
        {
            var rechazo = ReglasSolicitudEmpresa.ValidarRechazo(datos.MotivoRechazo);
            if (rechazo is not null)
                throw new ArgumentException(rechazo);
        }
        return await comando.GuardarAsync(datos, cancellationToken);
    }

    public async Task<int> GuardarPasajeroAsync(GuardarPasajeroSolicitudEmpresaDto pasajero, CancellationToken cancellationToken)
    {
        await ExigirSolicitudAsync(pasajero.SolicitudId, pasajero.CampamentoId, cancellationToken);
        if (pasajero.UsuarioPasajeroId <= 0)
            throw new ArgumentException("Seleccione un pasajero válido.");
        return await comando.GuardarPasajeroAsync(pasajero with
        {
            FechaInicioTrabajo = pasajero.FechaInicioTrabajo.Date,
            FechaLlegada = pasajero.FechaLlegada.Date,
            FechaTerminoTrabajo = pasajero.FechaTerminoTrabajo.Date
        }, cancellationToken);
    }

    public async Task EliminarPasajeroAsync(int solicitudId, int pasajeroId, int campamentoId, CancellationToken cancellationToken)
    {
        await ExigirSolicitudAsync(solicitudId, campamentoId, cancellationToken);
        if (pasajeroId <= 0)
            throw new ArgumentException("Seleccione un pasajero válido.");
        await comando.EliminarPasajeroAsync(solicitudId, pasajeroId, campamentoId, cancellationToken);
    }

    public async Task AsignarHabitacionAsync(
        int id, int pasajeroId, int habitacionId, int empresaMandanteId, int campamentoId, int usuarioId, CancellationToken cancellationToken)
    {
        await ExigirSolicitudAsync(id, campamentoId, cancellationToken);
        if (pasajeroId <= 0 || habitacionId <= 0)
            throw new ArgumentException("Indique un pasajero y una habitación válidos.");
        var pasajeros = await consulta.ListarPasajerosAsync(id, campamentoId, cancellationToken);
        var pasajero = pasajeros.FirstOrDefault(p => p.Id == pasajeroId)
            ?? throw new ArgumentException("El pasajero no pertenece a la solicitud.");
        var habitaciones = await consulta.HabitacionesDisponiblesAsync(id, empresaMandanteId, campamentoId, pasajeroId, cancellationToken);
        var habitacion = habitaciones.FirstOrDefault(h => h.HabitacionId == habitacionId)
            ?? throw new ArgumentException("La habitación no está disponible para esta solicitud.");
        var mensajeGenero = ReglasSolicitudHabitacion.MensajeAsignacionIncompatible(
            pasajero.Genero, habitacion.Sexo, pasajero.PasajeroNombre ?? pasajero.PasajeroRut);
        if (mensajeGenero is not null)
            throw new ArgumentException(mensajeGenero);
        await comando.AsignarHabitacionAsync(id, pasajeroId, habitacionId, empresaMandanteId, campamentoId, usuarioId, cancellationToken);
    }

    public async Task DesasignarHabitacionAsync(
        int id, int pasajeroId, int empresaMandanteId, int campamentoId, int usuarioId, CancellationToken cancellationToken)
    {
        await ExigirSolicitudAsync(id, campamentoId, cancellationToken);
        await comando.DesasignarHabitacionAsync(id, pasajeroId, empresaMandanteId, campamentoId, usuarioId, cancellationToken);
    }

    public async Task<int> GenerarReservasAsync(int id, int empresaMandanteId, int campamentoId, int usuarioId, CancellationToken cancellationToken)
    {
        await ExigirSolicitudAsync(id, campamentoId, cancellationToken);
        var pasajeros = await consulta.ListarPasajerosAsync(id, campamentoId, cancellationToken);
        if (pasajeros.Count == 0)
            throw new ArgumentException("La solicitud no tiene pasajeros.");
        if (pasajeros.Any(p => p.HabitacionId is null or <= 0))
            throw new ArgumentException("Asigne una habitación a todos los pasajeros antes de generar reservas.");
        return await comando.GenerarReservasAsync(id, empresaMandanteId, campamentoId, usuarioId, cancellationToken);
    }

    public async Task<IReadOnlyList<ResultadoCargaPasajeroEmpresaDto>> CargarPasajerosAsync(
        int id, int empresaMandanteId, int campamentoId, int usuarioId, IReadOnlyList<FilaCargaPasajeroEmpresaDto> filas, CancellationToken cancellationToken)
    {
        await ExigirSolicitudAsync(id, campamentoId, cancellationToken);
        var resultados = new List<ResultadoCargaPasajeroEmpresaDto>();
        foreach (var fila in filas)
        {
            var genero = fila.Genero.Trim().ToUpperInvariant();
            if (genero is not ("M" or "F"))
            {
                resultados.Add(new(fila.NumeroFila, false, "Género debe ser M o F."));
                continue;
            }
            var resultado = await comando.CargarPasajeroAsync(id, empresaMandanteId, campamentoId, usuarioId,
                fila with { Genero = genero }, cancellationToken);
            resultados.Add(new(fila.NumeroFila, resultado.Procesada,
                resultado.Mensaje ?? (resultado.Procesada ? "Procesada" : "El procedimiento rechazó la fila.")));
        }
        return resultados;
    }

    private static void ValidarSesion(int empresaMandanteId, int campamentoId)
    {
        var alcance = AlcanceSesion.ValidarAlcance(empresaMandanteId, campamentoId);
        if (alcance is not null)
            throw new ArgumentException(alcance);
    }

    private async Task ExigirSolicitudAsync(int id, int campamentoId, CancellationToken cancellationToken)
    {
        var detalle = await consulta.ObtenerAsync(id, campamentoId, cancellationToken);
        if (detalle is null)
            throw new ArgumentException(ReglasAlcance.RegistroAjenoCampamento);
    }
}