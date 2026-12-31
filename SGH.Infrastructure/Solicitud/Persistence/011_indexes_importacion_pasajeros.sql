/*
    Índices de apoyo a importación / carga masiva (idempotente).
    Ejecutar en QA y medir; en producción validar impacto en escrituras antes de aplicar.
*/
SET NOCOUNT ON;

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_Usuarios_EmpresaMandante_Rut_IsActive'
      AND object_id = OBJECT_ID(N'dbo.Usuarios'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Usuarios_EmpresaMandante_Rut_IsActive
    ON dbo.Usuarios (EmpresaMandanteId, Rut, IsActive)
    INCLUDE (Id, AreaEmpresaContratistaId, Nombre, Apellidos, EmpresaContratistaId, Genero);
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_Usuarios_Rut_IsActive'
      AND object_id = OBJECT_ID(N'dbo.Usuarios'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Usuarios_Rut_IsActive
    ON dbo.Usuarios (Rut, IsActive)
    INCLUDE (Id);
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_Reservas_Pasajero_Estado_Campamento'
      AND object_id = OBJECT_ID(N'dbo.Reservas'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Reservas_Pasajero_Estado_Campamento
    ON dbo.Reservas (PasajeroId, Estado, CampamentoId)
    INCLUDE (FechaLlegada, FechaSalida, CheckOut, HabitacionId);
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_PasajerosSolicitud_Solicitud_Usuario'
      AND object_id = OBJECT_ID(N'dbo.PasajerosSolicitudAlojamiento'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_PasajerosSolicitud_Solicitud_Usuario
    ON dbo.PasajerosSolicitudAlojamiento (SolicitudAlojamientoId, UsuarioPasajeroId);
END
GO

PRINT N'011_indexes_importacion_pasajeros: listo.';
GO