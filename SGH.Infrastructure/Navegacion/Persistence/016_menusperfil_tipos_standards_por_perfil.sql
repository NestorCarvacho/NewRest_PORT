/*
  Asigna Configuración → Tipos de módulo y Estándares de habitación a un perfil (MenusPerfil).
  Requiere 014_menu_config_tipos_modulo.sql y 015_menu_config_standards_habitacion.sql.
*/
SET NOCOUNT ON;

DECLARE @PerfilId int = 68;
DECLARE @Ahora datetime2 = SYSUTCDATETIME();
DECLARE @Usuario int = 1;

DECLARE @MenuTipo int = (SELECT TOP 1 Id FROM dbo.Menus WITH (NOLOCK) WHERE Link = N'/app/config/tipomodulo' AND IsActive = 1);
DECLARE @MenuStd int = (SELECT TOP 1 Id FROM dbo.Menus WITH (NOLOCK) WHERE Link = N'/app/config/standardhabitacion' AND IsActive = 1);

IF @MenuTipo IS NULL AND @MenuStd IS NULL
BEGIN
    RAISERROR(N'Faltan menús TiposModulo/Standards. Ejecute 014 y 015.', 16, 1);
    RETURN;
END

IF @MenuTipo IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.MenusPerfil WHERE PerfilId = @PerfilId AND MenuId = @MenuTipo)
    INSERT INTO dbo.MenusPerfil (PerfilId, MenuId, FechaCreacion, UsuarioCreacionId)
    VALUES (@PerfilId, @MenuTipo, @Ahora, @Usuario);

IF @MenuStd IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.MenusPerfil WHERE PerfilId = @PerfilId AND MenuId = @MenuStd)
    INSERT INTO dbo.MenusPerfil (PerfilId, MenuId, FechaCreacion, UsuarioCreacionId)
    VALUES (@PerfilId, @MenuStd, @Ahora, @Usuario);

SELECT @PerfilId AS PerfilId, @MenuTipo AS MenuTiposModuloId, @MenuStd AS MenuStandardsHabitacionId;
GO