/*
  Menú Configuración → Listas maestras y Unidades de negocio (SGH 2.1).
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

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Link = N'/app/config/lista' AND IsActive = 1)
BEGIN
    DECLARE @IdLista int = (SELECT ISNULL(MAX(Id), 0) + 1 FROM dbo.Menus);
    INSERT INTO dbo.Menus (Id, Nombre, Link, PadreId, Ubicacion, Orden, Icono, IsActive, FechaCreacion, UsuarioCreacionId)
    VALUES (@IdLista, N'Listas', N'/app/config/lista', @PadreConfig, N'side', 20, NULL, 1, @Ahora, @Usuario);
END

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Link = N'/app/config/unidadesNegocio' AND IsActive = 1)
BEGIN
    DECLARE @IdUn int = (SELECT ISNULL(MAX(Id), 0) + 1 FROM dbo.Menus);
    INSERT INTO dbo.Menus (Id, Nombre, Link, PadreId, Ubicacion, Orden, Icono, IsActive, FechaCreacion, UsuarioCreacionId)
    VALUES (@IdUn, N'Unidades de negocio', N'/app/config/unidadesNegocio', @PadreConfig, N'side', 21, NULL, 1, @Ahora, @Usuario);
END
GO
