# Comparador de seguridad — ingreso legacy vs SGH

Herramienta de **laboratorio** para demostrar que el sistema nuevo (SGH / NewRest_PORT) responde mejor que el legacy ante intentos repetidos de ingreso con claves incorrectas.

## Qué hace

1. Lee una lista de **claves inventadas** (nunca incluyas contraseñas reales en el repositorio).
2. Para cada clave, llama al **legacy** (`POST /api/usuarios/preauthenticate` por defecto) y/o al **login Razor** de SGH (`POST /Cuenta/Login`, paso `credenciales`).
3. Clasifica la respuesta: intento fallido, contador de intentos, bloqueo de cuenta, límite por IP, etc.
4. Opcionalmente genera un informe Markdown para presentaciones.

## Preparación

```bash
cd tools/comparador-seguridad-ingreso
Copy-Item config.qa.ejemplo.json config.local.json   # PowerShell
# o: cp config.qa.ejemplo.json config.local.json
```

**QA Newrest (dic 2025):** el SPA abre en `https://sghqa.nwr-it.cl`, pero los POST de login van al **API** en `https://apisghqa.nwr-it.cl`. Si `config.local.json` aún dice `sghqa`, el script **redirige solo en memoria** a `apisghqa` y muestra un AVISO (desde el último `git pull`); conviene corregir el archivo con `Copy-Item config.qa.ejemplo.json config.local.json -Force`.

Comprobar URLs antes del demo:

```bash
python3 ataque_fuerza_bruta.py --acepto-laboratorio --validar-config \
  --config config.local.json --objetivo ambos
```

Legacy aprobado si `GET .../mensajeAutorizacion` devuelve JSON y `POST preauthenticate` responde 400 con credenciales inventadas. SGH requiere `dotnet run` y token en `/Cuenta/Login`.

Variables recomendadas (no commitear):

- Usuario de prueba con RUT conocido en QA.
- Tras la demo, ejecutar `he_sp_usuario_reiniciar_intentos` si la cuenta quedó bloqueada.

### `error_config` en objetivo SGH

Si aparece *SPA React legacy* o *sin `__RequestVerificationToken`*, `sgh.baseUrl` apunta al mismo IIS que el frontend React (p. ej. `https://sghqa.nwr-it.cl`). Ese host **no** es NewRest_PORT.

1. Levantar SGH en tu PC: desde `SGH.Web`, `dotnet run` (HTTPS suele ser `https://localhost:7079`).
2. En `config.local.json`:

```json
"sgh": {
  "baseUrl": "https://localhost:7079",
  "loginPath": "/Cuenta/Login",
  "verificarCertificadoTls": false
}
```

`legacy.baseUrl` puede seguir siendo QA; **SGH en la demo local casi siempre es localhost**, salvo que exista un despliegue .NET aparte con login Razor.

## Generar claves (longitud 3–10, MD5 legacy)

Sin archivo de diccionario:

```bash
python3 ataque_fuerza_bruta.py --acepto-laboratorio --generar-claves \
  --longitud-min 3 --longitud-max 10 --cantidad 200 \
  --objetivo legacy --config config.local.json --rut 12345678-9
```

Muestra en consola el MD5 del primer candidato. Si el API legacy pide el hash en el JSON, en config: `"enviarHashMd5": true`.

Política “al menos 3 tipos” en claves de 10 caracteres:

```bash
python3 ataque_fuerza_bruta.py --acepto-laboratorio --generar-claves \
  --longitud-min 10 --longitud-max 10 --minimo-tipos 3 --cantidad 100 ...
```

## Demo de fuerza bruta (prueba real HTTP)

Para la presentación usá **`ataque_fuerza_bruta.py`**: ráfaga de POST (sin pausa), salida en vivo y veredicto automático. Guion paso a paso: [`DEMO-FUERZA-BRUTA.md`](DEMO-FUERZA-BRUTA.md).

```bash
cd tools/comparador-seguridad-ingreso
python3 ataque_fuerza_bruta.py --acepto-laboratorio \
  --config config.local.json \
  --rut 12345678-9 \
  --cantidad 30 \
  --objetivo ambos \
  --paralelo-legacy 4 \
  --informe informe-demo.md
```

Diccionario por defecto: `diccionario_demo_fuerza_bruta.txt` (claves débiles típicas + sufijos si pedís más de `--cantidad`).

## Uso (comparador simple)

```bash
python3 tools/comparador-seguridad-ingreso/comparador_ingreso.py \
  --config tools/comparador-seguridad-ingreso/config.local.json \
  --rut 12345678-9 \
  --claves tools/comparador-seguridad-ingreso/claves.demo.txt \
  --objetivo ambos \
  --informe /tmp/comparacion-ingreso.md
```

Solo legacy:

```bash
python3 tools/comparador-seguridad-ingreso/comparador_ingreso.py \
  --config config.local.json --rut 12345678-9 --claves claves.demo.txt --objetivo legacy
```

## Ajustar el contrato del legacy

Si el API legacy usa otros nombres de campo JSON, editá `legacy.campos` en el config:

```json
"campos": { "rut": "usuario", "clave": "password" }
```

La documentación as-is del legacy está en `Docs/as-is/as-is/DOC_MODULO_AUTENTICACION.md` (`preauthenticate` / `authenticate`).

## Qué destacar en la demo

| Control | Legacy (típico) | SGH (NewRest_PORT) |
|--------|------------------|---------------------|
| Hash de clave en reposo | MD5 (`CryptoService.MD5Hash`) | BCrypt + retiro progresivo de MD5 |
| Límite por IP en login | No documentado en RN | 8 intentos / 10 min (`RegistroVentanaIngreso`) |
| Bloqueo por RUT | Depende del SP legacy | 5 fallos → 30 min (`ReglasCuenta`) |
| Clave en memoria tras paso 1 | Flujo SPA | Servidor (`ClavePendienteAlmacen`), no reenvío al cliente |

## Autorización

Ejecutar **solo** en entornos controlados, con permiso del dueño del sistema y usuarios de prueba. No usar contra producción ni listas de contraseñas filtradas.