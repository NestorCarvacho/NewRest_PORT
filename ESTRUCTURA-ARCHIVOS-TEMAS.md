# Estructura de Archivos - Implementación Temas e Idiomas

```
NewRest_PORT/
│
├── 📄 README-TEMAS-IDIOMAS.md                    ← GUÍA RÁPIDA (empezar aquí)
├── 📄 IMPLEMENTACION-TEMAS-IDIOMAS.md            ← Especificación completa
├── 📄 SGH-PROGRESO-TEMAS-IDIOMAS.md              ← Tracking y checklist
│
│
├── Docs/
│   ├── 📄 prompt-temas-e-idiomas.md              ← Especificación original (referencia)
│   └── prompt-proyecto/                          ← (Existente)
│
│
├── SGH.Web/
│   ├── wwwroot/
│   │   ├── css/
│   │   │   ├── 🆕 variables-colores.css          ← NUEVO: Paleta base (157 líneas)
│   │   │   │   • 10 colores base (Peach, Caramel, etc)
│   │   │   │   • Tema claro (gradientes lineales)
│   │   │   │   • Tema oscuro (Glass Effect)
│   │   │   │   • Variables reutilizables
│   │   │   │
│   │   │   ├── ✏️ tema.css                        ← Existente: Estilos tema (SIN CAMBIOS)
│   │   │   │   • Selector luna/sol
│   │   │   │   • Campos bloqueados
│   │   │   │   • Foco visible
│   │   │   │
│   │   │   └── login.css, cookies.css, ...       ← (Existentes)
│   │   │
│   │   └── js/
│   │       └── core/
│   │           ├── ✅ tema.js                     ← Interruptor oscuro/claro
│   │           │   • localStorage.sgh.tema
│   │           │   • role="switch", aria-checked
│   │           │   • Aplica antes del renderizado
│   │           │
│   │           ├── ✏️ idioma.js                   ← Traductor (MODIFICADO +14)
│   │           │   • 4 idiomas: es, en, pt, fr
│   │           │   • 200+ traducciones base
│   │           │   • 14 NUEVAS: Matriz Empresas
│   │           │   • MutationObserver (traducción dinámica)
│   │           │
│   │           └── ...otros JS
│   │
│   └── Pages/
│       └── Shared/
│           ├── ✏️ _Layout.cshtml                 ← MODIFICADO: Agregó variables-colores.css
│           │   <link rel="stylesheet" href="~/css/variables-colores.css" />
│           │   <link rel="stylesheet" href="~/css/tema.css" />
│           │   <script src="~/js/core/tema.js" />
│           │   <script src="~/js/core/idioma.js" />
│           │
│           ├── ✏️ _LayoutMinimo.cshtml            ← MODIFICADO: Agregó variables-colores.css
│           │
│           ├── ✏️ _LoginLayout.cshtml             ← MODIFICADO: Agregó variables-colores.css
│           │
│           ├── _SelectorTema.cshtml              ← (Existente, renderiza botón luna/sol)
│           ├── _SelectorIdioma.cshtml            ← (Existente, renderiza selector idiomas)
│           │
│           └── ...otras vistas
│
│
├── SGH.Tests/
│   └── ...tests (286/286 ✅ pasando)
│
│
└── .gitignore, SGH.sln, ...

```

---

## 🔍 Rutas Rápidas

### CSS - Paleta Base
📁 `SGH.Web/wwwroot/css/variables-colores.css`
- Líneas 1-10: Paleta 10 colores
- Líneas 11-50: Tema claro (:root)
- Líneas 51-100: Tema oscuro (html[data-tema="oscuro"])
- Líneas 101-157: Utilitarios y glass-effect

### JavaScript - Traductor
📁 `SGH.Web/wwwroot/js/core/idioma.js`
- Línea 1-50: Variables de función
- Línea 51-451: Matriz mensajes (200+ traducciones) ← Aquí agregar nuevas
- Línea 452-465: **14 NUEVAS traducciones Matriz Empresas** ✅
- Línea 466-500: Funciones de traducción
- Línea 501+: MutationObserver

### JavaScript - Interruptor
📁 `SGH.Web/wwwroot/js/core/tema.js`
- Línea 1-10: Variables (clave, tema default)
- Línea 11-20: Lectura localStorage
- Línea 21-30: Aplicar tema al DOM
- Línea 31-40: Event listener (DOMContentLoaded)

### Layouts - Integración CSS
📁 `SGH.Web/Pages/Shared/_Layout.cshtml`
- Línea ~XX: `<link ... variables-colores.css />` ← DEBE ir antes de tema.css
- Línea ~XX+1: `<link ... tema.css />`
- Línea ~XX+2: `<script ... tema.js />`
- Línea ~XX+3: `<script ... idioma.js />`

---

## 📝 Cambios de Una Línea

### 1. Nueva traducción en idioma.js
```javascript
// Línea 452-465 (agregar línea nueva):
["Texto español", "English", "Português", "Français"],
```

### 2. Nuevo color en variables-colores.css
```css
/* Línea ~15 (en :root): */
--color-nuevo: #RRGGBB;

/* También en html[data-tema="oscuro"]: */
--color-nuevo-oscuro: #RRGGBB;
```

### 3. Usar variable CSS en nuevo CSS
```css
/* Cualquier selector: */
color: var(--text-principal);
background: var(--bg-superficie);
border-color: var(--border-color);
```

---

## 🔗 Dependencias entre Archivos

```
variables-colores.css (define variables CSS)
        ↓
tema.css (usa variables CSS)
        ↓
_Layout.cshtml (carga ambas)
        ↓
tema.js (aplica data-tema al HTML)
        ↓
idioma.js (observa cambios en DOM)
```

**Importante**: El orden en _Layout.cshtml es CRÍTICO:
1. variables-colores.css **primero**
2. tema.css **después**
3. Scripts de tema/idioma **al final**

---

## ✅ Checklist de Compilación

```bash
# 1. Compilar
$ dotnet build SGH.sln --configuration Debug
✅ 0 Errores (variables-colores.css debe estar en wwwroot/css)

# 2. Tests
$ dotnet test SGH.Tests\SGH.Tests.csproj
✅ 286/286 pasados

# 3. Ejecutar
$ dotnet run --project SGH.Web\SGH.Web.csproj
✅ http://localhost:5194 (tema oscuro por default)

# 4. Verificar en navegador
✅ Interruptor luna/sol funciona
✅ Selector idiomas funciona
✅ CSS cargando (network tab: variables-colores + tema)
✅ localStorage: sgh.tema y sgh.idioma
```

---

## 🎯 Próxima Tarea

**Para agregar traducción nueva**:
1. Abrir `idioma.js`
2. Buscar: `["Faltan columnas obligatorias:",`
3. Ir a línea después: `],` (línea 465)
4. Agregar: `["Mi texto", "My text", "Meu texto", "Mon texte"],`
5. Compilar y probar

**Para crear nuevo color**:
1. Abrir `variables-colores.css`
2. En `:root`, agregar: `--color-micolor: #RRGGBB;`
3. En `html[data-tema="oscuro"]`, agregar variante si es necesario
4. Usar en CSS: `color: var(--color-micolor);`
5. Compilar

---

## 📞 Contacto

**Especificación**: [`Docs/prompt-temas-e-idiomas.md`](../Docs/prompt-temas-e-idiomas.md)
**Implementación completa**: [`IMPLEMENTACION-TEMAS-IDIOMAS.md`](../IMPLEMENTACION-TEMAS-IDIOMAS.md)
**Tracking**: [`SGH-PROGRESO-TEMAS-IDIOMAS.md`](../SGH-PROGRESO-TEMAS-IDIOMAS.md)
**Resumen visual**: [`README-TEMAS-IDIOMAS.md`](../README-TEMAS-IDIOMAS.md) ← Estás aquí

---

✅ **Status**: Completado y compilado
📊 **Tests**: 286/286 pasando
🚀 **Próximo**: Verificación en navegador
