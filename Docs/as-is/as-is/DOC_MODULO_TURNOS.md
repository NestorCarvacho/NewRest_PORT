# Módulo: Turnos

## 1. Propósito y Descripción General
Administra sistemas de turno asociados a empresa mandante y áreas de empresa; registra días trabajados, días libres y cantidad de sábanas programadas.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/configuracion/turno/turnos.js`, `turnoNew.js`, `turnoEdit.js`, `components/Forms/NewTurnoForm.js`.
- **Flujo de Navegación / Vistas:** `/app/config/turno`, `/app/config/turno/new`, `/app/config/turno/:id/edit`.
- **Entradas e Interacciones del Usuario:** La lista carga turnos del mandante actual; formulario de filtro, alta, edición, reinicio de filtros y eliminación con confirmación.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/turnos?empresaMandanteId={id}` | `TurnoController.GetAllTurnos` | Lista turnos por mandante. |
| GET | `/api/turnos/{id}` | `TurnoController.GetTurnoById` | Obtiene turno. |
| POST | `/api/turnos` | `TurnoController.CreateTurno` | Crea turno. |
| PUT | `/api/turnos/{id}` | `TurnoController.UpdateTurno` | Actualiza turno. |
| DELETE | `/api/turnos/{id}` | `TurnoController.DeleteTurno` | Elimina turno. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `Turnos`, `Empresas`, `Listas` (tipo de turno) y `AreasEmpresa`.
- **Operaciones:** Lectura y CRUD mediante `ITurnoRepository`; los cambios de entidad se guardan en el contexto.
- **Campos Clave / Relaciones:** Nombre, empresa mandante, `DiasTrabajados`, `DiasLibres`, `SabanasProgramados`, tipo de turno, estado y auditoría; el área puede referenciar turno (`AreaEmpresa.TurnoId`).

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. **RN-01:** El turno requiere nombre, empresa mandante, días trabajados/libres, sábanas programadas y tipo de turno.
2. **RN-02:** El tipo de turno se acompaña de `TipoTurnoTabla` y `TipoTurno`, asociado a un elemento de `Lista`.
3. **RN-03:** La lista filtra turnos usando el mandante de sesión y expone estado activo.
4. **RN-04:** El borrado devuelve `409` cuando hay datos relacionados (error FK `547`).
5. **RN-05:** Los cambios requieren autorización/rol `all`; la pantalla confirma el borrado antes de solicitarlo.
