/* SGH 2.5 inventory workflow wrappers. Deploy to HOTELDB before enabling the module. */
SET NOCOUNT ON;
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_item_inventario_listar
    @EmpresaMandanteId int, @StandardHabitacionId int, @IncluirInactivos bit = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Nombre, IsActive
    FROM dbo.ItemsInventario
    WHERE EmpresaMandanteId = @EmpresaMandanteId
      AND StandardHabitacionId = @StandardHabitacionId
      AND (@IncluirInactivos = 1 OR IsActive = 1)
    ORDER BY Nombre, Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_item_inventario_guardar
    @Id int, @Nombre nvarchar(50), @EmpresaMandanteId int, @StandardHabitacionId int, @UsuarioId int, @IsActive bit
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.StandardsHabitacion WHERE Id = @StandardHabitacionId AND EmpresaMandanteId = @EmpresaMandanteId)
    BEGIN SELECT CAST(0 AS bit) AS Resultado, N'El estándar no pertenece a la empresa de sesión.' AS Mensaje, 0 AS Id; RETURN; END;
    IF NULLIF(LTRIM(RTRIM(@Nombre)), N'') IS NULL
    BEGIN SELECT CAST(0 AS bit) AS Resultado, N'Ingrese el nombre del ítem.' AS Mensaje, 0 AS Id; RETURN; END;
    IF @Id = 0
    BEGIN
        INSERT dbo.ItemsInventario
            (Nombre, EmpresaMandanteId, StandardHabitacionId, IsActive, FechaCreacion, UsuarioCreacionId)
        VALUES
            (LTRIM(RTRIM(@Nombre)), @EmpresaMandanteId, @StandardHabitacionId, @IsActive, SYSUTCDATETIME(), @UsuarioId);
        SELECT CAST(1 AS bit) AS Resultado, N'Ítem guardado.' AS Mensaje, CONVERT(int, SCOPE_IDENTITY()) AS Id;
        RETURN;
    END;
    UPDATE dbo.ItemsInventario
    SET Nombre = LTRIM(RTRIM(@Nombre)), IsActive = @IsActive,
        UsuarioActualizacionId = @UsuarioId, FechaActualizacion = SYSUTCDATETIME()
    WHERE Id = @Id AND EmpresaMandanteId = @EmpresaMandanteId AND StandardHabitacionId = @StandardHabitacionId;
    DECLARE @Filas int = @@ROWCOUNT;
    SELECT CAST(IIF(@Filas = 1, 1, 0) AS bit) AS Resultado,
           IIF(@Filas = 1, N'Ítem actualizado.', N'No se encontró el ítem.') AS Mensaje, @Id AS Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_item_inventario_eliminar
    @Id int, @EmpresaMandanteId int, @StandardHabitacionId int
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DELETE FROM dbo.ItemsInventario
        WHERE Id = @Id AND EmpresaMandanteId = @EmpresaMandanteId AND StandardHabitacionId = @StandardHabitacionId;
        IF @@ROWCOUNT = 1
            SELECT CAST(1 AS bit) AS Resultado, N'Ítem eliminado.' AS Mensaje, @Id AS Id;
        ELSE
            SELECT CAST(0 AS bit) AS Resultado, N'No se encontró el ítem.' AS Mensaje, 0 AS Id;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 547
            SELECT CAST(0 AS bit) AS Resultado, N'El ítem está asociado a inventarios y no se puede eliminar.' AS Mensaje, 0 AS Id;
        ELSE
            THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_inventario_habitacion_qr
    @HabitacionId int, @CampamentoId int, @EmpresaMandanteId int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT h.Id, h.Nombre AS Habitacion, p.Nombre AS Modulo, m.Nombre AS Piso,
           h.StandardHabitacionId
    FROM dbo.Habitaciones h
    INNER JOIN dbo.Modulos m ON m.Id = h.ModuloId
    INNER JOIN dbo.Pabellones p ON p.Id = m.PabellonId
    INNER JOIN dbo.Campamentos c ON c.Id = p.CampamentoId
    INNER JOIN dbo.TiposInstalacion ti ON ti.Id = h.TipoInstalacionId
    WHERE h.Id = @HabitacionId AND h.IsActive = 1 AND p.CampamentoId = @CampamentoId
      AND c.EmpresaMandanteId = @EmpresaMandanteId
      AND h.StandardHabitacionId IS NOT NULL AND h.StandardHabitacionId > 0
      AND ti.Nombre = N'Alojamiento';
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_inventario_listar
    @CampamentoId int, @ModuloId int = NULL, @PisoId int = NULL,
    @HabitacionId int = NULL, @Fecha date = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT i.Id, h.Id AS HabitacionId, h.Nombre AS Habitacion, i.FechaCreacion AS Fecha,
           CAST(i.UsuarioCreacionId AS nvarchar(30)) AS Usuario
    FROM dbo.InventariosHabitacion i
    INNER JOIN dbo.Habitaciones h ON h.Id = i.HabitacionId
    INNER JOIN dbo.Modulos m ON m.Id = h.ModuloId
    INNER JOIN dbo.Pabellones p ON p.Id = m.PabellonId
    WHERE p.CampamentoId = @CampamentoId
      AND (@ModuloId IS NULL OR p.Id = @ModuloId)
      AND (@PisoId IS NULL OR m.Id = @PisoId)
      AND (@HabitacionId IS NULL OR h.Id = @HabitacionId)
      AND (@Fecha IS NULL OR CAST(i.FechaCreacion AS date) = @Fecha)
    ORDER BY i.FechaCreacion DESC, i.Id DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_inventario_mis_listar
    @CampamentoId int, @UsuarioId int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT i.Id, h.Id AS HabitacionId, h.Nombre AS Habitacion, i.FechaCreacion AS Fecha,
           CAST(i.UsuarioCreacionId AS nvarchar(30)) AS Usuario
    FROM dbo.InventariosHabitacion i
    INNER JOIN dbo.Habitaciones h ON h.Id = i.HabitacionId
    INNER JOIN dbo.Modulos m ON m.Id = h.ModuloId
    INNER JOIN dbo.Pabellones p ON p.Id = m.PabellonId
    WHERE p.CampamentoId = @CampamentoId AND i.UsuarioCreacionId = @UsuarioId
    ORDER BY i.FechaCreacion DESC, i.Id DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_inventario_obtener
    @Id int, @CampamentoId int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT i.Id, h.Id AS HabitacionId, h.Nombre AS Habitacion, i.FechaCreacion AS Fecha,
           CAST(i.UsuarioCreacionId AS nvarchar(30)) AS Usuario
    FROM dbo.InventariosHabitacion i
    INNER JOIN dbo.Habitaciones h ON h.Id = i.HabitacionId
    INNER JOIN dbo.Modulos m ON m.Id = h.ModuloId
    INNER JOIN dbo.Pabellones p ON p.Id = m.PabellonId
    WHERE i.Id = @Id AND p.CampamentoId = @CampamentoId;

    SELECT d.ItemInventarioId, it.Nombre, d.Valor, d.Observacion
    FROM dbo.DetalleInventariosHabitacion d
    INNER JOIN dbo.ItemsInventario it ON it.Id = d.ItemInventarioId
    WHERE d.InventarioHabitacionId = @Id
    ORDER BY it.Nombre;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_inventario_guardar
    @Id int, @UsuarioId int, @CampamentoId int, @EmpresaMandanteId int,
    @HabitacionId int, @Fecha datetime2, @DetalleJson nvarchar(max)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @EsActualizacion bit = IIF(@Id > 0, 1, 0);
    IF NOT EXISTS (
        SELECT 1 FROM dbo.Habitaciones h
        JOIN dbo.Modulos m ON m.Id = h.ModuloId
        JOIN dbo.Pabellones p ON p.Id = m.PabellonId
        JOIN dbo.Campamentos c ON c.Id = p.CampamentoId
        WHERE h.Id = @HabitacionId AND p.CampamentoId = @CampamentoId
          AND c.EmpresaMandanteId = @EmpresaMandanteId AND h.IsActive = 1
    )
    BEGIN SELECT CAST(0 AS bit) AS Resultado, N'La habitación no pertenece al alcance de sesión.' AS Mensaje, 0 AS Id; RETURN; END;

    IF @EsActualizacion = 1 AND NOT EXISTS (
        SELECT 1 FROM dbo.InventariosHabitacion i
        JOIN dbo.Habitaciones h ON h.Id = i.HabitacionId
        JOIN dbo.Modulos m ON m.Id = h.ModuloId
        JOIN dbo.Pabellones p ON p.Id = m.PabellonId
        JOIN dbo.Campamentos c ON c.Id = p.CampamentoId
        WHERE i.Id = @Id AND h.Id = @HabitacionId
          AND p.CampamentoId = @CampamentoId AND c.EmpresaMandanteId = @EmpresaMandanteId
    )
    BEGIN SELECT CAST(0 AS bit) AS Resultado, N'El inventario no pertenece al alcance de sesión o a la habitación.' AS Mensaje, 0 AS Id; RETURN; END;

    BEGIN TRY
        IF ISJSON(@DetalleJson) <> 1
            THROW 50002, 'El detalle del inventario no tiene un formato válido.', 1;
        IF NOT EXISTS (SELECT 1 FROM OPENJSON(@DetalleJson))
            THROW 50001, 'No se seleccionaron ítems del inventario.', 1;
        IF EXISTS (
            SELECT ItemInventarioId
            FROM OPENJSON(@DetalleJson) WITH (ItemInventarioId int '$.ItemInventarioId')
            GROUP BY ItemInventarioId
            HAVING COUNT(*) > 1
        )
            THROW 50004, 'El detalle contiene ítems repetidos.', 1;
        IF EXISTS (
            SELECT 1
            FROM OPENJSON(@DetalleJson)
            WITH (ItemInventarioId int '$.ItemInventarioId', Observacion nvarchar(max) '$.Observacion') j
            LEFT JOIN dbo.ItemsInventario i
              ON i.Id = j.ItemInventarioId
             AND i.EmpresaMandanteId = @EmpresaMandanteId
             AND i.StandardHabitacionId = (SELECT StandardHabitacionId FROM dbo.Habitaciones WHERE Id = @HabitacionId)
             AND (i.IsActive = 1 OR (
                 @EsActualizacion = 1
                 AND EXISTS (
                     SELECT 1 FROM dbo.DetalleInventariosHabitacion existente
                     WHERE existente.InventarioHabitacionId = @Id
                       AND existente.ItemInventarioId = i.Id
                 )
             ))
            WHERE i.Id IS NULL OR LEN(j.Observacion) > 200
        )
            THROW 50003, 'El detalle incluye ítems fuera del catálogo activo de la habitación o una observación demasiado larga.', 1;
        BEGIN TRANSACTION;
        IF @EsActualizacion = 0
        BEGIN
            INSERT dbo.InventariosHabitacion (HabitacionId, FechaCreacion, UsuarioCreacionId)
            VALUES (@HabitacionId, @Fecha, @UsuarioId);
            SET @Id = CONVERT(int, SCOPE_IDENTITY());
        END
        ELSE
        BEGIN
            UPDATE dbo.InventariosHabitacion
            SET FechaCreacion = @Fecha, FechaActualizacion = SYSUTCDATETIME(), UsuarioActualizacionId = @UsuarioId
            WHERE Id = @Id;
        END;

        UPDATE d
        SET d.Valor = j.Valor, d.Observacion = NULLIF(j.Observacion, N''),
            d.FechaActualizacion = SYSUTCDATETIME(), d.UsuarioActualizacionId = @UsuarioId
        FROM dbo.DetalleInventariosHabitacion d
        JOIN OPENJSON(@DetalleJson)
            WITH (ItemInventarioId int '$.ItemInventarioId', Valor bit '$.Valor', Observacion nvarchar(200) '$.Observacion') j
          ON j.ItemInventarioId = d.ItemInventarioId
        WHERE d.InventarioHabitacionId = @Id;

        INSERT dbo.DetalleInventariosHabitacion
            (InventarioHabitacionId, ItemInventarioId, Valor, Observacion, FechaCreacion, UsuarioCreacionId)
        SELECT @Id, j.ItemInventarioId, j.Valor, NULLIF(j.Observacion, N''), SYSUTCDATETIME(), @UsuarioId
        FROM OPENJSON(@DetalleJson)
        WITH (ItemInventarioId int '$.ItemInventarioId', Valor bit '$.Valor', Observacion nvarchar(200) '$.Observacion') j
        WHERE NOT EXISTS (
            SELECT 1 FROM dbo.DetalleInventariosHabitacion d
            WHERE d.InventarioHabitacionId = @Id AND d.ItemInventarioId = j.ItemInventarioId
        );

        DELETE d
        FROM dbo.DetalleInventariosHabitacion d
        WHERE d.InventarioHabitacionId = @Id
          AND NOT EXISTS (
              SELECT 1 FROM OPENJSON(@DetalleJson)
              WITH (ItemInventarioId int '$.ItemInventarioId') j
              WHERE j.ItemInventarioId = d.ItemInventarioId
          );
        COMMIT;
        SELECT CAST(1 AS bit) AS Resultado,
               IIF(@EsActualizacion = 1, N'Inventario actualizado.', N'Inventario guardado.') AS Mensaje, @Id AS Id;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        SELECT CAST(0 AS bit) AS Resultado, ERROR_MESSAGE() AS Mensaje, 0 AS Id;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_inventario_eliminar
    @Id int, @CampamentoId int
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (
        SELECT 1 FROM dbo.InventariosHabitacion i
        JOIN dbo.Habitaciones h ON h.Id = i.HabitacionId
        JOIN dbo.Modulos m ON m.Id = h.ModuloId
        JOIN dbo.Pabellones p ON p.Id = m.PabellonId
        WHERE i.Id = @Id AND p.CampamentoId = @CampamentoId
    )
    BEGIN SELECT CAST(0 AS bit) AS Resultado, N'No se encontró el inventario.' AS Mensaje, 0 AS Id; RETURN; END;
    BEGIN TRY
        /* A linked detail row blocks deletion, matching the legacy FK conflict behavior. */
        DELETE FROM dbo.InventariosHabitacion WHERE Id = @Id;
        SELECT CAST(1 AS bit) AS Resultado, N'Inventario eliminado.' AS Mensaje, @Id AS Id;
    END TRY
    BEGIN CATCH
        SELECT CAST(0 AS bit) AS Resultado, ERROR_MESSAGE() AS Mensaje, 0 AS Id;
    END CATCH
END
GO
