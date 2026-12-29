# Persistencia SQL (HOTELDB)

La fuente de verdad son los scripts por módulo bajo `SGH.Infrastructure/**/Persistence/*.sql`.
Cada carpeta documenta los procedimientos `he_sp_*` (y parches de esquema legado) de ese bounded context.

## Cómo actualizar una base existente

No hay un script único de instalación nueva: las bases QA/producción ya tienen HOTELDB.
Ante un cambio en la aplicación, ejecutá en SSMS (o `sqlcmd`) **solo los `.sql` del módulo tocado**,
en orden numérico dentro de esa carpeta (`001_`, `002_`, …).

Ejemplo (reserva):

```bash
sqlcmd -S localhost -d HOTELDB -E -i SGH.Infrastructure/Reserva/Persistence/003_sp_reserva_anular.sql
```

Los scripts usan `CREATE OR ALTER` cuando aplica; repetir la ejecución es seguro.

## Módulos con scripts

| Carpeta | Alcance |
|---------|---------|
| `Cuenta/Persistence` | Login |
| `Navegacion/Persistence` | Menú y entradas de configuración |
| `Censo/Persistence` | Censo y QR |
| `Habitacion/Persistence` | Habitaciones, baños, tipos de cama |
| `Reserva/Persistence` | Reservas y turnos |
| `Solicitud/Persistence` | Solicitudes y pasajeros |
| `Empresa/Persistence` | Maestros empresa / organización |
| `EstructuraFisica/Persistence` | Campamentos, pabellones, módulos |
| `Seguridad/Persistence` | Perfiles y usuarios (admin) |
| `Inventario/Persistence` | Inventario escritorio |
| `Listas/Persistence` | Seeds de listas (p. ej. tipos empresa) |

`SGH.Infrastructure/Persistence/` solo contiene infraestructura .NET (`FabricaConexionSql.cs`), no scripts de despliegue.

## Diagnóstico (opcional)

- `T2_investigacion_local.sql` — consultas para turnos en entorno local.
- `solicitud_diagnostico_habitacion_disponible.sql` — habitación disponible en solicitud.

No forman parte del contrato de la app; no ejecutarlos en producción salvo soporte.

## Después de aplicar SQL

Recargar la aplicación. El catálogo de solicitud en el navegador puede cachearse unos minutos.