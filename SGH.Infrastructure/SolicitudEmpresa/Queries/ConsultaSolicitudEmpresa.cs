using System.Data;
using System.Globalization;
using Dapper;
using SGH.Application.Solicitud.DTOs;
using SGH.Application.SolicitudEmpresa.DTOs;
using SGH.Application.SolicitudEmpresa.Interfaces;
using SGH.Infrastructure.Persistence;

namespace SGH.Infrastructure.SolicitudEmpresa.Queries;

public sealed class ConsultaSolicitudEmpresa(IFabricaConexionSql fabrica) : IConsultaSolicitudEmpresa
{
    public async Task<IReadOnlyList<SolicitudEmpresaListadaDto>> BuscarAsync(
        FiltroSolicitudesEmpresaDto filtro, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<SolicitudEmpresaListadaFila>(new CommandDefinition(
            "dbo.he_sp_solicitud_empresa_buscar",
            new
            {
                EmpresaMandanteId = filtro.EmpresaMandanteId,
                CampamentoId = filtro.CampamentoId,
                EmpresaContratistaId = filtro.EmpresaContratistaId,
                Desde = filtro.Desde,
                Hasta = filtro.Hasta,
                Estado = filtro.Estado,
                Numero = filtro.Numero,
                Usuario = filtro.UsuarioId,
                Perfil = filtro.PerfilId
            },
            commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));
        return filas.Select(MapearListada).ToList();
    }

    private static SolicitudEmpresaListadaDto MapearListada(SolicitudEmpresaListadaFila fila) =>
        new(fila.Numero, fila.Fecha, fila.Empresa ?? "", fila.Estado, fila.EstadoCodigo ?? "", fila.SolicitudId);

    private sealed class SolicitudEmpresaListadaFila
    {
        public int Numero { get; set; }
        public DateTime Fecha { get; set; }
        public string? Empresa { get; set; }
        public string? Estado { get; set; }
        public int SolicitudId { get; set; }
        public string? EstadoCodigo { get; set; }
        public int CampamentoId { get; set; }
        public int EmpresaContratistaId { get; set; }
    }

    public async Task<SolicitudEmpresaDetalleDto?> ObtenerAsync(int id, int campamentoId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var fila = await conexion.QuerySingleOrDefaultAsync<SolicitudEmpresaDetalleFila>(new CommandDefinition(
            "dbo.he_sp_solicitud_empresa_obtener",
            new { Id = id, EmpresaMandanteId = 0, CampamentoId = campamentoId },
            commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));
        return fila is null || fila.CampamentoId != campamentoId ? null : MapearDetalle(fila);
    }

    public async Task<IReadOnlyList<PasajeroSolicitudEmpresaDto>> ListarPasajerosAsync(
        int id, int campamentoId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<PasajeroSolicitudEmpresaDto>(new CommandDefinition(
            "dbo.he_sp_solicitud_empresa_listar_pasajeros",
            new { SolicitudId = id, EmpresaMandanteId = 0, CampamentoId = campamentoId },
            commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));
        return filas.AsList();
    }

    public async Task<IReadOnlyList<HabitacionDisponibleSolicitudEmpresaDto>> HabitacionesDisponiblesAsync(
        int id, int empresaMandanteId, int campamentoId, int pasajeroId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<HabitacionDisponibleSolicitudEmpresaDto>(new CommandDefinition(
            "dbo.he_sp_solicitud_empresa_habitaciones_disponibles",
            new { SolicitudId = id, empresaMandanteId, campamentoId, PasajeroId = pasajeroId },
            commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));
        return filas.AsList();
    }

    public async Task<CatalogoSolicitudEmpresaDto> CatalogoAsync(
        int empresaMandanteId, int campamentoId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        using var multi = await conexion.QueryMultipleAsync(new CommandDefinition(
            "dbo.he_sp_solicitud_empresa_listar_catalogo",
            new { EmpresaMandanteId = empresaMandanteId, CampamentoId = campamentoId },
            commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));
        var empresas = (await multi.ReadAsync<OpcionCatalogoDto>()).AsList();
        var estados = (await multi.ReadAsync<EstadoSolicitudEmpresaDto>()).AsList();
        var grupos = (await multi.ReadAsync<GrupoSolicitudEmpresaDto>()).AsList();
        var turnos = (await multi.ReadAsync<TurnoSolicitudEmpresaDto>()).AsList();
        var email = (await multi.ReadAsync<EmailCampamentoFila>()).FirstOrDefault();
        return new CatalogoSolicitudEmpresaDto(empresas, estados, grupos, turnos, email?.EmailCampamento);
    }

    public async Task<CatalogoOrganizacionSolicitudDto> OrganizacionAsync(
        int empresaMandanteId, int unidadId, int divisionId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        using var multi = await conexion.QueryMultipleAsync(new CommandDefinition(
            "dbo.he_sp_solicitud_listar_organizacion",
            new { EmpresaMandanteId = empresaMandanteId, UnidadId = unidadId, DivisionId = divisionId },
            commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));
        var unidades = (await multi.ReadAsync<OpcionSolicitudDto>()).AsList();
        var divisiones = (await multi.ReadAsync<OpcionSolicitudDto>()).AsList();
        var departamentos = (await multi.ReadAsync<OpcionSolicitudDto>()).AsList();
        return new CatalogoOrganizacionSolicitudDto(unidades, divisiones, departamentos);
    }

    private static SolicitudEmpresaDetalleDto MapearDetalle(SolicitudEmpresaDetalleFila fila) =>
        new(fila.Id, fila.Estado, fila.EstadoNombre, ParseFecha(fila.FechaSolicitud),
            fila.EmpresaContratistaId, fila.EmpresaContratistaNombre, fila.EmpresaContratistaRut,
            fila.CampamentoId, fila.CampamentoNombre, fila.CampamentoEmail,
            fila.MotivoRequerimiento, fila.Adc, fila.EmailContactoCampamento, fila.NumeroContactoCampamento,
            fila.NombreContactoCampamento, fila.UnidadNegocioId, fila.UnidadNegocioNombre, fila.DivisionId,
            fila.DivisionNombre, fila.DepartamentoId, fila.DepartamentoNombre, fila.NumeroContrato,
            fila.turno, fila.turnoNombre, fila.areaEmpresaSolicitanteId, fila.areaEmpresaSolicitanteNombre,
            fila.FechaFinalizacion, fila.MotivoRechazo, fila.ReservaVisita);

    private static DateTime? ParseFecha(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            return null;
        if (DateTime.TryParse(valor, CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha))
            return fecha;
        if (DateTime.TryParseExact(valor, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha))
            return fecha;
        return null;
    }

    private sealed class EmailCampamentoFila
    {
        public string? EmailCampamento { get; set; }
    }

    private sealed class SolicitudEmpresaDetalleFila
    {
        public int Id { get; set; }
        public string? Estado { get; set; }
        public string? EstadoNombre { get; set; }
        public string? FechaSolicitud { get; set; }
        public int EmpresaContratistaId { get; set; }
        public string? EmpresaContratistaNombre { get; set; }
        public string? EmpresaContratistaRut { get; set; }
        public int CampamentoId { get; set; }
        public string? CampamentoNombre { get; set; }
        public string? CampamentoEmail { get; set; }
        public string? MotivoRequerimiento { get; set; }
        public string? Adc { get; set; }
        public string? EmailContactoCampamento { get; set; }
        public string? NumeroContactoCampamento { get; set; }
        public string? NombreContactoCampamento { get; set; }
        public int? UnidadNegocioId { get; set; }
        public string? UnidadNegocioNombre { get; set; }
        public int? DivisionId { get; set; }
        public string? DivisionNombre { get; set; }
        public int? DepartamentoId { get; set; }
        public string? DepartamentoNombre { get; set; }
        public string? NumeroContrato { get; set; }
        public int turno { get; set; }
        public string? turnoNombre { get; set; }
        public int areaEmpresaSolicitanteId { get; set; }
        public string? areaEmpresaSolicitanteNombre { get; set; }
        public string? FechaFinalizacion { get; set; }
        public string? MotivoRechazo { get; set; }
        public bool ReservaVisita { get; set; }
    }
}