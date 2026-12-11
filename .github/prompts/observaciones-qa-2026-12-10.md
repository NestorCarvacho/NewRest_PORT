## Observaciones QA
* el perfil gestiónTI puede cambiar de campamento dentro de la misma sesion iniciada despues del login
* agregar un cbo con buscador en e login para no buscar el campamento por nombre, porque hay perfiles que tienen muchos campamentos para poder logearse o administrar
* el sistema de turno es para poder generar reservas necesarios apra poder cubrir el tiempo de estadía.
* el turno debería mostrar turno "tipo-turno" como por ejemplo 10x10 - dia || 10x10 - turno noche
* el sistema de turnos en la selección de reserva su está seleccionado por turno fraccionará los dias de reserva por los dias de turno, por ejemplo si el switch está seleccionado "si" el turno es 4x3 quiere decir que la habitación, quedando disponible 3 dias, lo s que estpan libres, en caso de que sea 10x10 por ejemplo la habitación quedará bloqueada 10 dias y los proximos 10 dias (libres) no estará bloqueado para que quede disponible para otra asignación.
* en el formulario los campos obligatorios deben estar informados por un asterisco, los campos son:
    - Grupo empresa
    - fecha solicitud (default hoy)
    - fechas CheckIn
    - fechas CheckOut
    - correo electronico
* el detalle de historial completo por habitaicón mediante filtros en la reserva, para poder mostrar quien utilizó la habitación
* implementar un boton de "anular reserva" que funcione de manera individual y masivo, el boton para anular debe ser color rojo
* cambiar el nombre de btn a "anular" a "revertir checkIn" y "revertir CheckOut"
* se puede anular una reserva finalizada
* en la opción de editar reserva la fecha de reserva no debe ser modificable, debe ser solo lectura (bloqueado)
* fix/ verificar si cuando uno crea una habitación se crea 2 veces (duplicidad de creación de habitaciones)
* mostrar la habitación utiizada al editar la reserva en la tabla de la reserva
* se puede cambiar la persona en la reserva y cambiar la habitación
* al modificar la fecha de salida de tener validación de habitación en caso de que se quiera alargar la estadía
* censo, en el filtro censo no se habilita el aplicar filtro si no está seleccionado modulo y piso
* los censos al ingresar el numero de camas utilizadas debe ser validado "onchange", evitando ingresar mas camas de las disponibles
* cuando hay diferencias entre ocupado y checkIn pintar cuadro de input en naranja
* excuir del senso las habitaciones bloqueadas
* los estados de la habitación son siempre disponibles cuando se crea
* eliminar minutos del higenización del formularío
* ocultar reervable, uso por turno y uso exclusivo del formulario
* agregar columna de inactivo/activo en tabla de habitaciones
* fix -> las habitaciones una vez que se inactivan no está la posiblidad de activar
* en habitaciones el btn de acciones queda visible cuando se presiona otro btn de la tabla, preferible usar hover desplazado a la derecha