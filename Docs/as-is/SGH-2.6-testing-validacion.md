# SGH 2.6 - GUÍA DE VALIDACIÓN Y TESTING

## Estado Pre-Deployment

✅ **Compilación**: Éxito (0 errores, 0 advertencias)  
✅ **Tests unitarios**: 286/286 pasando  
✅ **Autorización**: Implementada (Policy: AdministrarUsuarios)  
✅ **CSRF**: Token incluido en página

---

## Checklist Pre-Producción

Antes de acceder a la pantalla en producción, el DBA debe:

- [ ] Crear tabla `dbo.EmpresasMandanteAreasEmpresaContratista` (si no existe)
- [ ] Ejecutar `004_sp_matriz_empresa_mandante.sql` para crear 4 procedimientos
- [ ] Verificar que los 4 SP existen:
  ```sql
  SELECT ROUTINE_NAME FROM INFORMATION_SCHEMA.ROUTINES
  WHERE ROUTINE_NAME LIKE 'he_sp_matriz_empresa_mandante%'
  ORDER BY ROUTINE_NAME;
  ```
  **Resultado esperado**: 4 filas

---

## Testing Manual - Escenarios

### 1. Acceso a la Página

**Pasos**:
1. Abrir navegador: `http://<host>/Configuracion/MatrizEmpresas`
2. Verificar autenticación (debe requerir login con rol AdministrarUsuarios)
3. Verificar que página carga sin errores JavaScript

**Resultado esperado**:
- Página se carga
- Se muestra tabla con encabezados
- Botón "Nueva Relación" visible
- Campo de búsqueda funcional
- Tabla inicialmente vacía o con datos existentes

---

### 2. Cargar Catálogos (Mandantes y Áreas)

**Pasos**:
1. Click en botón "Nueva Relación"
2. Modal abre
3. Verificar que se cargan mandantes en combobox
4. Verificar que se cargan áreas en combobox

**Resultado esperado**:
- Modal se abre sin errores
- Combobox "Empresa Mandante" muestra lista de empresas
- Combobox "Área Empresa Contratista" muestra lista de áreas
- Ambos combos tienen opción "Seleccionar..." como defecto

**Troubleshooting**:
- Si los combos están vacíos: Verificar que `/Empresas/Mid/MidEmpresas.cs` y `/Configuracion/Mid/MidAreasEmpresa.cs` respondan correctamente
- Abrir consola del navegador (F12) y buscar errores en Network/Console

---

### 3. Crear Nueva Relación

**Pasos**:
1. Abrir modal "Nueva Relación"
2. Seleccionar empresa mandante (ej: "Empresa A")
3. Seleccionar área (ej: "Área 1")
4. Click "Guardar"
5. Verificar aviso de éxito
6. Verificar que fila aparece en tabla

**Resultado esperado**:
- Aviso: "Relación creada exitosamente." ✅
- Modal se cierra
- Tabla se recarga
- Nueva fila aparece con datos correctos
- Fecha/hora de creación se muestra en formato local (es-CL)

**Validaciones**:
- No permite guardar sin seleccionar mandante
- No permite guardar sin seleccionar área
- No permite crear duplicados (la misma relación dos veces)

**Troubleshooting**:
- Si falla la creación: Verificar que empresa mandante está activa (IsActive=1 en BD)
- Verificar que área existe y está activa
- Revisar console del navegador para ver mensaje de error exacto

---

### 4. Listar y Filtrar Relaciones

**Pasos**:
1. Verificar que tabla muestra todas las relaciones creadas
2. Escribir en campo "Filtrar" un texto (ej: nombre de mandante)
3. Click botón "Buscar" (o presionar Enter)
4. Verificar que tabla se filtra

**Resultado esperado**:
- Tabla muestra todas las relaciones
- Filtro por texto funciona (oculta filas que no coinciden)
- Clear de filtro vuelve a mostrar todas

**Resultado no esperado**:
- Si tabla está vacía pero existen datos: Verificar que usuario tiene acceso a minera de empresas

---

### 5. Eliminar Relación

**Pasos**:
1. Verificar que al menos una relación existe en tabla
2. Click botón rojo "🗑️" (papelera) en la fila
3. Se muestra confirmación: "¿Desea eliminar esta relación?"
4. Click "OK" para confirmar
5. Verificar aviso de éxito
6. Verificar que fila desaparece de tabla

**Resultado esperado**:
- Confirmación dialog aparece
- Aviso de éxito: "Relación eliminada exitosamente." ✅
- Fila se elimina de tabla inmediatamente
- Tabla se recarga

**Cancelación**:
- Click "Cancelar" en dialog → Relación NO se elimina

---

### 6. Validaciones de Negocio

**Crear duplicado**:
- Intentar crear la MISMA relación dos veces
- Resultado: Debe fallar con mensaje "Ya existe" o similar

**Crear con empresa/área inválida**:
- Manipular formulario (ej: cambiar ID en DevTools)
- Enviar relación con ID que no existe
- Resultado: Error de validación BD

**Cambio de idioma**:
- Cambiar idioma de aplicación
- Volver a cargar página
- Resultado: Textos en español (aún sin traducciones dinámicas, pero hardcodeados)

---

## Verificación de Integración

### Sesión y Autorización
```
Usuario ← HOTELDB (sesion)
   ├─ UsuarioId: 123
   ├─ EmpresaMandanteId: 5
   ├─ MineraId: 1
   └─ Roles: [AdministrarUsuarios]
```

**Verificar**:
- Usuario SIN rol `AdministrarUsuarios` → Debe redirigir a /Sin-Autorizacion
- Usuario SIN EmpresaMandanteId en sesion → Debe fallar con "Alcance sin minera"
- Usuario de MINERA A intenta ver MINERA B → Debe ver solo datos de MINERA A

### Cross-Origin (CORS)
Fetches internos a:
- `/Empresas/Mid/MidEmpresas.cs` → Mismo dominio ✅
- `/Configuracion/Mid/MidAreasEmpresa.cs` → Mismo dominio ✅
- `/Configuracion/Mid/MidMatrizEmpresas.cs` → Mismo dominio ✅

**Resultado esperado**: Ningún error CORS (todo es mismo dominio)

---

## Verificación de BD

### Post-despliegue, ejecutar en SSMS:

```sql
-- 1. Verificar tabla existe
SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_NAME = 'EmpresasMandanteAreasEmpresaContratista';

-- 2. Verificar SP existen
SELECT ROUTINE_NAME, ROUTINE_TYPE
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_NAME LIKE 'he_sp_matriz_empresa_mandante%'
ORDER BY ROUTINE_NAME;

-- 3. Ver registros insertados desde la UI
SELECT em.Nombre AS Mandante, ae.Nombre AS Area, 
       e.Nombre AS EmpresaContratista, r.FechaCreacion
FROM dbo.EmpresasMandanteAreasEmpresaContratista r
INNER JOIN dbo.Empresas em ON em.Id = r.EmpresaMandanteId
INNER JOIN dbo.AreasEmpresa ae ON ae.Id = r.AreaEmpresaContratistaId
INNER JOIN dbo.Empresas e ON e.Id = ae.EmpresaId
ORDER BY r.FechaCreacion DESC;

-- 4. Validar integridad de datos (sin huérfanos)
SELECT COUNT(*) FROM dbo.EmpresasMandanteAreasEmpresaContratista r
WHERE NOT EXISTS (SELECT 1 FROM dbo.Empresas WHERE Id = r.EmpresaMandanteId)
   OR NOT EXISTS (SELECT 1 FROM dbo.AreasEmpresa WHERE Id = r.AreaEmpresaContratistaId);
-- Resultado esperado: 0
```

---

## Troubleshooting

### Síntoma: "El Mid no pudo leer la petición" (400)
**Causa**: JSON malformado o token CSRF inválido
**Solución**: 
- Verificar console del navegador (Network tab)
- Recargar página (token CSRF se renueva)
- Limpiar cookies si es necesario

### Síntoma: "La opción 'listar' no está en MidMatrizEmpresas"
**Causa**: Ruta del Mid incorrecta o no registrado
**Solución**:
- Verificar que `MidMatrizEmpresas` está registrado en `ApplicationServiceCollectionExtensions`
- Verificar ruta del controlador: `/Configuracion/Mid/MidMatrizEmpresas.cs`

### Síntoma: Tabla vacía pero sin errores
**Causa**: 
1. No hay datos en HOTELDB
2. Usuario no tiene permiso en su minera
3. Procedimiento no ejecutándose correctamente

**Solución**:
- Crear pruebas manuales desde SSMS (ejecutar SP directamente)
- Verificar que usuario está en la misma minera que empresas mandantes

### Síntoma: "No se pudieron cargar mandantes" o "No se pudieron cargar áreas"
**Causa**: Rutas incorrectas o endpoints no responden
**Solución**:
- Verificar en Network (F12) si `/Empresas/Mid/MidEmpresas.cs` y `/Configuracion/Mid/MidAreasEmpresa.cs` responden con 200
- Verificar que ambos endpoints devuelven JSON formato `{ registros: [...] }`

---

## Consideraciones de Producción

1. **Backups**: Hacer backup HOTELDB antes de desplegar SP
2. **Performance**: Índices en tablas Empresas, AreasEmpresa, y tabla matriz ya creados en script
3. **Auditoría**: FechaCreacion y UsuarioCreacionId se guardan automáticamente
4. **Cascadas**: Las FKs permiten eliminar si se elimina empresa o área (verificar política deseada)
5. **Logs**: Revisar logs de aplicación (SGH logs) después del despliegue

---

## Fin del Testing

✅ Todos los escenarios documentados
✅ Troubleshooting incluido
✅ Listo para DBA desplegar SP
✅ Listo para QA validar en integración
