/* Aseo QR: listado, detalle de habitación y guardado (wrappers al legado ASO_*).
   20261231 ncarvacho: Módulo Operaciones — Aseo QR. */
SET NOCOUNT ON;
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_aseo_listar_por_usuario
    @CampamentoId int,
    @EmpresaMandanteId int,
    @UsuarioId int,
    @Fecha date
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.Id,
        h.Nombre AS Habitacion,
        p.Nombre AS Modulo,
        m.Nombre AS Piso,
        ISNULL(g.Nombre, '') AS GrupoServicio,
        CONVERT(varchar(10), COALESCE(a.FechaInicioAseo, a.FechaCreacion), 23) AS Fecha,
        CONVERT(varchar(5), COALESCE(a.FechaInicioAseo, a.FechaCreacion), 108) AS Hora
    FROM dbo.Aseo AS a WITH (NOLOCK)
    INNER JOIN dbo.Habitaciones AS h WITH (NOLOCK) ON h.Id = a.HabitacionId
    INNER JOIN dbo.Modulos AS m WITH (NOLOCK) ON m.Id = h.ModuloId
    INNER JOIN dbo.Pabellones AS p WITH (NOLOCK) ON p.Id = m.PabellonId
    LEFT JOIN dbo.GrupoActividadAseo AS g WITH (NOLOCK) ON g.Id = a.GrupoServicioId
    WHERE a.UsuarioCreacionId = @UsuarioId
      AND a.IsActive = 1
      AND p.CampamentoId = @CampamentoId
      AND CAST(COALESCE(a.FechaInicioAseo, a.FechaCreacion) AS date) = @Fecha
    ORDER BY COALESCE(a.FechaInicioAseo, a.FechaCreacion) DESC, h.Nombre;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_aseo_obtener_habitacion_qr
    @CampamentoId int,
    @EmpresaMandanteId int,
    @HabitacionId int
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.Habitaciones AS h WITH (NOLOCK)
        INNER JOIN dbo.Modulos AS m WITH (NOLOCK) ON m.Id = h.ModuloId
        INNER JOIN dbo.Pabellones AS p WITH (NOLOCK) ON p.Id = m.PabellonId
        WHERE h.Id = @HabitacionId
          AND h.IsActive = 1
          AND p.CampamentoId = @CampamentoId)
    BEGIN
        RETURN;
    END

    DECLARE @TipoInstalacionId int = ISNULL((
        SELECT h.TipoInstalacionId
        FROM dbo.Habitaciones AS h WITH (NOLOCK)
        WHERE h.Id = @HabitacionId), 0);

    SELECT
        h.Id AS HabitacionId,
        h.Nombre AS Habitacion,
        p.Nombre AS Modulo,
        m.Nombre AS Piso,
        @TipoInstalacionId AS TipoInstalacionId,
        ISNULL(t.GrupoActividadAseoId, 0) AS GrupoServicioPorDefectoId
    FROM dbo.Habitaciones AS h WITH (NOLOCK)
    INNER JOIN dbo.Modulos AS m WITH (NOLOCK) ON m.Id = h.ModuloId
    INNER JOIN dbo.Pabellones AS p WITH (NOLOCK) ON p.Id = m.PabellonId
    LEFT JOIN dbo.TiposInstalacion AS t WITH (NOLOCK) ON t.Id = @TipoInstalacionId
    WHERE h.Id = @HabitacionId;

    SELECT
        g.Id,
        g.Nombre
    FROM dbo.GrupoActividadAseo AS g WITH (NOLOCK)
    WHERE (@TipoInstalacionId = 0 OR g.TipoInstalacionId = @TipoInstalacionId)
      AND ISNULL(g.IsActive, 1) = 1
    ORDER BY g.Nombre;

    SELECT
        i.Id AS ItemCheckListAseoId,
        i.Nombre,
        CAST(0 AS bit) AS PermiteCantidad
    FROM dbo.ItemCheckListAseo AS i WITH (NOLOCK)
    WHERE i.EmpresaMandanteId = @EmpresaMandanteId
      AND i.IsActive = 1
      AND (@TipoInstalacionId = 0 OR i.TipoInstalacionId = @TipoInstalacionId)
    ORDER BY i.Nombre;
END
GO
