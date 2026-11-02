namespace SGH.Web.Models;

/// <summary>Filtros de la búsqueda de reservas (equivale a SearchReservaForm de la versión anterior).</summary>
public class ReservaFiltro
{
    public int CampamentoId { get; set; }
    public int Id { get; set; }
    public int AreaId { get; set; }
    /// <summary>"" = todos; E empresa, S solicitud, R recepción.</summary>
    public string Origen { get; set; } = "";
    public int SolicitudId { get; set; }
    /// <summary>"" = todos; P, A (asignada sin check-in), I (con check-in), O (con check-out), F, N.</summary>
    public string Estado { get; set; } = "";
    public DateTime? FechaReserva { get; set; }
    public DateTime? FechaLlegada { get; set; }
    public DateTime? FechaSalida { get; set; }
    public DateTime? CheckIn { get; set; }
    public DateTime? CheckOut { get; set; }
    public int PasajeroId { get; set; }
    public int HabitacionId { get; set; }
    /// <summary>"" = todos; "1" con agua; "2" sin agua.</summary>
    public string TieneAgua { get; set; } = "";
}

public class ReservaListItem
{
    public int Id { get; set; }
    public string Area { get; set; } = "";
    public int? PasajeroId { get; set; }
    public string Pasajero { get; set; } = "";
    public string PasajeroRut { get; set; } = "";
    public int? HabitacionId { get; set; }
    public string Habitacion { get; set; } = "";
    public string Estado { get; set; } = "";
    public string EstadoNombre { get; set; } = "";
    public string Origen { get; set; } = "";
    public int? SolicitudAlojamientoId { get; set; }
    public DateTime FechaLlegada { get; set; }
    public DateTime? FechaSalida { get; set; }
    public DateTime? CheckIn { get; set; }
    public DateTime? CheckOut { get; set; }
    public bool TieneAgua { get; set; }

    /// <summary>Derivado: A + CheckIn sin CheckOut = alojado; con ambos = salió.</summary>
    public string Situacion => Estado switch
    {
        "A" when CheckIn.HasValue && CheckOut.HasValue => "Out",
        "A" when CheckIn.HasValue => "In-house",
        _ => EstadoNombre
    };

    public bool PuedeCheckIn => Estado == "A" && !CheckIn.HasValue && HabitacionId.HasValue;
    public bool PuedeCheckOut => Estado == "A" && CheckIn.HasValue && !CheckOut.HasValue;
    public bool PuedeRevertir => Estado == "A" && CheckIn.HasValue;
    public bool PuedeFinalizar => Estado == "A" && CheckIn.HasValue && CheckOut.HasValue;
    public bool PuedeAnular => (Estado == "P" || Estado == "A") && !CheckIn.HasValue;
    public bool PuedeRegistrarArticulo => Estado == "A" && CheckIn.HasValue;

    // Se calculan en el repositorio con la configuración de Listas (tabla 32).
    public bool CheckInAnticipado { get; set; }
    public bool CheckOutAnticipado { get; set; }
}

public class ReservaDetalle
{
    public int Id { get; set; }
    public int CampamentoId { get; set; }
    public int EmpresaMandanteId { get; set; }
    public int AreaEmpresaContratistaId { get; set; }
    public string Area { get; set; } = "";
    public string Origen { get; set; } = "";
    public string OrigenNombre { get; set; } = "";
    public int? SolicitudAlojamientoId { get; set; }
    public DateTime FechaReserva { get; set; }
    public DateTime FechaLlegada { get; set; }
    public DateTime? FechaSalida { get; set; }
    public DateTime? CheckIn { get; set; }
    public DateTime? CheckOut { get; set; }
    public string? Observacion { get; set; }
    public string Estado { get; set; } = "";
    public string EstadoNombre { get; set; } = "";
    public int? PasajeroId { get; set; }
    public string? Pasajero { get; set; }
    public int? HabitacionId { get; set; }
    public string? Habitacion { get; set; }
    public bool TieneAgua { get; set; }
    public int? TurnoId { get; set; }
    public string? Turno { get; set; }

    public bool Editable => Estado is "P" or "A";
    public bool PuedeCheckIn => Estado == "A" && !CheckIn.HasValue && HabitacionId.HasValue;
    public bool PuedeCheckOut => Estado == "A" && CheckIn.HasValue && !CheckOut.HasValue;
    public bool PuedeRevertir => Estado == "A" && CheckIn.HasValue;
    public bool PuedeFinalizar => Estado == "A" && CheckIn.HasValue && CheckOut.HasValue;
    public bool PuedeAnular => Editable && !CheckIn.HasValue;
    public bool AceptaArticulos => Estado is not ("N" or "F") && CheckIn.HasValue;
}

public class ReservaNueva
{
    public int CampamentoId { get; set; }
    public int EmpresaMandanteId { get; set; }
    public int AreaEmpresaContratistaId { get; set; }
    public DateTime FechaLlegada { get; set; }
    public DateTime? FechaSalida { get; set; }
    public int TurnoId { get; set; }
    public int? PasajeroId { get; set; }
    public string? Observacion { get; set; }
    public bool TieneAgua { get; set; }
}

public class ReservaCambios
{
    public int? PasajeroId { get; set; }
    public int? HabitacionId { get; set; }
    public bool TieneAgua { get; set; }
    public string? Observacion { get; set; }
    /// <summary>Pre-reserva (P) -> Asignada (A). Exige habitación.</summary>
    public bool Asignar { get; set; }
}

/// <summary>Resultado por reserva de una operación (individual o masiva).</summary>
public record ResultadoOperacion(int ReservaId, bool Ok, string Mensaje);

public class AreaContratistaItem
{
    public int AreaId { get; set; }
    public string Nombre { get; set; } = "";
}

public class PasajeroItem
{
    public int Id { get; set; }
    public string Rut { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string Texto => $"{Nombre} ({Rut})";
}

public class TurnoItem
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string TipoTurno { get; set; } = "";
}

/// <summary>Par Id/Nombre genérico para combos (pabellón, módulo, habitación).</summary>
public class ComboItem
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
}

public class HabitacionDisponible
{
    public int HabitacionId { get; set; }
    public string PabellonName { get; set; } = "";
    public string ModuloName { get; set; } = "";
    public string HabitacionName { get; set; } = "";
    public int TotalCamas { get; set; }
    public string Sexo { get; set; } = "";
    public string StandardHabitacion { get; set; } = "";
    public int CantidadCamasAsignadas { get; set; }
    public int CantidadCamasDisponibles { get; set; }
}

public class ArticuloItem
{
    public int Id { get; set; }
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
}

public class ArticuloReserva
{
    public int Id { get; set; }
    public int ArticuloId { get; set; }
    public string ArticuloCodigo { get; set; } = "";
    public string ArticuloNombre { get; set; } = "";
    public int Cantidad { get; set; }
}

public class ConfigBloqueoCheck
{
    public int DiasAntesLlegada { get; set; } = 2;
    public int DiasAntesSalida { get; set; } = 3;
}
