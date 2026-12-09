/* Gate SGH 2.7.0 — verificar objetos mínimos en HOTELDB UAT.
   Ejecutar: sqlcmd -S <servidor> -d HOTELDB -E -i Docs/datos/sgh-2.7-gate-hoteldB.sql
   Resultado esperado: ninguna fila en "FALTA_*" salvo menús opcionales no asignados aún.
*/
SET NOCOUNT ON;

DECLARE @esperados TABLE (nombre sysname NOT NULL PRIMARY KEY);
INSERT INTO @esperados (nombre) VALUES
 (N'dbo.he_sp_empresa_admin_listar'),
 (N'dbo.he_sp_empresa_admin_obtener'),
 (N'dbo.he_sp_empresa_admin_guardar'),
 (N'dbo.he_sp_empresa_admin_eliminar'),
 (N'dbo.he_sp_area_empresa_admin_listar'),
 (N'dbo.he_sp_area_empresa_admin_obtener'),
 (N'dbo.he_sp_area_empresa_admin_guardar'),
 (N'dbo.he_sp_area_empresa_admin_eliminar'),
 (N'dbo.he_sp_campamento_admin_listar'),
 (N'dbo.he_sp_campamento_admin_obtener'),
 (N'dbo.he_sp_campamento_admin_guardar'),
 (N'dbo.he_sp_campamento_admin_eliminar'),
 (N'dbo.he_sp_pabellon_admin_listar'),
 (N'dbo.he_sp_pabellon_admin_obtener'),
 (N'dbo.he_sp_pabellon_admin_guardar'),
 (N'dbo.he_sp_pabellon_admin_eliminar'),
 (N'dbo.he_sp_tipo_modulo_admin_listar'),
 (N'dbo.he_sp_tipo_modulo_admin_obtener'),
 (N'dbo.he_sp_tipo_modulo_admin_guardar'),
 (N'dbo.he_sp_tipo_modulo_admin_eliminar'),
 (N'dbo.he_sp_standard_habitacion_admin_listar'),
 (N'dbo.he_sp_standard_habitacion_admin_obtener'),
 (N'dbo.he_sp_standard_habitacion_admin_guardar'),
 (N'dbo.he_sp_standard_habitacion_admin_eliminar'),
 (N'dbo.he_sp_modulo_admin_listar'),
 (N'dbo.he_sp_modulo_admin_obtener'),
 (N'dbo.he_sp_modulo_admin_guardar'),
 (N'dbo.he_sp_modulo_admin_eliminar'),
 (N'dbo.LIS_ObtieneListas'),
 (N'dbo.LIS_GuardaItemLista'),
 (N'dbo.LIS_EliminaItemLista'),
 (N'dbo.UNG_ObtieneUnidadesNegocio'),
 (N'dbo.DIV_ObtieneDivisiones'),
 (N'dbo.DEP_ObtieneDepartamentos');

SELECT e.nombre AS FALTA_PROCEDIMIENTO
FROM @esperados AS e
WHERE NOT EXISTS (
    SELECT 1
    FROM sys.objects AS o
    INNER JOIN sys.schemas AS s ON s.schema_id = o.schema_id
    WHERE o.type IN ('P', 'PC')
      AND s.name + N'.' + o.name = e.nombre
);

DECLARE @links TABLE (link nvarchar(256) NOT NULL PRIMARY KEY);
INSERT INTO @links (link) VALUES
 (N'/app/config/lista'),
 (N'/app/config/empresa'),
 (N'/app/config/areasempresa'),
 (N'/app/config/unidadesNegocio'),
 (N'/app/config/divisiones'),
 (N'/app/config/departamentos'),
 (N'/app/config/campamento'),
 (N'/app/config/pabellones'),
 (N'/app/config/tipomodulo'),
 (N'/app/config/standardhabitacion'),
 (N'/app/config/modulo');

SELECT l.link AS FALTA_MENU_LINK
FROM @links AS l
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Menus AS m WITH (NOLOCK) WHERE m.Link = l.link
);

PRINT N'SGH 2.7: si FALTA_PROCEDIMIENTO tiene filas, ejecutar 010_deploy y 011_deploy.';
PRINT N'SGH 2.7: FALTA_MENU_LINK puede resolverse con scripts menú del deploy o carga legado.';