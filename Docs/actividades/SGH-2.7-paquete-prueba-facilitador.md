# SGH 2.7.1 — Paquete de prueba (facilitador UAT)

**Audiencia:** QA / facilitador de sesiones con usuarios clave.  
**Matriz editable:** [`../datos/sgh-2.7-matriz-uat.tsv`](../datos/sgh-2.7-matriz-uat.tsv)  
**Casos detallados:** [`SGH-2.7-validacion-maestros-usuarios-clave.md`](SGH-2.7-validacion-maestros-usuarios-clave.md)

## Alcance Listas (primera ronda — por defecto)

IdTabla **1, 5, 6, 7, 8, 17** (`CatalogosListasLotes.Lote2_1_1a`). Cambiar solo con firma producto en gate 2.7.0.

## Antes de la sesión

1. Confirmar gate **2.7.0** (checklist en registro 2.7).
2. En el servidor UAT: `./tools/sgh-2.7-gate.sh` en la build desplegada (o mismo comando en CI).
3. En HOTELDB: `Docs/datos/sgh-2.7-gate-hoteldB.sql` sin filas críticas en `FALTA_PROCEDIMIENTO`.
4. Entregar a cada participante: URL UAT, usuario, mandante/campamento de prueba, **no usar producción**.

## Guión S1 — Organización (90 min)

1. Login con perfil administración.
2. Menú → **Empresas**: listar, filtrar por RUT, abrir registro, editar y guardar.
3. **Áreas empresa**: mismo flujo; verificar empresa del mandante.
4. **Unidades de negocio** → **Divisiones** → **Departamentos**: crear registro de prueba con prefijo `UAT-2.7-` en nombre.
5. Abrir **Solicitud**: verificar que combos UN / División / Departamento muestran el registro `UAT-2.7-*`.
6. Marcar matriz TSV columnas `usuario_clave_ok` y `incidencia`.

## Guión S2 — Listas (60–90 min)

1. **Configuración → Listas**: catálogo dinámico.
2. Por cada IdTabla del alcance: listar, intentar edición solo donde negocio sabe que es editable.
3. IdTabla **1** y **5/6**: contrastar con Solicitud / Reserva si el equipo lo tiene en UAT.
4. Registrar desvíos vs legado con captura y código de caso L01–L05.

## Guión S3 — Estructura física (90 min)

Seguir orden jerárquico:

1. Campamentos → Pabellones (filtro campamento).
2. Tipos de módulo y Estándares de habitación.
3. Módulos: cascada campamento → pabellón; intentar desactivar solo con datos de prueba.
4. Verificar enlace menú legado (si el menú BD aún muestra `/app/config/...`) abre solapa NewRest.

Detalle casos: [`SGH-2.2-estructura-fisica-registro.md`](SGH-2.2-estructura-fisica-registro.md).

## Sesión S4 — Cierre

1. Re-ejecutar solo casos con incidencias **P1/P2** corregidas.
2. Completar acta en [`SGH-2.7-validacion-maestros-usuarios-clave.md`](SGH-2.7-validacion-maestros-usuarios-clave.md) § Acta.
3. Actualizar [`../SGH-2.7-plan-actividad.md`](../SGH-2.7-plan-actividad.md) tabla por pantalla.

## Evidencia

- Capturas en gestor de incidencias; no commitear RUT ni datos personales al repo.
- Opcional: grabación interna con consentimiento del equipo.