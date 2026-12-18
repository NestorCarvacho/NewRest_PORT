/*
  Goldfield / mandante 4601: ¿qué grupos empresa tienen usuarios utilizables
  para solicitud/reserva (perfil pasajero)?

  Ejecutar en HOTELDB. Ajuste @CampamentoId si solo le interesa un campamento.
*/
SET NOCOUNT ON;

DECLARE @EmpresaMandanteId int = 4601;
DECLARE @CampamentoId int = 0;  /* 0 = todos los campamentos del mandante */

PRINT N'--- Mandante ---';
SELECT e.Id, e.Nombre, e.MineraId, NULLIF(LTRIM(RTRIM(e.Email)), N'') AS Email
FROM dbo.Empresas AS e WITH (NOLOCK)
WHERE e.Id = @EmpresaMandanteId;

PRINT N'--- Campamentos del mandante ---';
SELECT c.Id, c.Nombre, NULLIF(LTRIM(RTRIM(c.Email)), N'') AS Email
FROM dbo.Campamentos AS c WITH (NOLOCK)
WHERE c.EmpresaMandanteId = @EmpresaMandanteId
  AND (@CampamentoId = 0 OR c.Id = @CampamentoId)
ORDER BY c.Nombre;

PRINT N'--- Grupos (áreas) vinculados al mandante (catálogo solicitud/reserva) ---';
SELECT
    a.Id AS GrupoEmpresaId,
    a.Nombre + N' - ' + e.Nombre AS GrupoEtiqueta,
    a.EmpresaId AS EmpresaContratistaId,
    e.Nombre AS EmpresaContratista,
    a.TurnoId
FROM dbo.EmpresasMandanteAreasEmpresaContratista AS rel WITH (NOLOCK)
INNER JOIN dbo.AreasEmpresa AS a WITH (NOLOCK) ON a.Id = rel.AreaEmpresaContratistaId
INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = a.EmpresaId
WHERE rel.EmpresaMandanteId = @EmpresaMandanteId
ORDER BY GrupoEtiqueta;

PRINT N'--- Pasajeros elegibles por grupo (misma regla que he_sp_solicitud_guardar_pasajero) ---';
SELECT
    a.Id AS GrupoEmpresaId,
    a.Nombre + N' - ' + e.Nombre AS GrupoEtiqueta,
    COUNT(*) AS CantidadUsuariosPasajero
FROM dbo.EmpresasMandanteAreasEmpresaContratista AS rel WITH (NOLOCK)
INNER JOIN dbo.AreasEmpresa AS a WITH (NOLOCK) ON a.Id = rel.AreaEmpresaContratistaId
INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = a.EmpresaId
INNER JOIN dbo.Usuarios AS u WITH (NOLOCK)
    ON u.EmpresaMandanteId = @EmpresaMandanteId
   AND u.AreaEmpresaContratistaId = a.Id
   AND u.IsActive = 1
   AND LTRIM(RTRIM(ISNULL(u.Rut, N''))) <> N''
   AND (
        u.PerfilId = 2
        OR EXISTS (
            SELECT 1
            FROM dbo.PerfilesUsuario AS pu WITH (NOLOCK)
            WHERE pu.UsuarioId = u.Id
              AND pu.EmpresaMandanteId = u.EmpresaMandanteId
              AND pu.PerfilId = 2))
WHERE rel.EmpresaMandanteId = @EmpresaMandanteId
GROUP BY a.Id, a.Nombre, e.Nombre
ORDER BY CantidadUsuariosPasajero DESC, GrupoEtiqueta;

PRINT N'--- Grupos SIN pasajeros elegibles (catálogo vacío en solicitud) ---';
SELECT
    a.Id AS GrupoEmpresaId,
    a.Nombre + N' - ' + e.Nombre AS GrupoEtiqueta
FROM dbo.EmpresasMandanteAreasEmpresaContratista AS rel WITH (NOLOCK)
INNER JOIN dbo.AreasEmpresa AS a WITH (NOLOCK) ON a.Id = rel.AreaEmpresaContratistaId
INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = a.EmpresaId
WHERE rel.EmpresaMandanteId = @EmpresaMandanteId
  AND NOT EXISTS (
      SELECT 1
      FROM dbo.Usuarios AS u WITH (NOLOCK)
      WHERE u.EmpresaMandanteId = @EmpresaMandanteId
        AND u.AreaEmpresaContratistaId = a.Id
        AND u.IsActive = 1
        AND LTRIM(RTRIM(ISNULL(u.Rut, N''))) <> N''
        AND (
             u.PerfilId = 2
             OR EXISTS (
                 SELECT 1 FROM dbo.PerfilesUsuario AS pu WITH (NOLOCK)
                 WHERE pu.UsuarioId = u.Id AND pu.EmpresaMandanteId = u.EmpresaMandanteId AND pu.PerfilId = 2)))
ORDER BY GrupoEtiqueta;

PRINT N'--- Usuarios activos del mandante SIN grupo o con grupo no vinculado al mandante ---';
SELECT
    u.Id,
    u.Rut,
    LTRIM(RTRIM(u.Nombre + N' ' + u.Apellidos)) AS Nombre,
    u.AreaEmpresaContratistaId,
    u.PerfilId
FROM dbo.Usuarios AS u WITH (NOLOCK)
WHERE u.EmpresaMandanteId = @EmpresaMandanteId
  AND u.IsActive = 1
  AND (
      u.AreaEmpresaContratistaId IS NULL
      OR NOT EXISTS (
          SELECT 1
          FROM dbo.EmpresasMandanteAreasEmpresaContratista AS rel WITH (NOLOCK)
          WHERE rel.EmpresaMandanteId = @EmpresaMandanteId
            AND rel.AreaEmpresaContratistaId = u.AreaEmpresaContratistaId))
ORDER BY u.Id;

/* Opcional: listado legado USU_ObtieneUsuarios por grupo (si existe en HOTELDB) */
IF OBJECT_ID(N'dbo.USU_ObtieneUsuarios', N'P') IS NOT NULL
BEGIN
    PRINT N'--- Comparación legado USU_ObtieneUsuarios (perfil=2) por grupo ---';
    DECLARE @Grupo int;
    DECLARE cr CURSOR LOCAL FAST_FORWARD FOR
        SELECT a.Id
        FROM dbo.EmpresasMandanteAreasEmpresaContratista AS rel
        INNER JOIN dbo.AreasEmpresa AS a ON a.Id = rel.AreaEmpresaContratistaId
        WHERE rel.EmpresaMandanteId = @EmpresaMandanteId
        ORDER BY a.Id;
    OPEN cr;
    FETCH NEXT FROM cr INTO @Grupo;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        DECLARE @Cnt int;
        CREATE TABLE #u (Id int, Nombre nvarchar(200), Apellidos nvarchar(200));
        INSERT INTO #u
        EXEC dbo.USU_ObtieneUsuarios
            @perfil = 2,
            @empresaMandante = @EmpresaMandanteId,
            @empresaContratista = @Grupo,
            @rut = N'',
            @nombre = N'',
            @apellidos = N'',
            @cargo = N'',
            @activo = 1,
            @origen = N'standard';
        SELECT @Cnt = COUNT(*) FROM #u;
        SELECT @Grupo AS GrupoEmpresaId, @Cnt AS Cantidad_USU_ObtieneUsuarios;
        DROP TABLE #u;
        FETCH NEXT FROM cr INTO @Grupo;
    END
    CLOSE cr;
    DEALLOCATE cr;
END
ELSE
    PRINT N'USU_ObtieneUsuarios no está en esta base; use el conteo por Usuarios arriba.';