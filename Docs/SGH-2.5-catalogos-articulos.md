# SGH 2.5: catálogo de artículos

Se agregan las pantallas MVC/Mid para grupos de artículos, artículos y estados. Las lecturas y mutaciones usan exclusivamente procedimientos almacenados SQL Server en `ConnectionStrings:Hoteldb`; el Mid toma campamento, mandante y usuario de la sesión de servidor, y el endpoint POST exige antiforgery.

## Procedimientos almacenados

Se reutilizan los procedimientos heredados `GRP_GrupoArticulos*`, `ART_Articulos*` y `ESTART_EstadosArticulo*`. Las consultas y mutaciones con ID comprueban primero la pertenencia del grupo/artículo al campamento de la sesión; el campamento y el usuario de auditoría no se aceptan desde el cliente.

Páginas: `/Configuracion/GruposArticulos`, `/Configuracion/Articulos` y `/Configuracion/EstadosArticulo`.
