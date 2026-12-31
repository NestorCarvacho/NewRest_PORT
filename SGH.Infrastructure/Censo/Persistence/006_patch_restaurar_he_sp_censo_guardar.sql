/*
    HOTELDB: restaurar he_sp_censo_guardar tras despliegue erróneo.

    Síntoma en aplicación (guardarqr / guardar censo):
      Procedure 'he_sp_censo_guardar' expects parameter '@CodigoCama', which was not supplied.

    Causa: un bundle histórico (20261120_censo_scripts.sql, ya retirado del repo) definió
    he_sp_censo_guardar con la lógica de camas (CodigoCama, Habilitada, etc.) en lugar del
    guardado de censo vía CSO_GuardaCenso. El código .NET solo envía Id, HabitacionId,
    Cantidad, Fecha, Turno, UsuarioId y CampamentoId.

    Acción: ejecutar este script (o el bloque he_sp_censo_guardar de 001_sp_censo.sql) en HOTELDB.
*/

CREATE OR ALTER PROCEDURE dbo.he_sp_censo_guardar
    @Id varchar(20),
    @HabitacionId int,
    @Cantidad int,
    @Fecha datetime2,
    @Turno varchar(10),
    @UsuarioId int,
    @CampamentoId int
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.Habitaciones AS h WITH (NOLOCK)
        INNER JOIN dbo.Modulos AS m WITH (NOLOCK) ON m.Id = h.ModuloId
        INNER JOIN dbo.Pabellones AS p WITH (NOLOCK) ON p.Id = m.PabellonId
        WHERE h.Id = @HabitacionId
          AND p.CampamentoId = @CampamentoId
          AND h.IsActive = 1
          AND UPPER(ISNULL(h.Estado, '')) NOT IN ('B', 'BL')
          AND UPPER(ISNULL(h.Estado, '')) NOT LIKE '%BLOQ%')
    BEGIN
        SELECT 1 AS Resultado, N'La habitación no está activa y disponible para censo.' AS Mensaje;
        RETURN;
    END

    DECLARE @ret int;
    EXEC dbo.CSO_GuardaCenso
        @id = @Id,
        @habitacion = @HabitacionId,
        @cantidad = @Cantidad,
        @fecha = @Fecha,
        @tipoTurno = @Turno,
        @usuario = @UsuarioId,
        @ret = @ret OUTPUT;

    SELECT
        ISNULL(@ret, 0) AS Resultado,
        CASE
            WHEN ISNULL(@ret, 0) > 0 THEN N'No se pudo guardar el censo.'
            ELSE NULL
        END AS Mensaje;
END
GO