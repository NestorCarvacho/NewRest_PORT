/*
  Compara listados de habitaciones para dos solicitudes (ej. 86212 vs 86213).
  Ejecutar en HOTELDB tras desplegar 005_sp_habitaciones_solicitud.sql.

  Si los conjuntos de habitacionId son iguales, revisar:
    - Mismo CampamentoId y mismas fechas en SolicitudesAlojamiento
    - Distinto AreaEmpresaSolicitanteId / EmpresaId en AreasEmpresa
  Si difieren grupo/fechas y siguen iguales, el SP antiguo (solo @empresaContratista=0) era la causa.
*/
SET NOCOUNT ON;

DECLARE @A int = 86212;
DECLARE @B int = 86213;

PRINT N'--- Contexto solicitudes ---';
SELECT s.Id, s.Estado, s.CampamentoId, c.Nombre AS Campamento,
       s.AreaEmpresaSolicitanteId, ae.Nombre AS GrupoEmpresa, ae.EmpresaId,
       s.FechaCheckIn, s.FechaCheckOut
FROM dbo.SolicitudesAlojamiento s
INNER JOIN dbo.AreasEmpresa ae ON ae.Id = s.AreaEmpresaSolicitanteId
LEFT JOIN dbo.Campamentos c ON c.Id = s.CampamentoId
WHERE s.Id IN (@A, @B);

DECLARE @EmpresaMandanteId int, @CampamentoId int;

SELECT @EmpresaMandanteId = s.EmpresaMandanteId, @CampamentoId = s.CampamentoId
FROM dbo.SolicitudesAlojamiento s WHERE s.Id = @A;

IF @EmpresaMandanteId IS NULL
BEGIN
    RAISERROR(N'No existe solicitud %d.', 16, 1, @A);
    RETURN;
END

DECLARE @DispA TABLE (habitacionId int PRIMARY KEY, habitacionName nvarchar(100), areaEmpresaContratista int, cantidadCamasDisponibles int);
DECLARE @DispB TABLE (habitacionId int PRIMARY KEY, habitacionName nvarchar(100), areaEmpresaContratista int, cantidadCamasDisponibles int);

INSERT INTO @DispA (habitacionId, habitacionName, areaEmpresaContratista, cantidadCamasDisponibles)
EXEC dbo.he_sp_solicitud_habitaciones_disponibles @A, @EmpresaMandanteId, @CampamentoId;

INSERT INTO @DispB (habitacionId, habitacionName, areaEmpresaContratista, cantidadCamasDisponibles)
EXEC dbo.he_sp_solicitud_habitaciones_disponibles @B, @EmpresaMandanteId, @CampamentoId;

PRINT N'--- Conteo ---';
SELECT @A AS SolicitudId, COUNT(*) AS Habitaciones FROM @DispA
UNION ALL
SELECT @B, COUNT(*) FROM @DispB;

PRINT N'--- Solo en ' + CAST(@A AS nvarchar(20)) + N' ---';
SELECT a.* FROM @DispA a
WHERE NOT EXISTS (SELECT 1 FROM @DispB b WHERE b.habitacionId = a.habitacionId);

PRINT N'--- Solo en ' + CAST(@B AS nvarchar(20)) + N' ---';
SELECT b.* FROM @DispB b
WHERE NOT EXISTS (SELECT 1 FROM @DispA a WHERE a.habitacionId = b.habitacionId);

PRINT N'--- En ambas (mismo habitacionId) ---';
SELECT a.habitacionId, a.habitacionName,
       a.areaEmpresaContratista AS areaGrupo_A, b.areaEmpresaContratista AS areaGrupo_B,
       a.cantidadCamasDisponibles AS camas_A, b.cantidadCamasDisponibles AS camas_B
FROM @DispA a
INNER JOIN @DispB b ON b.habitacionId = a.habitacionId
ORDER BY a.habitacionName;