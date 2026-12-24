using System.Data;
using Dapper;
using SGH.Application.Solicitud.DTOs;
using SGH.Application.Solicitud.Interfaces;
using SGH.Domain.Reserva;
using SGH.Domain.Solicitud;
using SGH.Infrastructure.Persistence;

namespace SGH.Infrastructure.Solicitud.Queries;

public sealed class ConsultaSolicitudAlojamiento(IFabricaConexionSql fabrica) : IConsultaSolicitudAlojamiento
{
    public async Task<IReadOnlyList<HabitacionDisponibleSolicitudDto>> HabitacionesDisponiblesAsync(
        int id, int empresaMandanteId, int campamentoId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var grupoId = await conexion.ExecuteScalarAsync<int?>(new CommandDefinition(
            """
            SELECT s.AreaEmpresaSolicitanteId
            FROM dbo.SolicitudesAlojamiento AS s
            WHERE s.Id = @id AND s.EmpresaMandanteId = @empresaMandanteId AND s.CampamentoId = @campamentoId
            """,
            new { id, empresaMandanteId, campamentoId },
            cancellationToken: cancellationToken));
        if (grupoId is null)
            return [];

        var filas = (await conexion.QueryAsync<HabitacionDisponibleSolicitudDto>(new CommandDefinition(
            "dbo.he_sp_solicitud_habitaciones_disponibles",
            new { SolicitudId = id, empresaMandanteId, campamentoId },
            commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken))).ToList();

        var baseLista = ReglasSolicitudAsignacion.FiltrarEmpresaOCampamento(
            filas, grupoId.Value, h => h.AreaEmpresaContratista);

        var pasajeros = await ListarPasajerosAsync(id, empresaMandanteId, campamentoId, cancellationToken);
        var preasignadas = pasajeros
            .Where(p => ReglasSolicitudAsignacion.EximeListadoDisponibles(p.UsuarioPasajeroId, p.HabitacionId))
            .Select(p => p.HabitacionId!.Value)
            .Distinct()
            .ToHashSet();

        var porId = baseLista.ToDictionary(h => h.HabitacionId);
        foreach (var habitacionId in preasignadas)
        {
            if (porId.ContainsKey(habitacionId))
            {
                var actual = porId[habitacionId];
                porId[habitacionId] = actual with { EsPreasignada = true };
                continue;
            }
            var extra = await CargarHabitacionPreasignadaAsync(
                conexion, habitacionId, campamentoId, grupoId.Value, cancellationToken);
            if (extra is not null)
                porId[habitacionId] = extra;
        }

        return porId.Values
            .OrderBy(h => ReglasSolicitudAsignacion.PrioridadListado(h.EsPreasignada, h.AreaEmpresaContratista, grupoId.Value))
            .ThenBy(h => h.PabellonName)
            .ThenBy(h => h.ModuloName)
            .ThenBy(h => h.HabitacionName)
            .ToList();
    }

    private static async Task<HabitacionDisponibleSolicitudDto?> CargarHabitacionPreasignadaAsync(
        IDbConnection conexion,
        int habitacionId,
        int campamentoId,
        int grupoId,
        CancellationToken cancellationToken)
    {
        var fila = await conexion.QuerySingleOrDefaultAsync<HabitacionPreasignadaFila>(new CommandDefinition(
            """
            SELECT
                p.Id AS PabellonId,
                p.Nombre AS PabellonName,
                m.Id AS ModuloId,
                m.Nombre AS ModuloName,
                h.Id AS HabitacionId,
                h.Nombre AS HabitacionName,
                ISNULL((
                    SELECT COUNT(*)
                    FROM dbo.Camas AS c
                    WHERE c.HabitacionId = h.Id AND c.IsActive = 1), h.CantidadCamas) AS TotalCamas,
                h.Sexo,
                CAST(NULL AS nvarchar(100)) AS TipoInstalacion,
                sh.Nombre AS StandardHabitacion
            FROM dbo.Habitaciones AS h
            INNER JOIN dbo.Modulos AS m ON m.Id = h.ModuloId
            INNER JOIN dbo.Pabellones AS p ON p.Id = m.PabellonId
            LEFT JOIN dbo.StandardsHabitacion AS sh ON sh.Id = h.StandardHabitacionId
            WHERE h.Id = @habitacionId
              AND p.CampamentoId = @campamentoId
              AND h.IsActive = 1
            """,
            new { habitacionId, campamentoId },
            cancellationToken: cancellationToken));
        if (fila is null)
            return null;
        var camas = Math.Max(1, fila.TotalCamas);
        return new HabitacionDisponibleSolicitudDto(
            fila.PabellonId,
            fila.PabellonName,
            fila.ModuloId,
            fila.ModuloName,
            fila.HabitacionId,
            fila.HabitacionName,
            camas,
            fila.Sexo,
            fila.TipoInstalacion,
            fila.StandardHabitacion,
            0,
            0,
            camas)
        {
            EsPreasignada = true
        };
    }

    private sealed class HabitacionPreasignadaFila
    {
        public int PabellonId { get; set; }
        public string? PabellonName { get; set; }
        public int ModuloId { get; set; }
        public string? ModuloName { get; set; }
        public int HabitacionId { get; set; }
        public string? HabitacionName { get; set; }
        public int TotalCamas { get; set; }
        public string? Sexo { get; set; }
        public string? TipoInstalacion { get; set; }
        public string? StandardHabitacion { get; set; }
    }

    public async Task<int?> ResolverPasajeroActivoEnGrupoPorIdentificadorAsync(
        int empresaMandanteId, int grupoId, string tipo, string identificador, CancellationToken cancellationToken)
    {
        if (grupoId <= 0 || string.IsNullOrWhiteSpace(identificador))
            return null;
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<PasajeroGrupoPorIdentificadorFila>(new CommandDefinition(
            """
            SELECT u.Id, u.Rut, u.TipoIdentificador
            FROM dbo.Usuarios AS u WITH (NOLOCK)
            WHERE u.EmpresaMandanteId = @empresaMandanteId
              AND u.AreaEmpresaContratistaId = @grupoId
              AND u.IsActive = 1
              AND LTRIM(RTRIM(ISNULL(u.Rut, ''))) <> ''
            """,
            new { empresaMandanteId, grupoId },
            cancellationToken: cancellationToken));
        var coincidencias = filas
            .Where(f => ReglasSolicitudIdentificador.Coincide(f.TipoIdentificador, f.Rut, tipo, identificador))
            .Select(f => f.Id)
            .Distinct()
            .ToList();
        return coincidencias.Count switch
        {
            0 => null,
            1 => coincidencias[0],
            _ => throw new ArgumentException(
                "Hay más de un usuario activo con ese identificador en el grupo de la solicitud. Regularice los datos en administración.")
        };
    }

    public async Task<IReadOnlyList<PasajeroSolicitudDto>> ListarPasajerosAsync(
        int id, int empresaMandanteId, int campamentoId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<PasajeroFila>(new CommandDefinition(
            "dbo.he_sp_solicitud_listar_pasajeros",
            new { SolicitudId = id, empresaMandanteId, campamentoId },
            commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));
        var reservas = await conexion.QueryAsync<ReservaPasajeroFila>(new CommandDefinition(
            "dbo.he_sp_solicitud_reservas_por_pasajero",
            new { SolicitudId = id },
            commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));
        var reservasPorPasajero = reservas.ToDictionary(r => r.PasajeroSolicitudId, r => r.NumeroReserva);
        var generosPorUsuario = await CargarGenerosPasajerosAsync(
            conexion, empresaMandanteId, filas, cancellationToken);
        return filas.Select(p => new PasajeroSolicitudDto(
            p.Id, p.UsuarioPasajeroId, p.NombrePasajero, p.Rut, p.TipoIdentificador,
            p.Empresa, p.Cargo, p.CheckIn, p.CheckOut, p.HabitacionId, p.Habitacion,
            reservasPorPasajero.GetValueOrDefault(p.Id),
            p.UsuarioPasajeroId is > 0
                ? generosPorUsuario.GetValueOrDefault(p.UsuarioPasajeroId.Value)
                : NormalizarGeneroUsuario(p.Genero))).ToList();
    }

    private static async Task<IReadOnlyDictionary<int, string?>> CargarGenerosPasajerosAsync(
        IDbConnection conexion,
        int empresaMandanteId,
        IEnumerable<PasajeroFila> filas,
        CancellationToken cancellationToken)
    {
        var ids = filas.Where(f => f.UsuarioPasajeroId is > 0)
            .Select(f => f.UsuarioPasajeroId!.Value)
            .Distinct()
            .ToArray();
        return await CargarGenerosUsuariosAsync(conexion, empresaMandanteId, ids, cancellationToken);
    }

    private static async Task<IReadOnlyDictionary<int, string?>> CargarGenerosUsuariosAsync(
        IDbConnection conexion,
        int empresaMandanteId,
        IReadOnlyCollection<int> ids,
        CancellationToken cancellationToken)
    {
        if (ids.Count == 0)
            return new Dictionary<int, string?>();
        var generos = await conexion.QueryAsync<GeneroUsuarioFila>(new CommandDefinition(
            """
            SELECT u.Id, u.Genero
            FROM dbo.Usuarios AS u
            WHERE u.EmpresaMandanteId = @empresaMandanteId AND u.Id IN @ids
            """,
            new { empresaMandanteId, ids },
            cancellationToken: cancellationToken));
        return generos.ToDictionary(
            g => g.Id,
            g => NormalizarGeneroUsuario(g.Genero));
    }

    private sealed class ReservaPasajeroFila
    {
        public int PasajeroSolicitudId { get; set; }
        public int? NumeroReserva { get; set; }
    }

    private sealed class PasajeroFila
    {
        public int Id { get; set; }
        public int? UsuarioPasajeroId { get; set; }
        public string? NombrePasajero { get; set; }
        public string? Rut { get; set; }
        public string? TipoIdentificador { get; set; }
        public string? Empresa { get; set; }
        public string? Cargo { get; set; }
        public string? CheckIn { get; set; }
        public string? CheckOut { get; set; }
        public int? HabitacionId { get; set; }
        public string? Habitacion { get; set; }
        public string? Genero { get; set; }
    }

    private sealed class GeneroUsuarioFila
    {
        public int Id { get; set; }
        public string? Genero { get; set; }
    }

    public async Task<IReadOnlyList<SolicitudListadaDto>> BuscarAsync(FiltroSolicitudesDto filtro, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<SolicitudListadaFila>(new CommandDefinition(
            "dbo.he_sp_solicitud_buscar",
            new { filtro.EmpresaMandanteId, filtro.CampamentoId, filtro.Desde, filtro.Hasta,
                filtro.GrupoId, filtro.SolicitanteId, filtro.Estado, filtro.Numero },
            commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));
        return filas.Select(MapearListada).ToList();
    }

    private static SolicitudListadaDto MapearListada(SolicitudListadaFila fila) =>
        new(fila.Numero, fila.Fecha, fila.Empresa, fila.Solicitante, fila.Estado,
            new SolicitudListadaDepuracionDto(
                fila.SolicitudId, fila.EstadoCodigo, fila.EstadoTabla, fila.CampamentoId, fila.EmpresaMandanteId,
                fila.AreaEmpresaSolicitanteId, fila.UsuarioSolicitanteId, fila.EmpresaContratistaId,
                fila.FechaCheckIn, fila.FechaCheckOut, fila.TurnoId, fila.ConSistemaTurno, fila.PrimeraReservaGeneradaId));

    private sealed class SolicitudListadaFila
    {
        public int Numero { get; set; }
        public DateTime Fecha { get; set; }
        public string Empresa { get; set; } = "";
        public string? Solicitante { get; set; }
        public string? Estado { get; set; }
        public int SolicitudId { get; set; }
        public string EstadoCodigo { get; set; } = "";
        public int EstadoTabla { get; set; }
        public int CampamentoId { get; set; }
        public int EmpresaMandanteId { get; set; }
        public int AreaEmpresaSolicitanteId { get; set; }
        public int? UsuarioSolicitanteId { get; set; }
        public int EmpresaContratistaId { get; set; }
        public DateTime FechaCheckIn { get; set; }
        public DateTime? FechaCheckOut { get; set; }
        public int? TurnoId { get; set; }
        public bool ConSistemaTurno { get; set; }
        public int? PrimeraReservaGeneradaId { get; set; }
    }

    public async Task<SolicitudDetalleDto?> ObtenerAsync(int id, int empresaMandanteId, int campamentoId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var detalle = await conexion.QuerySingleOrDefaultAsync<SolicitudDetalleFila>(new CommandDefinition(
            "dbo.SOL_ObtieneSolicitudAlojamiento", new { id },
            commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));
        if (detalle is null || detalle.EmpresaMandanteId != empresaMandanteId || detalle.CampamentoId != campamentoId)
            return null;
        var primeraReservaId = detalle.Estado == "R"
            ? await conexion.QuerySingleOrDefaultAsync<int?>(new CommandDefinition(
                "dbo.he_sp_solicitud_obtener_primera_reserva", new { id, empresaMandanteId, campamentoId },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken))
            : null;
        return new SolicitudDetalleDto(detalle.Id, detalle.FechaSolicitud, detalle.UsuarioSolicitanteId,
            detalle.UsuarioSolicitante, detalle.EmpresaMandanteId, detalle.EmpresaMandante, detalle.EmpresaContratistaId,
            detalle.EmpresaContratistaNombre, detalle.AreaEmpresaSolicitanteId, detalle.AreaEmpresaSolicitante,
            detalle.ConSistemaTurno, detalle.Turno, detalle.TurnoRotacion, detalle.TipoTurno, detalle.TipoTurnoRotacion,
            detalle.CampamentoId, detalle.CampamentoNombre, detalle.CampamentoEmail, detalle.Observacion,
            detalle.FechaCheckIn, detalle.FechaCheckOut, detalle.Estado, detalle.EstadoNombre, detalle.UsuarioCreacionId,
            primeraReservaId, detalle.Adc, detalle.EmailContactoCampamento,
            detalle.NumeroContactoCampamento, detalle.UnidadNegocioId, detalle.UnidadNegocioNombre, detalle.DivisionId,
            detalle.DivisionNombre, detalle.DepartamentoId, detalle.DepartamentoNombre, detalle.NumeroContrato, detalle.ReservaVisita);
    }

    public async Task<CatalogoSolicitudDto> CatalogoAsync(
        int empresaMandanteId, int campamentoId, int grupoId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        using var multi = await conexion.QueryMultipleAsync(new CommandDefinition(
            "dbo.he_sp_solicitud_listar_catalogo", new { empresaMandanteId },
            commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));
        var grupos = (await multi.ReadAsync<GrupoSolicitudFila>())
            .Select(fila => new GrupoSolicitudDto(
                fila.Id,
                fila.Nombre ?? "",
                EmpresaContratistaDeGrupo(fila.Nombre, fila.EmpresaNombre),
                fila.TurnoId,
                fila.UnidadNegocioId,
                fila.Contrato))
            .ToList();
        var estados = (await multi.ReadAsync<EstadoSolicitudDto>()).AsList();
        var turnos = (await multi.ReadAsync<TurnoSolicitudDto>()).AsList()
            .Select(turno => turno with
            {
                Nombre = ReglasTurno.EtiquetaLista(turno.Nombre, turno.TipoTurno)
            })
            .ToList();
        multi.Dispose();
        if (grupoId != 0 && !grupos.Any(grupo => grupo.Id == grupoId))
            throw new ArgumentException("El grupo no corresponde a la empresa de la sesión.");
        IReadOnlyList<SolicitanteCatalogoDto> solicitantes = Array.Empty<SolicitanteCatalogoDto>();
        if (grupoId > 0)
        {
            var usuarios = (await conexion.QueryAsync<UsuarioSolicitante>(new CommandDefinition(
                "dbo.USU_ObtieneUsuarios",
                new
                {
                    perfil = 2, empresaMandante = empresaMandanteId, empresaContratista = grupoId,
                    rut = "", nombre = "", apellidos = "", cargo = "", activo = 1, origen = "standard"
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken))).ToList();
            var generosPorUsuario = await CargarGenerosUsuariosAsync(
                conexion, empresaMandanteId, usuarios.Select(u => u.Id).ToArray(), cancellationToken);
            solicitantes = usuarios.Select(u => new SolicitanteCatalogoDto(
                u.Id,
                $"{u.Nombre} {u.Apellidos}".Trim(),
                generosPorUsuario.GetValueOrDefault(u.Id)
                    ?? NormalizarGeneroUsuario(u.Genero))).ToList();
        }
        using var correos = await conexion.QueryMultipleAsync(new CommandDefinition(
            "dbo.he_sp_solicitud_contacto_correo",
            new { EmpresaMandanteId = empresaMandanteId, CampamentoId = campamentoId },
            commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));
        var emailEmpresa = (await correos.ReadAsync<EmailEmpresaFila>()).FirstOrDefault()?.EmailEmpresa;
        var emailCampamento = (await correos.ReadAsync<EmailCampamentoFila>()).FirstOrDefault()?.EmailCampamento;
        return new CatalogoSolicitudDto(grupos, estados, solicitantes, turnos, emailEmpresa, emailCampamento);
    }

    private sealed class EmailEmpresaFila
    {
        public string? EmailEmpresa { get; set; }
    }

    private sealed class EmailCampamentoFila
    {
        public string? EmailCampamento { get; set; }
    }

    private static string? EmpresaContratistaDeGrupo(string? nombreGrupo, string? empresaNombre)
    {
        if (!string.IsNullOrWhiteSpace(empresaNombre))
            return empresaNombre.Trim();
        if (string.IsNullOrWhiteSpace(nombreGrupo))
            return empresaNombre;
        var nombre = nombreGrupo.Trim();
        const string separador = " - ";
        var indice = nombre.LastIndexOf(separador, StringComparison.Ordinal);
        return indice >= 0 ? nombre[(indice + separador.Length)..].Trim() : empresaNombre;
    }

    private static string? NormalizarGeneroUsuario(string? genero)
    {
        if (string.IsNullOrWhiteSpace(genero))
            return null;
        var codigo = genero.Trim().ToUpperInvariant();
        if (codigo is "M" or "F" or "O")
            return codigo;
        if (codigo is "HOMBRE" or "MASCULINO" or "MALE")
            return "M";
        if (codigo is "MUJER" or "FEMENINO" or "FEMALE")
            return "F";
        if (codigo is "OTRO" or "OTROS" or "OTHER")
            return "O";
        return null;
    }

    private sealed class UsuarioSolicitante
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public string? Apellidos { get; set; }
        public string? Genero { get; set; }
    }

    public async Task<CatalogoOrganizacionSolicitudDto> OrganizacionAsync(
        int empresaMandanteId, int unidadId, int divisionId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        using var multi = await conexion.QueryMultipleAsync(new CommandDefinition(
            "dbo.he_sp_solicitud_listar_organizacion", new { empresaMandanteId, unidadId, divisionId },
            commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));
        var unidades = (await multi.ReadAsync<OpcionFila>()).Select(x => new OpcionSolicitudDto(x.Id, x.Nombre)).ToList();
        var divisiones = (await multi.ReadAsync<OpcionFila>()).Select(x => new OpcionSolicitudDto(x.Id, x.Nombre)).ToList();
        var departamentos = (await multi.ReadAsync<OpcionFila>()).Select(x => new OpcionSolicitudDto(x.Id, x.Nombre)).ToList();
        return new CatalogoOrganizacionSolicitudDto(unidades, divisiones, departamentos);
    }

    private sealed class OpcionFila
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
    }

    private sealed class SolicitudDetalleFila
    {
        public int Id { get; set; }
        public DateTime FechaSolicitud { get; set; }
        public int? UsuarioSolicitanteId { get; set; }
        public string? UsuarioSolicitante { get; set; }
        public int EmpresaMandanteId { get; set; }
        public string? EmpresaMandante { get; set; }
        public int EmpresaContratistaId { get; set; }
        public string? EmpresaContratistaNombre { get; set; }
        public int AreaEmpresaSolicitanteId { get; set; }
        public string? AreaEmpresaSolicitante { get; set; }
        public bool ConSistemaTurno { get; set; }
        public int? Turno { get; set; }
        public int? TurnoRotacion { get; set; }
        public string? TipoTurno { get; set; }
        public string? TipoTurnoRotacion { get; set; }
        public int CampamentoId { get; set; }
        public string? CampamentoNombre { get; set; }
        public string? CampamentoEmail { get; set; }
        public string? Observacion { get; set; }
        public DateTime FechaCheckIn { get; set; }
        public DateTime? FechaCheckOut { get; set; }
        public string Estado { get; set; } = "";
        public string? EstadoNombre { get; set; }
        public int UsuarioCreacionId { get; set; }
        public string? Adc { get; set; }
        public string? EmailContactoCampamento { get; set; }
        public string? NumeroContactoCampamento { get; set; }
        public int? UnidadNegocioId { get; set; }
        public string? UnidadNegocioNombre { get; set; }
        public int? DivisionId { get; set; }
        public string? DivisionNombre { get; set; }
        public int? DepartamentoId { get; set; }
        public string? DepartamentoNombre { get; set; }
        public string? NumeroContrato { get; set; }
        public bool? ReservaVisita { get; set; }
    }

    /// <summary>Fila Dapper del catálogo de grupos (5 o 6 columnas según versión del SP).</summary>
    private sealed class PasajeroGrupoPorIdentificadorFila
    {
        public int Id { get; set; }
        public string? Rut { get; set; }
        public string? TipoIdentificador { get; set; }
    }

    private sealed class GrupoSolicitudFila
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public string? EmpresaNombre { get; set; }
        public int? TurnoId { get; set; }
        public int? UnidadNegocioId { get; set; }
        public string? Contrato { get; set; }
    }
}
