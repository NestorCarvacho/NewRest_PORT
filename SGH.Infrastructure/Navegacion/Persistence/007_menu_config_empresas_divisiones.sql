/*
  Menú Configuración → Empresas y Divisiones (SGH 2.1.2 / 2.1.4b).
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

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Link = N'/app/config/empresa' AND IsActive = 1)
BEGIN
    DECLARE @IdEmp int = (SELECT ISNULL(MAX(Id), 0) + 1 FROM dbo.Menus);
    INSERT INTO dbo.Menus (Id, Nombre, Link, PadreId, Ubicacion, Orden, Icono, IsActive, FechaCreacion, UsuarioCreacionId)
    VALUES (@IdEmp, N'Empresas', N'/app/config/empresa', @PadreConfig, N'side', 22, NULL, 1, @Ahora, @Usuario);
END

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Link = N'/app/config/divisiones' AND IsActive = 1)
BEGIN
    DECLARE @IdDiv int = (SELECT ISNULL(MAX(Id), 0) + 1 FROM dbo.Menus);
    INSERT INTO dbo.Menus (Id, Nombre, Link, PadreId, Ubicacion, Orden, Icono, IsActive, FechaCreacion, UsuarioCreacionId)
    VALUES (@IdDiv, N'Divisiones', N'/app/config/divisiones', @PadreConfig, N'side', 23, NULL, 1, @Ahora, @Usuario);
END
GO
