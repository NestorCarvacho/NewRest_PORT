using System.Data;
using System.Globalization;
using System.Xml.Linq;
using Dapper;
using SGH.Domain.MaestrosOperativos;
using SGH.Infrastructure.Data;
using SGH.Infrastructure.Persistence;

namespace SGH.Infrastructure.MaestrosOperativos;

public sealed class AdministracionMaestrosOperativos(IFabricaConexionSql fabrica) :
    IAdministracionTurnos,
    IAdministracionPrecios,
    IAdministracionPlantillasUbicacion,
    IAdministracionActivos
{
    async Task<IReadOnlyList<Turno>> IAdministracionTurnos.ListarAsync(
        int empresaMandanteId,
        string? nombre,
        bool incluirInactivos,
        CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<Turno>(new CommandDefinition(
            "dbo.he_sp_turno_admin_listar",
            new
            {
                EmpresaMandanteId = empresaMandanteId,
                Nombre = string.IsNullOrWhiteSpace(nombre) ? null : nombre.Trim(),
                IncluirInactivos = incluirInactivos
            },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.AsList();
    }

    async Task<Turno?> IAdministracionTurnos.ObtenerAsync(int id, int empresaMandanteId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        return await conexion.QuerySingleOrDefaultAsync<Turno>(new CommandDefinition(
            "dbo.he_sp_turno_admin_obtener",
            new { Id = id, EmpresaMandanteId = empresaMandanteId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
    }

    public async Task<int> GuardarAsync(TurnoGuardar turno, CancellationToken cancellationToken)
    {
        var ejecucion = await EjecutarLegacyAsync(
            "dbo.he_sp_turno_admin_guardar",
            [
                new("@Id", turno.Id > 0 ? turno.Id : null, ParameterDirection.InputOutput, SqlDbType.Int),
                new("@EmpresaMandanteId", turno.EmpresaMandanteId),
                new("@Nombre", turno.Nombre),
                new("@DiasTrabajados", turno.DiasTrabajados),
                new("@DiasLibres", turno.DiasLibres),
                new("@SabanasProgramados", turno.SabanasProgramados, Tipo: SqlDbType.Int),
                new("@TipoTurnoTabla", turno.TipoTurnoTabla),
                new("@TipoTurno", turno.TipoTurno),
                new("@IsActive", turno.IsActive),
                new("@UsuarioId", turno.UsuarioId),
                new("@Ret", null, ParameterDirection.Output, SqlDbType.Int)
            ],
            cancellationToken);
        AsegurarEjecucion(ejecucion.Resultado, "No se pudo guardar el turno.");
        if (ejecucion.Ret != 0)
            throw new InvalidOperationException(ejecucion.Ret == 1
                ? "La empresa mandante del turno no existe."
                : "El turno no existe en la empresa mandante de la sesión.");
        return ejecucion.Id ?? throw new InvalidOperationException("El procedimiento no devolvió el id del turno.");
    }

    async Task IAdministracionTurnos.EliminarAsync(int id, int empresaMandanteId, CancellationToken cancellationToken)
    {
        var ejecucion = await EjecutarLegacyAsync(
            "dbo.he_sp_turno_admin_eliminar",
            [
                new("@Id", id),
                new("@EmpresaMandanteId", empresaMandanteId),
                new("@Ret", null, ParameterDirection.Output, SqlDbType.Int)
            ],
            cancellationToken);
        AsegurarEjecucion(ejecucion.Resultado, "No se pudo eliminar el turno.");
        if (ejecucion.Ret != 0)
            throw new InvalidOperationException("El turno no existe en la empresa mandante de la sesión.");
    }

    public async Task<IReadOnlyList<Precio>> ListarAsync(int empresaMandanteId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<PrecioFila>(new CommandDefinition(
            "dbo.PRC_ObtienePrecios",
            new { EmpresaMandanteId = empresaMandanteId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.Select(MapearPrecio).ToArray();
    }

    public async Task<Precio?> ObtenerAsync(int id, int empresaMandanteId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        return await conexion.QuerySingleOrDefaultAsync<Precio>(new CommandDefinition(
            "dbo.he_sp_precio_admin_obtener",
            new { Id = id, EmpresaMandanteId = empresaMandanteId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
    }

    public async Task ActualizarAsync(Precio precio, int empresaMandanteId, CancellationToken cancellationToken)
    {
        var ejecucion = await EjecutarLegacyAsync(
            "dbo.he_sp_precio_admin_actualizar",
            [
                new("@Id", precio.Id),
                new("@EmpresaMandanteId", empresaMandanteId),
                new("@PrecioAlojamiento", precio.PrecioAlojamiento),
                new("@AlojamientoActivo", Convert.ToInt32(precio.AlojamientoActivo)),
                new("@PrecioLavadoSabana", precio.PrecioLavadoSabana),
                new("@LavadoSabanasActivo", Convert.ToInt32(precio.LavadoSabanasActivo)),
                new("@PrecioJabon", precio.PrecioJabon),
                new("@JabonActivo", Convert.ToInt32(precio.JabonActivo)),
                new("@PrecioShampoo", precio.PrecioShampoo),
                new("@ShampooActivo", Convert.ToInt32(precio.ShampooActivo)),
                new("@PrecioLavadoToalla", precio.PrecioLavadoToalla),
                new("@LavadoToallaActivo", Convert.ToInt32(precio.LavadoToallaActivo)),
                new("@Ret", null, ParameterDirection.Output, SqlDbType.Int)
            ],
            cancellationToken);
        AsegurarEjecucion(ejecucion.Resultado, "No se pudieron actualizar los precios.");
        if (ejecucion.Ret != 0)
            throw new InvalidOperationException("El precio no existe para la empresa mandante de la sesión.");
    }

    async Task<PlantillasUbicacionListado> IAdministracionPlantillasUbicacion.ListarAsync(
        int campamentoId,
        bool incluirInactivas,
        CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        using var resultados = await conexion.QueryMultipleAsync(new CommandDefinition(
            "dbo.he_sp_plantilla_ubicacion_admin_listar",
            new { CampamentoId = campamentoId, IncluirInactivas = incluirInactivas },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        var filas = (await resultados.ReadAsync<PlantillaUbicacionResumen>()).AsList();
        var adjuntosDisponibles = await resultados.ReadSingleAsync<bool>();
        return new PlantillasUbicacionListado(filas, adjuntosDisponibles);
    }

    async Task<PlantillaUbicacion?> IAdministracionPlantillasUbicacion.ObtenerAsync(int id, int campamentoId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        using var resultados = await conexion.QueryMultipleAsync(new CommandDefinition(
            "dbo.he_sp_plantilla_ubicacion_admin_obtener",
            new { Id = id, CampamentoId = campamentoId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));

        var cabecera = await resultados.ReadSingleOrDefaultAsync<PlantillaUbicacionCabecera>();
        if (cabecera is null)
            return null;

        var dias = (await resultados.ReadAsync<DiaSemanaPlantilla>()).AsList();
        var adjuntos = (await resultados.ReadAsync<ArchivoPlantillaMetadata>()).AsList();
        return new PlantillaUbicacion(
            cabecera.Id,
            cabecera.CampamentoId,
            cabecera.Nombre,
            cabecera.IsActive,
            cabecera.PersonasCantidadMin,
            cabecera.PersonasCantidadMax,
            cabecera.MinutosMin,
            cabecera.MinutosMax,
            cabecera.TieneServiciosAlimentacion,
            cabecera.FechaReservaDesde,
            cabecera.FechaReservaHasta,
            cabecera.ReservaDiasAnticipacion,
            cabecera.ReservaDiasCancelacion,
            cabecera.ReservaTotalEnMes,
            dias,
            CrearArchivo(adjuntos, imagen: false),
            CrearArchivo(adjuntos, imagen: true));
    }

    public async Task<bool> AdjuntosDisponiblesAsync(CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        return await conexion.QuerySingleAsync<bool>(new CommandDefinition(
            "dbo.he_sp_plantilla_ubicacion_admin_archivos_disponibles",
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
    }

    public async Task<int> GuardarAsync(PlantillaUbicacionGuardar plantilla, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var xmlSemana = CrearXmlSemana(plantilla.DiasSemana);
        var parametros = new DynamicParameters(new
        {
            Id = plantilla.Id,
            plantilla.CampamentoId,
            plantilla.Nombre,
            IsActive = Convert.ToInt32(plantilla.IsActive),
            Usuario = plantilla.UsuarioId,
            plantilla.PersonasCantidadMin,
            plantilla.PersonasCantidadMax,
            plantilla.MinutosMin,
            plantilla.MinutosMax,
            TieneServiciosAlimentacion = plantilla.TieneServiciosAlimentacion is null ? (int?)null : Convert.ToInt32(plantilla.TieneServiciosAlimentacion),
            plantilla.FechaReservaDesde,
            plantilla.FechaReservaHasta,
            plantilla.ReservaDiasAnticipacion,
            plantilla.ReservaDiasCancelacion,
            plantilla.ReservaTotalEnMes,
            FileId = plantilla.EliminarArchivo ? -1 : plantilla.Archivo?.Id,
            FileName = plantilla.Archivo?.Nombre,
            ContentType = plantilla.Archivo?.ContentType,
            Archivo = plantilla.Archivo?.Contenido,
            ImageId = plantilla.EliminarImagen ? -1 : plantilla.Imagen?.Id,
            ImageName = plantilla.Imagen?.Nombre,
            ImageContentType = plantilla.Imagen?.ContentType,
            Image = plantilla.Imagen?.Contenido,
        });
        parametros.Add("XMLSemana", xmlSemana, DbType.Xml);
        parametros.Add("ret", dbType: DbType.Int32, direction: ParameterDirection.Output);
        var respuesta = await conexion.QuerySingleAsync<ResultadoPlantilla>(new CommandDefinition(
            "dbo.PLTUBI_GuardaPlantillaUbicacion",
            parametros,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        if (respuesta.Resultado <= 0)
            throw new InvalidOperationException(respuesta.Mensaje ?? "No se pudo guardar la plantilla.");
        return respuesta.Resultado;
    }

    async Task IAdministracionPlantillasUbicacion.EliminarAsync(int id, int campamentoId, CancellationToken cancellationToken)
    {
        var ejecucion = await EjecutarLegacyAsync(
            "dbo.he_sp_plantilla_ubicacion_admin_eliminar",
            [
                new("@Id", id),
                new("@CampamentoId", campamentoId),
                new("@Ret", null, ParameterDirection.Output, SqlDbType.Int)
            ],
            cancellationToken);
        AsegurarEjecucion(ejecucion.Resultado, "No se pudo eliminar la plantilla.");
        if (ejecucion.Ret != 0)
            throw new InvalidOperationException(ejecucion.Ret == 2
                ? "No se puede eliminar la plantilla mientras HOTELDB_FILES no esté disponible."
                : "La plantilla no existe en el campamento de la sesión.");
    }

    public async Task<DescargaPlantilla?> DescargarAsync(
        int id,
        int campamentoId,
        int archivoId,
        CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        return await conexion.QuerySingleOrDefaultAsync<DescargaPlantilla>(new CommandDefinition(
            "dbo.he_sp_plantilla_ubicacion_admin_descargar",
            new { Id = id, CampamentoId = campamentoId, ArchivoId = archivoId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<Activo>> ListarAsync(
        int usuarioId,
        int campamentoId,
        FiltroActivos filtro,
        CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var filas = await conexion.QueryAsync<ActivoFila>(new CommandDefinition(
            "dbo.ACT_ActivosByCampamento",
            new
            {
                UsuarioId = usuarioId,
                CampamentoId = campamentoId,
                Nombre = filtro.Nombre,
                PabellonId = filtro.PabellonId,
                ModuloId = filtro.ModuloId,
                HabitacionId = filtro.HabitacionId
            },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return filas.Select(MapearActivo).ToArray();
    }

    async Task<Activo?> IAdministracionActivos.ObtenerAsync(int id, int campamentoId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var fila = await conexion.QuerySingleOrDefaultAsync<ActivoFila>(new CommandDefinition(
            "dbo.he_sp_activo_admin_obtener",
            new { Id = id, CampamentoId = campamentoId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        return fila is null ? null : MapearActivo(fila);
    }

    public async Task<int> GuardarAsync(ActivoGuardar activo, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        var esAlta = activo.Id <= 0;
        const string procedimiento = "dbo.he_sp_activo_admin_guardar";
        var parametros = new DynamicParameters(new
        {
            Id = esAlta ? 0 : activo.Id,
            activo.CampamentoId,
            activo.Codigo,
            activo.Nombre,
            activo.Descripcion,
            activo.HabitacionId,
            activo.Clasificacion,
            M2 = activo.M2,
            activo.Modelo,
            activo.Serie,
            activo.Observacion
        });
        parametros.Add(esAlta ? "UsuarioCreacionId" : "UsuarioActualizacionId", activo.UsuarioId);
        using var multiple = await conexion.QueryMultipleAsync(new CommandDefinition(
            procedimiento,
            parametros,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
        var guardado = await multiple.ReadSingleOrDefaultAsync<ActivoFila>();
        return guardado?.Id ?? throw new InvalidOperationException("No se pudo guardar el activo.");
    }

    async Task IAdministracionActivos.EliminarAsync(int id, int campamentoId, CancellationToken cancellationToken)
    {
        using var conexion = fabrica.Crear();
        await conexion.ExecuteAsync(new CommandDefinition(
            "dbo.he_sp_activo_admin_eliminar",
            new { Id = id, CampamentoId = campamentoId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
    }

    private static string CrearXmlSemana(IReadOnlyList<DiaSemanaPlantilla> dias)
    {
        var documento = new XDocument(
            new XElement("PlantillaUbicacionDiasSemana",
                dias.Select(dia => new XElement("PlantillaUbicacionDiaSemana",
                    new XElement("Id", dia.Id),
                    new XElement("DiaNumber", dia.DiaNumber),
                    new XElement("IsSelected", dia.IsSelected),
                    new XElement("HoraInicio", dia.HoraInicio?.ToString(@"hh\:mm") ?? string.Empty),
                    new XElement("HoraTermino", dia.HoraTermino?.ToString(@"hh\:mm") ?? string.Empty)))));
        return documento.ToString(SaveOptions.DisableFormatting);
    }

    private static ArchivoPlantilla? CrearArchivo(IReadOnlyList<ArchivoPlantillaMetadata> adjuntos, bool imagen)
    {
        var archivo = adjuntos.FirstOrDefault(item =>
            item.ContentType?.StartsWith("image/", StringComparison.OrdinalIgnoreCase) == imagen);
        return archivo is null ? null : new ArchivoPlantilla(archivo.Id, archivo.Nombre, archivo.ContentType, null);
    }

    private static Precio MapearPrecio(PrecioFila fila) =>
        new(
            fila.Id,
            ParsearPrecio(fila.PrecioAlojamiento, nameof(fila.PrecioAlojamiento)),
            fila.AlojamientoActivo,
            ParsearPrecio(fila.PrecioLavadoSabana, nameof(fila.PrecioLavadoSabana)),
            fila.LavadoSabanasActivo,
            ParsearPrecio(fila.PrecioJabon, nameof(fila.PrecioJabon)),
            fila.JabonActivo,
            ParsearPrecio(fila.PrecioShampoo, nameof(fila.PrecioShampoo)),
            fila.ShampooActivo,
            ParsearPrecio(fila.PrecioLavadoToalla, nameof(fila.PrecioLavadoToalla)),
            fila.LavadoToallaActivo);

    private static decimal ParsearPrecio(string? valor, string campo)
    {
        if (decimal.TryParse(valor, NumberStyles.Number, CultureInfo.InvariantCulture, out var precio))
            return precio;

        throw new InvalidOperationException($"El procedimiento devolvió un valor inválido para {campo}.");
    }

    private static Activo MapearActivo(ActivoFila fila) =>
        new(
            fila.Id,
            fila.CampamentoId,
            fila.Codigo,
            fila.Nombre,
            fila.Descripcion,
            fila.Clasificacion,
            fila.M2,
            fila.HabitacionId,
            fila.ModuloId,
            fila.PabellonId,
            fila.Modelo,
            fila.Serie,
            fila.Observacion,
            fila.PabellonNombre,
            fila.ModuloNombre,
            fila.HabitacionNombre,
            fila.ClasificacionNombre,
            fila.UsuarioCreacionNombre,
            fila.UsuarioActualizacionNombre);

    private static async Task<(LIB_ControlResultado Resultado, int? Ret, int? Id)> EjecutarLegacyAsync(
        string procedimiento,
        IReadOnlyList<ParametroLegado> parametros,
        CancellationToken cancellationToken)
    {
        var db = new AD_Global();
        try
        {
            var resultado = await db.DBOpenAsync(300, cancellationToken);
            if (resultado.Resultado)
            {
                db.NameProcedure = procedimiento;
                foreach (var parametro in parametros)
                {
                    resultado = parametro.Tipo is { } tipo
                        ? db.AddParameter(parametro.Nombre, parametro.Valor, parametro.Direccion, tipo)
                        : db.AddParameter(parametro.Nombre, parametro.Valor);
                    if (!resultado.Resultado) break;
                }
            }

            if (resultado.Resultado)
                resultado = await db.ExecuteNonQueryAsync(cancellationToken);

            return (resultado, db.LeerSalidaInt("@Ret"), db.LeerSalidaInt("@Id"));
        }
        finally
        {
            db.DBClose();
        }
    }

    private static void AsegurarEjecucion(LIB_ControlResultado resultado, string mensaje)
    {
        if (!resultado.Resultado)
            throw new InvalidOperationException(resultado.Mensaje ?? mensaje);
    }

    private sealed record ParametroLegado(
        string Nombre,
        object? Valor,
        ParameterDirection Direccion = ParameterDirection.Input,
        SqlDbType? Tipo = null);

    private sealed record ResultadoPlantilla(int Resultado, string? Mensaje);
    private sealed record PrecioFila(
        int Id,
        string? PrecioAlojamiento,
        bool AlojamientoActivo,
        string? PrecioLavadoSabana,
        bool LavadoSabanasActivo,
        string? PrecioJabon,
        bool JabonActivo,
        string? PrecioShampoo,
        bool ShampooActivo,
        string? PrecioLavadoToalla,
        bool LavadoToallaActivo);
    private sealed record ActivoFila(
        int Id,
        int CampamentoId,
        string Codigo,
        string Nombre,
        string? Descripcion,
        int? ClasificacionTableId,
        string? Clasificacion,
        decimal? M2,
        int HabitacionId,
        int? ModuloId,
        int? PabellonId,
        string? Modelo,
        string? Serie,
        string? Observacion,
        int UsuarioCreacionId,
        DateTime FecHorCreacion,
        int? UsuarioActualizacionId,
        DateTime? FecHorActualizacion,
        string? UsuarioCreacionNombre,
        string? UsuarioActualizacionNombre,
        string? PabellonNombre,
        string? ModuloNombre,
        string? HabitacionNombre,
        string? ClasificacionNombre);
    private sealed record PlantillaUbicacionCabecera(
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
        int? ReservaTotalEnMes);
    private sealed record ArchivoPlantillaMetadata(int Id, string? Nombre, string? ContentType);
}
