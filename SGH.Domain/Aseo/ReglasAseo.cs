namespace SGH.Domain.Aseo;

public static class ReglasAseo
{
    public const string HabitacionAjena = "La habitación no pertenece al campamento de la sesión.";

    public static string? ValidarGuardarQr(int habitacionId, int grupoServicioId, IReadOnlyCollection<DetalleChecklistAseo> checklist)
    {
        if (habitacionId <= 0)
            return "Seleccione una habitación.";
        if (grupoServicioId <= 0)
            return "Seleccione un grupo de servicio.";
        if (checklist.Count == 0)
            return "Complete todos los ítems del checklist.";

        foreach (var item in checklist)
        {
            if (item.ItemCheckListAseoId <= 0 || !item.Valor)
                return "Complete todos los ítems del checklist.";
            if (item.PermiteCantidad && (item.Cantidad is null or < 0))
                return "Complete todos los ítems del checklist.";
        }

        return null;
    }
}

public sealed record DetalleChecklistAseo(int ItemCheckListAseoId, bool Valor, int? Cantidad, bool PermiteCantidad);

public sealed record AseoListadoFila(
    int Id,
    string Habitacion,
    string Modulo,
    string Piso,
    string GrupoServicio,
    string Fecha,
    string Hora);

public sealed record AseoGrupoServicio(int Id, string Nombre);

public sealed record AseoItemChecklist(int ItemCheckListAseoId, string Nombre, bool PermiteCantidad);

public sealed record HabitacionAseoQr(
    int HabitacionId,
    string Habitacion,
    string Modulo,
    string Piso,
    int TipoInstalacionId,
    int? GrupoServicioPorDefectoId,
    IReadOnlyList<AseoGrupoServicio> GruposServicio,
    IReadOnlyList<AseoItemChecklist> Checklist);

public sealed record NuevoAseoQr(
    int UsuarioId,
    int CampamentoId,
    int EmpresaMandanteId,
    int HabitacionId,
    int GrupoServicioId,
    DateTime FechaInicio,
    IReadOnlyList<DetalleChecklistAseo> Checklist);

public sealed record ResultadoAseo(bool Exito, string Mensaje, int Id = 0);