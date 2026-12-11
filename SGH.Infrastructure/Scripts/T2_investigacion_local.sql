/*
  T2 — Inventario y pruebas rápidas en HOTELDB local.
  Ejecutar en SSMS / Azure Data Studio contra tu instancia local.
*/
SET NOCOUNT ON;

PRINT N'=== Procedimientos clave (existencia) ===';
SELECT name, create_date, modify_date
FROM sys.procedures
WHERE name IN (
    N'RES_CreaReserva',
    N'HAB_ObtieneHabitacionesDisponiblesV2',
    N'HAB_ValidaCreacionReserva_Solicitud',
    N'he_sp_solicitud_generar_reservas',
    N'he_sp_solicitud_habitaciones_disponibles',
    N'he_sp_reserva_actualizar',
    N'he_fn_turno_dia_en_bloqueo',
    N'he_sp_reserva_validar_cupo_habitacion'
)
ORDER BY name;

PRINT N'=== Parámetros HAB_ObtieneHabitacionesDisponiblesV2 ===';
SELECT p.name AS parametro, TYPE_NAME(p.user_type_id) AS tipo, p.max_length, p.is_output
FROM sys.parameters p
WHERE p.object_id = OBJECT_ID(N'dbo.HAB_ObtieneHabitacionesDisponiblesV2')
ORDER BY p.parameter_id;

PRINT N'=== Definición RES_CreaReserva (primeros 4000 chars) ===';
DECLARE @def nvarchar(max) = OBJECT_DEFINITION(OBJECT_ID(N'dbo.RES_CreaReserva'));
IF @def IS NULL
    PRINT N'RES_CreaReserva no existe en esta base.';
ELSE
    PRINT LEFT(@def, 4000);

PRINT N'=== Turnos de ejemplo (activos) ===';
SELECT TOP 20 Id, Nombre, DiasTrabajados, DiasLibres, TipoTurno, EmpresaMandanteId, IsActive
FROM dbo.Turnos
ORDER BY Id DESC;

PRINT N'=== Prueba función he_fn_turno_dia_en_bloqueo (si existe) — patrón 4x3 desde 2026-01-01 ===';
IF OBJECT_ID(N'dbo.he_fn_turno_dia_en_bloqueo', N'FN') IS NOT NULL
BEGIN
    DECLARE @ancla date = '20260101';
    DECLARE @i int = 0;
    WHILE @i < 10
    BEGIN
        SELECT @i AS dia_offset,
               DATEADD(day, @i, @ancla) AS fecha,
               dbo.he_fn_turno_dia_en_bloqueo(@ancla, DATEADD(day, @i, @ancla), 4, 3) AS en_bloqueo;
        SET @i += 1;
    END
END
ELSE
    PRINT N'Despliegue primero SGH.Infrastructure/Reserva/Persistence/010_sp_turno_disponibilidad.sql';

PRINT N'=== Solicitudes recientes con turno ===';
SELECT TOP 10
    s.Id,
    s.ConSistemaTurno,
    s.TurnoId,
    t.DiasTrabajados,
    t.DiasLibres,
    s.FechaCheckIn,
    s.FechaCheckOut,
    s.Estado
FROM dbo.SolicitudesAlojamiento s
LEFT JOIN dbo.Turnos t ON t.Id = s.TurnoId
ORDER BY s.Id DESC;