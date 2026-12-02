# Módulo: Precios

## 1. Propósito y Descripción General
Consulta y actualiza tarifas y banderas de activación de conceptos de alojamiento, lavado de sábanas/toallas, jabón y shampoo por empresa mandante.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/configuracion/precios/precios.js`, `precioEdit.js`, `components/Forms/NewPrecioForm.js`.
- **Flujo de Navegación / Vistas:** `/app/config/precio` y `/app/config/precio/:id/edit`; no hay ruta `new` registrada en `Layout.js`.
- **Entradas e Interacciones del Usuario:** La lista muestra precio y estado por concepto; el flujo de edición carga/guarda el registro. La página contiene handlers de alta/borrado, pero la API revisada no ofrece rutas POST/DELETE.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/precios?empresaMandanteId={id}` | `PrecioController.GetAllPrecios` | Lista precios por mandante. |
| GET | `/api/precios/{id}` | `PrecioController.GetPrecioById` | Obtiene precio. |
| PUT | `/api/precios/{id}` | `PrecioController.UpdatePrecio` | Actualiza precios y banderas. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** N/A como DbSet: `Precio`/`PrecioDto` son resultados de consulta y el contexto no declara `DbSet<Precio>`.
- **Operaciones:** Lectura y actualización a través de `PRC_ObtienePrecios`, `PRC_ObtienePrecio` y `IPrecioRepository`; la tabla física de persistencia no se identifica en el código revisado.
- **Campos Clave / Relaciones:** `Id`; precios y activadores para alojamiento, lavado de sábanas, jabón, shampoo y lavado de toallas.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. **RN-01:** Cada concepto mantiene precio y bandera activa independientes.
2. **RN-02:** La consulta se filtra por `empresaMandanteId`.
3. **RN-03:** La API solo expone lectura y actualización; no asumir alta ni eliminación soportada por backend.
4. **RN-04:** La edición rechaza objeto nulo o `ModelState` inválido; el método no consulta existencia por el ID de ruta antes de invocar el repositorio.
