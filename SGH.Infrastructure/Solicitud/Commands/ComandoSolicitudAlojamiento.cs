using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using SGH.Application.Solicitud.DTOs;
using SGH.Application.Solicitud.Interfaces;
using SGH.Infrastructure.Data;
using SGH.Infrastructure.Persistence;

namespace SGH.Infrastructure.Solicitud.Commands;

public sealed class ComandoSolicitudAlojamiento(IFabricaConexionSql fabrica) : IComandoSolicitudAlojamiento
{
    private const string TvpTipoFilas = "dbo.TvpFilaCargaPasajeroSolicitud";
    private const string TvpTipoPasajeroIds = "dbo.TvpPasajeroSolicitudId";

    public Task AsegurarPeriodoImportacionAsync(int solicitudId, int empresaMandanteId, int campamentoId, int usuarioId, CancellationToken cancellationToken) =>
        EjecutarAsync("dbo.he_sp_solicitud_asegurar_periodo", cancellationToken,
            ("@SolicitudId", solicitudId), ("@EmpresaMandanteId", empresaMandanteId),
            ("@CampamentoId", campamentoId), ("@UsuarioId", usuarioId));

    public async Task<ResultadoProcedimientoCargaDto> CargarPasajeroAsync(int solicitudId, int empresaMandanteId, int campamentoId,
        int usuarioId, FilaCargaPasajeroDto fila, CancellationToken cancellationToken, bool periodoYaAsegurado = false)
    {
        var lista = await CargarPasajerosEnLoteAsync(
            solicitudId, empresaMandanteId, campamentoId, usuarioId, [fila], periodoYaAsegurado, cancellationToken);
        return lista[0];
    }

    public async Task<IReadOnlyList<ResultadoProcedimientoCargaDto>> CargarPasajerosEnLoteAsync(
        int solicitudId, int empresaMandanteId, int campamentoId, int usuarioId,
        IReadOnlyList<FilaCargaPasajeroDto> filas, bool periodoYaAsegurado, CancellationToken cancellationToken)
    {
        if (filas.Count == 0)
            return [];

        try
        {
            return await CargarPasajerosBulkAsync(
                solicitudId, empresaMandanteId, campamentoId, usuarioId, filas, cancellationToken);
        }
        catch (SqlException ex) when (ex.Number is 2812 or 2715 or 206)
        {
            /* SP o tipo TVP aún no desplegados: mismo camino fila a fila que antes. */
        }

        var oDB = new AD_Global();
        var resultados = new List<ResultadoProcedimientoCargaDto>(filas.Count);
        try
        {
            foreach (var fila in filas)
                resultados.Add(await EjecutarCargarPasajeroAsync(
                    oDB, solicitudId, empresaMandanteId, campamentoId, usuarioId, fila, periodoYaAsegurado, cancellationToken));
        }
        finally
        {
            oDB.DBClose();
        }

        return resultados;
    }

    private async Task<IReadOnlyList<ResultadoProcedimientoCargaDto>> CargarPasajerosBulkAsync(
        int solicitudId, int empresaMandanteId, int campamentoId, int usuarioId,
        IReadOnlyList<FilaCargaPasajeroDto> filas, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var parametros = new DynamicParameters();
        parametros.Add("@SolicitudId", solicitudId);
        parametros.Add("@EmpresaMandanteId", empresaMandanteId);
        parametros.Add("@CampamentoId", campamentoId);
        parametros.Add("@UsuarioId", usuarioId);
        parametros.Add("@Filas", CrearTablaFilas(filas).AsTableValuedParameter(TvpTipoFilas));

        var filasSalida = (await conexion.QueryAsync<FilaResultadoCargaBulk>(new CommandDefinition(
            "dbo.he_sp_solicitud_cargar_pasajeros_bulk",
            parametros,
            commandType: CommandType.StoredProcedure,
            commandTimeout: 600,
            cancellationToken: cancellationToken))).ToList();

        var porNumero = filasSalida.ToDictionary(f => f.NumeroFila);
        var resultados = new List<ResultadoProcedimientoCargaDto>(filas.Count);
        foreach (var fila in filas)
        {
            if (!porNumero.TryGetValue(fila.NumeroFila, out var salida))
            {
                resultados.Add(new ResultadoProcedimientoCargaDto(false, "El procedimiento bulk no devolvió resultado para la fila."));
                continue;
            }

            var mensaje = salida.Mensaje;
            if (string.IsNullOrWhiteSpace(mensaje) && salida.CodigoRetorno > 0)
                mensaje = "Procesada";
            resultados.Add(new ResultadoProcedimientoCargaDto(salida.CodigoRetorno > 0, mensaje));
        }

        return resultados;
    }

    private static DataTable CrearTablaFilas(IReadOnlyList<FilaCargaPasajeroDto> filas)
    {
        var tabla = new DataTable();
        tabla.Columns.Add("NumeroFila", typeof(int));
        tabla.Columns.Add("Identificador", typeof(string));
        tabla.Columns.Add("TipoIdentificador", typeof(string));
        tabla.Columns.Add("Nombres", typeof(string));
        tabla.Columns.Add("Apellidos", typeof(string));
        tabla.Columns.Add("Genero", typeof(string));
        foreach (var fila in filas)
        {
            tabla.Rows.Add(
                fila.NumeroFila,
                fila.Identificador,
                fila.TipoIdentificador,
                fila.Nombres,
                fila.Apellidos,
                fila.Genero);
        }

        return tabla;
    }

    private sealed class FilaResultadoCargaBulk
    {
        public int NumeroFila { get; init; }
        public int CodigoRetorno { get; init; }
        public string? Mensaje { get; init; }
    }

    private static async Task<ResultadoProcedimientoCargaDto> EjecutarCargarPasajeroAsync(
        AD_Global oDB, int solicitudId, int empresaMandanteId, int campamentoId, int usuarioId,
        FilaCargaPasajeroDto fila, bool periodoYaAsegurado, CancellationToken cancellationToken)
    {
        var oCRB = await AbrirAsync(oDB, "dbo.he_sp_solicitud_cargar_pasajero", cancellationToken);
        if (oCRB.Resultado)
        {
            oCRB = oDB.AddParameter("@SolicitudId", solicitudId);
            oCRB = oDB.AddParameter("@EmpresaMandanteId", empresaMandanteId);
            oCRB = oDB.AddParameter("@CampamentoId", campamentoId);
            oCRB = oDB.AddParameter("@UsuarioId", usuarioId);
            oCRB = oDB.AddParameter("@Identificador", fila.Identificador);
            oCRB = oDB.AddParameter("@TipoIdentificador", fila.TipoIdentificador);
            oCRB = oDB.AddParameter("@Nombres", fila.Nombres);
            oCRB = oDB.AddParameter("@Apellidos", fila.Apellidos);
            oCRB = oDB.AddParameter("@Genero", fila.Genero);
            oCRB = oDB.AddParameter("@PeriodoYaAsegurado", periodoYaAsegurado ? 1 : 0);
            oCRB = oDB.AddParameter("@Ret", null, ParameterDirection.Output, SqlDbType.Int);
            oCRB = oDB.AddParameter("@Mensaje", null, ParameterDirection.Output, SqlDbType.VarChar, 1000);
        }

        if (oCRB.Resultado)
            oCRB = await oDB.ExecuteNonQueryAsync(cancellationToken);

        var codigo = oDB.LeerSalidaInt("@Ret");
        var mensaje = oDB.LeerSalidaString("@Mensaje");
        if (!oCRB.Resultado)
            throw new InvalidOperationException(oCRB.Mensaje);
        if (codigo is not int resultado)
            throw new InvalidOperationException("El procedimiento de carga no devolvió un resultado.");

        return new ResultadoProcedimientoCargaDto(resultado > 0, mensaje);
    }

    public Task AsignarHabitacionAsync(int solicitudId, int pasajeroId, int habitacionId, int empresaMandanteId, int campamentoId, int usuarioId, CancellationToken cancellationToken) =>
        EjecutarAsync("dbo.he_sp_solicitud_asignar_habitacion", cancellationToken,
            ("@SolicitudId", solicitudId), ("@PasajeroId", pasajeroId), ("@HabitacionId", habitacionId),
            ("@EmpresaMandanteId", empresaMandanteId), ("@CampamentoId", campamentoId), ("@UsuarioId", usuarioId));

    public Task DesasignarHabitacionAsync(int solicitudId, int pasajeroId, int empresaMandanteId, int campamentoId, int usuarioId, CancellationToken cancellationToken) =>
        EjecutarAsync("dbo.he_sp_solicitud_desasignar_habitacion", cancellationToken,
            ("@SolicitudId", solicitudId), ("@PasajeroId", pasajeroId),
            ("@EmpresaMandanteId", empresaMandanteId), ("@CampamentoId", campamentoId), ("@UsuarioId", usuarioId));

    public async Task<int> GenerarReservasAsync(int solicitudId, int empresaMandanteId, int campamentoId, int usuarioId, CancellationToken cancellationToken)
    {
        var id = await EjecutarSalidaAsync("dbo.he_sp_solicitud_generar_reservas", "@PrimeraReservaId", cancellationToken,
            ("@SolicitudId", solicitudId), ("@EmpresaMandanteId", empresaMandanteId),
            ("@CampamentoId", campamentoId), ("@UsuarioId", usuarioId));
        return id > 0 ? id : throw new InvalidOperationException("El procedimiento no devolvió una reserva válida.");
    }

    public async Task<int> GuardarPasajeroAsync(GuardarPasajeroSolicitudDto pasajero, CancellationToken cancellationToken)
    {
        var id = await EjecutarSalidaAsync("dbo.he_sp_solicitud_guardar_pasajero", "@Ret", cancellationToken,
            ("@SolicitudId", pasajero.SolicitudId), ("@PasajeroId", pasajero.PasajeroId),
            ("@UsuarioPasajeroId", pasajero.UsuarioPasajeroId), ("@EmpresaMandanteId", pasajero.EmpresaMandanteId),
            ("@CampamentoId", pasajero.CampamentoId), ("@UsuarioId", pasajero.UsuarioId),
            ("@FechaCheckIn", pasajero.FechaCheckIn), ("@FechaCheckOut", pasajero.FechaCheckOut),
            ("@Genero", string.IsNullOrWhiteSpace(pasajero.Genero) ? null : pasajero.Genero.Trim().ToUpperInvariant()));
        return id > 0 ? id : throw new InvalidOperationException("El procedimiento no devolvió un identificador de pasajero válido.");
    }

    public Task AgregarCuposAsync(int solicitudId, int empresaMandanteId, int campamentoId, int usuarioId, int cantidad, CancellationToken cancellationToken) =>
        EjecutarAsync("dbo.he_sp_solicitud_agregar_cupos", cancellationToken,
            ("@SolicitudId", solicitudId), ("@EmpresaMandanteId", empresaMandanteId),
            ("@CampamentoId", campamentoId), ("@UsuarioId", usuarioId), ("@Cantidad", cantidad));

    public Task EliminarPasajeroAsync(int solicitudId, int pasajeroId, int empresaMandanteId, int campamentoId, CancellationToken cancellationToken) =>
        EliminarPasajerosEnLoteAsync(solicitudId, [pasajeroId], empresaMandanteId, campamentoId, cancellationToken);

    public async Task EliminarPasajerosEnLoteAsync(int solicitudId, IReadOnlyList<int> pasajeroIds, int empresaMandanteId, int campamentoId, CancellationToken cancellationToken)
    {
        if (pasajeroIds.Count == 0)
            return;

        if (pasajeroIds.Count == 1)
        {
            try
            {
                await EjecutarEliminarPasajerosBulkAsync(solicitudId, pasajeroIds, empresaMandanteId, campamentoId, cancellationToken);
                return;
            }
            catch (SqlException ex) when (ex.Number is 2812 or 2715 or 206)
            {
                /* bulk no desplegado */
            }

            await EjecutarAsync("dbo.he_sp_solicitud_eliminar_pasajero", cancellationToken,
                ("@SolicitudId", solicitudId), ("@PasajeroId", pasajeroIds[0]),
                ("@EmpresaMandanteId", empresaMandanteId), ("@CampamentoId", campamentoId));
            return;
        }

        try
        {
            await EjecutarEliminarPasajerosBulkAsync(solicitudId, pasajeroIds, empresaMandanteId, campamentoId, cancellationToken);
        }
        catch (SqlException ex) when (ex.Number is 2812 or 2715 or 206)
        {
            foreach (var pasajeroId in pasajeroIds)
                await EjecutarAsync("dbo.he_sp_solicitud_eliminar_pasajero", cancellationToken,
                    ("@SolicitudId", solicitudId), ("@PasajeroId", pasajeroId),
                    ("@EmpresaMandanteId", empresaMandanteId), ("@CampamentoId", campamentoId));
        }
    }

    private async Task EjecutarEliminarPasajerosBulkAsync(int solicitudId, IReadOnlyList<int> pasajeroIds, int empresaMandanteId, int campamentoId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var tabla = new DataTable();
        tabla.Columns.Add("PasajeroSolicitudId", typeof(int));
        foreach (var id in pasajeroIds.Distinct())
            tabla.Rows.Add(id);

        var parametros = new DynamicParameters();
        parametros.Add("@SolicitudId", solicitudId);
        parametros.Add("@EmpresaMandanteId", empresaMandanteId);
        parametros.Add("@CampamentoId", campamentoId);
        parametros.Add("@Ids", tabla.AsTableValuedParameter(TvpTipoPasajeroIds));

        await conexion.ExecuteAsync(new CommandDefinition(
            "dbo.he_sp_solicitud_eliminar_pasajeros_bulk",
            parametros,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
    }

    public async Task<int> GuardarAsync(DatosSolicitudDto solicitud, CancellationToken cancellationToken)
    {
        var id = await EjecutarSalidaAsync("dbo.he_sp_solicitud_guardar", "@Ret", cancellationToken,
            ("@Id", solicitud.Id), ("@EmpresaMandanteId", solicitud.EmpresaMandanteId),
            ("@CampamentoId", solicitud.CampamentoId), ("@UsuarioId", solicitud.UsuarioId),
            ("@FechaSolicitud", solicitud.FechaSolicitud?.Date), ("@FechaCheckIn", solicitud.FechaCheckIn?.Date),
            ("@FechaCheckOut", solicitud.FechaCheckOut?.Date), ("@GrupoId", solicitud.GrupoId),
            ("@SolicitanteId", solicitud.SolicitanteId), ("@ConSistemaTurno", solicitud.ConSistemaTurno),
            ("@TurnoId", solicitud.TurnoId), ("@TurnoRotacionId", solicitud.TurnoRotacionId),
            ("@Observacion", solicitud.Observacion), ("@Adc", solicitud.Adc),
            ("@Email", solicitud.EmailContactoCampamento), ("@Telefono", solicitud.NumeroContactoCampamento),
            ("@UnidadNegocioId", solicitud.UnidadNegocioId), ("@DivisionId", solicitud.DivisionId),
            ("@DepartamentoId", solicitud.DepartamentoId), ("@NumeroContrato", solicitud.NumeroContrato),
            ("@ReservaVisita", solicitud.ReservaVisita));
        return id > 0 ? id : throw new InvalidOperationException("El procedimiento no devolvió un identificador de solicitud válido.");
    }

    public Task AnularAsync(int id, int empresaMandanteId, int campamentoId, int usuarioId, CancellationToken cancellationToken) =>
        EjecutarAsync("dbo.he_sp_solicitud_anular", cancellationToken,
            ("@Id", id), ("@EmpresaMandanteId", empresaMandanteId),
            ("@CampamentoId", campamentoId), ("@UsuarioId", usuarioId));

    private static async Task EjecutarAsync(string procedimiento, CancellationToken cancellationToken, params (string Nombre, object? Valor)[] parametros)
    {
        var oDB = new AD_Global();
        var oCRB = await AbrirAsync(oDB, procedimiento, cancellationToken);
        if (oCRB.Resultado)
            oCRB = Agregar(oDB, parametros);

        if (oCRB.Resultado)
            oCRB = await oDB.ExecuteNonQueryAsync(cancellationToken);

        oDB.DBClose();
        if (!oCRB.Resultado)
            throw new InvalidOperationException(oCRB.Mensaje);
    }

    private static async Task<int> EjecutarSalidaAsync(string procedimiento, string salida, CancellationToken cancellationToken, params (string Nombre, object? Valor)[] parametros)
    {
        var oDB = new AD_Global();
        var oCRB = await AbrirAsync(oDB, procedimiento, cancellationToken);
        if (oCRB.Resultado)
        {
            oCRB = Agregar(oDB, parametros);
            oCRB = oDB.AddParameter(salida, null, ParameterDirection.Output, SqlDbType.Int);
        }

        if (oCRB.Resultado)
            oCRB = await oDB.ExecuteNonQueryAsync(cancellationToken);

        var id = oDB.LeerSalidaInt(salida) ?? 0;
        oDB.DBClose();
        if (!oCRB.Resultado)
            throw new InvalidOperationException(MensajeError(procedimiento, oCRB));

        return id;
    }

    internal static string MensajeError(string procedimiento, LIB_ControlResultado resultado) =>
        procedimiento == "dbo.he_sp_solicitud_generar_reservas" && resultado.Codigo == "51051"
            ? "Asigne una habitación a todos los pasajeros antes de generar reservas."
            : resultado.Mensaje;

    private static async Task<LIB_ControlResultado> AbrirAsync(AD_Global oDB, string procedimiento, CancellationToken cancellationToken)
    {
        var oCRB = await oDB.DBOpenAsync(300, cancellationToken);
        if (oCRB.Resultado)
            oDB.NameProcedure = procedimiento;

        return oCRB;
    }

    private static LIB_ControlResultado Agregar(AD_Global oDB, (string Nombre, object? Valor)[] parametros)
    {
        var oCRB = new LIB_ControlResultado();
        foreach (var (nombre, valor) in parametros)
        {
            oCRB = valor is null
                ? oDB.AddParameter(nombre, null, ParameterDirection.Input, TipoNulo(nombre), -1)
                : oDB.AddParameter(nombre, valor);
        }

        return oCRB;
    }

    private static SqlDbType TipoNulo(string nombre) => nombre switch
    {
        _ when nombre.Contains("Fecha", StringComparison.Ordinal) => SqlDbType.DateTime,
        "@Observacion" or "@Adc" or "@Email" or "@Telefono" or "@NumeroContrato"
            or "@Identificador" or "@TipoIdentificador" or "@Nombres" or "@Apellidos" or "@Genero" => SqlDbType.NVarChar,
        _ => SqlDbType.Int
    };
}
