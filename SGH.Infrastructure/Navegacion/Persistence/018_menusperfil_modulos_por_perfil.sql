/*
  SGH 2.2.4 — MenusPerfil Módulos físicos.
  Ejecutar en HOTELDB tras 017_menu_config_modulos.sql. Ajustar @PerfilId.
*/
SET NOCOUNT ON;

DECLARE @PerfilId int = 68;
DECLARE @Ahora datetime2 = SYSUTCDATETIME();
DECLARE @Usuario int = 1;

DECLARE @MenuMod int = (SELECT TOP 1 Id FROM dbo.Menus WITH (NOLOCK) WHERE Link = N'/app/config/modulo' AND IsActive = 1);

IF @MenuMod IS NULL
BEGIN
    RAISERROR(N'Falta menú Módulos. Ejecute 017_menu_config_modulos.sql.', 16, 1);
    RETURN;
END

IF NOT EXISTS (SELECT 1 FROM dbo.MenusPerfil WHERE PerfilId = @PerfilId AND MenuId = @MenuMod)
    INSERT INTO dbo.MenusPerfil (PerfilId, MenuId, FechaCreacion, UsuarioCreacionId)
    VALUES (@PerfilId, @MenuMod, @Ahora, @Usuario);

SELECT @PerfilId AS PerfilId, @MenuMod AS MenuModulosId;
GO