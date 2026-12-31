using System.Data;
using Dapper;
using SGH.Domain.Aseo;
using SGH.Domain.Aseo.Interfaces;
using SGH.Infrastructure.Persistence;

namespace SGH.Infrastructure.Aseo;

public sealed class AseoRepository(IFabricaConexionSql fabrica) : IAseoRepository
{
    public async Task<IReadOnlyList<AseoListadoFila>> ListarPorUsuarioAsync(
        int campamentoId,
        int empresaMandanteId,
        int usuarioId,
        DateTime fecha,
        CancellationToken ct)
    {
        using var db = fabrica.Crear();
        return (await db.QueryAsync<AseoListadoFila>(
            new CommandDefinition(
                "he_sp_aseo_listar_por_usuario",
                new { CampamentoId = campamentoId, EmpresaMandanteId = empresaMandanteId, UsuarioId = usuarioId, Fecha = fecha.Date },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct))).AsList();
    }

    public async Task<HabitacionAseoQr?> ObtenerHabitacionQrAsync(
        int campamentoId,
        int empresaMandanteId,
        int habitacionId,
        CancellationToken ct)
    {
        using var db = fabrica.Crear();
        using var resultados = await db.QueryMultipleAsync(new CommandDefinition(
            "he_sp_aseo_obtener_habitacion_qr",
            new { CampamentoId = campamentoId, EmpresaMandanteId = empresaMandanteId, HabitacionId = habitacionId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));

        var cabecera = await resultados.ReadSingleOrDefaultAsync<CabeceraHabitacionAseo>();
        if (cabecera is null)
            return null;

        var grupos = (await resultados.ReadAsync<FilaGrupo>()).Select(g => new AseoGrupoServicio(g.Id, g.Nombre)).ToList();
        var checklist = (await resultados.ReadAsync<FilaChecklist>()).Select(c =>
            new AseoItemChecklist(c.ItemCheckListAseoId, c.Nombre, c.PermiteCantidad)).ToList();

        var idDefecto = cabecera.GrupoServicioPorDefectoId > 0 ? cabecera.GrupoServicioPorDefectoId : (int?)null;
        return new HabitacionAseoQr(
            cabecera.HabitacionId,
            cabecera.Habitacion,
            cabecera.Modulo,
            cabecera.Piso,
            cabecera.TipoInstalacionId,
            idDefecto,
            grupos,
            checklist);
    }

    public async Task<ResultadoAseo> GuardarQrAsync(NuevoAseoQr aseo, CancellationToken ct)
    {
        using var db = fabrica.Crear();

        var hab = await ObtenerHabitacionQrAsync(aseo.CampamentoId, aseo.EmpresaMandanteId, aseo.HabitacionId, ct);
        if (hab is null)
            return new ResultadoAseo(false, ReglasAseo.HabitacionAjena);

        var ahora = DateTime.Now;
        var parametros = new DynamicParameters();
        parametros.Add("@HabitacionId", aseo.HabitacionId);
        parametros.Add("@FechaCreacion", aseo.FechaInicio);
        parametros.Add("@UsuarioCreacionId", aseo.UsuarioId);
        parametros.Add("@GrupoServicioId", aseo.GrupoServicioId);
        parametros.Add("@IsActive", true);
        parametros.Add("@FechaInicioAseo", aseo.FechaInicio);
        parametros.Add("@FechaGrabacion", ahora);
        parametros.Add("@Imagen", dbType: DbType.String, value: (string?)null);
        parametros.Add("@ret", dbType: DbType.Int32, direction: ParameterDirection.Output);

        var creacion = await db.QueryFirstOrDefaultAsync<ResultadoSpAseo>(
            new CommandDefinition(
                "ASO_CreaAseo",
                parametros,
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));

        var aseoId = creacion?.Resultado ?? 0;
        if (aseoId <= 0)
        {
            var retSalida = parametros.Get<int>("@ret");
            if (retSalida > 0)
                aseoId = retSalida;
        }
        if (aseoId <= 0)
            return new ResultadoAseo(false, creacion?.Mensaje ?? "No se pudo registrar el aseo.");
        foreach (var item in aseo.Checklist.Where(x => x.Valor && x.ItemCheckListAseoId > 0))
        {
            var idDetalle = await db.QuerySingleOrDefaultAsync<int?>(
                new CommandDefinition(
                    """
                    SELECT TOP 1 acl.Id
                    FROM dbo.AseoCheckList AS acl WITH (NOLOCK)
                    WHERE acl.AseoId = @AseoId AND acl.ItemCheckListAseoId = @ItemId
                    """,
                    new { AseoId = aseoId, ItemId = item.ItemCheckListAseoId },
                    cancellationToken: ct));

            var cantidad = item.Cantidad ?? 0;
            if (idDetalle is > 0)
            {
                var pItem = new DynamicParameters();
                pItem.Add("@aseoId", aseoId);
                pItem.Add("@idItemChecklist", idDetalle.Value);
                pItem.Add("@valueCheckbox", "true");
                pItem.Add("@cantidad", cantidad);
                pItem.Add("@ret", dbType: DbType.Int32, direction: ParameterDirection.Output);
                await db.QueryFirstOrDefaultAsync<ResultadoSpAseo>(
                    new CommandDefinition(
                        "ASO_guardaItemCheckListAseo",
                        pItem,
                        commandType: CommandType.StoredProcedure,
                        cancellationToken: ct));
            }
            else
            {
                await db.ExecuteAsync(new CommandDefinition(
                    """
                    INSERT INTO dbo.AseoCheckList (AseoId, ItemCheckListAseoId, value, Cantidad, FechaCreacion, UsuarioCreacionId)
                    VALUES (@AseoId, @ItemId, 'true', @Cantidad, @FechaCreacion, @UsuarioId)
                    """,
                    new
                    {
                        AseoId = aseoId,
                        ItemId = item.ItemCheckListAseoId,
                        Cantidad = cantidad,
                        FechaCreacion = aseo.FechaInicio,
                        UsuarioId = aseo.UsuarioId
                    },
                    cancellationToken: ct));
            }
        }

        var pRegistro = new DynamicParameters();
        pRegistro.Add("@aseoId", aseoId);
        pRegistro.Add("@usuarioCreacionId", aseo.UsuarioId);
        pRegistro.Add("@ret", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await db.QueryFirstOrDefaultAsync<ResultadoSpAseo>(
            new CommandDefinition(
                "ASO_RegistraArticulosServicio",
                pRegistro,
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));

        return new ResultadoAseo(true, "Aseo registrado correctamente.", aseoId);
    }

    private sealed record CabeceraHabitacionAseo(
        int HabitacionId,
        string Habitacion,
        string Modulo,
        string Piso,
        int TipoInstalacionId,
        int GrupoServicioPorDefectoId);

    private sealed record FilaGrupo(int Id, string Nombre);

    private sealed record FilaChecklist(int ItemCheckListAseoId, string Nombre, bool PermiteCantidad);

    private sealed class ResultadoSpAseo
    {
        public int resultado { get; set; }
        public string? mensaje { get; set; }
        public int Resultado => resultado;
        public string? Mensaje => mensaje;
    }
}