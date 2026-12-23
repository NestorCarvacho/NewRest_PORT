namespace SGH.Domain.MaestrosOperativos;

public sealed record DiaSemanaPlantilla(
    int Id,
    int DiaNumber,
    bool IsSelected,
    TimeSpan? HoraInicio,
    TimeSpan? HoraTermino);

public sealed record ArchivoPlantilla(
    int? Id,
    string? Nombre,
    string? ContentType,
    byte[]? Contenido);

public sealed record PlantillaUbicacion(
    int Id,
    int CampamentoId,
    string Nombre,
    bool IsActive,
    int? PersonasCantidadMin,
    int? PersonasCantidadMax,
    int? MinutosMin,
    int? MinutosMax,
    bool? TieneServiciosAlimentacion,
    DateTime? FechaReservaDesde,
    DateTime? FechaReservaHasta,
    int? ReservaDiasAnticipacion,
    int? ReservaDiasCancelacion,
    int? ReservaTotalEnMes,
    IReadOnlyList<DiaSemanaPlantilla> DiasSemana,
    ArchivoPlantilla? Archivo,
    ArchivoPlantilla? Imagen);

public sealed record PlantillaUbicacionResumen(
    int Id,
    int CampamentoId,
    string Nombre,
    bool IsActive,
    int? PersonasCantidadMin,
    int? PersonasCantidadMax,
    int? MinutosMin,
    int? MinutosMax,
    bool? TieneServiciosAlimentacion,
    DateTime? FechaReservaDesde,
    DateTime? FechaReservaHasta,
    int? ReservaDiasAnticipacion,
    int? ReservaDiasCancelacion,
    int? ReservaTotalEnMes,
    int? ArchivoId,
    string? ArchivoNombre,
    string? ArchivoContentType,
    int? ImagenId,
    string? ImagenNombre,
    string? ImagenContentType);

public sealed record PlantillasUbicacionListado(
    IReadOnlyList<PlantillaUbicacionResumen> Filas,
    bool AdjuntosDisponibles);

public sealed record PlantillaUbicacionGuardar(
    int Id,
    int CampamentoId,
    int UsuarioId,
    string Nombre,
    bool IsActive,
    int? PersonasCantidadMin,
    int? PersonasCantidadMax,
    int? MinutosMin,
    int? MinutosMax,
    bool? TieneServiciosAlimentacion,
    DateTime? FechaReservaDesde,
    DateTime? FechaReservaHasta,
    int? ReservaDiasAnticipacion,
    int? ReservaDiasCancelacion,
    int? ReservaTotalEnMes,
    IReadOnlyList<DiaSemanaPlantilla> DiasSemana,
    ArchivoPlantilla? Archivo,
    bool EliminarArchivo,
    ArchivoPlantilla? Imagen,
    bool EliminarImagen);

public sealed record DescargaPlantilla(string Nombre, string ContentType, byte[] Contenido);

public interface IAdministracionPlantillasUbicacion
{
    Task<PlantillasUbicacionListado> ListarAsync(int campamentoId, bool incluirInactivas, CancellationToken cancellationToken);
    Task<PlantillaUbicacion?> ObtenerAsync(int id, int campamentoId, CancellationToken cancellationToken);
    Task<bool> AdjuntosDisponiblesAsync(CancellationToken cancellationToken);
    Task<int> GuardarAsync(PlantillaUbicacionGuardar plantilla, CancellationToken cancellationToken);
    Task EliminarAsync(int id, int campamentoId, CancellationToken cancellationToken);
    Task<DescargaPlantilla?> DescargarAsync(int id, int campamentoId, int archivoId, CancellationToken cancellationToken);
}
