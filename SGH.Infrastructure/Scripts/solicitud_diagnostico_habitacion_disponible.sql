/*
  Diagnóstico: ¿por qué una habitación asignada no aparece en
  he_sp_solicitud_habitaciones_disponibles / Asignar habitaciones?

  Ejecutar en HOTELDB. Ajuste las variables de la sección 1.
  La decisión final la toma el legado dbo.HAB_ObtieneHabitacionesDisponiblesV2
  (no está en el repo); este script compara contexto + listados + ocupación evidente.
*/
SET NOCOUNT ON;

/* ========== 1) Parámetros ========== */
DECLARE @SolicitudId int = 0;              /* Id solicitud */
DECLARE @EmpresaMandanteId int = 0;
DECLARE @CampamentoId int = 0;
DECLARE @NombreHabitacion nvarchar(100) = N'HAB-11';  /* o NULL si usa @HabitacionId */
DECLARE @HabitacionId int = NULL;          /* ej. NULL y buscar por nombre */

/* ========== 2) Contexto solicitud (mismos datos que he_sp_solicitud_habitaciones_disponibles) ========== */
PRINT N'--- 2) Solicitud y parámetros al legado ---';

DECLARE @Grupo int, @EmpresaContratista int, @Desde datetime, @Hasta datetime;
DECLARE @ConTurno bit, @TurnoId int, @EstadoSol nvarchar(450);

SELECT
    @Grupo = s.AreaEmpresaSolicitanteId,
    @EmpresaContratista = a.EmpresaId,
    @Desde = s.FechaCheckIn,
    @Hasta = s.FechaCheckOut,
    @ConTurno = s.ConSistemaTurno,
    @TurnoId = s.TurnoId,
    @EstadoSol = s.Estado
FROM dbo.SolicitudesAlojamiento AS s
INNER JOIN dbo.AreasEmpresa AS a ON a.Id = s.AreaEmpresaSolicitanteId
WHERE s.Id = @SolicitudId
  AND s.EmpresaMandanteId = @EmpresaMandanteId
  AND s.CampamentoId = @CampamentoId;

IF @Grupo IS NULL
BEGIN
    RAISERROR(N'Solicitud no encontrada en mandante/campamento indicados.', 16, 1);
    RETURN;
END

SELECT
    @SolicitudId AS SolicitudId,
    @EstadoSol AS EstadoSolicitud,
    @Grupo AS AreaEmpresaSolicitanteId_Grupo,
    ae.Nombre AS GrupoNombre,
    @EmpresaContratista AS EmpresaContratistaId,
    e.Nombre AS EmpresaContratistaNombre,
    @Desde AS FechaCheckIn,
    @Hasta AS FechaCheckOut,
    @ConTurno AS ConSistemaTurno,
    @TurnoId AS TurnoId,
    t.Nombre AS TurnoNombre,
    t.DiasTrabajados,
    t.DiasLibres
FROM dbo.AreasEmpresa AS ae
INNER JOIN dbo.Empresas AS e ON e.Id = ae.EmpresaId
LEFT JOIN dbo.Turnos AS t ON t.Id = @TurnoId
WHERE ae.Id = @Grupo;

IF @Hasta IS NULL
    PRINT N'AVISO: FechaCheckOut NULL — el legado puede inferir checkout al generar (he_sp_solicitud_asegurar_periodo). Compare también simulando checkout.';

/* ========== 3) Habitación objetivo ========== */
PRINT N'--- 3) Habitación en catálogo ---';

IF @HabitacionId IS NULL AND @NombreHabitacion IS NOT NULL
    SELECT TOP 1 @HabitacionId = h.Id
    FROM dbo.Habitaciones AS h
    INNER JOIN dbo.Modulos AS m ON m.Id = h.ModuloId
    INNER JOIN dbo.Pabellones AS p ON p.Id = m.PabellonId
    WHERE p.CampamentoId = @CampamentoId
      AND h.Nombre = @NombreHabitacion
    ORDER BY h.Id;

SELECT
    h.Id AS HabitacionId,
    h.Nombre,
    h.Sexo,
    h.Estado AS EstadoHabitacion,
    h.IsActive,
    h.IsReservable,
    h.CantidadCamas AS CantidadCamasTabla,
    (SELECT COUNT(*) FROM dbo.Camas AS c WHERE c.HabitacionId = h.Id AND c.IsActive = 1) AS PlazasActivas,
    (SELECT COUNT(*) FROM dbo.Camas AS c WHERE c.HabitacionId = h.Id AND c.IsActive = 1 AND c.Habilitada = 1) AS PlazasHabilitadas,
    p.Nombre AS Pabellon,
    m.Nombre AS Modulo,
    p.CampamentoId
FROM dbo.Habitaciones AS h
INNER JOIN dbo.Modulos AS m ON m.Id = h.ModuloId
INNER JOIN dbo.Pabellones AS p ON p.Id = m.PabellonId
WHERE h.Id = @HabitacionId;

/* ========== 4) ¿Aparece en disponibles NewRest (wrapper)? ========== */
PRINT N'--- 4) Listado he_sp_solicitud_habitaciones_disponibles ---';

DECLARE @Disp TABLE (
    pabellonId int, pabellonName nvarchar(100), moduloId int, moduloName nvarchar(100),
    habitacionId int, habitacionName nvarchar(100), totalCamas int, sexo nvarchar(100),
    tipoInstalacion nvarchar(100), StandardHabitacion nvarchar(100),
    areaEmpresaContratista int, cantidadCamasAsignadas int, cantidadCamasDisponibles int);

INSERT INTO @Disp
EXEC dbo.he_sp_solicitud_habitaciones_disponibles
    @SolicitudId = @SolicitudId,
    @EmpresaMandanteId = @EmpresaMandanteId,
    @CampamentoId = @CampamentoId;

SELECT
    CASE WHEN EXISTS (SELECT 1 FROM @Disp WHERE habitacionId = @HabitacionId) THEN N'SÍ' ELSE N'NO' END AS HabitacionEnListadoDisponibles,
    d.*
FROM @Disp AS d
WHERE d.habitacionId = @HabitacionId;

IF NOT EXISTS (SELECT 1 FROM @Disp WHERE habitacionId = @HabitacionId)
    SELECT COUNT(*) AS TotalHabitacionesEnListado, SUM(cantidadCamasDisponibles) AS SumaCamasDisponibles
    FROM @Disp;

/* Muestra todas las disponibles (comentar TOP si necesita listado completo) */
SELECT TOP 50 * FROM @Disp ORDER BY pabellonName, moduloName, habitacionName;

/* ========== 4b) Grupo solicitante vs mandante (catálogo NewRest) ========== */
PRINT N'--- 4b) ¿El grupo de la solicitud está habilitado para el mandante? ---';

SELECT
    @Grupo AS AreaEmpresaSolicitanteId,
    @EmpresaContratista AS EmpresaIdDelArea,
    CASE WHEN EXISTS (
        SELECT 1 FROM dbo.EmpresasMandanteAreasEmpresaContratista AS rel
        WHERE rel.EmpresaMandanteId = @EmpresaMandanteId AND rel.AreaEmpresaContratistaId = @Grupo)
        THEN N'SÍ' ELSE N'NO — revisar EmpresasMandanteAreasEmpresaContratista'
    END AS GrupoEnMandante;

SELECT
    rel.EmpresaMandanteId,
    rel.AreaEmpresaContratistaId,
    a.Nombre AS AreaNombre,
    e.Nombre AS EmpresaNombre
FROM dbo.EmpresasMandanteAreasEmpresaContratista AS rel
INNER JOIN dbo.AreasEmpresa AS a ON a.Id = rel.AreaEmpresaContratistaId
INNER JOIN dbo.Empresas AS e ON e.Id = a.EmpresaId
WHERE rel.EmpresaMandanteId = @EmpresaMandanteId
  AND rel.AreaEmpresaContratistaId = @Grupo;

/* Parámetros exactos que NewRest pasa a HAB_ObtieneHabitacionesDisponiblesV2 */
SELECT
    @Grupo AS Param_grupoEmpresa,
    @EmpresaContratista AS Param_empresaContratista_legado_y_union,
    0 AS Param_empresaContratista_libre_uso_segunda_llamada,
    @Desde AS Param_fechaLlegada,
    @Hasta AS Param_fechaSalida,
    @EmpresaMandanteId AS Param_EmpresaMandante,
    @CampamentoId AS Param_Campamento,
    @SolicitudId AS Param_solicitudEmpresaId_si_aplica;

/* ========== 4c) Inventario físico vs listado legado (suele explicar «solo 1 habitación») ========== */
PRINT N'--- 4c) Inventario campamento vs filas devueltas por disponibles ---';

SELECT
    COUNT(*) AS HabitacionesActivasEnCampamento,
    SUM(CASE WHEN h.IsReservable = 1 THEN 1 ELSE 0 END) AS ConIsReservable1,
    SUM(CASE WHEN h.Sexo IN (N'F', N'M', N'O') THEN 1 ELSE 0 END) AS ConSexoCodificado
FROM dbo.Habitaciones AS h
INNER JOIN dbo.Modulos AS m ON m.Id = h.ModuloId
INNER JOIN dbo.Pabellones AS p ON p.Id = m.PabellonId
WHERE p.CampamentoId = @CampamentoId AND h.IsActive = 1;

SELECT
    (SELECT COUNT(*) FROM @Disp) AS HabitacionesEnListadoDisponibles,
    (SELECT COUNT(DISTINCT moduloId) FROM @Disp) AS ModulosDistintosEnListado,
    (SELECT COUNT(DISTINCT pabellonId) FROM @Disp) AS PabellonesDistintosEnListado,
    (SELECT SUM(cantidadCamasDisponibles) FROM @Disp) AS SumaCamasDisponiblesListado;

SELECT
  h.Sexo,
  COUNT(*) AS EnCatalogo,
  SUM(CASE WHEN h.IsReservable = 1 THEN 1 ELSE 0 END) AS Reservables
FROM dbo.Habitaciones h
INNER JOIN dbo.Modulos m ON m.Id = h.ModuloId
INNER JOIN dbo.Pabellones p ON p.Id = m.PabellonId
WHERE p.CampamentoId = @CampamentoId AND h.IsActive = 1
GROUP BY h.Sexo
ORDER BY h.Sexo;

SELECT
  d.sexo AS SexoListadoLegado,
  COUNT(*) AS Filas,
  SUM(d.cantidadCamasDisponibles) AS CamasDisponibles
FROM @Disp AS d
GROUP BY d.sexo
ORDER BY d.sexo;

PRINT N'Nota: columna areaEmpresaContratista en @Disp es lo que el legado asocia a cada fila; grupoEmpresa de la solicitud debe coincidir con las reglas internas del V2.';

SELECT DISTINCT areaEmpresaContratista, StandardHabitacion, sexo
FROM @Disp
ORDER BY areaEmpresaContratista, sexo;

/* ========== 5) Legado V2 — columnas del result set y línea ~125 si falla Msg 213 ========== */
PRINT N'--- 5) HAB_ObtieneHabitacionesDisponiblesV2 (legado) ---';

IF OBJECT_ID(N'dbo.HAB_ObtieneHabitacionesDisponiblesV2', N'P') IS NULL
    PRINT N'El procedimiento HAB_ObtieneHabitacionesDisponiblesV2 no existe en esta base.';
ELSE
BEGIN
    DECLARE @SqlLegado nvarchar(max) = N'EXEC dbo.HAB_ObtieneHabitacionesDisponiblesV2 '
        + N'@grupoEmpresa=' + CAST(@Grupo AS nvarchar(20)) + N','
        + N'@empresaContratista=0,'  /* mismo criterio que he_sp_solicitud_habitaciones_disponibles */
        + N'@modulo=0,@piso=0,@habitacion=0,'
        + N'@fechaLlegada=''' + CONVERT(nvarchar(30), @Desde, 126) + N''','
        + N'@fechaSalida=''' + CONVERT(nvarchar(30), ISNULL(@Hasta, @Desde), 126) + N''','
        + N'@EmpresaMandante=' + CAST(@EmpresaMandanteId AS nvarchar(20)) + N','
        + N'@Campamento=' + CAST(@CampamentoId AS nvarchar(20));

    IF EXISTS (
        SELECT 1
        FROM sys.parameters AS p
        WHERE p.object_id = OBJECT_ID(N'dbo.HAB_ObtieneHabitacionesDisponiblesV2', N'P')
          AND p.name = N'@solicitudEmpresaId')
        SET @SqlLegado = @SqlLegado + N',@solicitudEmpresaId=' + CAST(@SolicitudId AS nvarchar(20));

    PRINT N'Columnas que devuelve el legado (compare con tabla @Disp de la sección 4):';
    SELECT d.column_ordinal, d.name, d.system_type_name, d.max_length, d.is_nullable
    FROM sys.dm_exec_describe_first_result_set(@SqlLegado, NULL, 0) AS d
    WHERE d.error_message IS NULL
    ORDER BY d.column_ordinal;

    SELECT d.error_number, d.error_message
    FROM sys.dm_exec_describe_first_result_set(@SqlLegado, NULL, 0) AS d
    WHERE d.error_message IS NOT NULL;

    PRINT N'Contexto del error Msg 213 (INSERT interno en el SP, suele ser desfase de columnas con tablas/vistas legado):';
    ;WITH lineas AS (
        SELECT
            ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n,
            LTRIM(RTRIM(value)) AS linea
        FROM STRING_SPLIT(REPLACE(OBJECT_DEFINITION(OBJECT_ID(N'dbo.HAB_ObtieneHabitacionesDisponiblesV2')), CHAR(13), N''), CHAR(10))
    )
    SELECT n AS linea, linea AS texto
    FROM lineas
    WHERE n BETWEEN 118 AND 132
    ORDER BY n;

    PRINT N'Para ver filas sin INSERT…EXEC (evita segundo Msg 213 por tabla # desalineada), ejecute solo:';
    PRINT @SqlLegado;
    PRINT N'Luego filtre habitacionId = ' + ISNULL(CAST(@HabitacionId AS nvarchar(20)), N'NULL');
END

/* ========== 6) Pasajeros de ESTA solicitud con esa habitación (preasignación) ========== */
PRINT N'--- 6) Pasajeros solicitud con habitación asignada ---';

SELECT
    p.Id AS PasajeroSolicitudId,
    p.UsuarioPasajeroId,
    p.HabitacionId,
    h.Nombre AS HabitacionNombre,
    s.FechaCheckIn AS SolicitudCheckIn,
    s.FechaCheckOut AS SolicitudCheckOut
FROM dbo.PasajerosSolicitudAlojamiento AS p
INNER JOIN dbo.SolicitudesAlojamiento AS s ON s.Id = p.SolicitudAlojamientoId
LEFT JOIN dbo.Habitaciones AS h ON h.Id = p.HabitacionId
WHERE p.SolicitudAlojamientoId = @SolicitudId
  AND (@HabitacionId IS NULL OR p.HabitacionId = @HabitacionId);

/* ========== 7) Reservas activas/pendientes que solapan fechas de la solicitud ========== */
PRINT N'--- 7) Reservas en la habitación que solapan el período de la solicitud ---';

DECLARE @HastaEfectiva datetime = COALESCE(@Hasta, DATEADD(day, 30, @Desde));

SELECT
    r.Id AS ReservaId,
    r.Estado,
    r.FechaLlegada,
    r.FechaSalida,
    r.CheckIn,
    r.CheckOut,
    r.PasajeroId,
    r.SolicitudAlojamientoId,
    r.AreaEmpresaContratistaId
FROM dbo.Reservas AS r
WHERE r.HabitacionId = @HabitacionId
  AND r.CampamentoId = @CampamentoId
  AND r.Estado IN (N'A', N'P')
  AND r.FechaLlegada < @HastaEfectiva
  AND COALESCE(r.FechaSalida, r.CheckOut, DATEADD(day, 1, r.FechaLlegada)) > @Desde
ORDER BY r.FechaLlegada, r.Id;

/* ========== 8) Otras solicitudes pendientes con pasajeros en la misma habitación ========== */
PRINT N'--- 8) Otras solicitudes (pendientes) con asignación a la misma habitación ---';

SELECT
    s.Id AS SolicitudId,
    s.Estado,
    s.FechaCheckIn,
    s.FechaCheckOut,
    s.AreaEmpresaSolicitanteId,
    COUNT(*) AS PasajerosAsignados
FROM dbo.SolicitudesAlojamiento AS s
INNER JOIN dbo.PasajerosSolicitudAlojamiento AS p ON p.SolicitudAlojamientoId = s.Id
WHERE s.CampamentoId = @CampamentoId
  AND s.EmpresaMandanteId = @EmpresaMandanteId
  AND p.HabitacionId = @HabitacionId
  AND s.Id <> @SolicitudId
  AND s.Estado = N'P'
GROUP BY s.Id, s.Estado, s.FechaCheckIn, s.FechaCheckOut, s.AreaEmpresaSolicitanteId;

/* ========== 9) Resumen interpretación ========== */
PRINT N'--- 9) Resumen ---';
SELECT
    @HabitacionId AS HabitacionId,
    @NombreHabitacion AS NombreBuscado,
    CASE WHEN EXISTS (SELECT 1 FROM @Disp WHERE habitacionId = @HabitacionId AND cantidadCamasDisponibles > 0)
        THEN N'ASIGNABLE según listado NewRest (hay fila con camas > 0)'
        WHEN EXISTS (SELECT 1 FROM @Disp WHERE habitacionId = @HabitacionId)
        THEN N'En listado pero sin camas disponibles (cantidadCamasDisponibles = 0)'
        ELSE N'NO está en listado legado para este grupo/fechas/campamento — la UI mostrará aviso y generar fallará'
    END AS LecturaRapida;

GO