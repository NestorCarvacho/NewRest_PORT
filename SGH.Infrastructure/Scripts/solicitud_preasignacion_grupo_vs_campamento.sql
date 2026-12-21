/*
  Pasajeros por grupo empresa con habitación preasignada y comprobación:
  ¿el listado de asignación es del campamento o "por empresa"?

  Regla NewRest (he_sp_solicitud_habitaciones_disponibles):
    - Ubicación física: solo habitaciones del @Campamento de la solicitud/sesión
      (Pabellones → Módulos → Habitaciones).
    - Filtro legado V2: @empresaContratista = EmpresaId; @grupoEmpresa recorre cada área del mandante
      con ese EmpresaId (no solo el grupo de la solicitud), @EmpresaMandante, @Campamento (+ @solicitudEmpresaId si el V2 lo tiene).
    - Cada fila del V2 trae areaEmpresaContratista: cupo asociado a contratista (0 = libre uso).

  Ejecutar en HOTELDB.
*/
SET NOCOUNT ON;

DECLARE @EmpresaMandanteId int = 4601;
DECLARE @CampamentoId int = 0;       /* 0 = todos los campamentos del mandante */
DECLARE @SoloSolicitudesPendientes bit = 1;  /* Estado P */
DECLARE @SolicitudId int = 0;        /* >0 limita a una solicitud */

/* ========== 1) Pasajeros con habitación preasignada, agrupados por grupo empresa ========== */
PRINT N'--- 1) Preasignaciones por grupo empresa (solicitud / pasajero) ---';

SELECT
    s.EmpresaMandanteId,
    s.CampamentoId,
    camp.Nombre AS CampamentoNombre,
    s.Id AS SolicitudId,
    s.Estado AS EstadoSolicitud,
    s.FechaCheckIn,
    s.FechaCheckOut,
    a.Id AS GrupoEmpresaId,
    RTRIM(a.Nombre) + N' - ' + RTRIM(e.Nombre) AS GrupoEtiqueta,
    ec.Id AS EmpresaContratistaId,
    ec.Nombre AS EmpresaContratistaNombre,
    p.Id AS PasajeroSolicitudId,
    p.UsuarioPasajeroId,
    CASE WHEN p.UsuarioPasajeroId IS NULL OR p.UsuarioPasajeroId = 0
        THEN N'(cupo sin usuario)'
        ELSE LTRIM(RTRIM(ISNULL(u.Nombre, N'') + N' ' + ISNULL(u.Apellidos, N'')))
    END AS PasajeroNombre,
    u.Rut,
    p.HabitacionId,
    h.Nombre AS HabitacionNombre,
    pab.Id AS PabellonId,
    pab.Nombre AS PabellonNombre,
    m.Nombre AS ModuloNombre,
    pab.CampamentoId AS HabitacionCampamentoId,
    CASE
        WHEN h.Id IS NULL THEN N'Habitación Id inválida'
        WHEN pab.CampamentoId = s.CampamentoId THEN N'Sí — misma solicitud/campamento'
        ELSE N'No — habitación en otro campamento'
    END AS CoherenciaCampamento
FROM dbo.SolicitudesAlojamiento AS s WITH (NOLOCK)
INNER JOIN dbo.Campamentos AS camp WITH (NOLOCK) ON camp.Id = s.CampamentoId
INNER JOIN dbo.AreasEmpresa AS a WITH (NOLOCK) ON a.Id = s.AreaEmpresaSolicitanteId
INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = a.EmpresaId
INNER JOIN dbo.Empresas AS ec WITH (NOLOCK) ON ec.Id = a.EmpresaId
INNER JOIN dbo.PasajerosSolicitudAlojamiento AS p WITH (NOLOCK) ON p.SolicitudAlojamientoId = s.Id
LEFT JOIN dbo.Usuarios AS u WITH (NOLOCK) ON u.Id = p.UsuarioPasajeroId
LEFT JOIN dbo.Habitaciones AS h WITH (NOLOCK) ON h.Id = p.HabitacionId
LEFT JOIN dbo.Modulos AS m WITH (NOLOCK) ON m.Id = h.ModuloId
LEFT JOIN dbo.Pabellones AS pab WITH (NOLOCK) ON pab.Id = m.PabellonId
WHERE s.EmpresaMandanteId = @EmpresaMandanteId
  AND (@CampamentoId = 0 OR s.CampamentoId = @CampamentoId)
  AND (@SolicitudId = 0 OR s.Id = @SolicitudId)
  AND (@SoloSolicitudesPendientes = 0 OR s.Estado = N'P')
  AND p.HabitacionId IS NOT NULL
ORDER BY GrupoEtiqueta, s.Id, p.Id;

PRINT N'--- 1b) Resumen: cuántas preasignaciones por grupo empresa ---';

SELECT
    a.Id AS GrupoEmpresaId,
    RTRIM(a.Nombre) + N' - ' + RTRIM(e.Nombre) AS GrupoEtiqueta,
    s.CampamentoId,
    camp.Nombre AS CampamentoNombre,
    COUNT(*) AS PasajerosConHabitacion,
    SUM(CASE WHEN pab.CampamentoId = s.CampamentoId THEN 1 ELSE 0 END) AS HabitacionEnMismoCampamento,
    SUM(CASE WHEN pab.CampamentoId <> s.CampamentoId OR pab.CampamentoId IS NULL THEN 1 ELSE 0 END) AS HabitacionFueraCampamento
FROM dbo.SolicitudesAlojamiento AS s WITH (NOLOCK)
INNER JOIN dbo.Campamentos AS camp WITH (NOLOCK) ON camp.Id = s.CampamentoId
INNER JOIN dbo.AreasEmpresa AS a WITH (NOLOCK) ON a.Id = s.AreaEmpresaSolicitanteId
INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = a.EmpresaId
INNER JOIN dbo.PasajerosSolicitudAlojamiento AS p WITH (NOLOCK) ON p.SolicitudAlojamientoId = s.Id
LEFT JOIN dbo.Habitaciones AS h WITH (NOLOCK) ON h.Id = p.HabitacionId
LEFT JOIN dbo.Modulos AS m WITH (NOLOCK) ON m.Id = h.ModuloId
LEFT JOIN dbo.Pabellones AS pab WITH (NOLOCK) ON pab.Id = m.PabellonId
WHERE s.EmpresaMandanteId = @EmpresaMandanteId
  AND (@CampamentoId = 0 OR s.CampamentoId = @CampamentoId)
  AND (@SolicitudId = 0 OR s.Id = @SolicitudId)
  AND (@SoloSolicitudesPendientes = 0 OR s.Estado = N'P')
  AND p.HabitacionId IS NOT NULL
GROUP BY a.Id, a.Nombre, e.Nombre, s.CampamentoId, camp.Nombre
ORDER BY GrupoEtiqueta, CampamentoNombre;

/* ========== 2) ¿Campamento o empresa? — inventario vs listado disponibles ========== */
PRINT N'--- 2) Alcance del listado: inventario del CAMPAMENTO vs filas del V2 ---';
PRINT N'El catálogo físico es siempre del campamento de la solicitud; el V2 filtra por grupo + reglas de cupo empresa (columna areaEmpresaContratista).';

DECLARE @Camp int;
DECLARE @Grupo int;
DECLARE @Sol int;

DECLARE camp_cur CURSOR LOCAL FAST_FORWARD FOR
    SELECT DISTINCT s.CampamentoId
    FROM dbo.SolicitudesAlojamiento AS s WITH (NOLOCK)
    WHERE s.EmpresaMandanteId = @EmpresaMandanteId
      AND (@CampamentoId = 0 OR s.CampamentoId = @CampamentoId)
      AND (@SolicitudId = 0 OR s.Id = @SolicitudId);
OPEN camp_cur;
FETCH NEXT FROM camp_cur INTO @Camp;
WHILE @@FETCH_STATUS = 0
BEGIN
    SELECT
        @Camp AS CampamentoId,
        camp.Nombre AS CampamentoNombre,
        COUNT(*) AS HabitacionesActivasEnCampamento,
        SUM(CASE WHEN ISNULL(h.IsReservable, 0) = 1 THEN 1 ELSE 0 END) AS MarcadasReservables
    FROM dbo.Habitaciones AS h WITH (NOLOCK)
    INNER JOIN dbo.Modulos AS m WITH (NOLOCK) ON m.Id = h.ModuloId
    INNER JOIN dbo.Pabellones AS p WITH (NOLOCK) ON p.Id = m.PabellonId
    INNER JOIN dbo.Campamentos AS camp WITH (NOLOCK) ON camp.Id = p.CampamentoId
    WHERE p.CampamentoId = @Camp AND h.IsActive = 1
    GROUP BY camp.Nombre;

    FETCH NEXT FROM camp_cur INTO @Camp;
END
CLOSE camp_cur;
DEALLOCATE camp_cur;

/* Por cada solicitud con preasignación (o la única @SolicitudId): ¿la habitación está en disponibles? */
PRINT N'--- 3) Preasignada ¿aparece en he_sp_solicitud_habitaciones_disponibles? ---';

IF OBJECT_ID(N'dbo.he_sp_solicitud_habitaciones_disponibles', N'P') IS NULL
    PRINT N'Falta he_sp_solicitud_habitaciones_disponibles en esta base.';
ELSE
BEGIN
    DECLARE sol_cur CURSOR LOCAL FAST_FORWARD FOR
        SELECT DISTINCT s.Id, s.CampamentoId, s.AreaEmpresaSolicitanteId
        FROM dbo.SolicitudesAlojamiento AS s WITH (NOLOCK)
        INNER JOIN dbo.PasajerosSolicitudAlojamiento AS p WITH (NOLOCK) ON p.SolicitudAlojamientoId = s.Id
        WHERE s.EmpresaMandanteId = @EmpresaMandanteId
          AND (@CampamentoId = 0 OR s.CampamentoId = @CampamentoId)
          AND (@SolicitudId = 0 OR s.Id = @SolicitudId)
          AND (@SoloSolicitudesPendientes = 0 OR s.Estado = N'P')
          AND p.HabitacionId IS NOT NULL;
    OPEN sol_cur;
    FETCH NEXT FROM sol_cur INTO @Sol, @Camp, @Grupo;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        DECLARE @Disp TABLE (
            pabellonId int, pabellonName nvarchar(100), moduloId int, moduloName nvarchar(100),
            habitacionId int, habitacionName nvarchar(100), totalCamas int, sexo nvarchar(100),
            tipoInstalacion nvarchar(100), StandardHabitacion nvarchar(100),
            areaEmpresaContratista int, cantidadCamasAsignadas int, cantidadCamasDisponibles int);

        DELETE FROM @Disp;
        INSERT INTO @Disp
        EXEC dbo.he_sp_solicitud_habitaciones_disponibles
            @SolicitudId = @Sol,
            @EmpresaMandanteId = @EmpresaMandanteId,
            @CampamentoId = @Camp;

        SELECT
            @Sol AS SolicitudId,
            @Camp AS CampamentoId,
            @Grupo AS GrupoEmpresaId,
            (SELECT COUNT(*) FROM @Disp) AS FilasEnListadoDisponibles,
            (SELECT COUNT(DISTINCT areaEmpresaContratista) FROM @Disp) AS DistinctAreaEmpresaContratistaEnListado,
            (SELECT SUM(cantidadCamasDisponibles) FROM @Disp) AS SumaCamasDisponibles;

        SELECT
            p.Id AS PasajeroSolicitudId,
            p.HabitacionId,
            h.Nombre AS HabitacionNombre,
            CASE WHEN d.habitacionId IS NOT NULL THEN N'SÍ en listado' ELSE N'NO en listado (UI avisará)' END AS EnDisponibles,
            d.areaEmpresaContratista AS CupoEmpresaEnFilaLegado,
            d.cantidadCamasDisponibles
        FROM dbo.PasajerosSolicitudAlojamiento AS p WITH (NOLOCK)
        LEFT JOIN dbo.Habitaciones AS h WITH (NOLOCK) ON h.Id = p.HabitacionId
        LEFT JOIN @Disp AS d ON d.habitacionId = p.HabitacionId
        WHERE p.SolicitudAlojamientoId = @Sol AND p.HabitacionId IS NOT NULL;

        SELECT
            areaEmpresaContratista,
            COUNT(*) AS HabitacionesEnListado,
            SUM(cantidadCamasDisponibles) AS CamasDisponibles
        FROM @Disp
        GROUP BY areaEmpresaContratista
        ORDER BY areaEmpresaContratista;

        FETCH NEXT FROM sol_cur INTO @Sol, @Camp, @Grupo;
    END
    CLOSE sol_cur;
    DEALLOCATE sol_cur;
END

PRINT N'--- Interpretación rápida ---';
PRINT N'• areaEmpresaContratista = 0 en el listado V2 → cupo libre / sin contratista fijo en esa fila.';
PRINT N'• areaEmpresaContratista > 0 → fila asociada a un área-contratista (regla legado por empresa/grupo).';
PRINT N'• Siempre @Campamento acota el inventario físico; no se listan habitaciones de otros campamentos.';