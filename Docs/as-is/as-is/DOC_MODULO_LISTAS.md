# Módulo: Listas maestras

## 1. Propósito y Descripción General
Administra catálogos de valores utilizados por distintas áreas del sistema. La API agrupa valores por tabla lógica y minera; la interfaz permite seleccionar una lista y editar sus ítems.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/configuracion/lista/listas.js`, `components/Forms/SearchListaForm.js`, `NewItemListaForm.js`.
- **Flujo de Navegación / Vistas:** `/app/config/lista`.
- **Entradas e Interacciones del Usuario:** Selección de catálogo, alta/edición y eliminación de ítems, ordenamiento/listado; el formulario valida que el nombre no esté vacío y recarga el catálogo tras guardar.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/listas/minera/{minera}` | `ListasControllers.GetAllListas` | Obtiene catálogos para minera. |
| GET | `/api/listas/{idTabla}?tipo={tipo}&valor1={valor1}` | `ListasControllers.GetListaById` | Consulta valores por tabla/tipo/valor. |
| GET | `/api/listas/todas/{idTabla}` | `ListasControllers.GetListaByIdTabla` | Obtiene todos los valores de una tabla lógica. |
| GET | `/api/listas/minera/{minera}/tabla/{idTabla}` | `ListasControllers.GetListasByMineraTablaTipo` | Obtiene valores por minera y tabla; responde `404` si no hay resultados. |
| POST | `/api/listas` | `ListasControllers.CreateLista` | Agrega ítem. |
| PUT | `/api/listas/{idTabla}` | `ListasControllers.UpdateLista` | Actualiza ítem identificado también por tipo/valor. |
| DELETE | `/api/listas/{idTabla}?valor1={valor1}&minera={minera}&usuario={usuario}` | `ListasControllers.DeleteItemLista` | Elimina ítem con contexto de minera y usuario. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `Listas` (`Lista`); clave compuesta configurada en `RepositoryContext`: (`IdTabla`, `Valor1`).
- **Operaciones:** Lectura con `LIS_ObtieneListas` y `LIS_ObtenerListasPorMinera`; creación/actualización/borrado por `IListaRepository`. El código no documenta todas las tablas internas de sus procedimientos.
- **Campos Clave / Relaciones:** `IdTabla`, `Tipo`, `Descripcion`, `Valor1`, `Orden`, `IsEditable`, fechas y usuarios de auditoría.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. **RN-01:** Cada catálogo se identifica por `IdTabla`; en el modelo, cada ítem queda identificado por `IdTabla` y `Valor1`.
2. **RN-02:** La creación desde la pantalla usa la minera y el usuario actual, y valida un nombre no vacío antes de enviar.
3. **RN-03:** La API respeta `IsEditable` como atributo del ítem; la autorización de escritura requiere rol `all`.
4. **RN-04:** La API devuelve conflicto funcional `422` cuando el resultado de alta/baja reporta error; la pantalla muestra el detalle y refresca la lista después de guardar.
