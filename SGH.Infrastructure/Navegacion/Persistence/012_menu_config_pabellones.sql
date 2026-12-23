/*
  Menú Configuración → Pabellones (SGH 2.2.2).
  Ejecutar en HOTELDB. Asignar MenusPerfil según política del mandante.
*/

DECLARE @PadreConfig int;
SELECT TOP (1) @PadreConfig = m.Id
FROM dbo.Menus AS m WITH (NOLOCK)
WHERE m.IsActive = 1
  AND m.Ubicacion = N'nav'
  AND (m.Link LIKE N'%/config%' OR m.Nombre LIKE N'%Configur%')
ORDER BY m.Id;

IF @PadreConfig IS NULL
    SET @PadreConfig = 4;

DECLARE @Ahora datetime2 = SYSUTCDATETIME();
DECLARE @Usuario int = 1;

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Link = N'/app/config/pabellones' AND IsActive = 1)
BEGIN
    DECLARE @IdPab int = (SELECT ISNULL(MAX(Id), 0) + 1 FROM dbo.Menus);
    INSERT INTO dbo.Menus (Id, Nombre, Link, PadreId, Ubicacion, Orden, Icono, IsActive, FechaCreacion, UsuarioCreacionId)
    VALUES (@IdPab, N'Pabellones', N'/app/config/pabellones', @PadreConfig, N'side', 26, NULL, 1, @Ahora, @Usuario);
END

/* Ejemplo: perfil administración (Id = 1). Repetir para otros PerfilId según política. */
DECLARE @MenuPab int = (SELECT TOP 1 Id FROM dbo.Menus WHERE Link = N'/app/config/pabellones' AND IsActive = 1);

IF @PadreConfig IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.MenusPerfil WHERE PerfilId = 1 AND MenuId = @PadreConfig)
    INSERT INTO dbo.MenusPerfil (PerfilId, MenuId, FechaCreacion, UsuarioCreacionId)
    VALUES (1, @PadreConfig, @Ahora, @Usuario);

IF @MenuPab IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.MenusPerfil WHERE PerfilId = 1 AND MenuId = @MenuPab)
    INSERT INTO dbo.MenusPerfil (PerfilId, MenuId, FechaCreacion, UsuarioCreacionId)
    VALUES (1, @MenuPab, @Ahora, @Usuario);
GO