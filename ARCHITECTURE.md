# Arquitectura: Clean Architecture

La solución **SGH** sigue **Clean Architecture** (Robert C. Martin): políticas de negocio en el centro; frameworks y detalles técnicos en el borde. La regla que no se negocia es la **regla de dependencias**: el código fuente solo depende hacia adentro.

## Anillos y proyectos

| Anillo (Clean) | Proyecto | Responsabilidad |
|----------------|----------|-----------------|
| Entidades y reglas de negocio | `SGH.Domain` | `Reglas*`, entidades, puertos de dominio (`IConsulta*`, `IComando*`) |
| Casos de uso | `SGH.Application` | Use cases, DTOs, `Mid/` (orquestación por `opcion`), sesión de aplicación |
| Adaptadores (gateways) | `SGH.Infrastructure` | SQL Server (Dapper y `AD_Global`), implementación de puertos, correo, Excel, PDF |
| Adaptadores (UI + composición) | `SGH.Web` | Razor Pages, controladores Mid, `wwwroot`, **composition root** |

`SGH.Tests` valida reglas, casos de uso y las restricciones de dependencia entre ensamblados.

## Regla de dependencias (grafo permitido)

```
SGH.Web  ──────────────►  SGH.Application  ──►  SGH.Domain
   │                              ▲
   │                              │
   └──────────►  SGH.Infrastructure ─┘
```

- **Domain** no referencia ningún otro proyecto de la solución.
- **Application** solo referencia **Domain**.
- **Infrastructure** referencia **Application** y **Domain** (implementa puertos definidos en capas internas).
- **Web** referencia **Application** e **Infrastructure** solo para presentación y registro DI; no accede a datos ni ejecuta SQL.

Prohibido: `Application → Infrastructure`, `Domain → Application|Infrastructure`.

## Composition root

El cableado de DI vive en **`SGH.Web`**:

- `Program.cs` invoca `AddCapasSgh(configuration)` (`SGH.Web/Composition/ComposicionCapas.cs`).
- Ese método llama, en orden: `AddAplicacion()` y luego `AddInfraestructura(configuration)`.
- **Infrastructure no registra Application**; cada capa expone solo su propio `Add*`.

## Flujo de una petición (pantalla Mid)

Patrón de adaptador de presentación **MVC + Mid** (convención NewRest, compatible con Clean):

1. Browser → POST JSON con `opcion` a ruta `…/Mid/Mid{Modulo}.cs`.
2. **Web** (`Controller`): auth, antiforgery, valida catálogo de opciones, delega en el Mid.
3. **Application** (`Mid*`): alcance de sesión, `Reglas*` de dominio, caso de uso o puerto.
4. **Infrastructure**: procedimientos almacenados / adaptadores técnicos.
5. Respuesta HTTP 200 con `{ "registros": … }` (`EjecucionMid` / `RespuestaDeMid`).

El Mid es **capa de aplicación** (caso de uso o fachada delgada), no un bypass de Clean.

## Cuenta y otros flujos sin Mid

Login y operaciones de cuenta usan **use cases** inyectados desde PageModels (`IPreautenticarUsuario`, etc.): misma regla de dependencias, otro adaptador de UI.

## Verificación automática

En `SGH.Tests/Architecture/ReglasCleanArchitectureTests.cs` se comprueban las referencias entre ensamblados. Tras cambios estructurales, ejecutar:

```shell
dotnet test SGH.sln
```

## Documentación complementaria

- Plantilla y checklist de módulos: `Docs/prompt-proyecto/arquitectura-base.md`
- Flujo pantalla a pantalla: `Docs/prompt-proyecto/flujo-mvc-mid.md`