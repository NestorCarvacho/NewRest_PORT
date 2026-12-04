# Combo buscable (`combo-buscable.js`)

Componente único para desplegables con opciones y búsqueda.

## Cuándo usarlo

- Cualquier `<select>` que cargue opciones (catálogo, Mid, formulario, filtros).
- Marcar en markup: `class="selector-buscable"` y `data-sgh-combo="1"`.
- Ajax remoto (ej. usuarios): `data-select2-ajax="1"` + `montarComboAjax` en el módulo.

No invocar `jQuery().select2()` fuera de `wwwroot/js/core/combo-buscable.js`.

## API

- `montarCombo(select, opciones?)` — monta o remonta.
- `montarComboAjax(select, config)` — búsqueda remota.
- `llenarOpciones(select, [{ value, text, padre? }], vacio?)` — solo DOM.
- `actualizarCombo(select, opciones?, vacio?)` — llenar + montar.
- `repoblarOpcionesIdEtiqueta(select, [{ id, etiqueta }], valor?, config?)` — catálogos Seguridad.
- `inicializarCombosEn(contenedor)` / `destruirCombosEn(contenedor)` — escaneo de formularios.
- `marcarComboBuscable(select)` — aplica clases/atributos estándar.

## Integración

- `formularios.js` y filtros del escritorio delegan aquí.
- `catalogos-seguridad.js` reexporta helpers legacy (`inicializarSelect2`, `poblarSelect`).