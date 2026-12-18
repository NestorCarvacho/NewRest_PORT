CREATE OR ALTER PROCEDURE dbo.he_sp_crear_indice_si_no_existe
    @Esquema sysname = N'dbo',
    @Tabla sysname,
    @Indice sysname,
    @SqlCreacion nvarchar(max)
AS
BEGIN
    --======================================================
    --  description: Ejecuta DDL de índice solo si @Indice no existe en @Esquema.@Tabla.
    --  Uso: pasar el CREATE INDEX completo en @SqlCreacion (incluye nombre del índice).
    --======================================================
    SET NOCOUNT ON;

    IF @Tabla IS NULL OR @Indice IS NULL OR @SqlCreacion IS NULL OR LTRIM(RTRIM(@SqlCreacion)) = N''
        RETURN;

    IF NOT EXISTS (
        SELECT 1
        FROM sys.indexes AS i
        INNER JOIN sys.tables AS t ON t.object_id = i.object_id
        INNER JOIN sys.schemas AS s ON s.schema_id = t.schema_id
        WHERE i.name = @Indice
          AND t.name = @Tabla
          AND s.name = @Esquema
    )
        EXEC sys.sp_executesql @SqlCreacion;
END
GO