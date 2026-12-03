/*
  Menú Configuración → Tipos de módulo (SGH 2.2.3).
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

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Link = N'/app/config/tipomodulo' AND IsActive = 1)
BEGIN
    DECLARE @IdTipo int = (SELECT ISNULL(MAX(Id), 0) + 1 FROM dbo.Menus);
    INSERT INTO dbo.Menus (Id, Nombre, Link, PadreId, Ubicacion, Orden, Icono, IsActive, FechaCreacion, UsuarioCreacionId)
    VALUES (@IdTipo, N'Tipos de módulo', N'/app/config/tipomodulo', @PadreConfig, N'side', 26, NULL, 1, @Ahora, @Usuario);
END
GO