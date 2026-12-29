/*
  QA — medir importación masiva (TVP) antes/después de índices y precálculo.

  1) Ajustar @SolicitudId, @EmpresaMandanteId, @CampamentoId, @UsuarioId.
  2) Rellenar @Filas con los mismos 200 RUT que la planilla de prueba (o un subconjunto).
  3) Opcional: SET STATISTICS TIME ON; IO ON;
  4) Ejecutar. Revisar duración total en mensajes de tiempo de SQL.

  Recomendado: correr primero PATCH_solicitud_pasajeros_bulk.sql (o los .sql modulares
  en Solicitud/Persistence/ según LEEME-SOLICITUD-PASAJEROS-SQL.md) y repetir medición.
*/
SET NOCOUNT ON;

DECLARE @SolicitudId int = 0;          /* TODO QA */
DECLARE @EmpresaMandanteId int = 0;
DECLARE @CampamentoId int = 0;
DECLARE @UsuarioId int = 0;

DECLARE @Filas dbo.TvpFilaCargaPasajeroSolicitud;

/* Ejemplo: una fila de prueba — sustituir por INSERT masivo desde planilla staging */
/*
INSERT INTO @Filas (NumeroFila, Identificador, TipoIdentificador, Nombres, Apellidos, Genero)
VALUES (1, N'11111111-1', N'RUT', N'Nombre', N'Apellido', N'M');
*/

SET STATISTICS TIME ON;

DECLARE @t0 datetime2 = SYSDATETIME();

EXEC dbo.he_sp_solicitud_cargar_pasajeros_bulk
    @SolicitudId = @SolicitudId,
    @EmpresaMandanteId = @EmpresaMandanteId,
    @CampamentoId = @CampamentoId,
    @UsuarioId = @UsuarioId,
    @Filas = @Filas;

DECLARE @ms bigint = DATEDIFF(millisecond, @t0, SYSDATETIME());
PRINT N'Duración he_sp_solicitud_cargar_pasajeros_bulk (ms): ' + CAST(@ms AS nvarchar(20));

SET STATISTICS TIME OFF;
GO