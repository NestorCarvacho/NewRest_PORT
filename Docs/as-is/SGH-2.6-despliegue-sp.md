# SGH 2.6 - Despliegue de Procedimientos Almacenados
## Matriz de Empresas Mandante y Áreas de Empresa Contratista

**Requisito**: Tabla `dbo.EmpresasMandanteAreasEmpresaContratista` debe existir en HOTELDB.

### Verificación Previa

```sql
SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_NAME = 'EmpresasMandanteAreasEmpresaContratista' 
  AND TABLE_SCHEMA = 'dbo';
```

Si no existe, crear la tabla:

```sql
CREATE TABLE dbo.EmpresasMandanteAreasEmpresaContratista (
    EmpresaMandanteId INT NOT NULL,
    AreaEmpresaContratistaId INT NOT NULL,
    FechaCreacion DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UsuarioCreacionId INT NOT NULL,
    
    CONSTRAINT PK_EmpresasMandanteAreasEmpresaContratista 
        PRIMARY KEY (EmpresaMandanteId, AreaEmpresaContratistaId),
    
    CONSTRAINT FK_EmpresasMandante 
        FOREIGN KEY (EmpresaMandanteId) 
        REFERENCES dbo.Empresas(Id),
    
    CONSTRAINT FK_AreaEmpresaContratista 
        FOREIGN KEY (AreaEmpresaContratistaId) 
        REFERENCES dbo.AreasEmpresa(Id),
    
    CONSTRAINT FK_UsuarioCreacion 
        FOREIGN KEY (UsuarioCreacionId) 
        REFERENCES dbo.Usuarios(Id)
);

CREATE INDEX IX_EmpresasMandante ON dbo.EmpresasMandanteAreasEmpresaContratista(EmpresaMandanteId);
CREATE INDEX IX_AreaEmpresaContratista ON dbo.EmpresasMandanteAreasEmpresaContratista(AreaEmpresaContratistaId);
```

### Procedimientos Almacenados

Ejecutar el script SQL ubicado en:

```
SGH.Infrastructure\Empresa\Persistence\004_sp_matriz_empresa_mandante.sql
```

Este archivo contiene 4 procedimientos:
1. `dbo.he_sp_matriz_empresa_mandante_listar` - Listado de relaciones
2. `dbo.he_sp_matriz_empresa_mandante_obtener` - Obtener un registro
3. `dbo.he_sp_matriz_empresa_mandante_guardar` - Crear relación (con validaciones)
4. `dbo.he_sp_matriz_empresa_mandante_eliminar` - Eliminar relación

**Opción A: Desde SSMS o Azure Data Studio**
1. Conectar a HOTELDB
2. File → Open → Seleccionar `004_sp_matriz_empresa_mandante.sql`
3. Ejecutar (F5)

**Opción B: Desde PowerShell**
```powershell
sqlcmd -S <servidor> -d HOTELDB -i "SGH.Infrastructure\Empresa\Persistence\004_sp_matriz_empresa_mandante.sql" -E
```

**Opción C: Desde línea de comandos (cmd.exe)**
```cmd
sqlcmd -S <servidor> -d HOTELDB -i "SGH.Infrastructure\Empresa\Persistence\004_sp_matriz_empresa_mandante.sql"
```

### Verificación Post-Despliegue

```sql
-- Verificar que los 4 SP existen
SELECT ROUTINE_NAME, ROUTINE_TYPE
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_NAME LIKE 'he_sp_matriz_empresa_mandante%'
  AND ROUTINE_SCHEMA = 'dbo'
ORDER BY ROUTINE_NAME;
```

**Resultado esperado**: 4 filas (PROCEDURE)

### Acceso a la Pantalla

Una vez desplegados los SP, la pantalla estará disponible en:

```
http://<aplicacion>/Configuracion/MatrizEmpresas
```

Requisitos:
- Usuario con rol `AdministrarUsuarios` (política de autorización)
- Acceso a sesión con empresa mandante asignada
