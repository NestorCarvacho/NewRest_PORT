-- Grupo empresa: misma etiqueta que el listado (área - empresa), no empresa - área.
-- Ejecutar en HOTELDB local/QA tras desplegar.

CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_listar_catalogo
    @EmpresaMandanteId int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT a.Id, a.Nombre + ' - ' + e.Nombre AS Nombre, a.TurnoId, e.UnidadNegocioId, e.Contrato
    FROM dbo.EmpresasMandanteAreasEmpresaContratista AS rel WITH (NOLOCK)
    INNER JOIN dbo.AreasEmpresa AS a WITH (NOLOCK) ON a.Id = rel.AreaEmpresaContratistaId
    INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = a.EmpresaId
    WHERE rel.EmpresaMandanteId = @EmpresaMandanteId
    ORDER BY Nombre;

    SELECT Valor1 AS Id, Descripcion AS Nombre
    FROM dbo.Listas WITH (NOLOCK) WHERE IdTabla = 1 AND Tipo = 'Detalle'
    ORDER BY Orden, Descripcion;

    SELECT Id, Nombre, DiasTrabajados, DiasLibres, TipoTurno
    FROM dbo.Turnos WITH (NOLOCK)
    WHERE EmpresaMandanteId = @EmpresaMandanteId
    ORDER BY Nombre;
END
GO