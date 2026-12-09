# Plan de ejecución — SGH 2.7 (vivo)

Ver épica [`SGH-2.7-validacion-funcional-maestros.md`](SGH-2.7-validacion-funcional-maestros.md).  
Detalle de casos y acta: [`actividades/SGH-2.7-validacion-maestros-usuarios-clave.md`](actividades/SGH-2.7-validacion-maestros-usuarios-clave.md).

## Hecho

| ID | Entregable |
|----|------------|
| — | Documentación épica 2.7 + plan + matriz de UAT (repo) |
| **2.7.0 (parcial)** | Baseline técnico: `tools/sgh-2.7-gate.sh`, `SGH.Tests/Uat/Sgh27MaestrosGateTests`, `Docs/datos/sgh-2.7-gate-hoteldB.sql` |
| **2.7.1 (paquete)** | [`actividades/SGH-2.7-paquete-prueba-facilitador.md`](actividades/SGH-2.7-paquete-prueba-facilitador.md), [`datos/sgh-2.7-matriz-uat.tsv`](datos/sgh-2.7-matriz-uat.tsv) |

## Pendiente

| ID | Acción |
|----|--------|
| **2.7.0** | Resto gate: HOTELDB UAT (`010`, `011`), `MenusPerfil`, inventario SP en servidor, build UAT publicada, QA manual matriz TSV |
| **2.7.1** | Firmar alcance Listas en gestor; calendarizar usuarios clave |
| **2.7.2** | Sesión S1 organización; S2 listas; S3 estructura física |
| **2.7.3** | Regresión Solicitud (combos); smoke menú Configuración (SGH 1.5) |
| **2.7.4** | Acta; cierre o segunda ronda según P1/P2 |

## Orden respecto a otras épicas

```text
2.1.x / 2.2.x implementado
  → QA interno (2.1.5, QA 2.2 en plan)
  → 2.7.0 gate
  → 2.7.2 sesiones negocio
  → correcciones
  → 2.7.4 acta
  → (paralelo posible) 2.2.7 deploy todos los ambientes
```

## Estado por pantalla (rellenar en UAT)

| Pantalla | QA interno | Usuario clave | Acta |
|----------|------------|---------------|------|
| Listas (lote acordado) | [ ] | [ ] | |
| Empresas | [ ] | [ ] | |
| Áreas empresa | [ ] | [ ] | |
| Unidades de negocio | [ ] | [ ] | |
| Divisiones | [ ] | [ ] | |
| Departamentos | [ ] | [ ] | |
| Campamentos | [ ] | [ ] | |
| Pabellones | [ ] | [ ] | |
| Tipos módulo | [ ] | [ ] | |
| Estándares habitación | [ ] | [ ] | |
| Módulos | [ ] | [ ] | |
| Regresión Solicitud | [ ] | [ ] | |