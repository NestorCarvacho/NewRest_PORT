namespace SGH.Application.SolicitudEmpresa.DTOs;

public sealed record FiltroSolicitudesEmpresaDto(
    int EmpresaMandanteId, int CampamentoId, int PerfilId, int UsuarioId,
    DateTime Desde, DateTime Hasta, int EmpresaContratistaId, string Estado, int Numero);

public sealed record SolicitudEmpresaListadaDto(
    int Numero, DateTime Fecha, string Empresa, string? Estado, string EstadoCodigo, int SolicitudId);

public sealed record DatosSolicitudEmpresaDto(
    int Id, int EmpresaMandanteId, int CampamentoId, int UsuarioId,
    DateTime? FechaSolicitud, int EmpresaContratistaId, int TurnoId, int GrupoId,
    string? MotivoRequerimiento, string? Adc, string EmailContactoCampamento,
    string? NumeroContactoCampamento, string? NombreContactoCampamento,
    int? UnidadNegocioId, int? DivisionId, int? DepartamentoId,
    string? NumeroContrato, bool ReservaVisita, string? Estado, string? MotivoRechazo);

public sealed record SolicitudEmpresaDetalleDto(
    int Id, string? Estado, string? EstadoNombre, DateTime? FechaSolicitud,
    int EmpresaContratistaId, string? EmpresaContratistaNombre, string? EmpresaContratistaRut,
    int CampamentoId, string? CampamentoNombre, string? CampamentoEmail,
    string? MotivoRequerimiento, string? Adc, string? EmailContactoCampamento,
    string? NumeroContactoCampamento, string? NombreContactoCampamento,
    int? UnidadNegocioId, string? UnidadNegocioNombre, int? DivisionId, string? DivisionNombre,
    int? DepartamentoId, string? DepartamentoNombre, string? NumeroContrato,
    int Turno, string? TurnoNombre, int AreaEmpresaSolicitanteId, string? AreaEmpresaSolicitanteNombre,
    string? FechaFinalizacion, string? MotivoRechazo, bool ReservaVisita);

public sealed record PasajeroSolicitudEmpresaDto(
    int Id, int? HabitacionId, string? HabitacionNombre, string? PasajeroRut,
    string? PasajeroNombre, string? Genero, int Turno, string? TurnoNombre,
    string? FechaInicioTrabajo, string? FechaLlegada, string? FechaTerminoTrabajo,
    int? ReservaId, string? Estado, string? EstadoNombre, bool? ErrorSolicitud, string? SexoHabitacion);

public sealed record GuardarPasajeroSolicitudEmpresaDto(
    int SolicitudId, int PasajeroId, int UsuarioPasajeroId, int EmpresaMandanteId,
    int CampamentoId, int UsuarioId, string? Genero, int TurnoId,
    DateTime FechaInicioTrabajo, DateTime FechaLlegada, DateTime FechaTerminoTrabajo, string? Estado);

public sealed record HabitacionDisponibleSolicitudEmpresaDto(
    int PabellonId, string? PabellonName, int ModuloId, string? ModuloName,
    int HabitacionId, string? HabitacionName, int TotalCamas, string? Sexo,
    string? TipoInstalacion, string? StandardHabitacion, int AreaEmpresaContratista,
    int CantidadCamasAsignadas, int CantidadCamasDisponibles);

public sealed record GrupoSolicitudEmpresaDto(
    int Id, string Nombre, int? TurnoId, int EmpresaContratistaId,
    int? UnidadNegocioId, string? EmpresaContratistaRut, string? EmpresaContratistaNombre, string? Contrato);

public sealed record OpcionCatalogoDto(int Id, string Nombre);
public sealed record EstadoSolicitudEmpresaDto(string Id, string Nombre);
public sealed record TurnoSolicitudEmpresaDto(int Id, string Nombre, int DiasTrabajados, int DiasLibres, string? TipoTurno);

public sealed record CatalogoSolicitudEmpresaDto(
    IReadOnlyList<OpcionCatalogoDto> EmpresasContratistas,
    IReadOnlyList<EstadoSolicitudEmpresaDto> Estados,
    IReadOnlyList<GrupoSolicitudEmpresaDto> Grupos,
    IReadOnlyList<TurnoSolicitudEmpresaDto> Turnos,
    string? EmailCampamento);

public sealed record FilaCargaPasajeroEmpresaDto(
    int NumeroFila, string Rut, string Nombres, string Apellidos,
    DateTime FechaLlegada, DateTime FechaInicioTrabajo, DateTime FechaTerminoTrabajo, string Genero);

public sealed record ResultadoCargaPasajeroEmpresaDto(int NumeroFila, bool Procesada, string Mensaje);