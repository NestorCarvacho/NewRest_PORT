# Guion de demo — fuerza bruta legacy vs SGH (prueba real)

Audiencia: mostrar en vivo que un atacante puede **seguir probando claves** contra el legacy, mientras **SGH corta** el ataque por IP y por cuenta.

## Objetivo del ataque

Probar **un RUT** con un **diccionario** (lista de claves posibles). El script:

- Reintenta hasta que la clave correcta **esté en el archivo** → entonces detecta **paso perfil** (`exito_preauthenticate`) y se detiene (`--hasta-perfil`, por defecto activo).
- No “adivina” contraseñas que no estén en el diccionario; para la demo, use un usuario QA con clave débil **incluida al final** del listado (`diccionario_con_clave_lab.ejemplo.txt`).

Con `--mostrar-clave` el JSON final incluye la clave en claro (solo laboratorio).

## Antes de la reunión (QA)

1. Usuario de prueba en HOTELDB QA (RUT conocido, **sin** ser un usuario real de producción).
2. `config.local.json` (partir de `config.qa.ejemplo.json`):
   - **Navegador legacy:** `https://sghqa.nwr-it.cl`
   - **API legacy (script):** `legacy.baseUrl` = `https://apisghqa.nwr-it.cl` + `POST /api/usuarios/preauthenticate` (clave en texto plano; MD5 en servidor).
   - **SGH:** `sgh.baseUrl` = `https://localhost:7079` (Razor con `dotnet run`), nunca el SPA `sghqa`.
   - Validación rápida: `python3 ataque_fuerza_bruta.py --acepto-laboratorio --validar-config --config config.local.json --objetivo ambos`
3. Ejecutar una vez en seco y guardar el informe de referencia:
   ```bash
   cd tools/comparador-seguridad-ingreso
   python3 ataque_fuerza_bruta.py --acepto-laboratorio \
     --config config.local.json --rut <RUT-QA> --cantidad 30 --objetivo ambos \
     --informe ensayo-informe.md
   ```
4. Si la cuenta quedó bloqueada: `EXEC dbo.he_sp_usuario_reiniciar_intentos @Rut = '...'` (ver `Docs/login-pendiente-revision-base-de-datos.md`).

## En la sala (10–15 min)

### 1. Contexto (1 min)

- Mismo RUT, mismo diccionario de claves débiles, mismo número de intentos.
- Tráfico **real** HTTP(S): no es un mock; son POST al login legacy y al login SGH.

### 2. Lanzar el ataque (en pantalla compartida)

```bash
python3 ataque_fuerza_bruta.py --acepto-laboratorio \
  --config config.local.json \
  --rut <RUT-QA> \
  --cantidad 30 \
  --objetivo ambos \
  --paralelo-legacy 4 \
  --informe demo-$(date +%Y%m%d).md
```

La consola muestra línea a línea:

- `[LEG nnn]` — cada intento legacy (muchas líneas `rechazado`, **sin** `limite_velocidad` ni `bloqueo_cuenta`).
- `[SGH nnn]` — tras ~5 intentos aparece contador de intentos restantes; tras ~8, **límite por IP** (`limite_velocidad_ip` / “Demasiados intentos”).

### 3. Qué decir mientras corre

| Momento | Legacy | SGH |
|--------|--------|-----|
| Intentos 1–5 | Sigue respondiendo JSON/HTML de error, **sin frenar la ráfaga** | Mensajes “Quedan N intentos” (cuenta) |
| Intentos 6–8 | Igual | Se acerca al tope por IP |
| 9+ | Aún acepta POST (demo típica) | Botón **Espere mm:ss** o cookie `sgh.espera` — **el ataque deja de ser viable** |

### 4. Cierre con el informe Markdown

Abrir `demo-*.md` y mostrar:

- `segundos_hasta_primera_defensa` en **sgh** (pocos segundos).
- `defensa_observada: false` en **legacy**.
- Bloque `veredicto_demo`.

### 5. Opcional: navegador

Abrir `/Cuenta/Login` en SGH después del ataque: debe verse el temporizador de espera (misma IP que el script).

## Números que respalda el código (no memorizar, citar la app)

- **SGH:** `RegistroVentanaIngreso.Tope = 8` en 10 minutos (por IP); `ReglasCuenta.IntentosAntesDeBloquear = 5` (por RUT).
- **Legacy (as-is):** `DOC_MODULO_AUTENTICACION` — MD5 en servidor; sin rate limit documentado en el API.

## Si el legacy no responde en QA

Ejecutar solo SGH en vivo y mostrar el informe del ensayo donde `objetivo=ambos` ya se ejecutó contra legacy la víspera.

```bash
python3 ataque_fuerza_bruta.py --acepto-laboratorio \
  --config config.local.json --rut <RUT-QA> --cantidad 30 --objetivo sgh
```