/*
  Semilla IdTabla 3 — Tipos de Empresa (HOTELDB).
  Necesario para MidEmpresas opción catalogo y combo Tipo en la UI.

  Ajustar @Minera y columnas de auditoría según el esquema real de dbo.Listas
  (validar con: EXEC sp_help 'dbo.Listas').

  Referencia as-is (export listas-hotldb-idtabla-resumen):
    Cabecera  Valor1=0   Tipos de Empresa
    Detalle   A          Mandante/Contratista
    Detalle   C          Contratista
    Detalle   M          Mandante
*/
SET NOCOUNT ON;

DECLARE @Minera int = 1;      -- cambiar por minera operativa
DECLARE @Usuario int = 1;     -- usuario técnico
DECLARE @Ahora datetime2 = SYSUTCDATETIME();

IF NOT EXISTS (
    SELECT 1 FROM dbo.Listas WITH (NOLOCK)
    WHERE IdTabla = 3 AND MineraId = @Minera AND Tipo = N'Cabecera')
BEGIN
    INSERT INTO dbo.Listas (IdTabla, Tipo, Descripcion, Valor1, Orden, MineraId, IsEditable, IsActive,
        FechaCreacion, UsuarioCreacionId, FechaEdicion, UsuarioEdicionId)
    VALUES (3, N'Cabecera', N'Tipos de Empresa', N'0', 0, @Minera, 0, 1,
        @Ahora, @Usuario, @Ahora, @Usuario);
END;

IF NOT EXISTS (
    SELECT 1 FROM dbo.Listas WITH (NOLOCK)
    WHERE IdTabla = 3 AND MineraId = @Minera AND Tipo = N'Detalle' AND Valor1 = N'A')
BEGIN
    INSERT INTO dbo.Listas (IdTabla, Tipo, Descripcion, Valor1, Orden, MineraId, IsEditable, IsActive,
        FechaCreacion, UsuarioCreacionId, FechaEdicion, UsuarioEdicionId)
    VALUES (3, N'Detalle', N'Mandante/Contratista', N'A', 0, @Minera, 0, 1,
        @Ahora, @Usuario, @Ahora, @Usuario);
END;

IF NOT EXISTS (
    SELECT 1 FROM dbo.Listas WITH (NOLOCK)
    WHERE IdTabla = 3 AND MineraId = @Minera AND Tipo = N'Detalle' AND Valor1 = N'C')
BEGIN
    INSERT INTO dbo.Listas (IdTabla, Tipo, Descripcion, Valor1, Orden, MineraId, IsEditable, IsActive,
        FechaCreacion, UsuarioCreacionId, FechaEdicion, UsuarioEdicionId)
    VALUES (3, N'Detalle', N'Contratista', N'C', 0, @Minera, 0, 1,
        @Ahora, @Usuario, @Ahora, @Usuario);
END;

IF NOT EXISTS (
    SELECT 1 FROM dbo.Listas WITH (NOLOCK)
    WHERE IdTabla = 3 AND MineraId = @Minera AND Tipo = N'Detalle' AND Valor1 = N'M')
BEGIN
    INSERT INTO dbo.Listas (IdTabla, Tipo, Descripcion, Valor1, Orden, MineraId, IsEditable, IsActive,
        FechaCreacion, UsuarioCreacionId, FechaEdicion, UsuarioEdicionId)
    VALUES (3, N'Detalle', N'Mandante', N'M', 0, @Minera, 0, 1,
        @Ahora, @Usuario, @Ahora, @Usuario);
END;

-- Verificación
EXEC dbo.LIS_ObtenerListasPorMinera @Minera = @Minera, @IdTabla = 3;