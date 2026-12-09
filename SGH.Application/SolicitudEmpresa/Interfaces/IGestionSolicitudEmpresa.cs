using SGH.Application.Solicitud.DTOs;
using SGH.Application.SolicitudEmpresa.DTOs;

namespace SGH.Application.SolicitudEmpresa.Interfaces;

public interface IConsultaSolicitudEmpresa
{
    Task<IReadOnlyList<SolicitudEmpresaListadaDto>> BuscarAsync(FiltroSolicitudesEmpresaDto filtro, CancellationToken cancellationToken);
    Task<SolicitudEmpresaDetalleDto?> ObtenerAsync(int id, int campamentoId, CancellationToken cancellationToken);
    Task<IReadOnlyList<PasajeroSolicitudEmpresaDto>> ListarPasajerosAsync(int id, int campamentoId, CancellationToken cancellationToken);
    Task<IReadOnlyList<HabitacionDisponibleSolicitudEmpresaDto>> HabitacionesDisponiblesAsync(
        int id, int empresaMandanteId, int campamentoId, int pasajeroId, CancellationToken cancellationToken);
    Task<CatalogoSolicitudEmpresaDto> CatalogoAsync(int empresaMandanteId, int campamentoId, CancellationToken cancellationToken);
    Task<CatalogoOrganizacionSolicitudDto> OrganizacionAsync(int empresaMandanteId, int unidadId, int divisionId, CancellationToken cancellationToken);
}

public interface IComandoSolicitudEmpresa
{
    Task<int> GuardarAsync(DatosSolicitudEmpresaDto datos, CancellationToken cancellationToken);
    Task<int> GuardarPasajeroAsync(GuardarPasajeroSolicitudEmpresaDto pasajero, CancellationToken cancellationToken);
    Task EliminarPasajeroAsync(int solicitudId, int pasajeroId, int campamentoId, CancellationToken cancellationToken);
    Task AsignarHabitacionAsync(int solicitudId, int pasajeroId, int habitacionId, int empresaMandanteId, int campamentoId, int usuarioId, CancellationToken cancellationToken);
    Task DesasignarHabitacionAsync(int solicitudId, int pasajeroId, int empresaMandanteId, int campamentoId, int usuarioId, CancellationToken cancellationToken);
    Task<int> GenerarReservasAsync(int id, int empresaMandanteId, int campamentoId, int usuarioId, CancellationToken cancellationToken);
    Task<ResultadoProcedimientoCargaDto> CargarPasajeroAsync(
        int solicitudId, int empresaMandanteId, int campamentoId, int usuarioId, FilaCargaPasajeroEmpresaDto fila, CancellationToken cancellationToken);
}

public interface IGestionSolicitudEmpresa
{
    Task<IReadOnlyList<SolicitudEmpresaListadaDto>> BuscarAsync(FiltroSolicitudesEmpresaDto filtro, CancellationToken cancellationToken);
    Task<SolicitudEmpresaDetalleDto?> ObtenerAsync(int id, int campamentoId, CancellationToken cancellationToken);
    Task<IReadOnlyList<PasajeroSolicitudEmpresaDto>> ListarPasajerosAsync(int id, int campamentoId, CancellationToken cancellationToken);
    Task<IReadOnlyList<HabitacionDisponibleSolicitudEmpresaDto>> HabitacionesDisponiblesAsync(
        int id, int empresaMandanteId, int campamentoId, int pasajeroId, CancellationToken cancellationToken);
    Task<CatalogoSolicitudEmpresaDto> CatalogoAsync(int empresaMandanteId, int campamentoId, CancellationToken cancellationToken);
    Task<CatalogoOrganizacionSolicitudDto> OrganizacionAsync(int empresaMandanteId, int campamentoId, int unidadId, int divisionId, CancellationToken cancellationToken);
    Task<int> GuardarAsync(DatosSolicitudEmpresaDto datos, CancellationToken cancellationToken);
    Task<int> GuardarPasajeroAsync(GuardarPasajeroSolicitudEmpresaDto pasajero, CancellationToken cancellationToken);
    Task EliminarPasajeroAsync(int solicitudId, int pasajeroId, int campamentoId, CancellationToken cancellationToken);
    Task AsignarHabitacionAsync(int solicitudId, int pasajeroId, int habitacionId, int empresaMandanteId, int campamentoId, int usuarioId, CancellationToken cancellationToken);
    Task DesasignarHabitacionAsync(int solicitudId, int pasajeroId, int empresaMandanteId, int campamentoId, int usuarioId, CancellationToken cancellationToken);
    Task<int> GenerarReservasAsync(int id, int empresaMandanteId, int campamentoId, int usuarioId, CancellationToken cancellationToken);
    Task<IReadOnlyList<ResultadoCargaPasajeroEmpresaDto>> CargarPasajerosAsync(
        int id, int empresaMandanteId, int campamentoId, int usuarioId, IReadOnlyList<FilaCargaPasajeroEmpresaDto> filas, CancellationToken cancellationToken);
}