/*
  Asigna Configuración → Matriz de empresas a perfiles de administración (MenusPerfil).
  Requiere 010_menu_config_matriz_empresas.sql
  SGH 2.6
*/

SET NOCOUNT ON;

DECLARE @Ahora datetime2 = SYSUTCDATETIME();
DECLARE @Usuario int = 1;

DECLARE @MenuMatriz int = (SELECT TOP 1 Id FROM dbo.Menus WITH (NOLOCK) WHERE Link = N'/app/config/matrizempresas' AND IsActive = 1);

IF @MenuMatriz IS NULL
BEGIN
    RAISERROR(N'Falta menú Matriz de empresas. Ejecute 010_menu_config_matriz_empresas.sql', 16, 1);
    RETURN;
END

DECLARE @PadreConfig int;
SELECT TOP (1) @PadreConfig = p.Id
FROM dbo.Menus AS p WITH (NOLOCK)
WHERE p.IsActive = 1
  AND p.Ubicacion = N'nav'
  AND EXISTS (
        SELECT 1
        FROM dbo.Menus AS h WITH (NOLOCK)
        WHERE h.PadreId = p.Id
          AND h.IsActive = 1
          AND h.Link = N'/app/config/matrizempresas'
      );

IF @PadreConfig IS NULL
    SELECT TOP (1) @PadreConfig = m.Id
    FROM dbo.Menus AS m WITH (NOLOCK)
    WHERE m.IsActive = 1
      AND m.Ubicacion = N'nav'
      AND (m.Link LIKE N'%/config%' OR m.Nombre LIKE N'%Configur%')
    ORDER BY m.Id;

-- Asignar a todos los perfiles no-pasajero (perfiles administrativos)
INSERT INTO dbo.MenusPerfil (PerfilId, MenuId, FechaCreacion, UsuarioCreacionId)
SELECT
    prf.Id,
    CASE
        WHEN @PadreConfig IS NOT NULL THEN @PadreConfig
        ELSE 4
    END AS MenuId,
    @Ahora,
    @Usuario
FROM dbo.Perfiles AS prf WITH (NOLOCK)
WHERE prf.IsActive = 1
  AND prf.Id <> 5  -- Excluir perfil pasajero (típicamente Id 5)
  AND NOT EXISTS (SELECT 1 FROM dbo.MenusPerfil WHERE PerfilId = prf.Id AND MenuId = @PadreConfig)
  AND @PadreConfig IS NOT NULL;

INSERT INTO dbo.MenusPerfil (PerfilId, MenuId, FechaCreacion, UsuarioCreacionId)
SELECT
    prf.Id,
    @MenuMatriz,
    @Ahora,
    @Usuario
FROM dbo.Perfiles AS prf WITH (NOLOCK)
WHERE prf.IsActive = 1
  AND prf.Id <> 5  -- Excluir perfil pasajero
  AND NOT EXISTS (SELECT 1 FROM dbo.MenusPerfil WHERE PerfilId = prf.Id AND MenuId = @MenuMatriz);

SELECT 
    @MenuMatriz AS MenuMatrizId,
    @PadreConfig AS PadreConfigId,
    COUNT(DISTINCT mp.PerfilId) AS PerfilesAsignados
FROM dbo.MenusPerfil AS mp WITH (NOLOCK)
WHERE mp.MenuId = @MenuMatriz;
GO
