using System.Data;
using SGH.Application.Solicitud.DTOs;
using SGH.Application.SolicitudEmpresa.DTOs;
using SGH.Application.SolicitudEmpresa.Interfaces;
using SGH.Infrastructure.Data;

namespace SGH.Infrastructure.SolicitudEmpresa.Commands;

public sealed class ComandoSolicitudEmpresa : IComandoSolicitudEmpresa
{
    public async Task<int> GuardarAsync(DatosSolicitudEmpresaDto datos, CancellationToken cancellationToken)
    {
        var id = await EjecutarSalidaAsync("dbo.he_sp_solicitud_empresa_guardar", "@Ret", cancellationToken,
            ("@Id", datos.Id), ("@EmpresaMandanteId", datos.EmpresaMandanteId),
            ("@CampamentoId", datos.CampamentoId), ("@UsuarioId", datos.UsuarioId),
            ("@FechaSolicitud", datos.FechaSolicitud ?? DateTime.Today),
            ("@EmpresaContratistaId", datos.EmpresaContratistaId), ("@TurnoId", datos.TurnoId),
            ("@GrupoId", datos.GrupoId), ("@MotivoRequerimiento", datos.MotivoRequerimiento),
            ("@Adc", datos.Adc), ("@Email", datos.EmailContactoCampamento),
            ("@Telefono", datos.NumeroContactoCampamento), ("@NombreContacto", datos.NombreContactoCampamento),
            ("@UnidadNegocioId", datos.UnidadNegocioId), ("@DivisionId", datos.DivisionId),
            ("@DepartamentoId", datos.DepartamentoId), ("@NumeroContrato", datos.NumeroContrato),
            ("@ReservaVisita", datos.ReservaVisita ? 1 : 0), ("@Estado", datos.Estado ?? ""),
            ("@MotivoRechazo", datos.MotivoRechazo));
        if (id > 0) return id;
        if (datos.Id > 0) return datos.Id;
        throw new InvalidOperationException("El procedimiento no devolvió un identificador válido.");
    }

    public async Task<int> GuardarPasajeroAsync(GuardarPasajeroSolicitudEmpresaDto pasajero, CancellationToken cancellationToken)
    {
        var id = await EjecutarSalidaAsync("dbo.he_sp_solicitud_empresa_guardar_pasajero", "@Ret", cancellationToken,
            ("@SolicitudId", pasajero.SolicitudId), ("@PasajeroId", pasajero.PasajeroId),
            ("@UsuarioPasajeroId", pasajero.UsuarioPasajeroId), ("@EmpresaMandanteId", pasajero.EmpresaMandanteId),
            ("@CampamentoId", pasajero.CampamentoId), ("@UsuarioId", pasajero.UsuarioId),
            ("@Genero", pasajero.Genero), ("@TurnoId", pasajero.TurnoId),
            ("@FechaInicioTrabajo", pasajero.FechaInicioTrabajo.Date),
            ("@FechaLlegada", pasajero.FechaLlegada.Date),
            ("@FechaTerminoTrabajo", pasajero.FechaTerminoTrabajo.Date),
            ("@Estado", pasajero.Estado));
        return id > 0 ? id : throw new InvalidOperationException("El procedimiento no devolvió un identificador de pasajero válido.");
    }

    public Task EliminarPasajeroAsync(int solicitudId, int pasajeroId, int campamentoId, CancellationToken cancellationToken) =>
        EjecutarAsync("dbo.he_sp_solicitud_empresa_eliminar_pasajero", cancellationToken,
            ("@SolicitudId", solicitudId), ("@PasajeroId", pasajeroId),
            ("@EmpresaMandanteId", 0), ("@CampamentoId", campamentoId));

    public Task AsignarHabitacionAsync(int solicitudId, int pasajeroId, int habitacionId, int empresaMandanteId, int campamentoId, int usuarioId, CancellationToken cancellationToken) =>
        EjecutarAsync("dbo.he_sp_solicitud_empresa_asignar_habitacion", cancellationToken,
            ("@SolicitudId", solicitudId), ("@PasajeroId", pasajeroId), ("@HabitacionId", habitacionId),
            ("@EmpresaMandanteId", empresaMandanteId), ("@CampamentoId", campamentoId), ("@UsuarioId", usuarioId));

    public Task DesasignarHabitacionAsync(int solicitudId, int pasajeroId, int empresaMandanteId, int campamentoId, int usuarioId, CancellationToken cancellationToken) =>
        EjecutarAsync("dbo.he_sp_solicitud_empresa_desasignar_habitacion", cancellationToken,
            ("@SolicitudId", solicitudId), ("@PasajeroId", pasajeroId),
            ("@EmpresaMandanteId", empresaMandanteId), ("@CampamentoId", campamentoId), ("@UsuarioId", usuarioId));

    public async Task<int> GenerarReservasAsync(int id, int empresaMandanteId, int campamentoId, int usuarioId, CancellationToken cancellationToken)
    {
        var reservaId = await EjecutarSalidaAsync("dbo.he_sp_solicitud_empresa_generar_reservas", "@PrimeraReservaId", cancellationToken,
            ("@SolicitudId", id), ("@EmpresaMandanteId", empresaMandanteId),
            ("@CampamentoId", campamentoId), ("@UsuarioId", usuarioId));
        return reservaId > 0 ? reservaId : throw new InvalidOperationException("El procedimiento no devolvió una reserva válida.");
    }

    public async Task<ResultadoProcedimientoCargaDto> CargarPasajeroAsync(
        int solicitudId, int empresaMandanteId, int campamentoId, int usuarioId, FilaCargaPasajeroEmpresaDto fila, CancellationToken cancellationToken)
    {
        var oDB = new AD_Global();
        var oCRB = await AbrirAsync(oDB, "dbo.he_sp_solicitud_empresa_cargar_pasajero", cancellationToken);
        var rut = fila.Rut.Replace(".", "").Replace("-", "");
        if (oCRB.Resultado)
        {
            oCRB = oDB.AddParameter("@SolicitudId", solicitudId);
            oCRB = oDB.AddParameter("@EmpresaMandanteId", empresaMandanteId);
            oCRB = oDB.AddParameter("@CampamentoId", campamentoId);
            oCRB = oDB.AddParameter("@UsuarioId", usuarioId);
            oCRB = oDB.AddParameter("@Rut", rut);
            oCRB = oDB.AddParameter("@Nombres", fila.Nombres);
            oCRB = oDB.AddParameter("@Apellidos", fila.Apellidos);
            oCRB = oDB.AddParameter("@FechaLlegada", fila.FechaLlegada.Date);
            oCRB = oDB.AddParameter("@FechaInicioTrabajo", fila.FechaInicioTrabajo.Date);
            oCRB = oDB.AddParameter("@FechaTerminoTrabajo", fila.FechaTerminoTrabajo.Date);
            oCRB = oDB.AddParameter("@Genero", fila.Genero);
            oCRB = oDB.AddParameter("@Ret", null, ParameterDirection.Output, SqlDbType.Int);
            oCRB = oDB.AddParameter("@Mensaje", null, ParameterDirection.Output, SqlDbType.VarChar, 1000);
        }
        if (oCRB.Resultado)
            oCRB = await oDB.ExecuteNonQueryAsync(cancellationToken);
        var codigo = oDB.LeerSalidaInt("@Ret");
        var mensaje = oDB.LeerSalidaString("@Mensaje");
        oDB.DBClose();
        if (!oCRB.Resultado)
            throw new InvalidOperationException(oCRB.Mensaje);
        return new ResultadoProcedimientoCargaDto(codigo is > 0, mensaje);
    }

    private static async Task EjecutarAsync(string procedimiento, CancellationToken cancellationToken, params (string Nombre, object? Valor)[] parametros)
    {
        var oDB = new AD_Global();
        var oCRB = await AbrirAsync(oDB, procedimiento, cancellationToken);
        foreach (var (nombre, valor) in parametros)
            if (oCRB.Resultado)
                oCRB = oDB.AddParameter(nombre, valor);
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
        foreach (var (nombre, valor) in parametros)
            if (oCRB.Resultado)
                oCRB = nombre == salida
                    ? oDB.AddParameter(nombre, null, ParameterDirection.Output, SqlDbType.Int)
                    : oDB.AddParameter(nombre, valor);
        if (oCRB.Resultado)
            oCRB = await oDB.ExecuteNonQueryAsync(cancellationToken);
        var resultado = oDB.LeerSalidaInt(salida) ?? 0;
        oDB.DBClose();
        if (!oCRB.Resultado)
            throw new InvalidOperationException(oCRB.Mensaje);
        return resultado;
    }

    private static async Task<LIB_ControlResultado> AbrirAsync(AD_Global oDB, string procedimiento, CancellationToken cancellationToken)
    {
        var oCRB = await oDB.DBOpenAsync(300, cancellationToken);
        if (oCRB.Resultado)
        {
            oDB.NameProcedure = procedimiento;
            cancellationToken.ThrowIfCancellationRequested();
        }
        return oCRB;
    }
}