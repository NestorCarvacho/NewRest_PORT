/*
  T2 — Disponibilidad/cupo con patrón de turno (DiasTrabajados + DiasLibres).
  Desplegar en HOTELDB local y validar antes de QA.
  Regla alineada con SGH.Domain.Reserva.ReglasTurno.
*/
GO
CREATE OR ALTER FUNCTION dbo.he_fn_turno_dia_en_bloqueo (
    @Ancla date,
    @Dia date,
    @DiasTrabajados int,
    @DiasLibres int
)
RETURNS bit
AS
BEGIN
    DECLARE @ciclo int = @DiasTrabajados + @DiasLibres;
    IF @DiasTrabajados <= 0 OR @ciclo <= 0
        RETURN 1;

    DECLARE @offset int = DATEDIFF(day, @Ancla, @Dia);
    IF @offset < 0
        RETURN 0;

    DECLARE @pos int = @offset % @ciclo;
    RETURN CASE WHEN @pos < @DiasTrabajados THEN 1 ELSE 0 END;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_reserva_validar_cupo_habitacion
    @ReservaId int,
    @HabitacionId int,
    @FechaLlegada datetime2,
    @FechaSalida datetime2 = NULL,
    @TurnoId int,
    @EmpresaMandanteId int,
    @CampamentoId int
AS
BEGIN
    SET NOCOUNT ON;

    IF @HabitacionId IS NULL
        RETURN;

  DECLARE @cap int;
    SELECT @cap = CantidadCamas
    FROM dbo.Habitaciones WITH (NOLOCK)
    WHERE Id = @HabitacionId;
    IF @cap IS NULL OR @cap <= 0
        RETURN;

    DECLARE @conTurno bit = 0;
    DECLARE @diasT int = 0;
    DECLARE @diasL int = 0;

    SELECT @conTurno = CASE WHEN ISNULL(s.ConSistemaTurno, 0) = 1 THEN 1 ELSE 0 END
    FROM dbo.Reservas r WITH (NOLOCK)
    LEFT JOIN dbo.SolicitudesAlojamiento s ON s.Id = r.SolicitudAlojamientoId
    WHERE r.Id = @ReservaId;

    IF @conTurno = 1 AND @TurnoId IS NOT NULL
        SELECT @diasT = DiasTrabajados, @diasL = DiasLibres
        FROM dbo.Turnos WITH (NOLOCK)
        WHERE Id = @TurnoId AND EmpresaMandanteId = @EmpresaMandanteId AND IsActive = 1;

    DECLARE @desde date = CAST(@FechaLlegada AS date);
    DECLARE @hasta date = CAST(ISNULL(@FechaSalida, @FechaLlegada) AS date);
    IF @hasta < @desde
        THROW 51023, 'La fecha de salida no puede ser anterior a la llegada.', 1;

    DECLARE @anclaPropia date = @desde;
    DECLARE @d date = @desde;

    WHILE @d <= @hasta
    BEGIN
        DECLARE @cuentaPropia bit = CASE
            WHEN @conTurno = 0 THEN 1
            ELSE dbo.he_fn_turno_dia_en_bloqueo(@anclaPropia, @d, @diasT, @diasL)
        END;

        IF @cuentaPropia = 1
        BEGIN
            DECLARE @ocupadas int;

            SELECT @ocupadas = COUNT(1)
            FROM dbo.Reservas AS r WITH (NOLOCK)
            INNER JOIN dbo.Turnos AS t WITH (NOLOCK) ON t.Id = r.TurnoId
            LEFT JOIN dbo.SolicitudesAlojamiento AS s WITH (NOLOCK) ON s.Id = r.SolicitudAlojamientoId
            WHERE r.HabitacionId = @HabitacionId
              AND r.CampamentoId = @CampamentoId
              AND r.Id <> @ReservaId
              AND r.Estado NOT IN ('N', 'F')
              AND @d >= CAST(r.FechaLlegada AS date)
              AND @d <= CAST(ISNULL(r.FechaSalida, r.FechaLlegada) AS date)
              AND (
                  ISNULL(s.ConSistemaTurno, 0) = 0
                  OR dbo.he_fn_turno_dia_en_bloqueo(
                        CAST(r.FechaLlegada AS date),
                        @d,
                        t.DiasTrabajados,
                        t.DiasLibres) = 1
              );

            IF @ocupadas >= @cap
                THROW 51024, 'La habitacion no tiene camas disponibles para el periodo indicado.', 1;
        END

        SET @d = DATEADD(day, 1, @d);
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_reserva_actualizar
    @ReservaId int,
    @EmpresaMandanteId int,
    @CampamentoId int,
    @AreaId int,
    @FechaReserva datetime2,
    @FechaLlegada datetime2,
    @FechaSalida datetime2 = NULL,
    @Observacion nvarchar(200) = NULL,
    @TurnoId int,
    @PasajeroId int = NULL,
    @HabitacionId int = NULL,
    @Estado char(1),
    @TieneAgua bit,
    @UsuarioId int
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Reservas WITH (NOLOCK) WHERE Id = @ReservaId AND CampamentoId = @CampamentoId)
        THROW 51020, 'La reserva no corresponde al campamento.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.Turnos WITH (NOLOCK) WHERE Id = @TurnoId AND EmpresaMandanteId = @EmpresaMandanteId AND IsActive = 1)
        THROW 51021, 'El turno no corresponde a la empresa.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.EmpresasMandanteAreasEmpresaContratista WITH (NOLOCK)
                   WHERE EmpresaMandanteId = @EmpresaMandanteId AND AreaEmpresaContratistaId = @AreaId)
        THROW 51022, 'El área no corresponde a la empresa.', 1;
    IF @FechaSalida IS NOT NULL AND @FechaSalida < @FechaLlegada
        THROW 51023, 'La fecha de salida no puede ser anterior a la llegada.', 1;

    DECLARE @HabitacionEfectiva int = @HabitacionId;
    DECLARE @PasajeroEfectivo int = @PasajeroId;
    SELECT
        @HabitacionEfectiva = COALESCE(@HabitacionEfectiva, HabitacionId),
        @PasajeroEfectivo = COALESCE(@PasajeroEfectivo, PasajeroId)
    FROM dbo.Reservas WITH (NOLOCK)
    WHERE Id = @ReservaId AND CampamentoId = @CampamentoId;

    IF @HabitacionEfectiva IS NOT NULL
    BEGIN
        EXEC dbo.he_sp_reserva_validar_cupo_habitacion
            @ReservaId = @ReservaId,
            @HabitacionId = @HabitacionEfectiva,
            @FechaLlegada = @FechaLlegada,
            @FechaSalida = @FechaSalida,
            @TurnoId = @TurnoId,
            @EmpresaMandanteId = @EmpresaMandanteId,
            @CampamentoId = @CampamentoId;
    END

    IF @PasajeroEfectivo IS NOT NULL AND @HabitacionEfectiva IS NOT NULL
       AND EXISTS (
            SELECT 1
            FROM dbo.Reservas AS r WITH (NOLOCK)
            WHERE r.CampamentoId = @CampamentoId
              AND r.PasajeroId = @PasajeroEfectivo
              AND r.HabitacionId = @HabitacionEfectiva
              AND r.Id <> @ReservaId
              AND r.Estado NOT IN ('N', 'F')
              AND CAST(@FechaLlegada AS date) <= CAST(ISNULL(r.FechaSalida, r.FechaLlegada) AS date)
              AND CAST(ISNULL(@FechaSalida, @FechaLlegada) AS date) >= CAST(r.FechaLlegada AS date)
        )
        THROW 51025, 'El pasajero ya tiene una reserva activa en la misma habitación y periodo.', 1;

    UPDATE dbo.Reservas
    SET EmpresaMandanteId = @EmpresaMandanteId,
        AreaEmpresaContratistaId = @AreaId,
        FechaReserva = @FechaReserva,
        FechaLlegada = @FechaLlegada,
        FechaSalida = @FechaSalida,
        Observacion = @Observacion,
        TurnoId = @TurnoId,
        PasajeroId = @PasajeroEfectivo,
        HabitacionId = @HabitacionEfectiva,
        Estado = @Estado,
        TieneAgua = @TieneAgua,
        UsuarioActualizacionId = @UsuarioId,
        FechaActualizacion = GETDATE()
    WHERE Id = @ReservaId AND CampamentoId = @CampamentoId;
END
GO