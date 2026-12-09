# SGH 2.4 · Maestros operativos

Implementación MVC + Mid para Turnos, Precios, Plantillas de ubicación y Activos.
La sesión del servidor define mandante, campamento y usuario; el JSON del navegador
no puede elegir ese alcance. Los cuatro POST usan antiforgery y el sobre `{ registros }`.

## Alcance funcional conservado

| Módulo | Operaciones migradas | Limitaciones del legado |
|---|---|---|
| Turnos | Listar, obtener, crear, editar y eliminar. Listado por empresa mandante de sesión; filtro opcional de inactivos. | La eliminación física puede ser rechazada por las referencias existentes (por ejemplo, áreas, reservas y solicitudes); se muestra el error en vez de ocultarlo. |
| Precios | Listar, obtener y editar conceptos y banderas. | **No hay alta ni eliminación en el API legado.** La UI no ofrece esas acciones. `PRC_GuardaPrecios` guarda monto cero al desactivar un concepto. |
| Plantillas de ubicación | Listar por campamento/estado, obtener, crear y editar. El listado y la edición de datos principales/días funcionan sin la base externa de archivos. | `PLTUBI_GuardaPlantillaUbicacion` conserva el guardado legado cuando no se envían archivos. Adjuntos, imágenes, descargas y eliminación quedan bloqueados hasta que el sinónimo `files.PlantillaUbicacionFiles` resuelva correctamente a `HOTELDB_FILES`; la limitación se comunica en la sección Archivos, no en el listado, que sigue el comportamiento legado. El modelo permite límites y ventanas opcionales. |
| Activos | Filtrar por nombre, pabellón, módulo y habitación; obtener, crear, editar y eliminar. | `ACT_ActivoModifica` no actualiza `Descripcion`, aunque acepta el parámetro. La pantalla lo informa al editar. La eliminación puede rechazarse si el activo está en uso y un cambio de ubicación puede rechazarse si hay una orden en curso. |

No se agregan opciones `crear` o `eliminar` para Precios: hacerlo contradiría el as-is.
Eliminación de Turnos, Plantillas y Activos sigue la semántica física de los procedimientos
legados (no se convierte a baja lógica).

En Plantillas, el listado y el detalle consultan primero los datos principales y los días;
la consulta de metadatos de archivos es dinámica y opcional. Si el sinónimo de archivos no
resuelve (como en LocalDB sin `HOTELDB_FILES`), la página mantiene el CRUD de datos sin
adjuntos (listado, consulta, alta y edición), sin mostrar una limitación global en el listado.
El Mid bloquea carga, descarga y eliminación con un mensaje explícito en la sección Archivos
para no perder ni dejar huérfanos archivos que no puede verificar.
Al configurar el almacén, la disponibilidad se detecta automáticamente y se habilitan esas
acciones.

## Procedimientos

Los procedimientos legados se conservan: `ACT_Activo*`, `PRC_ObtienePrecios`,
`PRC_GuardaPrecios` y `PLTUBI_GuardaPlantillaUbicacion`. El script
[`012_deploy_sgh_2_4_maestros_operativos.sql`](../SGH.Infrastructure/Persistence/012_deploy_sgh_2_4_maestros_operativos.sql)
agrega wrappers acotados por sesión y consultas administrativas para los flujos que el
as-is no cubre directamente (incluido el CRUD de Turnos).

Desplegar ese script en HOTELDB antes de usar las pantallas. El build y las pruebas unitarias
no ejecutan scripts SQL ni modifican la base de datos.

## Rutas

| Página | POST Mid |
|---|---|
| `/Configuracion/Turnos` | `/Configuracion/Mid/MidTurnos.cs` |
| `/Configuracion/Precios` | `/Configuracion/Mid/MidPrecios.cs` |
| `/Configuracion/PlantillasUbicacion` | `/Configuracion/Mid/MidPlantillasUbicacion.cs` |
| `/Configuracion/Activos` | `/Configuracion/Mid/MidActivos.cs` |

Los cuatro endpoints y páginas requieren `AdministrarUsuarios`. El catálogo de navegación
acepta las rutas heredadas `/app/config/turno`, `/app/config/precio`,
`/app/config/plantillaubicacion` y `/app/config/activos`.
Desde el escritorio, los cuatro módulos se abren en solapas; sus rutas directas se conservan
y cargan la misma solapa inicial.

Los comandos que devuelven únicamente parámetros de salida usan `AD_Global`. Se conserva
lectura Dapper para los procedimientos legados de guardado que devuelven el detalle del
registro o el mensaje de resultado como filas; descartarlas impediría conservar el contrato.
