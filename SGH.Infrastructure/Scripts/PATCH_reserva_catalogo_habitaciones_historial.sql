/*
  Filtro «Habitación (historial)»: incluye habitaciones de alojamiento aunque no sean
  IsReservable; excluye tipos de instalación «Oficina».
  Ejecutar en HOTELDB tras desplegar front con período «Hoy» por defecto.
*/
USE HOTELDB;
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_reserva_listar_catalogo
    @EmpresaMandanteId int,
    @CampamentoId int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT a.Id, e.Nombre + ' - ' + a.Nombre AS Etiqueta
    FROM dbo.EmpresasMandanteAreasEmpresaContratista AS rel WITH (NOLOCK)
    INNER JOIN dbo.AreasEmpresa AS a WITH (NOLOCK) ON a.Id = rel.AreaEmpresaContratistaId
    INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = a.EmpresaId
    WHERE rel.EmpresaMandanteId = @EmpresaMandanteId
      AND a.IsActive = 1
    ORDER BY Etiqueta;

    SELECT Valor1 AS Id, Descripcion AS Etiqueta
    FROM dbo.Listas WITH (NOLOCK)
    WHERE IdTabla = 5
    ORDER BY Orden, Descripcion;

    SELECT u.Id, LTRIM(RTRIM(ISNULL(u.Rut, '') + ' - ' + u.Nombre + ' ' + u.Apellidos)) AS Etiqueta
    FROM dbo.Usuarios AS u WITH (NOLOCK)
    WHERE u.EmpresaMandanteId = @EmpresaMandanteId
      AND u.IsActive = 1
    ORDER BY Etiqueta;

    SELECT h.Id,
        LTRIM(RTRIM(
            ISNULL(NULLIF(RTRIM(p.Nombre), N''), N'?')
            + N' / '
            + ISNULL(NULLIF(RTRIM(m.Nombre), N''), N'?')
            + N' / '
            + ISNULL(NULLIF(RTRIM(h.Nombre), N''), N'?')
            + CASE
                WHEN ti.Nombre IS NOT NULL AND LTRIM(RTRIM(ti.Nombre)) <> N''
                    THEN N' — ' + ti.Nombre
                ELSE N''
              END
            + N' #' + CAST(h.Id AS nvarchar(20))
        )) AS Etiqueta
    FROM dbo.Habitaciones AS h WITH (NOLOCK)
    INNER JOIN dbo.Modulos AS m WITH (NOLOCK) ON m.Id = h.ModuloId
    INNER JOIN dbo.Pabellones AS p WITH (NOLOCK) ON p.Id = m.PabellonId
    LEFT JOIN dbo.TiposInstalacion AS ti WITH (NOLOCK) ON ti.Id = h.TipoInstalacionId
    WHERE h.IsActive = 1
      AND (@CampamentoId = 0 OR p.CampamentoId = @CampamentoId)
      AND (ti.Id IS NULL OR UPPER(ti.Nombre) NOT LIKE N'%OFICINA%')
    ORDER BY p.Nombre, m.Nombre, h.Nombre, h.Id;

    SELECT Id, Nombre, TipoTurno
    FROM dbo.Turnos WITH (NOLOCK)
    WHERE EmpresaMandanteId = @EmpresaMandanteId
      AND IsActive = 1
    ORDER BY Nombre;
END
GO