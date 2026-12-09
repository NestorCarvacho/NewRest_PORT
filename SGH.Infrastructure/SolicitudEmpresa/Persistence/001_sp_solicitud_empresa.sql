CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_empresa_buscar
    @EmpresaMandanteId int,
    @CampamentoId int,
    @EmpresaContratistaId int,
    @Desde date = NULL,
    @Hasta date = NULL,
    @Estado varchar(1),
    @Numero int,
    @Usuario int,
    @Perfil int,
    @MaxFilas int = 5000
AS
BEGIN
    SET NOCOUNT ON;
    IF @Desde IS NULL AND @Hasta IS NULL
    BEGIN
        SET @Hasta = CAST(GETDATE() AS date);
        SET @Desde = DATEADD(day, -30, @Hasta);
    END;

    /* Mismo result set que SOL_ObtieneSolicitudEmpresa / SolicitudEmpresaDto (API legacy). */
    CREATE TABLE #Filas (
        Id int,
        Estado nvarchar(10),
        EstadoNombre nvarchar(200),
        FechaSolicitud nvarchar(30),
        EmpresaContratistaId int,
        EmpresaContratistaNombre nvarchar(400),
        EmpresaContratistaRut nvarchar(50),
        CampamentoId int,
        CampamentoNombre nvarchar(200),
        CampamentoEmail nvarchar(200),
        MotivoRequerimiento nvarchar(500),
        Adc nvarchar(100),
        EmailContactoCampamento nvarchar(100),
        NumeroContactoCampamento nvarchar(50),
        NombreContactoCampamento nvarchar(100),
        UnidadNegocioId int NULL,
        UnidadNegocioNombre nvarchar(200),
        DivisionId int NULL,
        DivisionNombre nvarchar(200),
        DepartamentoId int NULL,
        DepartamentoNombre nvarchar(200),
        NumeroContrato nvarchar(100),
        turno int,
        turnoNombre nvarchar(200),
        areaEmpresaSolicitanteId int,
        areaEmpresaSolicitanteNombre nvarchar(400),
        FechaFinalizacion nvarchar(30),
        MotivoRechazo nvarchar(200),
        ReservaVisita bit);

    INSERT INTO #Filas
    EXEC dbo.SOL_ObtieneSolicitudesEmpresa
        @EmpresaContratista = @EmpresaContratistaId,
        @FechaDesde = @Desde,
        @FechaHasta = @Hasta,
        @Estado = @Estado,
        @NumeroSolicitud = @Numero,
        @EmpresaMandante = @EmpresaMandanteId,
        @Usuario = @Usuario,
        @Perfil = @Perfil;

    SELECT TOP (@MaxFilas)
        f.Id AS Numero,
        COALESCE(
            TRY_CONVERT(datetime, f.FechaSolicitud, 103),
            TRY_CONVERT(datetime, f.FechaSolicitud, 126),
            TRY_CAST(f.FechaSolicitud AS datetime)) AS Fecha,
        f.EmpresaContratistaNombre AS Empresa,
        f.EstadoNombre AS Estado,
        f.Id AS SolicitudId,
        f.Estado AS EstadoCodigo,
        f.CampamentoId,
        f.EmpresaContratistaId
    FROM #Filas AS f
    WHERE f.CampamentoId = @CampamentoId
    ORDER BY Fecha DESC, f.Id DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_empresa_listar_catalogo
    @EmpresaMandanteId int,
    @CampamentoId int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT e.Id, e.Nombre
    FROM dbo.Empresas AS e WITH (NOLOCK)
    WHERE EXISTS (
        SELECT 1 FROM dbo.AreasEmpresa AS a WITH (NOLOCK)
        INNER JOIN dbo.EmpresasMandanteAreasEmpresaContratista AS rel WITH (NOLOCK)
            ON rel.AreaEmpresaContratistaId = a.Id AND rel.EmpresaMandanteId = @EmpresaMandanteId
        WHERE a.EmpresaId = e.Id)
    ORDER BY e.Nombre;

    SELECT Valor1 AS Id, Descripcion AS Nombre
    FROM dbo.Listas WITH (NOLOCK)
    WHERE IdTabla = 17 AND Tipo = 'Detalle'
    ORDER BY Orden, Descripcion;

    SELECT a.Id, e.Nombre + ' - ' + a.Nombre AS Nombre, a.TurnoId, e.Id AS EmpresaContratistaId,
           e.UnidadNegocioId, e.Rut AS EmpresaContratistaRut, e.Nombre AS EmpresaContratistaNombre,
           e.Contrato
    FROM dbo.EmpresasMandanteAreasEmpresaContratista AS rel WITH (NOLOCK)
    INNER JOIN dbo.AreasEmpresa AS a WITH (NOLOCK) ON a.Id = rel.AreaEmpresaContratistaId
    INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = a.EmpresaId
    WHERE rel.EmpresaMandanteId = @EmpresaMandanteId
    ORDER BY Nombre;

    SELECT Id, Nombre, DiasTrabajados, DiasLibres, TipoTurno
    FROM dbo.Turnos WITH (NOLOCK)
    WHERE EmpresaMandanteId = @EmpresaMandanteId
    ORDER BY Nombre;

    SELECT NULLIF(LTRIM(RTRIM(c.Email)), '') AS EmailCampamento
    FROM dbo.Campamentos AS c WITH (NOLOCK)
    WHERE c.Id = @CampamentoId;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_empresa_obtener
    @Id int,
    @EmpresaMandanteId int,
    @CampamentoId int
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (
        SELECT 1 FROM dbo.SolicitudesEmpresa AS s WITH (NOLOCK)
        WHERE s.Id = @Id AND s.Campamento = @CampamentoId)
        RETURN;

    EXEC dbo.SOL_ObtieneSolicitudEmpresa @Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.he_sp_solicitud_empresa_guardar
    @Id int,
    @EmpresaMandanteId int,
    @CampamentoId int,
    @UsuarioId int,
    @FechaSolicitud datetime,
    @EmpresaContratistaId int,
    @TurnoId int,
    @GrupoId int,
    @MotivoRequerimiento varchar(200) = NULL,
    @Adc varchar(100) = NULL,
    @Email varchar(100) = NULL,
    @Telefono varchar(20) = NULL,
    @NombreContacto varchar(100) = NULL,
    @UnidadNegocioId int = NULL,
    @DivisionId int = NULL,
    @DepartamentoId int = NULL,
    @NumeroContrato varchar(100) = NULL,
    @ReservaVisita int,
    @Estado varchar(1) = NULL,
    @MotivoRechazo varchar(200) = NULL,
    @Ret int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF @Id <> 0 AND NOT EXISTS (
            SELECT 1 FROM dbo.SolicitudesEmpresa AS s WITH (NOLOCK)
            WHERE s.Id = @Id AND s.Campamento = @CampamentoId)
            THROW 51030, 'La solicitud no existe en el campamento de la sesión.', 1;

        IF @Id = 0 AND NOT EXISTS (
            SELECT 1 FROM dbo.EmpresasMandanteAreasEmpresaContratista AS rel WITH (NOLOCK)
            WHERE rel.EmpresaMandanteId = @EmpresaMandanteId AND rel.AreaEmpresaContratistaId = @GrupoId)
            THROW 51031, 'El grupo no corresponde a la empresa de la sesión.', 1;

        IF @EmpresaContratistaId <= 0
        BEGIN
            SELECT @EmpresaContratistaId = e.Id
            FROM dbo.AreasEmpresa AS a WITH (NOLOCK)
            INNER JOIN dbo.Empresas AS e WITH (NOLOCK) ON e.Id = a.EmpresaId
            WHERE a.Id = @GrupoId;
        END;

        DECLARE @EstadoLegado varchar(10) = ISNULL(@Estado, N'');
        DECLARE @MotivoRechazoLegado varchar(200) = ISNULL(@MotivoRechazo, N'');

        EXEC dbo.SOL_GuardaSolicitudEmpresa
            @id = @Id,
            @fecha = @FechaSolicitud,
            @empresaContratista = @EmpresaContratistaId,
            @turno = @TurnoId,
            @grupo = @GrupoId,
            @campamento = @CampamentoId,
            @motivoRequerimiento = @MotivoRequerimiento,
            @adc = @Adc,
            @emailContactoCampamento = @Email,
            @numeroContactoCampamento = @Telefono,
            @nombreContactoCampamento = @NombreContacto,
            @usuario = @UsuarioId,
            @estado = @EstadoLegado,
            @unidadNegocio = @UnidadNegocioId,
            @division = @DivisionId,
            @departamento = @DepartamentoId,
            @numeroContrato = @NumeroContrato,
            @motivoRechazo = @MotivoRechazoLegado,
            @reservaVisita = @ReservaVisita,
            @ret = @Ret OUTPUT;

        IF ISNULL(@Ret, 0) <= 0
            THROW 51032, 'No se pudo guardar la solicitud de empresa.', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO