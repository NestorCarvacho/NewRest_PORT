# Diagnóstico: Sistema de Temas e Idiomas SGH

**Fecha**: 2026-12-07
**Estado Actual**: Sistema parcialmente implementado
**Alcance**: Auditoría y mejora siguiendo `prompt-temas-e-idiomas.md`

---

## **1. Estado Actual**

### ✅ Implementado

#### **Temas**
- **Archivo**: `wwwroot/js/core/tema.js` (40 líneas)
- **Funcionalidad**:
  - Interruptor visual (switch) con luna/sol
  - Toggle entre oscuro/claro
  - Persistencia en `localStorage` con clave `sgh.tema`
  - Aplicación automática al cargar (antes de DOMContentLoaded)
  - Accesibilidad básica: `role="switch"`, `aria-checked`
  
- **Archivo**: `wwwroot/css/tema.css` (~150 líneas)
- **Funcionalidad**:
  - Estilos oscuro (pista `#352a23`, indicador `#f9e3ce`)
  - Estilos claro (pista `#efe4d9`, indicador `#ffda9d`)
  - Transición 0.2s en indicador
  - Focus visible en selectores

#### **Idiomas**
- **Archivo**: `wwwroot/js/core/idioma.js` (678 líneas)
- **Funcionalidad**:
  - Soporta 4 idiomas: Español (es), Inglés (en), Portugués (pt), Francés (fr)
  - Matriz de traducción con 200+ mensajes
  - Persistencia en `localStorage` con clave `sgh.idioma`
  - Cambio inmediato sin recarga de página
  - MutationObserver para traducir elementos insertados dinámicamente
  - Sincronización con servidor via cookie `.AspNetCore.Culture`
  - API pública: `window.SGHI18n.idioma()`, `window.SGHI18n.traducir(texto)`

#### **Componentes Razor**
- **`_SelectorTema.cshtml`**: Botón interactivo con luna/sol SVG
- **`_SelectorIdioma.cshtml`**: Select nativo con 4 opciones

---

### ⚠️ Incompleto o No Implementado

#### **Paleta de Colores**
- ❌ No existe archivo de constantes CSS con la paleta recomendada
  - Falta: Peach, Caramel, Burgundy, Eggshell, Blizzard, Gray, Deep, Green, Teal
  - Impacto: Difícil mantener coherencia visual

#### **Tema Oscuro - Glass Cálido**
- ⚠️ Parcialmente implementado en `tema.css`
- ❌ Falta:
  - Degradados radiales naranja/caramelo en fondo principal
  - `backdrop-filter: blur(22px) saturate(160%)` en tarjetas
  - Gradientes en superficies de navegación
  - Fondo de respaldo si el navegador no soporta glass effect

#### **Estados de Campos**
- ❌ No implementado:
  - Visualización distintiva de campos bloqueados (disabled/readonly)
  - Rayas alternadas (`#e5dfdb` / `#d9d1cc` en claro)
  - Rayas alternadas (`#51443c` / `#423831` en oscuro)
  - Validación de contraste WCAG AA

#### **Componentes Select Nativo**
- ⚠️ Parcialmente:
  - Selector de idioma tiene estilos básicos
  - Falta: `color-scheme: dark;` / `color-scheme: light;` en selects
  - Falta: Opciones del select con estilos en tema oscuro

#### **Matriz de Empresas (SGH 2.6)**
- ⚠️ Nueva pantalla creada
- ❌ Falta:
  - Verificar que soporte temas claro/oscuro
  - Agregar traducciones al `idioma.js`
  - Revisar contraste visual en ambos temas

#### **Tests**
- ❌ No automatizados:
  - Sin tests de persistencia localStorage
  - Sin tests de WCAG AA
  - Sin tests de cambio inmediato

---

## **2. Gaps vs. Especificación**

| Requisito | Estado | Notas |
|-----------|--------|-------|
| Interruptor luna/sol | ✅ Hecho | Funciona, pero sin `prefers-reduced-motion` |
| Tema oscuro por defecto | ✅ Hecho | Correcto |
| Persistencia `sgh.tema` | ✅ Hecho | localStorage + fallback |
| Cambio inmediato sin recargar | ✅ Hecho | Funciona bien |
| Paleta base definida | ❌ Falta | No hay constantes CSS |
| Glass cálido (oscuro) | ⚠️ Parcial | Fondo sólido, sin blur |
| Contraste WCAG AA | ⚠️ Manual | No validado |
| Campos bloqueados/readonly | ❌ Falta | Sin visualización distintiva |
| Color-scheme en selects | ❌ Falta | Falta en CSS |
| Idiomas: es, en, pt, fr | ✅ Hecho | Funciona |
| Detección navegador | ✅ Hecho | Fallback es |
| Persistencia `sgh.idioma` | ✅ Hecho | localStorage |
| Cookie `.AspNetCore.Culture` | ✅ Hecho | Sincronizado |
| Cambio inmediato idioma | ✅ Hecho | MutationObserver funciona |
| Traducciones dinámicas | ✅ Hecho | Elementos insertados se traducen |
| Traducción Matriz Empresas | ❌ Falta | No agregada al idioma.js |
| `prefers-reduced-motion` | ❌ Falta | Sin soporte |

---

## **3. Prioridades para Implementación**

### **Alta Prioridad**
1. **Paleta de colores** - Base para coherencia visual
2. **Glass cálido** - Identidad visual del tema oscuro
3. **Campos bloqueados/readonly** - Accesibilidad visual
4. **Traducción Matriz Empresas** - Funcionalidad completa SGH 2.6
5. **Color-scheme en selects** - UX nativa del navegador

### **Media Prioridad**
1. **prefers-reduced-motion** - Accesibilidad (WCAG)
2. **Validación contraste WCAG AA** - Accesibilidad
3. **Tests automatizados** - Confiabilidad
4. **Documentación** - Mantenibilidad

### **Baja Prioridad**
1. Mejoras futuras en componentes terceros

---

## **4. Archivos a Modificar/Crear**

```
SGH.Web/
├── wwwroot/
│   ├── css/
│   │   ├── tema.css ✏️ Extender
│   │   └── variables-colores.css 🆕 Crear
│   └── js/core/
│       ├── tema.js ✏️ Mejorar (prefers-reduced-motion)
│       └── idioma.js ✏️ Agregar traducciones Matriz Empresas
├── Pages/
│   └── Shared/
│       └── _SelectorTema.cshtml ✏️ Revisar accesibilidad
└── Docs/
    └── IMPLEMENTACION-TEMAS-IDIOMAS.md 🆕 Crear
```

---

## **5. Comandos Propuestos**

```powershell
# 1. Compilar
dotnet build SGH.sln --configuration Debug

# 2. Tests (si existen)
dotnet test SGH.sln

# 3. Validar contraste (herramienta futura)
# npm run audit:wcag (si se agrega)
```

---

## **6. Próximos Pasos**

1. ✏️ Crear `variables-colores.css` con paleta base
2. ✏️ Extender `tema.css` con glass cálido y campos
3. ✏️ Mejorar `tema.js` para `prefers-reduced-motion`
4. ✏️ Agregar traducciones a `idioma.js` para Matriz Empresas
5. ✏️ Revisar contraste WCAG AA visualmente
6. ✏️ Crear tests de persistencia
7. ✏️ Documentar cambios en IMPLEMENTACION-TEMAS-IDIOMAS.md

---

**Fin del Diagnóstico**
