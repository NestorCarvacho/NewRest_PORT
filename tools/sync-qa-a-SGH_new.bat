@echo off
setlocal EnableExtensions EnableDelayedExpansion

rem ============================================================================
rem  Sincroniza NewRest_PORT (rama cursor/observaciones-qa-2026-12-22-45b2) hacia
rem  francisco-palacios-newrest/SGH_new (rama fix/observaciones-qa-2026-12-22).
rem  Usar solo minusculas en DEST_BRANCH: en Windows dos ramas que solo difieren
rem  en mayusculas rompen fetch/pull (origin/FIX/... vs origin/fix/...).
rem
rem  Requisitos: Git para Windows (git + tar en PATH), acceso push al repo destino.
rem
rem  Uso:
rem    cd ruta\a\NewRest_PORT
rem    tools\sync-qa-a-SGH_new.bat
rem
rem  Rutas por defecto (%USERPROFILE%\source\repos):
rem    Origen:  C:\Users\nestor.carvacho\source\repos\NewRest_PORT
rem    Destino: C:\Users\nestor.carvacho\source\repos\SGH_new
rem
rem  Variables opcionales (antes de ejecutar):
rem    set SYNC_SOURCE_DIR=C:\Users\nestor.carvacho\source\repos\NewRest_PORT
rem    set SYNC_DEST_DIR=C:\Users\nestor.carvacho\source\repos\SGH_new
rem    set SYNC_WORK_DIR=...             rem obsoleto: usa SYNC_DEST_DIR=%SYNC_WORK_DIR%\SGH_new
rem    set SYNC_SKIP_PUSH=1              rem solo commit local, sin push
rem    set SYNC_RUN_BUILD=1              rem dotnet build al final
rem    set SYNC_RUN_PUBLISH=1            rem dotnet publish (implica build)
rem    set SYNC_COMMIT_PIN=9fa0295       rem fijar commit; omitir = ultimo de la rama fuente
rem ============================================================================

set "SOURCE_BRANCH=cursor/observaciones-qa-2026-12-22-45b2"
set "DEST_BRANCH=fix/observaciones-qa-2026-12-22"
set "DEST_REMOTE=https://github.com/francisco-palacios-newrest/SGH_new.git"
rem Opcional: set SYNC_COMMIT_PIN=9fa0295 para fijar un commit; si no, usa la punta de SOURCE_BRANCH
set "COMMIT_MSG_PREFIX=fix(qa): sync desde NewRest_PORT"

if not defined SYNC_SOURCE_DIR set "SYNC_SOURCE_DIR=%USERPROFILE%\source\repos\NewRest_PORT"
if not defined SYNC_DEST_DIR (
    if defined SYNC_WORK_DIR (
        set "SYNC_DEST_DIR=!SYNC_WORK_DIR!\SGH_new"
    ) else (
        set "SYNC_DEST_DIR=%USERPROFILE%\source\repos\SGH_new"
    )
)
call :normalize_path SYNC_SOURCE_DIR
call :normalize_path SYNC_DEST_DIR

set "SYNC_TEMP_DIR=!SYNC_DEST_DIR!\.qa-sync-temp"

echo.
echo === Sync QA: NewRest_PORT -^> SGH_new ===
echo Origen:  "!SYNC_SOURCE_DIR!"  rama %SOURCE_BRANCH%
echo Destino: "!SYNC_DEST_DIR!"  rama %DEST_BRANCH%
echo.

where git >nul 2>&1
if errorlevel 1 (
    echo [ERROR] No se encontro git en PATH. Instale Git para Windows.
    goto :fail
)

where tar >nul 2>&1
if errorlevel 1 (
    echo [ERROR] No se encontro tar en PATH. Use Git para Windows reciente o instale tar.
    goto :fail
)

pushd "!SYNC_SOURCE_DIR!" 2>nul
if errorlevel 1 (
    echo [ERROR] No existe SYNC_SOURCE_DIR: !SYNC_SOURCE_DIR!
    goto :fail
)

echo [1/7] Actualizando rama fuente...
git fetch origin %SOURCE_BRANCH% 2>nul
if errorlevel 1 (
    echo [AVISO] git fetch origin fallo; se usa el commit local.
)
git checkout %SOURCE_BRANCH% 2>nul
git pull origin %SOURCE_BRANCH% 2>nul

set "COMMIT_SHA="
if defined SYNC_COMMIT_PIN (
    for /f "delims=" %%H in ('git rev-parse --verify %SYNC_COMMIT_PIN% 2^>nul') do set "COMMIT_SHA=%%H"
)
if not defined COMMIT_SHA (
    for /f "delims=" %%H in ('git rev-parse --verify origin/%SOURCE_BRANCH% 2^>nul') do set "COMMIT_SHA=%%H"
)
if not defined COMMIT_SHA (
    for /f "delims=" %%H in ('git rev-parse --verify %SOURCE_BRANCH% 2^>nul') do set "COMMIT_SHA=%%H"
)
if not defined COMMIT_SHA (
    for /f "delims=" %%H in ('git rev-parse --verify HEAD') do set "COMMIT_SHA=%%H"
)
set "COMMIT_SHORT="
set "COMMIT_SUBJECT="
for /f "delims=" %%H in ('git rev-parse --short !COMMIT_SHA! 2^>nul') do set "COMMIT_SHORT=%%H"
for /f "delims=" %%H in ('git log -1 --format^=%%s !COMMIT_SHA! 2^>nul') do set "COMMIT_SUBJECT=%%H"
set "COMMIT_MSG=!COMMIT_MSG_PREFIX! !COMMIT_SHORT!: !COMMIT_SUBJECT!"
echo       Commit a volcar: !COMMIT_SHA! ^(!COMMIT_SHORT!^)
echo       !COMMIT_SUBJECT!
popd

set "DEST_DIR=!SYNC_DEST_DIR!"
if exist "!DEST_DIR!\.git" (
    echo [2/7] Actualizando clon destino...
    pushd "!DEST_DIR!"
    git fetch origin %DEST_BRANCH%
    git checkout %DEST_BRANCH%
    git pull origin %DEST_BRANCH%
    popd
) else (
    echo [2/7] Clonando SGH_new...
    git clone -b %DEST_BRANCH% %DEST_REMOTE% "!DEST_DIR!"
    if errorlevel 1 goto :fail
)

echo [3/7] Respaldando appsettings del destino si existen...
set "BACKUP_DIR=!SYNC_TEMP_DIR!\backup-appsettings"
if not exist "!BACKUP_DIR!" mkdir "!BACKUP_DIR!"
if exist "!DEST_DIR!\SGH.Web\appsettings.Development.json" (
    copy /Y "!DEST_DIR!\SGH.Web\appsettings.Development.json" "!BACKUP_DIR!\" >nul
)
if exist "!DEST_DIR!\SGH.Web\appsettings.json" (
    copy /Y "!DEST_DIR!\SGH.Web\appsettings.json" "!BACKUP_DIR!\appsettings.json.dest" >nul
)

echo [4/7] Volcando arbol git archive desde origen...
if not exist "!SYNC_TEMP_DIR!" mkdir "!SYNC_TEMP_DIR!"
set "ARCHIVE=!SYNC_TEMP_DIR!\qa-archive.tar"
if exist "!ARCHIVE!" del /f /q "!ARCHIVE!"

pushd "!SYNC_SOURCE_DIR!"
git archive !COMMIT_SHA! -o "!ARCHIVE!"
if errorlevel 1 (
    popd
    echo [ERROR] git archive fallo.
    goto :fail
)
popd

pushd "!DEST_DIR!"
tar -xf "!ARCHIVE!"
if errorlevel 1 (
    popd
    echo [ERROR] tar -xf fallo.
    goto :fail
)
if exist ".cursor" rmdir /s /q ".cursor"
if exist ".vs" rmdir /s /q ".vs"
popd
del /f /q "!ARCHIVE!"

echo [5/7] Restaurando appsettings de QA si habia backup...
if exist "!BACKUP_DIR!\appsettings.Development.json" (
    copy /Y "!BACKUP_DIR!\appsettings.Development.json" "!DEST_DIR!\SGH.Web\" >nul
    echo       Restaurado appsettings.Development.json
)

echo [6/7] Commit en SGH_new...
pushd "!DEST_DIR!"
git add -A
git diff --cached --quiet
if not errorlevel 1 (
    echo       Sin cambios respecto al indice; nada que commitear.
    goto :after_commit
)
git commit -m "!COMMIT_MSG!"
if errorlevel 1 (
    popd
    echo [ERROR] git commit fallo.
    goto :fail
)
:after_commit
popd

if defined SYNC_SKIP_PUSH (
    echo [7/7] Push omitido ^(SYNC_SKIP_PUSH^).
    goto :post
)

echo [7/7] Push a origin/%DEST_BRANCH%...
choice /C SN /M "Desea hacer git push ahora"
if errorlevel 2 goto :post
if errorlevel 1 (
    pushd "!DEST_DIR!"
    git push origin %DEST_BRANCH%
    if errorlevel 1 (
        popd
        echo [ERROR] git push fallo.
        goto :fail
    )
    popd
)

:post
if defined SYNC_RUN_PUBLISH set "SYNC_RUN_BUILD=1"
if defined SYNC_RUN_BUILD (
    echo.
    echo === dotnet build ===
    pushd "!DEST_DIR!"
    dotnet build
    if errorlevel 1 (
        popd
        echo [AVISO] dotnet build fallo.
    ) else popd
)
if defined SYNC_RUN_PUBLISH (
    echo === dotnet publish ===
    pushd "!DEST_DIR!"
    dotnet publish SGH.Web\SGH.Web.csproj -c Release -o .\publish
    popd
    echo Publicacion en: !DEST_DIR!\publish
)

echo.
echo === Listo ===
echo Siguiente en el servidor QA:
echo   - Ejecutar SQL: SGH.Infrastructure\Scripts\HOTELDB_desplegar_todo.sql
echo     ^(o parches PATCH_* si QA ya tenia release anterior^)
echo   - Desplegar carpeta publish si corresponde
echo   - Ctrl+F5 en el navegador
echo.
goto :end

:fail
echo.
echo Proceso abortado con errores.
exit /b 1

:end
endlocal
exit /b 0

:normalize_path
set "NP_VAR=%~1"
for %%I in ("!%NP_VAR%!") do set "%NP_VAR%=%%~fI"
exit /b 0