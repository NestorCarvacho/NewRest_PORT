/*
  Asigna Configuración → Campamentos y Pabellones a un perfil (MenusPerfil).
  Requiere 011_menu_config_campamentos.sql y 012_menu_config_pabellones.sql.
*/
SET NOCOUNT ON;

DECLARE @PerfilId int = 68;
DECLARE @Ahora datetime2 = SYSUTCDATETIME();
DECLARE @Usuario int = 1;

DECLARE @MenuCamp int = (SELECT TOP 1 Id FROM dbo.Menus WITH (NOLOCK) WHERE Link = N'/app/config/campamento' AND IsActive = 1);
DECLARE @MenuPab int = (SELECT TOP 1 Id FROM dbo.Menus WITH (NOLOCK) WHERE Link = N'/app/config/pabellones' AND IsActive = 1);

IF @MenuCamp IS NULL AND @MenuPab IS NULL
BEGIN
    RAISERROR(N'Faltan menús Campamentos/Pabellones. Ejecute 011 y 012.', 16, 1);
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
          AND h.Link IN (N'/app/config/campamento', N'/app/config/pabellones')
      );

IF @PadreConfig IS NULL
    SELECT TOP (1) @PadreConfig = m.Id
    FROM dbo.Menus AS m WITH (NOLOCK)
    WHERE m.IsActive = 1
      AND m.Ubicacion = N'nav'
      AND (m.Link LIKE N'%/config%' OR m.Nombre LIKE N'%Configur%')
    ORDER BY m.Id;

IF @PadreConfig IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.MenusPerfil WHERE PerfilId = @PerfilId AND MenuId = @PadreConfig)
    INSERT INTO dbo.MenusPerfil (PerfilId, MenuId, FechaCreacion, UsuarioCreacionId)
    VALUES (@PerfilId, @PadreConfig, @Ahora, @Usuario);

IF @MenuCamp IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.MenusPerfil WHERE PerfilId = @PerfilId AND MenuId = @MenuCamp)
    INSERT INTO dbo.MenusPerfil (PerfilId, MenuId, FechaCreacion, UsuarioCreacionId)
    VALUES (@PerfilId, @MenuCamp, @Ahora, @Usuario);

IF @MenuPab IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.MenusPerfil WHERE PerfilId = @PerfilId AND MenuId = @MenuPab)
    INSERT INTO dbo.MenusPerfil (PerfilId, MenuId, FechaCreacion, UsuarioCreacionId)
    VALUES (@PerfilId, @MenuPab, @Ahora, @Usuario);

SELECT @PerfilId AS PerfilId, @PadreConfig AS PadreConfigId, @MenuCamp AS MenuCampamentosId, @MenuPab AS MenuPabellonesId;
GO