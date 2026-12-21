/* QA deploy — fix/observaciones-qa-2026-12-16 (regenerado) */
SET NOCOUNT ON; GO
/* ----- 001_sp_reserva.sql ----- */ GO
/*
    Reserva. La búsqueda y el alta reproducen el repositorio legado:
    el listado era LINQ y el alta grababa estado P, origen R, tablas 6, 5 y 10.
    Check-in y check-out en he_sp_reserva_registrar_movimiento (comparación por día calendario de FechaSalida).
    Los nombres de columna salen del modelo EF del legado. Si HOTELDB difiere, se ajusta este script.
*/

CREATE OR ALTER PROCEDURE dbo.he_sp_reserva_buscar
    @CampamentoId int,
    @Id int = 0,
    @AreaId int = 0,
    @Origen varchar(20) = '0',
    @SolicitudId int = 0,
    @Estado varchar(2) = '0',
    @FechaReserva date = NULL,
    @FechaReservaDesde date = NULL,
    @FechaReservaHasta date = NULL,
    @FechaLlegada date = NULL,
    @FechaSalida date = NULL,
    @CheckIn date = NULL,
    @CheckOut date = NULL,
    @PasajeroId int = 0,
    @HabitacionId int = 0,
    @TieneAgua varchar(2) = '0',
    @MaxFilas int = 5000
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @DesdeEfectivo date = @FechaReservaDesde;
    DECLARE @HastaEfectivo date = @FechaReservaHasta;

    IF @DesdeEfectivo IS NULL AND @HastaEfectivo IS NULL AND @FechaReserva IS NULL
       AND @FechaLlegada IS NULL AND @FechaSalida IS NULL AND @CheckIn IS NULL AND @CheckOut IS NULL
       AND @HabitacionId = 0
    BEGIN
        SET @HastaEfectivo = CAST(GETDATE() AS date);
        SET @DesdeEfectivo = DATEADD(day, -30, @HastaEfectivo);
    END

    DECLARE @SinFiltroFecha bit = CASE
        WHEN @DesdeEfectivo IS NULL AND @FechaReserva IS NULL
         AND @FechaLlegada IS NULL AND @FechaSalida IS NULL
         AND @CheckIn IS NULL AND @CheckOut IS NULL
        THEN 1 ELSE 0 END;

    SELECT TOP (@MaxFilas)
        r.Id,
        r.AreaEmpresaContratistaId AS AreaId,
        r.PasajeroId,
        r.HabitacionId,
        r.TurnoId,
        RTRIM(ISNULL(e.Nombre, '')) + ' - ' + RTRIM(ISNULL(a.Nombre, '')) AS GrupoEmpresa,
        LTRIM(RTRIM(ISNULL(u.Nombre, '') + ' ' + ISNULL(u.Apellidos, ''))) AS Pasajero,
        RTRIM(ISNULL(h.Nombre, '')) AS Habitacion,
        RTRIM(ISNULL(le.Descripcion, r.Estado)) AS Estado,
        RTRIM(r.Estado) AS EstadoNumero,
        CONVERT(varchar(10), r.FechaReserva, 103) AS FechaReserva,
        CONVERT(varchar(10), r.FechaLlegada, 103) + ' ' + CONVERT(varchar(5), r.FechaLlegada, 108) AS Llegada,
        CASE
            WHEN r.FechaSalida IS NULL THEN '<Sin Asignar>'
            ELSE CONVERT(varchar(10), r.FechaSalida, 103) + ' ' + CONVERT(varchar(5), r.FechaSalida, 108)
        END AS Salida,
        CASE WHEN r.CheckIn IS NULL THEN NULL ELSE CONVERT(varchar(10), r.CheckIn, 103) + ' ' + CONVERT(varchar(5), r.CheckIn, 108) END AS CheckIn,
        CASE WHEN r.CheckOut IS NULL THEN NULL ELSE CONVERT(varchar(10), r.CheckOut, 103) + ' ' + CONVERT(varchar(5), r.CheckOut, 108) END AS CheckOut
    FROM dbo.Reservas AS r WITH (NOLOCK)
    LEFT JOIN dbo.AreasEmpresa AS a WITH (NOLOCK) ON a.Id = r.AreaEmpresaContratistaId
    LEFT JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = a.EmpresaId
    LEFT JOIN dbo.Usuarios AS u WITH (NOLOCK) ON u.Id = r.PasajeroId
    LEFT JOIN dbo.Habitaciones AS h WITH (NOLOCK) ON h.Id = r.HabitacionId
    LEFT JOIN dbo.Listas AS le WITH (NOLOCK) ON le.IdTabla = r.EstadoTabla AND le.Valor1 = r.Estado
    WHERE r.CampamentoId = @CampamentoId
      AND (@Id = 0 OR r.Id = @Id)
      AND (@AreaId = 0 OR r.AreaEmpresaContratistaId = @AreaId)
      AND (@Origen = '0' OR r.OrigenReserva = @Origen)
      AND (@SolicitudId = 0 OR r.SolicitudAlojamientoId = @SolicitudId)
      AND (
            @Estado = '0'
            OR (@Estado = 'I' AND r.Estado = 'A' AND r.CheckIn IS NOT NULL AND r.CheckOut IS NULL)
            OR (@Estado = 'O' AND r.Estado = 'A' AND r.CheckIn IS NOT NULL AND r.CheckOut IS NOT NULL)
            OR (@Estado = 'A' AND r.Estado = 'A' AND r.CheckIn IS NULL AND r.CheckOut IS NULL)
            OR (@Estado = 'N' AND r.Estado = 'N')
            OR (@Estado = 'F' AND r.Estado = 'F')
          )
      AND (
            @SinFiltroFecha = 1
            OR (@DesdeEfectivo IS NOT NULL AND r.FechaReserva >= @DesdeEfectivo
                AND (@HastaEfectivo IS NULL OR r.FechaReserva < DATEADD(day, 1, @HastaEfectivo)))
            OR (@DesdeEfectivo IS NULL AND @FechaReserva IS NOT NULL
                AND r.FechaReserva >= @FechaReserva
                AND r.FechaReserva < DATEADD(day, 1, @FechaReserva))
          )
      AND (@FechaLlegada IS NULL OR CONVERT(date, r.FechaLlegada) = @FechaLlegada)
      AND (@FechaSalida IS NULL OR CONVERT(date, r.FechaSalida) = @FechaSalida)
      AND (@CheckIn IS NULL OR CONVERT(date, r.CheckIn) = @CheckIn)
      AND (@CheckOut IS NULL OR CONVERT(date, r.CheckOut) = @CheckOut)
      AND (@PasajeroId = 0 OR r.PasajeroId = @PasajeroId)
      AND (@HabitacionId = 0 OR r.HabitacionId = @HabitacionId)
      AND (
            @TieneAgua = '0'
            OR (@TieneAgua = '1' AND r.TieneAgua = 1)
            OR (@TieneAgua <> '0' AND @TieneAgua <> '1' AND r.TieneAgua = 0)
          )
    ORDER BY r.Id DESC
    OPTION (RECOMPILE);
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_reserva_listar_catalogo
    @EmpresaMandanteId int,
    @CampamentoId int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT a.Id, e.Nombre + ' - ' + a.Nombre AS Etiqueta
    FROM dbo.EmpresasMandanteAreasEmpresaContratista AS rel WITH (NOLOCK)
    INNER JOIN dbo.AreasEmpresa AS a WITH (NOLOCK) ON a.Id = rel.AreaEmpresaContratistaId
    INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = a.EmpresaId
    WHERE rel.EmpresaMandanteId = @EmpresaMandanteId
      AND a.IsActive = 1
    ORDER BY Etiqueta;

    SELECT Valor1 AS Id, Descripcion AS Etiqueta
    FROM dbo.Listas WITH (NOLOCK)
    WHERE IdTabla = 5
    ORDER BY Orden, Descripcion;

    SELECT u.Id, LTRIM(RTRIM(ISNULL(u.Rut, '') + ' - ' + u.Nombre + ' ' + u.Apellidos)) AS Etiqueta
    FROM dbo.Usuarios AS u WITH (NOLOCK)
    WHERE u.EmpresaMandanteId = @EmpresaMandanteId
      AND u.IsActive = 1
    ORDER BY Etiqueta;

    SELECT h.Id,
        LTRIM(RTRIM(
            ISNULL(NULLIF(RTRIM(p.Nombre), N''), N'?')
            + N' / '
            + ISNULL(NULLIF(RTRIM(m.Nombre), N''), N'?')
            + N' / '
            + ISNULL(NULLIF(RTRIM(h.Nombre), N''), N'?')
            + CASE
                WHEN ti.Nombre IS NOT NULL AND LTRIM(RTRIM(ti.Nombre)) <> N''
                    THEN N' — ' + ti.Nombre
                ELSE N''
              END
            + N' #' + CAST(h.Id AS nvarchar(20))
        )) AS Etiqueta
    FROM dbo.Habitaciones AS h WITH (NOLOCK)
    INNER JOIN dbo.Modulos AS m WITH (NOLOCK) ON m.Id = h.ModuloId
    INNER JOIN dbo.Pabellones AS p WITH (NOLOCK) ON p.Id = m.PabellonId
    LEFT JOIN dbo.TiposInstalacion AS ti WITH (NOLOCK) ON ti.Id = h.TipoInstalacionId
    WHERE h.IsActive = 1
      AND (@CampamentoId = 0 OR p.CampamentoId = @CampamentoId)
      AND (ti.Id IS NULL OR UPPER(ti.Nombre) NOT LIKE N'%OFICINA%')
    ORDER BY p.Nombre, m.Nombre, h.Nombre, h.Id;

    SELECT Id, Nombre, TipoTurno
    FROM dbo.Turnos WITH (NOLOCK)
    WHERE EmpresaMandanteId = @EmpresaMandanteId
      AND IsActive = 1
    ORDER BY Nombre;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_reserva_crear
    @EmpresaMandanteId int,
    @CampamentoId int,
    @AreaId int,
    @FechaReserva datetime2,
    @FechaLlegada datetime2,
    @FechaSalida datetime2 = NULL,
    @Observacion nvarchar(200) = NULL,
    @TurnoId int,
    @UsuarioId int,
    @Id int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TipoTurno varchar(20);
    SELECT @TipoTurno = TipoTurno
    FROM dbo.Turnos WITH (NOLOCK)
    WHERE Id = @TurnoId
      AND EmpresaMandanteId = @EmpresaMandanteId
      AND IsActive = 1;

    IF @TipoTurno IS NULL
    BEGIN
        RAISERROR('El turno no corresponde a la empresa de la sesión.', 16, 1);
        RETURN;
    END

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.EmpresasMandanteAreasEmpresaContratista WITH (NOLOCK)
        WHERE EmpresaMandanteId = @EmpresaMandanteId
          AND AreaEmpresaContratistaId = @AreaId)
    BEGIN
        RAISERROR('El área no corresponde a la empresa de la sesión.', 16, 1);
        RETURN;
    END

    INSERT INTO dbo.Reservas (
        EmpresaMandanteId,
        CampamentoId,
        AreaEmpresaContratistaId,
        OrigenReservaTabla,
        OrigenReserva,
        SolicitudAlojamientoId,
        FechaReserva,
        FechaLlegada,
        FechaSalida,
        Observacion,
        EstadoTabla,
        Estado,
        PasajeroId,
        TurnoId,
        TipoTurnoTabla,
        TipoTurno,
        TieneAgua,
        FechaCreacion,
        UsuarioCreacionId,
        FechaActualizacion)
    VALUES (
        @EmpresaMandanteId,
        @CampamentoId,
        @AreaId,
        5,
        'R',
        NULL,
        @FechaReserva,
        @FechaLlegada,
        @FechaSalida,
        @Observacion,
        6,
        'P',
        @UsuarioId,
        @TurnoId,
        10,
        @TipoTurno,
        0,
        GETDATE(),
        @UsuarioId,
        GETDATE());

    SET @Id = CAST(SCOPE_IDENTITY() AS int);
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_reserva_esta_en_campamento
    @ReservaId int,
    @CampamentoId int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CAST(CASE WHEN EXISTS (
        SELECT 1
        FROM dbo.Reservas WITH (NOLOCK)
        WHERE Id = @ReservaId
          AND CampamentoId = @CampamentoId
    ) THEN 1 ELSE 0 END AS bit) AS Pertenece;
END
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

CREATE OR ALTER PROCEDURE dbo.he_sp_reserva_buscar_conflicto_pasajero
    @ReservaId int,
    @PasajeroId int,
    @HabitacionId int,
    @FechaLlegada datetime2,
    @FechaSalida datetime2 = NULL,
    @CampamentoId int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 1 r.Id AS ReservaConflicto
    FROM dbo.Reservas AS r WITH (NOLOCK)
    WHERE r.CampamentoId = @CampamentoId
      AND r.PasajeroId = @PasajeroId
      AND r.HabitacionId = @HabitacionId
      AND r.Id <> @ReservaId
      AND r.Estado NOT IN ('N', 'F')
      AND CAST(@FechaLlegada AS date) <= CAST(ISNULL(r.FechaSalida, r.FechaLlegada) AS date)
      AND CAST(ISNULL(@FechaSalida, @FechaLlegada) AS date) >= CAST(r.FechaLlegada AS date);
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

CREATE OR ALTER PROCEDURE dbo.he_sp_reserva_registrar_movimiento
    @ReservaId int,
    @Fecha datetime2,
    @UsuarioId int,
    @Operacion char(1),
    @CampamentoId int,
    @Ret int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Estado char(1);
    DECLARE @CheckIn datetime;
    DECLARE @CheckOut datetime;
    DECLARE @FechaSalida datetime2;
    DECLARE @HabitacionId int;
    DECLARE @PendientesCheckout int;

    SELECT @Estado = Estado,
           @CheckIn = CheckIn,
           @CheckOut = CheckOut,
           @FechaSalida = FechaSalida,
           @HabitacionId = HabitacionId
    FROM dbo.Reservas WITH (UPDLOCK, HOLDLOCK)
    WHERE Id = @ReservaId AND CampamentoId = @CampamentoId;

    IF @Estado IS NULL
    BEGIN
        RAISERROR('La reserva no corresponde al campamento de la sesión.', 16, 1);
        RETURN;
    END

    IF @Estado <> 'A'
    BEGIN
        RAISERROR('Solo se pueden registrar movimientos en reservas asignadas.', 16, 1);
        RETURN;
    END

    IF @Operacion = 'I'
    BEGIN
        IF @CheckIn IS NOT NULL
        BEGIN
            RAISERROR('La reserva ya tiene check-in registrado.', 16, 1);
            RETURN;
        END

        IF @FechaSalida IS NOT NULL AND CAST(@Fecha AS date) > CAST(@FechaSalida AS date)
        BEGIN
            RAISERROR('La fecha de check-in no puede ser posterior a la fecha de salida.', 16, 1);
            RETURN;
        END

        UPDATE dbo.Reservas
        SET CheckIn = @Fecha,
            UsuarioActualizacionId = @UsuarioId,
            FechaActualizacion = GETDATE()
        WHERE Id = @ReservaId AND CampamentoId = @CampamentoId;

        SET @Ret = @ReservaId;
        RETURN;
    END

    IF @Operacion = 'O'
    BEGIN
        IF @CheckIn IS NULL
        BEGIN
            RAISERROR('Registre el check-in antes del check-out.', 16, 1);
            RETURN;
        END

        IF @CheckOut IS NOT NULL
        BEGIN
            RAISERROR('La reserva ya tiene check-out registrado.', 16, 1);
            RETURN;
        END

        IF CAST(@Fecha AS date) < CAST(@CheckIn AS date)
        BEGIN
            RAISERROR('La fecha de check-out no puede ser anterior al check-in.', 16, 1);
            RETURN;
        END

        SELECT @PendientesCheckout = COUNT(*)
        FROM dbo.Reservas WITH (NOLOCK)
        WHERE Estado = 'A'
          AND HabitacionId = @HabitacionId
          AND CheckIn IS NOT NULL
          AND CheckOut IS NULL;

        UPDATE dbo.Reservas
        SET CheckOut = @Fecha,
            UsuarioActualizacionId = @UsuarioId,
            FechaActualizacion = GETDATE()
        WHERE Id = @ReservaId AND CampamentoId = @CampamentoId;

        IF @HabitacionId IS NOT NULL AND @PendientesCheckout = 1
        BEGIN
            UPDATE dbo.Habitaciones
            SET Estado = 'C'
            WHERE Id = @HabitacionId;
        END

        SET @Ret = @ReservaId;

        EXEC dbo.he_sp_reserva_finalizar_checkout @ReservaId = @ReservaId, @UsuarioId = @UsuarioId;
        RETURN;
    END

    RAISERROR('La operación no corresponde a un check-in ni a un check-out.', 16, 1);
END
GO
GO
/* ----- 001_sp_habitacion.sql ----- */ GO
/* Habitaciones — CRUD CU-HAB: legado HAB_* si está sano; si no (p. ej. files.HabitacionFiles), guardado nativo. */

CREATE OR ALTER PROCEDURE dbo.he_sp_habitacion_listar
    @EmpresaMandanteId int,
    @CampamentoId int,
    @PabellonId int = 0,
    @ModuloId int = 0,
    @TipoInstalacionId int = 0,
    @Estado varchar(10) = NULL,
    @SoloActivas int = 1,
    @SoloReservables bit = NULL,
    @HabitacionId int = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        h.Id,
        h.Nombre,
        h.Sexo,
        ls.Descripcion AS SexoEtiqueta,
        h.Estado,
        le.Descripcion AS EstadoEtiqueta,
        ISNULL((SELECT COUNT(*) FROM dbo.Camas AS c WITH (NOLOCK) WHERE c.HabitacionId = h.Id AND c.IsActive = 1), h.CantidadCamas) AS CantidadCamas,
        ISNULL((SELECT COUNT(*) FROM dbo.Camas AS c WITH (NOLOCK) WHERE c.HabitacionId = h.Id AND c.IsActive = 1 AND c.Habilitada = 1),
               CASE WHEN h.IsActive = 1 THEN h.CantidadCamas ELSE 0 END) AS CamasHabilitadas,
        CAST(ISNULL(h.IsActive, 0) AS bit) AS IsActive,
        CAST(ISNULL(h.IsReservable, 0) AS bit) AS IsReservable,
        m.Id AS ModuloId,
        m.Nombre AS ModuloNombre,
        p.Id AS PabellonId,
        p.Nombre AS PabellonNombre,
        h.BanoId,
        b.CodigoNombre AS BanoNombre,
        CAST(ISNULL(h.PermiteUsoPorTurnos, CASE WHEN h.MinutosMin > 0 OR h.MinutosMax > 0 THEN 1 ELSE 0 END) AS bit) AS PermiteUsoPorTurnos,
        CAST(ISNULL(h.PermiteUsoExclusivo, CASE WHEN h.PersonasCantidadMax >= h.CantidadCamas AND h.CantidadCamas > 0 THEN 1 ELSE 0 END) AS bit) AS PermiteUsoExclusivo,
        (
            SELECT TOP 1 RTRIM(ISNULL(e.Nombre, N'')) + N' - ' + RTRIM(ISNULL(a.Nombre, N''))
            FROM dbo.Reservas AS r WITH (NOLOCK)
            INNER JOIN dbo.AreasEmpresa AS a WITH (NOLOCK) ON a.Id = r.AreaEmpresaContratistaId
            INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = a.EmpresaId
            WHERE r.HabitacionId = h.Id
              AND r.CampamentoId = @CampamentoId
              AND r.Estado IN (N'A', N'P')
            ORDER BY r.FechaLlegada DESC, r.Id DESC
        ) AS GrupoEmpresa
    FROM dbo.Habitaciones AS h WITH (NOLOCK)
    INNER JOIN dbo.Modulos AS m WITH (NOLOCK) ON m.Id = h.ModuloId
    INNER JOIN dbo.Pabellones AS p WITH (NOLOCK) ON p.Id = m.PabellonId
    LEFT JOIN dbo.Banos AS b WITH (NOLOCK) ON b.Id = h.BanoId
    LEFT JOIN dbo.Listas AS ls WITH (NOLOCK)
        ON ls.IdTabla = 11 AND ls.Tipo = N'Detalle' AND ls.Valor1 = h.Sexo
    LEFT JOIN dbo.Listas AS le WITH (NOLOCK)
        ON le.IdTabla = 8 AND le.Tipo = N'Detalle' AND le.Valor1 = h.Estado
    WHERE p.CampamentoId = @CampamentoId
      AND (@PabellonId = 0 OR p.Id = @PabellonId)
      AND (@ModuloId = 0 OR m.Id = @ModuloId)
      AND (@TipoInstalacionId = 0 OR h.TipoInstalacionId = @TipoInstalacionId)
      AND (@Estado IS NULL OR @Estado = '' OR h.Estado = @Estado)
      AND (@SoloActivas = 0 OR h.IsActive = 1)
      AND (@SoloReservables IS NULL OR h.IsReservable = @SoloReservables)
      AND (@HabitacionId = 0 OR h.Id = @HabitacionId)
    ORDER BY p.Nombre, m.Nombre, h.Nombre;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_habitacion_obtener
    @Id int,
    @CampamentoId int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        h.Id,
        h.Nombre,
        h.ModuloId,
        h.Sexo,
        h.Estado,
        ISNULL((SELECT COUNT(*) FROM dbo.Camas AS c WHERE c.HabitacionId = h.Id AND c.IsActive = 1), h.CantidadCamas) AS CantidadCamas,
        CAST(ISNULL(h.IsActive, 0) AS bit) AS IsActive,
        CAST(ISNULL(h.IsReservable, 0) AS bit) AS IsReservable,
        h.TipoInstalacionId,
        h.StandardHabitacionId,
        h.ObservacionBloqueo,
        h.M2,
        h.BanoId,
        ISNULL(h.PersonasCantidadMin, 0) AS PersonasCantidadMin,
        ISNULL(h.PersonasCantidadMax, 0) AS PersonasCantidadMax,
        ISNULL(h.MinutosMin, 0) AS MinutosMin,
        ISNULL(h.MinutosMax, 0) AS MinutosMax,
        ISNULL(h.TiempoHigienizacionMin, h.MinutosMin) AS TiempoHigienizacionMin,
        CAST(ISNULL(h.TieneServiciosAlimentacion, 0) AS bit) AS TieneServiciosAlimentacion,
        CAST(ISNULL(h.PermiteUsoPorTurnos, CASE WHEN h.MinutosMin > 0 OR h.MinutosMax > 0 THEN 1 ELSE 0 END) AS bit) AS PermiteUsoPorTurnos,
        CAST(ISNULL(h.PermiteUsoExclusivo, CASE WHEN h.PersonasCantidadMax >= h.CantidadCamas AND h.CantidadCamas > 0 THEN 1 ELSE 0 END) AS bit) AS PermiteUsoExclusivo
    FROM dbo.Habitaciones AS h WITH (NOLOCK)
    INNER JOIN dbo.Modulos AS m WITH (NOLOCK) ON m.Id = h.ModuloId
    INNER JOIN dbo.Pabellones AS p WITH (NOLOCK) ON p.Id = m.PabellonId
    WHERE h.Id = @Id
      AND p.CampamentoId = @CampamentoId;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_habitacion_catalogo
    @CampamentoId int,
    @MineraId int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.Id, p.Nombre AS Etiqueta, 0 AS PadreId
    FROM dbo.Pabellones AS p
    WHERE p.IsActive = 1 AND p.CampamentoId = @CampamentoId
    ORDER BY p.Nombre;

    SELECT m.Id, m.Nombre AS Etiqueta, m.PabellonId AS PadreId
    FROM dbo.Modulos AS m
    INNER JOIN dbo.Pabellones AS p ON p.Id = m.PabellonId
    WHERE m.IsActive = 1 AND p.CampamentoId = @CampamentoId
    ORDER BY m.Nombre;

    SELECT l.Valor1 AS Id, l.Descripcion AS Etiqueta, 0 AS PadreId
    FROM dbo.Listas AS l WITH (NOLOCK)
    WHERE l.IdTabla = 11 AND l.Tipo = 'Detalle' AND l.Valor1 <> '0'
    ORDER BY l.Descripcion;

    SELECT l.Valor1 AS Id, l.Descripcion AS Etiqueta, 0 AS PadreId
    FROM dbo.Listas AS l WITH (NOLOCK)
    WHERE l.IdTabla = 8 AND l.Tipo = 'Detalle' AND l.Valor1 <> '0'
    ORDER BY l.Descripcion;

    SELECT t.Id, t.Nombre AS Etiqueta, 0 AS PadreId
    FROM dbo.TiposInstalacion AS t WITH (NOLOCK)
    WHERE t.IsActive = 1 AND (@MineraId = 0 OR t.EmpresaMandanteId = @MineraId)
    ORDER BY t.Nombre;

    SELECT s.Id, s.Nombre AS Etiqueta, 0 AS PadreId
    FROM dbo.StandardsHabitacion AS s WITH (NOLOCK)
    WHERE s.IsActive = 1
    ORDER BY s.Nombre;

    SELECT b.Id, b.CodigoNombre + N' (' + b.Ubicacion + N')' AS Etiqueta, 0 AS PadreId
    FROM dbo.Banos AS b WITH (NOLOCK)
    WHERE b.CampamentoId = @CampamentoId
      AND (b.IsActive = 1 OR b.Estado = N'ACTIVO')
      AND b.Estado <> N'INACTIVO'
    ORDER BY b.Ubicacion, b.CodigoNombre;

    IF OBJECT_ID(N'dbo.TipoCama', N'U') IS NOT NULL
        SELECT tc.Id,
               tc.Nombre + N' (' + CAST(tc.AnchoCm AS nvarchar(10)) + N'×' + CAST(tc.LargoCm AS nvarchar(10)) + N' cm)' AS Etiqueta,
               0 AS PadreId
        FROM dbo.TipoCama AS tc WITH (NOLOCK)
        WHERE tc.CampamentoId = @CampamentoId AND tc.IsActive = 1
        ORDER BY tc.Nombre;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_habitacion_guardar
    @Id int,
    @ModuloId int,
    @Nombre varchar(100),
    @IsActive int,
    @CantidadCamas int,
    @Sexo varchar(20),
    @UsuarioId int,
    @TipoInstalacionId int,
    @StandardHabitacionId int,
    @Estado varchar(10),
    @ObservacionBloqueo varchar(500) = NULL,
    @M2 decimal(10, 2) = NULL,
    @IsReservable bit = 1,
    @PersonasCantidadMin int = 0,
    @PersonasCantidadMax int = 0,
    @MinutosMin int = 0,
    @MinutosMax int = 0,
    @TieneServiciosAlimentacion int = 0,
    @BanoId int = NULL,
    @PermiteUsoExclusivo bit = 0,
    @PermiteUsoPorTurnos bit = 0,
    @TiempoHigienizacionMin int = 0,
    @CampamentoId int,
    @IdResultado int OUTPUT,
    @Mensaje nvarchar(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Mensaje = NULL;
    SET @IdResultado = 0;

    IF @ModuloId > 0 AND NOT EXISTS (
        SELECT 1
        FROM dbo.Modulos AS m
        INNER JOIN dbo.Pabellones AS p ON p.Id = m.PabellonId
        WHERE m.Id = @ModuloId AND p.CampamentoId = @CampamentoId)
    BEGIN
        SET @Mensaje = N'El módulo no pertenece al campamento de la sesión.';
        RETURN;
    END

    IF @BanoId IS NOT NULL AND @BanoId > 0
    BEGIN
        IF NOT EXISTS (
            SELECT 1 FROM dbo.Banos
            WHERE Id = @BanoId AND CampamentoId = @CampamentoId
              AND (IsActive = 1 OR Estado = N'ACTIVO'))
        BEGIN
            SET @Mensaje = N'El baño seleccionado no es válido para el campamento.';
            RETURN;
        END
        IF EXISTS (
            SELECT 1 FROM dbo.Banos AS b
            WHERE b.Id = @BanoId
              AND NOT (
                    (UPPER(b.TipoSexo) = N'MIXTO' AND UPPER(@Sexo) IN (N'M', N'F', N'MIXTO', N'O', N'HOMBRE', N'MUJER', N'OTROS'))
                    OR (UPPER(@Sexo) IN (N'O', N'MIXTO', N'OTROS') AND UPPER(b.TipoSexo) = N'MIXTO')
                    OR (UPPER(b.TipoSexo) IN (N'HOMBRE', N'M') AND UPPER(@Sexo) IN (N'M', N'MIXTO', N'HOMBRE'))
                    OR (UPPER(b.TipoSexo) IN (N'MUJER', N'F') AND UPPER(@Sexo) IN (N'F', N'MIXTO', N'MUJER'))
                  ))
        BEGIN
            SET @Mensaje = N'RN-02: El sexo de la habitación no es compatible con el baño.';
            RETURN;
        END
    END

    IF @ModuloId > 0 AND @Id > 0 AND EXISTS (
        SELECT 1 FROM dbo.Habitaciones AS h
        INNER JOIN dbo.Modulos AS m ON m.Id = h.ModuloId
        INNER JOIN dbo.Pabellones AS p ON p.Id = m.PabellonId
        WHERE h.Id = @Id AND p.CampamentoId <> @CampamentoId)
    BEGIN
        SET @Mensaje = N'La habitación no pertenece al campamento de la sesión.';
        RETURN;
    END

    IF @Id > 0 AND (@PersonasCantidadMax <= 0 OR @PersonasCantidadMin <= 0)
    BEGIN
        SELECT
            @PersonasCantidadMin = CASE
                WHEN @PersonasCantidadMin > 0 THEN @PersonasCantidadMin
                ELSE ISNULL(NULLIF(h.PersonasCantidadMin, 0), 1) END,
            @PersonasCantidadMax = CASE
                WHEN @PersonasCantidadMax > 0 THEN @PersonasCantidadMax
                ELSE ISNULL(NULLIF(h.PersonasCantidadMax, 0), @CantidadCamas) END
        FROM dbo.Habitaciones AS h WITH (NOLOCK)
        WHERE h.Id = @Id;
    END

    IF @PersonasCantidadMin <= 0 SET @PersonasCantidadMin = 1;
    IF @PersonasCantidadMax <= 0 SET @PersonasCantidadMax = @CantidadCamas;

    IF @CantidadCamas < 1
    BEGIN
        SET @Mensaje = N'La habitación debe tener al menos 1 cama.';
        RETURN;
    END

    /* HAB_ValidaHabitacion (as-is HOTELDB): no permite quitar reservable con reservas activas. */
    IF @Id > 0
       AND @IsReservable = 0
       AND EXISTS (
           SELECT 1 FROM dbo.Habitaciones WITH (NOLOCK)
           WHERE Id = @Id AND IsActive = 1 AND IsReservable = 1)
       AND EXISTS (
           SELECT 1 FROM dbo.ReservasInstalacion WITH (NOLOCK)
           WHERE ubicacionId = @Id
             AND fecHorInicio >= DATEADD(hour, DATEDIFF(hour, 0, SYSDATETIME()), 0))
    BEGIN
        SET @Mensaje = N'Ubicacion se encuentra con reservas activas';
        RETURN;
    END

    /* HAB_GuardaHabitacion legado solo hace UPDATE (Id > 0); el alta va por INSERT nativo CU-HAB. */
    DECLARE @UsarNativo bit = 1;
    DECLARE @GuardadoLegado bit = 0;
    DECLARE @ret int;
    DECLARE @ErrLegado nvarchar(500);

    IF OBJECT_ID(N'dbo.HAB_GuardaHabitacion', N'P') IS NULL
        SET @UsarNativo = 1;
    ELSE IF @Id > 0
        SET @UsarNativo = 0;

    /* Alta: solo INSERT nativo; el legado no debe ejecutarse con @Id = 0 (evita doble insert). */
    IF @Id = 0
        SET @UsarNativo = 1;

    IF @UsarNativo = 0 AND EXISTS (
        SELECT 1
        FROM sys.synonyms AS s
        WHERE s.name = N'HabitacionFiles'
          AND SCHEMA_NAME(s.schema_id) = N'files'
          AND OBJECT_ID(s.base_object_name) IS NULL)
        SET @UsarNativo = 1;

    /* QA / entornos sin permiso en HOTELDB_FILES: no llamar al legado (evita error 916). */
    IF @UsarNativo = 0
    BEGIN
        DECLARE @FilesDb sysname = N'HOTELDB_FILES';
        SELECT TOP 1 @FilesDb = NULLIF(PARSENAME(s.base_object_name, 3), N'')
        FROM sys.synonyms AS s
        WHERE s.name = N'HabitacionFiles'
          AND SCHEMA_NAME(s.schema_id) = N'files';

        IF @FilesDb IS NOT NULL AND HAS_DBACCESS(@FilesDb) = 0
            SET @UsarNativo = 1;
    END

    IF @UsarNativo = 0
    BEGIN
        BEGIN TRY
            EXEC dbo.HAB_ValidaHabitacion
                @id = @Id,
                @nombre = @Nombre,
                @isActive = @IsActive,
                @cantidadCamas = @CantidadCamas,
                @sexo = @Sexo,
                @usuario = @UsuarioId,
                @tipoInstalacion = @TipoInstalacionId,
                @standarHabitacion = @StandardHabitacionId,
                @estado = @Estado,
                @observacionBloqueo = @ObservacionBloqueo,
                @m2 = @M2,
                @isReservable = @IsReservable,
                @PersonasCantidadMin = @PersonasCantidadMin,
                @PersonasCantidadMax = @PersonasCantidadMax,
                @MinutosMin = @MinutosMin,
                @MinutosMax = @MinutosMax,
                @TieneServiciosAlimentacion = @TieneServiciosAlimentacion,
                @FechaReservaDesde = NULL,
                @FechaReservaHasta = NULL,
                @ReservaDiasAnticipacion = 0,
                @ReservaDiasCancelacion = 0,
                @ReservaTotalEnMes = 0,
                @FileId = 0,
                @FileName = NULL,
                @ContentType = NULL,
                @XMLSemana = NULL,
                @PlantillaUbicacionId = @ModuloId,
                @IsExistReservaConfirm = 0,
                @ImageId = 0,
                @ImageName = NULL,
                @ImageContentType = NULL;

            EXEC dbo.HAB_GuardaHabitacion
                @id = @Id,
                @nombre = @Nombre,
                @isActive = @IsActive,
                @cantidadCamas = @CantidadCamas,
                @sexo = @Sexo,
                @usuario = @UsuarioId,
                @tipoInstalacion = @TipoInstalacionId,
                @standarHabitacion = @StandardHabitacionId,
                @estado = @Estado,
                @observacionBloqueo = @ObservacionBloqueo,
                @m2 = @M2,
                @isReservable = @IsReservable,
                @PersonasCantidadMin = @PersonasCantidadMin,
                @PersonasCantidadMax = @PersonasCantidadMax,
                @MinutosMin = @MinutosMin,
                @MinutosMax = @MinutosMax,
                @TieneServiciosAlimentacion = @TieneServiciosAlimentacion,
                @FechaReservaDesde = NULL,
                @FechaReservaHasta = NULL,
                @ReservaDiasAnticipacion = 0,
                @ReservaDiasCancelacion = 0,
                @ReservaTotalEnMes = 0,
                @FileId = 0,
                @FileName = NULL,
                @ContentType = NULL,
                @Archivo = NULL,
                @ImageId = 0,
                @ImageName = NULL,
                @ImageContentType = NULL,
                @Image = NULL,
                @XMLSemana = NULL,
                @PlantillaUbicacionId = @ModuloId,
                @IsExistReservaConfirm = 0,
                @ret = @ret OUTPUT;

            IF ISNULL(@ret, 0) > 0
            BEGIN
                SET @IdResultado = @ret;
                SET @GuardadoLegado = 1;
            END
        END TRY
        BEGIN CATCH
            SET @ErrLegado = LEFT(ERROR_MESSAGE(), 500);
        END CATCH

        WHILE @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
    END

    IF @GuardadoLegado = 0
    BEGIN
        SET @UsarNativo = 1;

        /* HOTELDB (HAB_GuardaHabitacion + muestra): SexoTabla=11, Sexo varchar(1); EstadoTabla=8, Estado varchar(2). */
        DECLARE @EstadoTabla int = 8;
        DECLARE @SexoTabla int = 11;
        DECLARE @SexoLista varchar(1);

        IF NOT EXISTS (
            SELECT 1 FROM dbo.Listas WITH (NOLOCK)
            WHERE IdTabla = @EstadoTabla AND Tipo = N'Detalle' AND Valor1 = @Estado)
        BEGIN
            SET @Mensaje = N'El estado no existe en dbo.Listas (IdTabla 8).';
            RETURN;
        END

        DECLARE @SexoNorm varchar(10) = UPPER(LTRIM(RTRIM(ISNULL(@Sexo, N''))));
        IF @SexoNorm IN (N'HOMBRE', N'MASCULINO')
            SET @SexoNorm = N'M';
        IF @SexoNorm IN (N'MUJER', N'FEMENINO')
            SET @SexoNorm = N'F';

        IF LEN(@SexoNorm) = 1 AND @SexoNorm IN (N'M', N'F', N'O')
            SET @SexoLista = @SexoNorm;
        ELSE IF @SexoNorm = N'MIXTO'
        BEGIN
            SELECT TOP 1 @SexoLista = CAST(l.Valor1 AS varchar(1))
            FROM dbo.Listas AS l WITH (NOLOCK)
            WHERE l.IdTabla = @SexoTabla AND l.Tipo = N'Detalle' AND l.Valor1 IN (N'O', N'M', N'F', N'MIXTO')
            ORDER BY CASE l.Valor1 WHEN N'O' THEN 0 WHEN N'MIXTO' THEN 1 ELSE 2 END;
        END
        ELSE
            SET @SexoLista = LEFT(@SexoNorm, 1);

        IF @SexoLista IS NULL OR NOT EXISTS (
            SELECT 1 FROM dbo.Listas WITH (NOLOCK)
            WHERE IdTabla = @SexoTabla AND Tipo = N'Detalle' AND Valor1 = @SexoLista)
        BEGIN
            SET @Mensaje = N'El sexo no existe en dbo.Listas (IdTabla 11).';
            RETURN;
        END

        SET @MinutosMin = CASE
            WHEN @PermiteUsoPorTurnos = 1 AND @TiempoHigienizacionMin > 0 THEN @TiempoHigienizacionMin
            ELSE @MinutosMin END;
        SET @PersonasCantidadMax = CASE
            WHEN @PermiteUsoExclusivo = 1 THEN @CantidadCamas
            ELSE @PersonasCantidadMax END;

        BEGIN TRY
            BEGIN TRANSACTION;

            IF @Id > 0
            BEGIN
                UPDATE dbo.Habitaciones
                SET ModuloId = CASE WHEN @ModuloId > 0 THEN @ModuloId ELSE ModuloId END,
                    Nombre = @Nombre,
                    IsActive = @IsActive,
                    CantidadCamas = @CantidadCamas,
                    SexoTabla = @SexoTabla,
                    Sexo = @SexoLista,
                    TipoInstalacionId = @TipoInstalacionId,
                    StandardHabitacionId = NULLIF(@StandardHabitacionId, 0),
                    Estado = @Estado,
                    ObservacionBloqueo = @ObservacionBloqueo,
                    M2 = @M2,
                    IsReservable = @IsReservable,
                    PersonasCantidadMin = @PersonasCantidadMin,
                    PersonasCantidadMax = @PersonasCantidadMax,
                    MinutosMin = @MinutosMin,
                    MinutosMax = @MinutosMax,
                    TieneServiciosAlimentacion = @TieneServiciosAlimentacion,
                    BanoId = @BanoId,
                    PermiteUsoExclusivo = @PermiteUsoExclusivo,
                    PermiteUsoPorTurnos = @PermiteUsoPorTurnos,
                    TiempoHigienizacionMin = NULLIF(@TiempoHigienizacionMin, 0),
                    FechaActualizacion = SYSUTCDATETIME(),
                    UsuarioActualizacionId = @UsuarioId
                WHERE Id = @Id;

                IF @@ROWCOUNT = 0
                BEGIN
                    ROLLBACK TRANSACTION;
                    SET @Mensaje = N'La habitación no existe.';
                    RETURN;
                END

                SET @IdResultado = @Id;
            END
            ELSE
            BEGIN
                IF @ModuloId <= 0
                BEGIN
                    ROLLBACK TRANSACTION;
                    SET @Mensaje = N'Seleccione un módulo.';
                    RETURN;
                END

                INSERT INTO dbo.Habitaciones (
                    ModuloId, Nombre, IsActive, CantidadCamas, SexoTabla, Sexo,
                    TipoInstalacionId, StandardHabitacionId, EstadoTabla, Estado,
                    ObservacionBloqueo, M2, IsReservable,
                    PersonasCantidadMin, PersonasCantidadMax,
                    MinutosMin, MinutosMax, TieneServiciosAlimentacion,
                    BanoId, PermiteUsoExclusivo, PermiteUsoPorTurnos, TiempoHigienizacionMin,
                    FechaCreacion, UsuarioCreacionId)
                VALUES (
                    @ModuloId, @Nombre, @IsActive, @CantidadCamas, @SexoTabla, @SexoLista,
                    @TipoInstalacionId, NULLIF(@StandardHabitacionId, 0), @EstadoTabla, @Estado,
                    @ObservacionBloqueo, @M2, @IsReservable,
                    @PersonasCantidadMin, @PersonasCantidadMax,
                    @MinutosMin, @MinutosMax, @TieneServiciosAlimentacion,
                    @BanoId, @PermiteUsoExclusivo, @PermiteUsoPorTurnos, NULLIF(@TiempoHigienizacionMin, 0),
                    SYSUTCDATETIME(), @UsuarioId);

                SET @IdResultado = SCOPE_IDENTITY();
            END

            COMMIT TRANSACTION;
        END TRY
        BEGIN CATCH
            WHILE @@TRANCOUNT > 0
                ROLLBACK TRANSACTION;

            SET @Mensaje = LEFT(
                COALESCE(@ErrLegado + N' ', N'') + ERROR_MESSAGE(),
                500);
            RETURN;
        END CATCH
    END
    ELSE
    BEGIN
        UPDATE dbo.Habitaciones
        SET ModuloId = CASE WHEN @ModuloId > 0 THEN @ModuloId ELSE ModuloId END,
            CantidadCamas = @CantidadCamas,
            BanoId = @BanoId,
            PermiteUsoExclusivo = @PermiteUsoExclusivo,
            PermiteUsoPorTurnos = @PermiteUsoPorTurnos,
            TiempoHigienizacionMin = NULLIF(@TiempoHigienizacionMin, 0),
            MinutosMin = CASE WHEN @PermiteUsoPorTurnos = 1 AND @TiempoHigienizacionMin > 0 THEN @TiempoHigienizacionMin ELSE MinutosMin END,
            PersonasCantidadMax = CASE WHEN @PermiteUsoExclusivo = 1 THEN @CantidadCamas ELSE PersonasCantidadMax END
        WHERE Id = @IdResultado;
    END

    IF @IdResultado <= 0
    BEGIN
        SET @Mensaje = COALESCE(@ErrLegado, N'No se pudo guardar la habitación.');
        RETURN;
    END

    BEGIN TRY
        EXEC dbo.he_sp_habitacion_sincronizar_camas
            @HabitacionId = @IdResultado,
            @CantidadObjetivo = @CantidadCamas,
            @CampamentoId = @CampamentoId,
            @UsuarioId = @UsuarioId;
    END TRY
    BEGIN CATCH
        SET @Mensaje = LEFT(ERROR_MESSAGE(), 500);
        RETURN;
    END CATCH
END
GOGO
/* ----- 003_sp_bano_cama.sql ----- */ GO
/* Baños y camas — CRUD CU-HAB-01 */

CREATE OR ALTER PROCEDURE dbo.he_sp_bano_listar
    @CampamentoId int,
    @SoloActivos int = 1,
    @BanoId int = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        b.Id,
        b.CodigoNombre,
        b.Ubicacion,
        b.TipoSexo,
        b.Estado,
        CAST(ISNULL(b.IsActive, 0) AS bit) AS IsActive,
        (SELECT COUNT(*) FROM dbo.Habitaciones AS h WITH (NOLOCK)
         WHERE h.BanoId = b.Id AND h.IsActive = 1) AS HabitacionesVinculadas
    FROM dbo.Banos AS b WITH (NOLOCK)
    WHERE b.CampamentoId = @CampamentoId
      AND (@SoloActivos = 0 OR b.IsActive = 1)
      AND (@BanoId = 0 OR b.Id = @BanoId)
    ORDER BY b.Ubicacion, b.CodigoNombre;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_bano_habitaciones_activas_por_bano
    @BanoId int,
    @CampamentoId int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        h.Id,
        h.Nombre
    FROM dbo.Habitaciones AS h WITH (NOLOCK)
    INNER JOIN dbo.Modulos AS m WITH (NOLOCK) ON m.Id = h.ModuloId
    INNER JOIN dbo.Pabellones AS p WITH (NOLOCK) ON p.Id = m.PabellonId
    WHERE h.BanoId = @BanoId
      AND h.IsActive = 1
      AND p.CampamentoId = @CampamentoId
    ORDER BY h.Nombre, h.Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_bano_guardar
    @Id int,
    @CampamentoId int,
    @CodigoNombre nvarchar(100),
    @Ubicacion nvarchar(200),
    @TipoSexo varchar(10),
    @Estado varchar(20),
    @IsActive bit,
    @UsuarioId int,
    @IdResultado int OUTPUT,
    @Mensaje nvarchar(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Mensaje = NULL;
    SET @IdResultado = 0;

    IF @CampamentoId <= 0
    BEGIN
        SET @Mensaje = N'Campamento inválido.';
        RETURN;
    END

    IF EXISTS (
        SELECT 1 FROM dbo.Banos WITH (NOLOCK)
        WHERE CampamentoId = @CampamentoId
          AND CodigoNombre = @CodigoNombre
          AND Ubicacion = @Ubicacion
          AND IsActive = 1
          AND Id <> @Id)
    BEGIN
        SET @Mensaje = N'Ya existe un baño activo con el mismo código en esa ubicación.';
        RETURN;
    END

    IF @Id > 0 AND @IsActive = 0
    BEGIN
        IF EXISTS (SELECT 1 FROM dbo.Habitaciones WITH (NOLOCK) WHERE BanoId = @Id AND IsActive = 1)
        BEGIN
            SET @Mensaje = N'RN-01: No puede inactivar el baño mientras tenga habitaciones activas vinculadas.';
            RETURN;
        END
    END

    IF @Id = 0
    BEGIN
        INSERT INTO dbo.Banos (CampamentoId, CodigoNombre, Ubicacion, TipoSexo, Estado, IsActive, UsuarioCreacionId)
        VALUES (@CampamentoId, @CodigoNombre, @Ubicacion, @TipoSexo, @Estado, @IsActive, @UsuarioId);
        SET @IdResultado = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.Banos WHERE Id = @Id AND CampamentoId = @CampamentoId)
        BEGIN
            SET @Mensaje = N'El baño no pertenece al campamento.';
            RETURN;
        END

        /* RN-02 al cambiar sexo: habitaciones vinculadas deben ser compatibles */
        IF EXISTS (
            SELECT 1
            FROM dbo.Habitaciones AS h WITH (NOLOCK)
            WHERE h.BanoId = @Id AND h.IsActive = 1
              AND NOT (
                    @TipoSexo IN ('MIXTO', 'M', 'F')
                    OR (@TipoSexo = 'M' AND h.Sexo IN ('M', 'MIXTO', 'HOMBRE'))
                    OR (@TipoSexo = 'F' AND h.Sexo IN ('F', 'MIXTO', 'MUJER'))
                    OR (@TipoSexo = 'MUJER' AND h.Sexo IN ('F', 'MIXTO', 'MUJER'))
                    OR (@TipoSexo = 'HOMBRE' AND h.Sexo IN ('M', 'MIXTO', 'HOMBRE'))
                  ))
        BEGIN
            SET @Mensaje = N'RN-02: Hay habitaciones vinculadas con sexo incompatible con el baño.';
            RETURN;
        END

        UPDATE dbo.Banos
        SET CodigoNombre = @CodigoNombre,
            Ubicacion = @Ubicacion,
            TipoSexo = @TipoSexo,
            Estado = @Estado,
            IsActive = @IsActive,
            FechaActualizacion = SYSUTCDATETIME(),
            UsuarioActualizacionId = @UsuarioId
        WHERE Id = @Id;
        SET @IdResultado = @Id;
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_cama_listar_por_habitacion
    @HabitacionId int,
    @CampamentoId int,
    @SoloActivas int = 1
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        c.Id,
        c.HabitacionId,
        c.CodigoCama,
        c.Habilitada,
        c.Orden,
        c.IsActive
    FROM dbo.Camas AS c WITH (NOLOCK)
    INNER JOIN dbo.Habitaciones AS h WITH (NOLOCK) ON h.Id = c.HabitacionId
    INNER JOIN dbo.Modulos AS m WITH (NOLOCK) ON m.Id = h.ModuloId
    INNER JOIN dbo.Pabellones AS p WITH (NOLOCK) ON p.Id = m.PabellonId
    WHERE c.HabitacionId = @HabitacionId
      AND p.CampamentoId = @CampamentoId
      AND (@SoloActivas = 0 OR c.IsActive = 1)
    ORDER BY c.Orden, c.CodigoCama;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_cama_guardar
    @Id int,
    @HabitacionId int,
    @CodigoCama nvarchar(50),
    @Habilitada bit,
    @Orden int,
    @IsActive bit,
    @CampamentoId int,
    @UsuarioId int,
    @IdResultado int OUTPUT,
    @Mensaje nvarchar(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Mensaje = NULL;
    SET @IdResultado = 0;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.Habitaciones AS h
        INNER JOIN dbo.Modulos AS m ON m.Id = h.ModuloId
        INNER JOIN dbo.Pabellones AS p ON p.Id = m.PabellonId
        WHERE h.Id = @HabitacionId AND p.CampamentoId = @CampamentoId)
    BEGIN
        SET @Mensaje = N'La habitación no pertenece al campamento.';
        RETURN;
    END

    IF @Id > 0
    BEGIN
        DECLARE @HabitacionRegistrada int;
        SELECT @HabitacionRegistrada = c.HabitacionId
        FROM dbo.Camas AS c
        WHERE c.Id = @Id;

        IF @HabitacionRegistrada IS NULL
        BEGIN
            SET @Mensaje = N'La cama no existe.';
            RETURN;
        END

        IF @HabitacionRegistrada <> @HabitacionId
        BEGIN
            SET @Mensaje = N'Una cama no puede asignarse a otra habitación.';
            RETURN;
        END
    END

    IF @Id = 0
    BEGIN
        INSERT INTO dbo.Camas (HabitacionId, CodigoCama, Habilitada, Orden, IsActive, UsuarioCreacionId)
        VALUES (@HabitacionId, @CodigoCama, @Habilitada, @Orden, @IsActive, @UsuarioId);
        SET @IdResultado = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        UPDATE c
        SET CodigoCama = @CodigoCama,
            Habilitada = @Habilitada,
            Orden = @Orden,
            IsActive = @IsActive,
            FechaActualizacion = SYSUTCDATETIME(),
            UsuarioActualizacionId = @UsuarioId
        FROM dbo.Camas AS c
        WHERE c.Id = @Id AND c.HabitacionId = @HabitacionId;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @Mensaje = N'No se pudo actualizar la cama.';
            RETURN;
        END

        SET @IdResultado = @Id;
    END

    DECLARE @fisicas int, @operativas int;
    SELECT @fisicas = COUNT(*) FROM dbo.Camas WHERE HabitacionId = @HabitacionId AND IsActive = 1;
    SELECT @operativas = COUNT(*) FROM dbo.Camas WHERE HabitacionId = @HabitacionId AND IsActive = 1 AND Habilitada = 1;

    /* CantidadCamas alimenta el legado (solicitudes/reservas): priorizar plazas habilitadas. */
    UPDATE dbo.Habitaciones
    SET CantidadCamas = CASE
            WHEN @operativas > 0 THEN @operativas
            WHEN @fisicas > 0 THEN @fisicas
            ELSE CantidadCamas END
    WHERE Id = @HabitacionId;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_habitacion_sincronizar_camas
    @HabitacionId int,
    @CantidadObjetivo int,
    @CampamentoId int,
    @UsuarioId int
AS
BEGIN
    SET NOCOUNT ON;

    IF @CantidadObjetivo < 1
        THROW 51080, 'La habitación debe tener al menos 1 cama.', 1;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.Habitaciones AS h
        INNER JOIN dbo.Modulos AS m ON m.Id = h.ModuloId
        INNER JOIN dbo.Pabellones AS p ON p.Id = m.PabellonId
        WHERE h.Id = @HabitacionId AND p.CampamentoId = @CampamentoId)
        THROW 51081, 'La habitación no pertenece al campamento.', 1;

    DECLARE @reactivar int, @n int;

    WHILE (SELECT COUNT(*) FROM dbo.Camas WHERE HabitacionId = @HabitacionId AND IsActive = 1) < @CantidadObjetivo
    BEGIN
        SET @reactivar = NULL;
        SELECT TOP (1) @reactivar = c.Id
        FROM dbo.Camas AS c
        WHERE c.HabitacionId = @HabitacionId AND c.IsActive = 0
        ORDER BY c.Orden, c.Id;

        IF @reactivar IS NOT NULL
        BEGIN
            UPDATE dbo.Camas
            SET IsActive = 1,
                Habilitada = 1,
                FechaActualizacion = SYSUTCDATETIME(),
                UsuarioActualizacionId = @UsuarioId
            WHERE Id = @reactivar;
        END
        ELSE
        BEGIN
            SET @n = (SELECT COUNT(*) FROM dbo.Camas WHERE HabitacionId = @HabitacionId AND IsActive = 1) + 1;
            INSERT INTO dbo.Camas (HabitacionId, CodigoCama, Habilitada, Orden, IsActive, UsuarioCreacionId)
            VALUES (@HabitacionId, CONCAT(N'Cama ', @n), 1, @n, 1, @UsuarioId);
        END
    END

    WHILE (SELECT COUNT(*) FROM dbo.Camas WHERE HabitacionId = @HabitacionId AND IsActive = 1) > @CantidadObjetivo
    BEGIN
        ;WITH pick AS (
            SELECT TOP (1) c.Id
            FROM dbo.Camas AS c
            WHERE c.HabitacionId = @HabitacionId AND c.IsActive = 1
            ORDER BY c.Orden DESC, c.Id DESC)
        UPDATE c
        SET IsActive = 0,
            FechaActualizacion = SYSUTCDATETIME(),
            UsuarioActualizacionId = @UsuarioId
        FROM dbo.Camas AS c
        INNER JOIN pick AS p ON p.Id = c.Id;
    END

    DECLARE @fisicas int, @operativas int;
    SELECT @fisicas = COUNT(*) FROM dbo.Camas WHERE HabitacionId = @HabitacionId AND IsActive = 1;
    SELECT @operativas = COUNT(*) FROM dbo.Camas WHERE HabitacionId = @HabitacionId AND IsActive = 1 AND Habilitada = 1;

    UPDATE dbo.Habitaciones
    SET CantidadCamas = CASE
            WHEN @operativas > 0 THEN @operativas
            WHEN @fisicas > 0 THEN @fisicas
            ELSE @CantidadObjetivo END
    WHERE Id = @HabitacionId;
END
GOGO
/* ----- 006_sp_tipo_cama_inventario.sql ----- */ GO
/* CU-HAB-02 — TipoCama y camas con inventario */

CREATE OR ALTER PROCEDURE dbo.he_sp_tipo_cama_listar
    @CampamentoId int,
    @SoloActivos int = 1,
    @TipoCamaId int = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        t.Id,
        t.CampamentoId,
        t.Nombre,
        t.AnchoCm,
        t.LargoCm,
        t.IsActive,
        (SELECT COUNT(*) FROM dbo.Camas AS c WITH (NOLOCK)
         WHERE c.TipoCamaId = t.Id AND c.IsActive = 1) AS CamasVinculadas
    FROM dbo.TipoCama AS t WITH (NOLOCK)
    WHERE t.CampamentoId = @CampamentoId
      AND (@SoloActivos = 0 OR t.IsActive = 1)
      AND (@TipoCamaId = 0 OR t.Id = @TipoCamaId)
    ORDER BY t.Nombre;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_tipo_cama_guardar
    @Id int,
    @CampamentoId int,
    @Nombre nvarchar(100),
    @AnchoCm smallint,
    @LargoCm smallint,
    @IsActive bit,
    @UsuarioId int,
    @IdResultado int OUTPUT,
    @Mensaje nvarchar(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Mensaje = NULL;
    SET @IdResultado = 0;

    IF @CampamentoId <= 0
    BEGIN
        SET @Mensaje = N'Campamento inválido.';
        RETURN;
    END

    IF NULLIF(LTRIM(RTRIM(@Nombre)), N'') IS NULL
    BEGIN
        SET @Mensaje = N'Ingrese el nombre del tipo de cama.';
        RETURN;
    END

    IF @AnchoCm <= 0 OR @LargoCm <= 0
    BEGIN
        SET @Mensaje = N'Ancho y largo deben ser mayores que cero.';
        RETURN;
    END

    IF EXISTS (
        SELECT 1 FROM dbo.TipoCama WITH (NOLOCK)
        WHERE CampamentoId = @CampamentoId
          AND Nombre = @Nombre
          AND IsActive = 1
          AND Id <> @Id)
    BEGIN
        SET @Mensaje = N'Ya existe un tipo de cama activo con ese nombre.';
        RETURN;
    END

    IF @Id = 0
    BEGIN
        INSERT INTO dbo.TipoCama (CampamentoId, Nombre, AnchoCm, LargoCm, IsActive, UsuarioCreacionId)
        VALUES (@CampamentoId, @Nombre, @AnchoCm, @LargoCm, @IsActive, @UsuarioId);
        SET @IdResultado = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.TipoCama WHERE Id = @Id AND CampamentoId = @CampamentoId)
        BEGIN
            SET @Mensaje = N'El tipo de cama no pertenece al campamento.';
            RETURN;
        END

        UPDATE dbo.TipoCama
        SET Nombre = @Nombre,
            AnchoCm = @AnchoCm,
            LargoCm = @LargoCm,
            IsActive = @IsActive,
            FechaActualizacion = SYSUTCDATETIME(),
            UsuarioActualizacionId = @UsuarioId
        WHERE Id = @Id;
        SET @IdResultado = @Id;
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_cama_listar_por_habitacion
    @HabitacionId int,
    @CampamentoId int,
    @SoloActivas int = 1
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        c.Id,
        c.HabitacionId,
        c.CodigoCama,
        c.Habilitada,
        c.Orden,
        c.IsActive,
        c.TipoCamaId,
        t.Nombre AS TipoCamaNombre,
        t.AnchoCm AS TipoCamaAnchoCm,
        t.LargoCm AS TipoCamaLargoCm,
        c.FechaColchon,
        c.ColchonObservacion,
        c.FechaCambioRopa,
        c.RopaCamaObservacion
    FROM dbo.Camas AS c WITH (NOLOCK)
    INNER JOIN dbo.Habitaciones AS h WITH (NOLOCK) ON h.Id = c.HabitacionId
    INNER JOIN dbo.Modulos AS m WITH (NOLOCK) ON m.Id = h.ModuloId
    INNER JOIN dbo.Pabellones AS p WITH (NOLOCK) ON p.Id = m.PabellonId
    LEFT JOIN dbo.TipoCama AS t WITH (NOLOCK) ON t.Id = c.TipoCamaId
    WHERE c.HabitacionId = @HabitacionId
      AND p.CampamentoId = @CampamentoId
      AND (@SoloActivas = 0 OR c.IsActive = 1)
    ORDER BY c.Orden, c.CodigoCama;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_cama_guardar
    @Id int,
    @HabitacionId int,
    @CodigoCama nvarchar(50),
    @Habilitada bit,
    @Orden int,
    @IsActive bit,
    @TipoCamaId int = NULL,
    @FechaColchon date = NULL,
    @ColchonObservacion nvarchar(500) = NULL,
    @FechaCambioRopa date = NULL,
    @RopaCamaObservacion nvarchar(500) = NULL,
    @CampamentoId int,
    @UsuarioId int,
    @IdResultado int OUTPUT,
    @Mensaje nvarchar(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Mensaje = NULL;
    SET @IdResultado = 0;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.Habitaciones AS h
        INNER JOIN dbo.Modulos AS m ON m.Id = h.ModuloId
        INNER JOIN dbo.Pabellones AS p ON p.Id = m.PabellonId
        WHERE h.Id = @HabitacionId AND p.CampamentoId = @CampamentoId)
    BEGIN
        SET @Mensaje = N'La habitación no pertenece al campamento.';
        RETURN;
    END

    IF @TipoCamaId IS NOT NULL AND NOT EXISTS (
        SELECT 1 FROM dbo.TipoCama
        WHERE Id = @TipoCamaId AND CampamentoId = @CampamentoId AND IsActive = 1)
    BEGIN
        SET @Mensaje = N'El tipo de cama no es válido para el campamento.';
        RETURN;
    END

    IF @Id > 0
    BEGIN
        DECLARE @HabitacionRegistrada int;
        SELECT @HabitacionRegistrada = c.HabitacionId
        FROM dbo.Camas AS c
        WHERE c.Id = @Id;

        IF @HabitacionRegistrada IS NULL
        BEGIN
            SET @Mensaje = N'La cama no existe.';
            RETURN;
        END

        IF @HabitacionRegistrada <> @HabitacionId
        BEGIN
            SET @Mensaje = N'Una cama no puede asignarse a otra habitación.';
            RETURN;
        END
    END

    IF @Id = 0
    BEGIN
        INSERT INTO dbo.Camas (
            HabitacionId, CodigoCama, Habilitada, Orden, IsActive,
            TipoCamaId, FechaColchon, ColchonObservacion, FechaCambioRopa, RopaCamaObservacion,
            UsuarioCreacionId)
        VALUES (
            @HabitacionId, @CodigoCama, @Habilitada, @Orden, @IsActive,
            @TipoCamaId, @FechaColchon, @ColchonObservacion, @FechaCambioRopa, @RopaCamaObservacion,
            @UsuarioId);
        SET @IdResultado = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        UPDATE c
        SET CodigoCama = @CodigoCama,
            Habilitada = @Habilitada,
            Orden = @Orden,
            IsActive = @IsActive,
            TipoCamaId = @TipoCamaId,
            FechaColchon = @FechaColchon,
            ColchonObservacion = @ColchonObservacion,
            FechaCambioRopa = @FechaCambioRopa,
            RopaCamaObservacion = @RopaCamaObservacion,
            FechaActualizacion = SYSUTCDATETIME(),
            UsuarioActualizacionId = @UsuarioId
        FROM dbo.Camas AS c
        WHERE c.Id = @Id AND c.HabitacionId = @HabitacionId;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @Mensaje = N'No se pudo actualizar la cama.';
            RETURN;
        END

        SET @IdResultado = @Id;
    END

    DECLARE @fisicas int, @operativas int;
    SELECT @fisicas = COUNT(*) FROM dbo.Camas WHERE HabitacionId = @HabitacionId AND IsActive = 1;
    SELECT @operativas = COUNT(*) FROM dbo.Camas WHERE HabitacionId = @HabitacionId AND IsActive = 1 AND Habilitada = 1;

    UPDATE dbo.Habitaciones
    SET CantidadCamas = CASE
            WHEN @operativas > 0 THEN @operativas
            WHEN @fisicas > 0 THEN @fisicas
            ELSE CantidadCamas END
    WHERE Id = @HabitacionId;
END
GO

/* Octavo result set: tipos de cama activos (requiere dbo.TipoCama). */
CREATE OR ALTER PROCEDURE dbo.he_sp_habitacion_catalogo
    @CampamentoId int,
    @MineraId int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.Id, p.Nombre AS Etiqueta, 0 AS PadreId
    FROM dbo.Pabellones AS p
    WHERE p.IsActive = 1 AND p.CampamentoId = @CampamentoId
    ORDER BY p.Nombre;

    SELECT m.Id, m.Nombre AS Etiqueta, m.PabellonId AS PadreId
    FROM dbo.Modulos AS m
    INNER JOIN dbo.Pabellones AS p ON p.Id = m.PabellonId
    WHERE m.IsActive = 1 AND p.CampamentoId = @CampamentoId
    ORDER BY m.Nombre;

    SELECT l.Valor1 AS Id, l.Descripcion AS Etiqueta, 0 AS PadreId
    FROM dbo.Listas AS l WITH (NOLOCK)
    WHERE l.IdTabla = 11 AND l.Tipo = 'Detalle' AND l.Valor1 <> '0'
    ORDER BY l.Descripcion;

    SELECT l.Valor1 AS Id, l.Descripcion AS Etiqueta, 0 AS PadreId
    FROM dbo.Listas AS l WITH (NOLOCK)
    WHERE l.IdTabla = 8 AND l.Tipo = 'Detalle' AND l.Valor1 <> '0'
    ORDER BY l.Descripcion;

    SELECT t.Id, t.Nombre AS Etiqueta, 0 AS PadreId
    FROM dbo.TiposInstalacion AS t WITH (NOLOCK)
    WHERE t.IsActive = 1 AND (@MineraId = 0 OR t.EmpresaMandanteId = @MineraId)
    ORDER BY t.Nombre;

    SELECT s.Id, s.Nombre AS Etiqueta, 0 AS PadreId
    FROM dbo.StandardsHabitacion AS s WITH (NOLOCK)
    WHERE s.IsActive = 1
    ORDER BY s.Nombre;

    SELECT b.Id, b.CodigoNombre + N' (' + b.Ubicacion + N')' AS Etiqueta, 0 AS PadreId
    FROM dbo.Banos AS b WITH (NOLOCK)
    WHERE b.CampamentoId = @CampamentoId
      AND (b.IsActive = 1 OR b.Estado = N'ACTIVO')
      AND b.Estado <> N'INACTIVO'
    ORDER BY b.Ubicacion, b.CodigoNombre;

    IF OBJECT_ID(N'dbo.TipoCama', N'U') IS NOT NULL
        SELECT tc.Id,
               tc.Nombre + N' (' + CAST(tc.AnchoCm AS nvarchar(10)) + N'×' + CAST(tc.LargoCm AS nvarchar(10)) + N' cm)' AS Etiqueta,
               0 AS PadreId
        FROM dbo.TipoCama AS tc WITH (NOLOCK)
        WHERE tc.CampamentoId = @CampamentoId AND tc.IsActive = 1
        ORDER BY tc.Nombre;
END
GOGO
/* ----- 004_sp_generar_reservas.sql ----- */ GO
/* ----- 005_sp_habitaciones_solicitud.sql ----- */ GO
CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_habitaciones_disponibles
    @SolicitudId int,
    @EmpresaMandanteId int,
    @CampamentoId int
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-11-23
    --  description: Lista habitaciones disponibles para una solicitud de alojamiento.
    --======================================================
    SET NOCOUNT ON;
    DECLARE @Grupo int, @Empresa int, @Desde datetime, @Hasta datetime;
    SELECT @Grupo = s.AreaEmpresaSolicitanteId, @Empresa = a.EmpresaId,
           @Desde = s.FechaCheckIn, @Hasta = s.FechaCheckOut
    FROM dbo.SolicitudesAlojamiento s
    INNER JOIN dbo.AreasEmpresa a ON a.Id = s.AreaEmpresaSolicitanteId
    WHERE s.Id = @SolicitudId AND s.EmpresaMandanteId = @EmpresaMandanteId AND s.CampamentoId = @CampamentoId;
    IF @Grupo IS NULL
        THROW 51030, 'La solicitud no existe en el campamento de la sesión.', 1;

    DECLARE @EmpresaContratistaLegado int = 0;

    IF EXISTS (
        SELECT 1
        FROM sys.parameters AS p
        WHERE p.object_id = OBJECT_ID(N'dbo.HAB_ObtieneHabitacionesDisponiblesV2', N'P')
          AND p.name = N'@solicitudEmpresaId')
        EXEC dbo.HAB_ObtieneHabitacionesDisponiblesV2
            @grupoEmpresa = @Grupo, @empresaContratista = @EmpresaContratistaLegado, @modulo = 0, @piso = 0,
            @habitacion = 0, @fechaLlegada = @Desde, @fechaSalida = @Hasta,
            @EmpresaMandante = @EmpresaMandanteId, @Campamento = @CampamentoId,
            @solicitudEmpresaId = @SolicitudId;
    ELSE
        EXEC dbo.HAB_ObtieneHabitacionesDisponiblesV2
            @grupoEmpresa = @Grupo, @empresaContratista = @EmpresaContratistaLegado, @modulo = 0, @piso = 0,
            @habitacion = 0, @fechaLlegada = @Desde, @fechaSalida = @Hasta,
            @EmpresaMandante = @EmpresaMandanteId, @Campamento = @CampamentoId;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_asignar_habitacion
    @SolicitudId int,
    @PasajeroId int,
    @HabitacionId int,
    @EmpresaMandanteId int,
    @CampamentoId int,
    @UsuarioId int
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-11-23
    --  description: Asigna una habitación a un pasajero en una solicitud de alojamiento.
    --======================================================
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @Estado nvarchar(450), @HabitacionActual int, @Bloqueo int;
        DECLARE @Recurso nvarchar(255) = CONCAT('SGH_Solicitud_Habitacion_', @CampamentoId);
        EXEC @Bloqueo = sys.sp_getapplock @Resource = @Recurso, @LockMode = 'Exclusive',
            @LockOwner = 'Transaction', @LockTimeout = 10000;
        IF @Bloqueo < 0
            THROW 51055, 'No se pudo bloquear la asignación de habitaciones. Intente nuevamente.', 1;
        SELECT @Estado = Estado
        FROM dbo.SolicitudesAlojamiento WITH (UPDLOCK, HOLDLOCK)
        WHERE Id = @SolicitudId AND EmpresaMandanteId = @EmpresaMandanteId AND CampamentoId = @CampamentoId;
        IF @Estado IS NULL
            THROW 51030, 'La solicitud no existe en el campamento de la sesión.', 1;
        IF @Estado IN ('R', 'A')
            THROW 51043, 'No se pueden modificar los pasajeros de una solicitud reservada o anulada.', 1;
        IF NOT EXISTS (
            SELECT 1 FROM dbo.PasajerosSolicitudAlojamiento WITH (UPDLOCK, HOLDLOCK)
            WHERE Id = @PasajeroId AND SolicitudAlojamientoId = @SolicitudId)
            THROW 51045, 'El pasajero no pertenece a la solicitud.', 1;
        SELECT @HabitacionActual = HabitacionId FROM dbo.PasajerosSolicitudAlojamiento WHERE Id = @PasajeroId;

        IF @HabitacionActual IS NULL OR @HabitacionActual <> @HabitacionId
        BEGIN
            DECLARE @Disponibles TABLE (
                pabellonId int, pabellonName nvarchar(100), moduloId int, moduloName nvarchar(100),
                habitacionId int, habitacionName nvarchar(100), totalCamas int, sexo nvarchar(100),
                tipoInstalacion nvarchar(100), StandardHabitacion nvarchar(100),
                areaEmpresaContratista int, cantidadCamasAsignadas int, cantidadCamasDisponibles int);
            INSERT INTO @Disponibles
            EXEC dbo.he_sp_solicitud_habitaciones_disponibles @SolicitudId, @EmpresaMandanteId, @CampamentoId;
            IF NOT EXISTS (
                SELECT 1 FROM @Disponibles d
                WHERE d.habitacionId = @HabitacionId
                  AND d.cantidadCamasDisponibles > (
                      SELECT COUNT(*) FROM dbo.PasajerosSolicitudAlojamiento p
                      WHERE p.SolicitudAlojamientoId = @SolicitudId AND p.HabitacionId = @HabitacionId))
                THROW 51056, 'La habitación no está disponible para esta solicitud o no tiene camas disponibles.', 1;

            DECLARE @Ret int;
            EXEC dbo.SOL_AsignaHabitacionPasajeroSolicitudEmpresa
                @id = @PasajeroId, @habitacion = @HabitacionId, @usuario = @UsuarioId,
                @origen = 'solicitud', @ret = @Ret OUTPUT;
            IF ISNULL(@Ret, 0) <> @PasajeroId
                THROW 51057, 'El procedimiento legado no pudo asignar la habitación.', 1;
        END
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_desasignar_habitacion
    @SolicitudId int,
    @PasajeroId int,
    @EmpresaMandanteId int,
    @CampamentoId int,
    @UsuarioId int
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-11-23
    --  description: Desasigna la habitación de un pasajero en una solicitud de alojamiento.
    --======================================================
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @Estado nvarchar(450), @Bloqueo int;
        DECLARE @Recurso nvarchar(255) = CONCAT('SGH_Solicitud_Habitacion_', @CampamentoId);
        EXEC @Bloqueo = sys.sp_getapplock @Resource = @Recurso, @LockMode = 'Exclusive',
            @LockOwner = 'Transaction', @LockTimeout = 10000;
        IF @Bloqueo < 0
            THROW 51055, 'No se pudo bloquear la asignación de habitaciones. Intente nuevamente.', 1;
        SELECT @Estado = Estado
        FROM dbo.SolicitudesAlojamiento WITH (UPDLOCK, HOLDLOCK)
        WHERE Id = @SolicitudId AND EmpresaMandanteId = @EmpresaMandanteId AND CampamentoId = @CampamentoId;
        IF @Estado IS NULL
            THROW 51030, 'La solicitud no existe en el campamento de la sesión.', 1;
        IF @Estado IN ('R', 'A')
            THROW 51043, 'No se pueden modificar los pasajeros de una solicitud reservada o anulada.', 1;
        IF NOT EXISTS (
            SELECT 1 FROM dbo.PasajerosSolicitudAlojamiento WITH (UPDLOCK, HOLDLOCK)
            WHERE Id = @PasajeroId AND SolicitudAlojamientoId = @SolicitudId)
            THROW 51045, 'El pasajero no pertenece a la solicitud.', 1;
        IF NOT EXISTS (
            SELECT 1 FROM dbo.PasajerosSolicitudAlojamiento
            WHERE Id = @PasajeroId AND SolicitudAlojamientoId = @SolicitudId AND HabitacionId IS NOT NULL)
            THROW 51058, 'El pasajero no tiene habitación asignada.', 1;

        DECLARE @Ret int;
        EXEC dbo.SOL_AsignaHabitacionPasajeroSolicitudEmpresa
            @id = @PasajeroId, @habitacion = NULL, @usuario = @UsuarioId,
            @origen = 'solicitud', @ret = @Ret OUTPUT;
        IF ISNULL(@Ret, 0) <> @PasajeroId
            THROW 51057, 'El procedimiento legado no pudo quitar la habitación.', 1;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
GO
/* ----- 007_sp_solicitud_asegurar_periodo.sql ----- */ GO
CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_asegurar_periodo
    @SolicitudId int,
    @EmpresaMandanteId int,
    @CampamentoId int,
    @UsuarioId int = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @FechaCheckIn datetime, @FechaCheckOut datetime, @ConTurno bit, @TurnoId int;

    SELECT @FechaCheckIn = FechaCheckIn, @FechaCheckOut = FechaCheckOut,
           @ConTurno = ConSistemaTurno, @TurnoId = TurnoId
    FROM dbo.SolicitudesAlojamiento
    WHERE Id = @SolicitudId
      AND EmpresaMandanteId = @EmpresaMandanteId
      AND CampamentoId = @CampamentoId;

    IF @FechaCheckIn IS NULL OR @FechaCheckOut IS NOT NULL
        RETURN;

    DECLARE @Dias int = NULL;
    IF @ConTurno = 1 AND @TurnoId IS NOT NULL
        SELECT @Dias = DiasTrabajados FROM dbo.Turnos WHERE Id = @TurnoId;

    SET @FechaCheckOut = DATEADD(
        day,
        CASE WHEN @Dias IS NOT NULL AND @Dias > 0 THEN @Dias - 1 ELSE 0 END,
        CAST(CAST(@FechaCheckIn AS date) AS datetime));

    UPDATE dbo.SolicitudesAlojamiento
    SET FechaCheckOut = @FechaCheckOut,
        FechaActualizacion = GETDATE(),
        UsuarioActualizacionId = COALESCE(@UsuarioId, UsuarioActualizacionId)
    WHERE Id = @SolicitudId
      AND EmpresaMandanteId = @EmpresaMandanteId
      AND CampamentoId = @CampamentoId
      AND FechaCheckOut IS NULL;
END
GOGO
/* ----- 004_sp_generar_reservas.sql ----- */ GO
CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_generar_reservas
    @SolicitudId int,
    @EmpresaMandanteId int,
    @CampamentoId int,
    @UsuarioId int,
    @PrimeraReservaId int OUTPUT
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-11-23
    --  description: Genera las reservas para una solicitud de alojamiento.
    --======================================================
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @Bloqueo int;
        DECLARE @Recurso nvarchar(255) = CONCAT('SGH_Solicitud_Habitacion_', @CampamentoId);
        EXEC @Bloqueo = sys.sp_getapplock @Resource = @Recurso, @LockMode = 'Exclusive',
            @LockOwner = 'Transaction', @LockTimeout = 10000;
        IF @Bloqueo < 0
            THROW 51055, 'No se pudo bloquear la generación de reservas. Intente nuevamente.', 1;
        DECLARE @Estado nvarchar(450), @ConTurno bit, @TurnoId int, @Detalle51056 nvarchar(500);
        SELECT @Estado = Estado, @ConTurno = ConSistemaTurno, @TurnoId = TurnoId
        FROM dbo.SolicitudesAlojamiento WITH (UPDLOCK, HOLDLOCK)
        WHERE Id = @SolicitudId AND EmpresaMandanteId = @EmpresaMandanteId AND CampamentoId = @CampamentoId;
        IF @Estado IS NULL
            THROW 51030, 'La solicitud no existe en el campamento de la sesión.', 1;
        IF @Estado <> 'P'
            THROW 51049, 'Solo se pueden generar reservas de una solicitud pendiente.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.PasajerosSolicitudAlojamiento WHERE SolicitudAlojamientoId = @SolicitudId)
            THROW 51050, 'Agregue al menos un pasajero o cupo antes de generar reservas.', 1;
        IF EXISTS (SELECT 1 FROM dbo.PasajerosSolicitudAlojamiento WHERE SolicitudAlojamientoId = @SolicitudId AND HabitacionId IS NULL)
            THROW 51051, 'Asigne una habitación a todos los pasajeros antes de generar reservas.', 1;
        IF @ConTurno = 1 AND NOT EXISTS (
            SELECT 1 FROM dbo.Turnos WHERE Id = @TurnoId AND DiasTrabajados > 0 AND DiasLibres >= 0)
            THROW 51052, 'El turno de la solicitud no tiene una duración válida.', 1;

        EXEC dbo.he_sp_solicitud_asegurar_periodo
            @SolicitudId = @SolicitudId,
            @EmpresaMandanteId = @EmpresaMandanteId,
            @CampamentoId = @CampamentoId,
            @UsuarioId = @UsuarioId;

        DECLARE @Disponibles TABLE (
            pabellonId int, pabellonName nvarchar(100), moduloId int, moduloName nvarchar(100),
            habitacionId int, habitacionName nvarchar(100), totalCamas int, sexo nvarchar(100),
            tipoInstalacion nvarchar(100), StandardHabitacion nvarchar(100),
            areaEmpresaContratista int, cantidadCamasAsignadas int, cantidadCamasDisponibles int);
        INSERT INTO @Disponibles
        EXEC dbo.he_sp_solicitud_habitaciones_disponibles @SolicitudId, @EmpresaMandanteId, @CampamentoId;
        IF EXISTS (
            SELECT 1
            FROM dbo.PasajerosSolicitudAlojamiento p
            LEFT JOIN @Disponibles d ON d.habitacionId = p.HabitacionId
            WHERE p.SolicitudAlojamientoId = @SolicitudId
            GROUP BY p.HabitacionId, d.habitacionId, d.cantidadCamasDisponibles
            HAVING d.habitacionId IS NULL OR COUNT(*) > d.cantidadCamasDisponibles)
        BEGIN
            SET @Detalle51056 = NULL;
            SELECT TOP (1) @Detalle51056 = CASE
                WHEN d.habitacionId IS NULL THEN
                    CONCAT(
                        N'La habitación asignada ',
                        COALESCE(NULLIF(LTRIM(RTRIM(h.Nombre)), N''), CONCAT(N'Id ', p.HabitacionId)),
                        N' no está disponible para el período o grupo de esta solicitud. Desasígnela y elija una habitación del listado de asignación.')
                ELSE
                    CONCAT(
                        N'La habitación ',
                        COALESCE(d.habitacionName, CONCAT(N'Id ', p.HabitacionId)),
                        N' no tiene cupo suficiente (',
                        CAST(COUNT(*) AS nvarchar(10)),
                        N' pasajero(s) asignados, ',
                        CAST(d.cantidadCamasDisponibles AS nvarchar(10)),
                        N' cama(s) disponibles).')
            END
            FROM dbo.PasajerosSolicitudAlojamiento p
            LEFT JOIN @Disponibles d ON d.habitacionId = p.HabitacionId
            LEFT JOIN dbo.Habitaciones h ON h.Id = p.HabitacionId
            WHERE p.SolicitudAlojamientoId = @SolicitudId
            GROUP BY p.HabitacionId, d.habitacionId, d.habitacionName, d.cantidadCamasDisponibles, h.Nombre
            HAVING d.habitacionId IS NULL OR COUNT(*) > d.cantidadCamasDisponibles;

            IF @Detalle51056 IS NULL OR @Detalle51056 = N''
                SET @Detalle51056 = N'La disponibilidad de las habitaciones cambió. Revise las asignaciones antes de generar reservas.';

            ;THROW 51056, @Detalle51056, 1;
        END

        UPDATE r
        SET r.FechaSalida = COALESCE(r.FechaSalida, r.CheckOut),
            r.Estado = 'F',
            r.FechaActualizacion = GETDATE(),
            r.UsuarioActualizacionId = @UsuarioId
        FROM dbo.Reservas AS r
        INNER JOIN dbo.PasajerosSolicitudAlojamiento AS p ON p.UsuarioPasajeroId = r.PasajeroId
        INNER JOIN dbo.Campamentos AS camp ON camp.Id = r.CampamentoId
        INNER JOIN dbo.Empresas AS emprCamp ON emprCamp.Id = camp.EmpresaMandanteId
        INNER JOIN dbo.Empresas AS e ON e.Id = @EmpresaMandanteId AND emprCamp.MineraId = e.MineraId
        WHERE p.SolicitudAlojamientoId = @SolicitudId
          AND r.CheckOut IS NOT NULL
          AND r.Estado = 'A';

        DECLARE @Conflictos TABLE (PasajeroId int, PasajeroNombre varchar(1000), ReservaId int, Tipo int);
        INSERT INTO @Conflictos
        EXEC dbo.HAB_ValidaCreacionReserva_Solicitud @SolicitudId = @SolicitudId;
        IF EXISTS (SELECT 1 FROM @Conflictos)
        BEGIN
            DECLARE @Mensaje nvarchar(2048);
            SELECT TOP (1) @Mensaje = CASE WHEN Tipo = 1
                THEN CONCAT(N'El pasajero ', PasajeroNombre, N' ya tiene una reserva para el periodo solicitado. Reserva N', NCHAR(176), N' ', ReservaId, N'.')
                ELSE PasajeroNombre END
            FROM @Conflictos;
            IF @Mensaje IS NULL OR @Mensaje = ''
                SET @Mensaje = 'La validación legada detectó un conflicto de reserva.';
            THROW 51053, @Mensaje, 1;
        END

        EXEC dbo.RES_CreaReserva @solicitudId = @SolicitudId, @usuarioCreacionId = @UsuarioId,
            @ret = @PrimeraReservaId OUTPUT;
        IF ISNULL(@PrimeraReservaId, 0) <= 0 OR NOT EXISTS (
            SELECT 1 FROM dbo.Reservas WHERE Id = @PrimeraReservaId AND SolicitudAlojamientoId = @SolicitudId)
            THROW 51054, 'El procedimiento legado no devolvió una reserva válida.', 1;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
GO
/* ----- 005_sp_habitaciones_solicitud.sql ----- */ GO
CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_habitaciones_disponibles
    @SolicitudId int,
    @EmpresaMandanteId int,
    @CampamentoId int
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-11-23
    --  description: Lista habitaciones disponibles para una solicitud de alojamiento.
    --======================================================
    SET NOCOUNT ON;
    DECLARE @Grupo int, @Empresa int, @Desde datetime, @Hasta datetime;
    SELECT @Grupo = s.AreaEmpresaSolicitanteId, @Empresa = a.EmpresaId,
           @Desde = s.FechaCheckIn, @Hasta = s.FechaCheckOut
    FROM dbo.SolicitudesAlojamiento s
    INNER JOIN dbo.AreasEmpresa a ON a.Id = s.AreaEmpresaSolicitanteId
    WHERE s.Id = @SolicitudId AND s.EmpresaMandanteId = @EmpresaMandanteId AND s.CampamentoId = @CampamentoId;
    IF @Grupo IS NULL
        THROW 51030, 'La solicitud no existe en el campamento de la sesión.', 1;

    DECLARE @EmpresaContratistaLegado int = 0;

    IF EXISTS (
        SELECT 1
        FROM sys.parameters AS p
        WHERE p.object_id = OBJECT_ID(N'dbo.HAB_ObtieneHabitacionesDisponiblesV2', N'P')
          AND p.name = N'@solicitudEmpresaId')
        EXEC dbo.HAB_ObtieneHabitacionesDisponiblesV2
            @grupoEmpresa = @Grupo, @empresaContratista = @EmpresaContratistaLegado, @modulo = 0, @piso = 0,
            @habitacion = 0, @fechaLlegada = @Desde, @fechaSalida = @Hasta,
            @EmpresaMandante = @EmpresaMandanteId, @Campamento = @CampamentoId,
            @solicitudEmpresaId = @SolicitudId;
    ELSE
        EXEC dbo.HAB_ObtieneHabitacionesDisponiblesV2
            @grupoEmpresa = @Grupo, @empresaContratista = @EmpresaContratistaLegado, @modulo = 0, @piso = 0,
            @habitacion = 0, @fechaLlegada = @Desde, @fechaSalida = @Hasta,
            @EmpresaMandante = @EmpresaMandanteId, @Campamento = @CampamentoId;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_asignar_habitacion
    @SolicitudId int,
    @PasajeroId int,
    @HabitacionId int,
    @EmpresaMandanteId int,
    @CampamentoId int,
    @UsuarioId int
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-11-23
    --  description: Asigna una habitación a un pasajero en una solicitud de alojamiento.
    --======================================================
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @Estado nvarchar(450), @HabitacionActual int, @Bloqueo int;
        DECLARE @Recurso nvarchar(255) = CONCAT('SGH_Solicitud_Habitacion_', @CampamentoId);
        EXEC @Bloqueo = sys.sp_getapplock @Resource = @Recurso, @LockMode = 'Exclusive',
            @LockOwner = 'Transaction', @LockTimeout = 10000;
        IF @Bloqueo < 0
            THROW 51055, 'No se pudo bloquear la asignación de habitaciones. Intente nuevamente.', 1;
        SELECT @Estado = Estado
        FROM dbo.SolicitudesAlojamiento WITH (UPDLOCK, HOLDLOCK)
        WHERE Id = @SolicitudId AND EmpresaMandanteId = @EmpresaMandanteId AND CampamentoId = @CampamentoId;
        IF @Estado IS NULL
            THROW 51030, 'La solicitud no existe en el campamento de la sesión.', 1;
        IF @Estado IN ('R', 'A')
            THROW 51043, 'No se pueden modificar los pasajeros de una solicitud reservada o anulada.', 1;
        IF NOT EXISTS (
            SELECT 1 FROM dbo.PasajerosSolicitudAlojamiento WITH (UPDLOCK, HOLDLOCK)
            WHERE Id = @PasajeroId AND SolicitudAlojamientoId = @SolicitudId)
            THROW 51045, 'El pasajero no pertenece a la solicitud.', 1;
        SELECT @HabitacionActual = HabitacionId FROM dbo.PasajerosSolicitudAlojamiento WHERE Id = @PasajeroId;

        IF @HabitacionActual IS NULL OR @HabitacionActual <> @HabitacionId
        BEGIN
            DECLARE @Disponibles TABLE (
                pabellonId int, pabellonName nvarchar(100), moduloId int, moduloName nvarchar(100),
                habitacionId int, habitacionName nvarchar(100), totalCamas int, sexo nvarchar(100),
                tipoInstalacion nvarchar(100), StandardHabitacion nvarchar(100),
                areaEmpresaContratista int, cantidadCamasAsignadas int, cantidadCamasDisponibles int);
            INSERT INTO @Disponibles
            EXEC dbo.he_sp_solicitud_habitaciones_disponibles @SolicitudId, @EmpresaMandanteId, @CampamentoId;
            IF NOT EXISTS (
                SELECT 1 FROM @Disponibles d
                WHERE d.habitacionId = @HabitacionId
                  AND d.cantidadCamasDisponibles > (
                      SELECT COUNT(*) FROM dbo.PasajerosSolicitudAlojamiento p
                      WHERE p.SolicitudAlojamientoId = @SolicitudId AND p.HabitacionId = @HabitacionId))
                THROW 51056, 'La habitación no está disponible para esta solicitud o no tiene camas disponibles.', 1;

            DECLARE @Ret int;
            EXEC dbo.SOL_AsignaHabitacionPasajeroSolicitudEmpresa
                @id = @PasajeroId, @habitacion = @HabitacionId, @usuario = @UsuarioId,
                @origen = 'solicitud', @ret = @Ret OUTPUT;
            IF ISNULL(@Ret, 0) <> @PasajeroId
                THROW 51057, 'El procedimiento legado no pudo asignar la habitación.', 1;
        END
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_desasignar_habitacion
    @SolicitudId int,
    @PasajeroId int,
    @EmpresaMandanteId int,
    @CampamentoId int,
    @UsuarioId int
AS
BEGIN
    --======================================================
    --  author: Nestor Carvacho
    --  date: 2026-11-23
    --  description: Desasigna la habitación de un pasajero en una solicitud de alojamiento.
    --======================================================
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @Estado nvarchar(450), @Bloqueo int;
        DECLARE @Recurso nvarchar(255) = CONCAT('SGH_Solicitud_Habitacion_', @CampamentoId);
        EXEC @Bloqueo = sys.sp_getapplock @Resource = @Recurso, @LockMode = 'Exclusive',
            @LockOwner = 'Transaction', @LockTimeout = 10000;
        IF @Bloqueo < 0
            THROW 51055, 'No se pudo bloquear la asignación de habitaciones. Intente nuevamente.', 1;
        SELECT @Estado = Estado
        FROM dbo.SolicitudesAlojamiento WITH (UPDLOCK, HOLDLOCK)
        WHERE Id = @SolicitudId AND EmpresaMandanteId = @EmpresaMandanteId AND CampamentoId = @CampamentoId;
        IF @Estado IS NULL
            THROW 51030, 'La solicitud no existe en el campamento de la sesión.', 1;
        IF @Estado IN ('R', 'A')
            THROW 51043, 'No se pueden modificar los pasajeros de una solicitud reservada o anulada.', 1;
        IF NOT EXISTS (
            SELECT 1 FROM dbo.PasajerosSolicitudAlojamiento WITH (UPDLOCK, HOLDLOCK)
            WHERE Id = @PasajeroId AND SolicitudAlojamientoId = @SolicitudId)
            THROW 51045, 'El pasajero no pertenece a la solicitud.', 1;
        IF NOT EXISTS (
            SELECT 1 FROM dbo.PasajerosSolicitudAlojamiento
            WHERE Id = @PasajeroId AND SolicitudAlojamientoId = @SolicitudId AND HabitacionId IS NOT NULL)
            THROW 51058, 'El pasajero no tiene habitación asignada.', 1;

        DECLARE @Ret int;
        EXEC dbo.SOL_AsignaHabitacionPasajeroSolicitudEmpresa
            @id = @PasajeroId, @habitacion = NULL, @usuario = @UsuarioId,
            @origen = 'solicitud', @ret = @Ret OUTPUT;
        IF ISNULL(@Ret, 0) <> @PasajeroId
            THROW 51057, 'El procedimiento legado no pudo quitar la habitación.', 1;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
GO
/* ----- 007_sp_solicitud_asegurar_periodo.sql ----- */ GO
CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_asegurar_periodo
    @SolicitudId int,
    @EmpresaMandanteId int,
    @CampamentoId int,
    @UsuarioId int = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @FechaCheckIn datetime, @FechaCheckOut datetime, @ConTurno bit, @TurnoId int;

    SELECT @FechaCheckIn = FechaCheckIn, @FechaCheckOut = FechaCheckOut,
           @ConTurno = ConSistemaTurno, @TurnoId = TurnoId
    FROM dbo.SolicitudesAlojamiento
    WHERE Id = @SolicitudId
      AND EmpresaMandanteId = @EmpresaMandanteId
      AND CampamentoId = @CampamentoId;

    IF @FechaCheckIn IS NULL OR @FechaCheckOut IS NOT NULL
        RETURN;

    DECLARE @Dias int = NULL;
    IF @ConTurno = 1 AND @TurnoId IS NOT NULL
        SELECT @Dias = DiasTrabajados FROM dbo.Turnos WHERE Id = @TurnoId;

    SET @FechaCheckOut = DATEADD(
        day,
        CASE WHEN @Dias IS NOT NULL AND @Dias > 0 THEN @Dias - 1 ELSE 0 END,
        CAST(CAST(@FechaCheckIn AS date) AS datetime));

    UPDATE dbo.SolicitudesAlojamiento
    SET FechaCheckOut = @FechaCheckOut,
        FechaActualizacion = GETDATE(),
        UsuarioActualizacionId = COALESCE(@UsuarioId, UsuarioActualizacionId)
    WHERE Id = @SolicitudId
      AND EmpresaMandanteId = @EmpresaMandanteId
      AND CampamentoId = @CampamentoId
      AND FechaCheckOut IS NULL;
END
GOGO
