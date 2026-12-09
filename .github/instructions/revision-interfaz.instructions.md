---
applyTo: "**/*.cshtml, **/*.js, **/*.css"
---

# Checklist de revisión de interfaces SGH

Aplicá esta lista al implementar o modificar una pantalla, módulo o flujo visual. No des por terminada una pantalla porque compile: revisá el comportamiento real en la aplicación local y comparalo con los patrones existentes del repositorio.

## Antes de cambiar

- [ ] Leé las directrices del proyecto en `Docs/prompt-proyecto/` y el documento de `Docs/as-is/` correspondiente al comportamiento funcional.
- [ ] Identificá una o más pantallas actuales equivalentes y reutilizá sus componentes, estilos y convenciones antes de crear patrones nuevos.
- [ ] Confirmá el alcance de autorización y de sesión. No amplíes permisos ni aceptes del navegador el campamento, mandante o usuario que deben venir de la sesión del servidor.

## Navegación y presentación

- [ ] Si la pantalla tiene secciones principales, presentalas con el patrón de solapas existente: estado activo claro, panel relacionado, navegación por teclado y diseño adaptable.
- [ ] Para formularios o flujos auxiliares, usá el panel lateral compartido cuando corresponda; verificá apertura, cierre, foco y contenido en tamaños de pantalla habituales.
- [ ] Usá las tablas y controles compartidos del sistema en lugar de crear equivalentes locales. Revisá estados con datos, vacíos, carga y error.
- [ ] Compará jerarquía, espaciado, tarjetas, encabezados, botones, campos y colores con módulos implementados. Comprobá tema claro y oscuro, responsive y que no se dependan de estilos o librerías que la página no carga.

## Notificaciones y mensajes

- [ ] Para avisos de éxito, error o advertencia, reutilizá `crearAvisos()` / `mostrarAviso` de `SGH.Web/wwwroot/js/core/avisos.js`; el aviso global debe aparecer abajo a la derecha.
- [ ] No agregues bandas, alertas o toasts locales que dupliquen el patrón global. Conservá mensajes junto al campo solo cuando ayuden a corregir una validación específica.
- [ ] Verificá que el tipo del aviso corresponda al resultado y que los errores no se oculten ni se presenten como éxitos.

## Traducciones y accesibilidad

- [ ] Localizá todo texto visible con el mecanismo compartido `SGHI18n` y sus diccionarios; no agregues traducciones aisladas si existe una clave compartida.
- [ ] Revisá también el contenido dinámico: títulos de paneles, botones, errores, confirmaciones, estados vacíos, tablas, placeholders y opciones de combos buscables.
- [ ] Probá cambiar el idioma con la pantalla abierta y volver a cargarla. Confirmá que no queden textos en otro idioma en las lenguas habilitadas por el selector.
- [ ] Traducí etiquetas accesibles (`aria-label`, `title`) y mantén nombres de datos del usuario o del catálogo sin traducir.
- [ ] Comprueba etiquetas asociadas a campos, roles de solapas/paneles, foco visible y uso por teclado.

## Prueba funcional y cierre

- [ ] Recorre los flujos principales de punta a punta, incluidas validaciones, cancelación, éxito, error, carga y estado vacío.
- [ ] Verifica en la aplicación local después de una recarga, no solo en el código. Comprueba los controles interactivos y el aspecto visual.
- [ ] No guardes, elimines ni alteres datos reales durante la comprobación; usa escenarios de solo lectura o datos de prueba autorizados.
- [ ] Ejecuta `dotnet build SGH.sln` y `dotnet test SGH.sln`. Informa resultados y cualquier limitación que impida validar una parte.
- [ ] Resume qué se comprobó visual y funcionalmente, qué pruebas se ejecutaron y qué limitaciones quedan pendientes.
