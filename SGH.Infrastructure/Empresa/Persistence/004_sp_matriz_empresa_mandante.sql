/*
  SGH 2.6 — Administración de dbo.EmpresasMandanteAreasEmpresaContratista (CRUD Mid).
  Ejecutar en HOTELDB antes de usar /Configuracion/MatrizEmpresas.
  Mantiene la relación entre empresas mandante y áreas de empresas contratistas.
*/

CREATE OR ALTER PROCEDURE dbo.he_sp_matriz_empresa_mandante_listar
    @MineraId int,
    @EmpresaMandanteId int = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        rel.EmpresaMandanteId,
        rel.AreaEmpresaContratistaId,
        em.Nombre AS EmpresaMandanteNombre,
        ae.Nombre AS AreaNombre,
        e.Nombre AS EmpresaContratatista,
        rel.FechaCreacion,
        rel.UsuarioCreacionId
    FROM dbo.EmpresasMandanteAreasEmpresaContratista AS rel WITH (NOLOCK)
    INNER JOIN dbo.Empresas AS em WITH (NOLOCK) ON em.Id = rel.EmpresaMandanteId
    INNER JOIN dbo.AreasEmpresa AS ae WITH (NOLOCK) ON ae.Id = rel.AreaEmpresaContratistaId
    INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = ae.EmpresaId
    WHERE em.MineraId = @MineraId
      AND (@EmpresaMandanteId IS NULL OR @EmpresaMandanteId <= 0 OR rel.EmpresaMandanteId = @EmpresaMandanteId)
    ORDER BY em.Nombre, ae.Nombre, rel.AreaEmpresaContratistaId;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_matriz_empresa_mandante_obtener
    @EmpresaMandanteId int,
    @AreaEmpresaContratistaId int,
    @MineraId int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        rel.EmpresaMandanteId,
        rel.AreaEmpresaContratistaId,
        em.Nombre AS EmpresaMandanteNombre,
        ae.Nombre AS AreaNombre,
        e.Nombre AS EmpresaContratatista,
        rel.FechaCreacion,
        rel.UsuarioCreacionId
    FROM dbo.EmpresasMandanteAreasEmpresaContratista AS rel WITH (NOLOCK)
    INNER JOIN dbo.Empresas AS em WITH (NOLOCK) ON em.Id = rel.EmpresaMandanteId
    INNER JOIN dbo.AreasEmpresa AS ae WITH (NOLOCK) ON ae.Id = rel.AreaEmpresaContratistaId
    INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = ae.EmpresaId
    WHERE rel.EmpresaMandanteId = @EmpresaMandanteId
      AND rel.AreaEmpresaContratistaId = @AreaEmpresaContratistaId
      AND em.MineraId = @MineraId;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_matriz_empresa_mandante_guardar
    @EmpresaMandanteId int,
    @AreaEmpresaContratistaId int,
    @MineraId int,
    @UsuarioId int,
    @Ret int = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Ret = 0;

    -- Validar que la empresa mandante existe y pertenece a la minera
    IF NOT EXISTS (
        SELECT 1 FROM dbo.Empresas WITH (NOLOCK)
        WHERE Id = @EmpresaMandanteId
          AND MineraId = @MineraId
          AND IsActive = 1
    )
    BEGIN
        SET @Ret = 1;
        RETURN;
    END

    -- Validar que el área existe y pertenece a la minera
    IF NOT EXISTS (
        SELECT 1 FROM dbo.AreasEmpresa AS ae WITH (NOLOCK)
        INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = ae.EmpresaId
        WHERE ae.Id = @AreaEmpresaContratistaId
          AND e.MineraId = @MineraId
          AND ae.IsActive = 1
    )
    BEGIN
        SET @Ret = 2;
        RETURN;
    END

    -- Si ya existe, no hacer nada (idempotencia)
    IF EXISTS (
        SELECT 1 FROM dbo.EmpresasMandanteAreasEmpresaContratista WITH (NOLOCK)
        WHERE EmpresaMandanteId = @EmpresaMandanteId
          AND AreaEmpresaContratistaId = @AreaEmpresaContratistaId
    )
    BEGIN
        SET @Ret = 3;  -- Ya existe
        RETURN;
    END

    -- Insertar la relación
    BEGIN TRY
        INSERT INTO dbo.EmpresasMandanteAreasEmpresaContratista
            (EmpresaMandanteId, AreaEmpresaContratistaId, FechaCreacion, UsuarioCreacionId)
        VALUES
            (@EmpresaMandanteId, @AreaEmpresaContratistaId, GETUTCDATE(), @UsuarioId);
        
        SET @Ret = 0;  -- Éxito
    END TRY
    BEGIN CATCH
        SET @Ret = -1;  -- Error en BD
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_matriz_empresa_mandante_eliminar
    @EmpresaMandanteId int,
    @AreaEmpresaContratistaId int,
    @MineraId int,
    @Ret int = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Ret = 0;

    -- Validar que la empresa mandante pertenece a la minera
    IF NOT EXISTS (
        SELECT 1 FROM dbo.Empresas WITH (NOLOCK)
        WHERE Id = @EmpresaMandanteId
          AND MineraId = @MineraId
    )
    BEGIN
        SET @Ret = 1;
        RETURN;
    END

    -- Eliminar la relación
    DELETE FROM dbo.EmpresasMandanteAreasEmpresaContratista
    WHERE EmpresaMandanteId = @EmpresaMandanteId
      AND AreaEmpresaContratistaId = @AreaEmpresaContratistaId;

    SET @Ret = 0;  -- Éxito (aunque no haya filas para eliminar)
END
GO
