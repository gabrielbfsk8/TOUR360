# TOUR360 — Visita virtual del instituto

Proyecto Unity de un recorrido virtual por las instalaciones del instituto mediante fotografías panorámicas de 360°. La escena permite cambiar de ubicación y explorar distintos espacios del centro, como pasillos, escaleras, patios y plantas del edificio.

## Qué contiene el proyecto

- **70 fotografías panorámicas** en `Assets/textures (panoramas)/`.
- **Escena principal:** `Assets/Tour3602.unity`.
- **Gestor del recorrido:** `Assets/TourManager.cs`.
- **Configuración XR:** XR Management, OpenXR y XR Interaction Toolkit.
- **Materiales, recursos, paquetes y ajustes** necesarios para abrir el proyecto en Unity.

## Versión de Unity

El proyecto está preparado para **Unity 6000.3.9f1**. Se recomienda abrirlo con esa versión para evitar conversiones innecesarias.

## Descargar el proyecto completo

### Opción 1 — GitHub Release (recomendada)

Abre la sección [Releases](https://github.com/gabrielbfsk8/TOUR360/releases) y descarga `TOUR360-Unity-Source.zip` de la versión que quieras. El archivo adjunto a una Release no tiene la caducidad automática de los artefactos de GitHub Actions.

### Opción 2 — Descargar ZIP desde GitHub

1. Abre el repositorio: https://github.com/gabrielbfsk8/TOUR360
2. Pulsa **Code → Download ZIP**.
3. Extrae el ZIP y abre la carpeta desde Unity Hub.

**Importante: incluir los archivos Git LFS.** Las panorámicas y algunos recursos gráficos se almacenan mediante Git LFS. GitHub, por defecto, puede dejar en el ZIP pequeños archivos de referencia en lugar de los archivos originales. Para que **Code → Download ZIP** incluya los recursos reales, un administrador del repositorio debe activar:

`Settings → General → Archives → Include Git LFS objects in archives`

Esta opción hace que las descargas de ZIP consuman ancho de banda de Git LFS. La configuración es del repositorio, no se puede activar modificando un archivo del proyecto.

### Opción 3 — Clonar el proyecto con Git LFS

Si la opción anterior no está activada, esta es la forma fiable de obtener todos los recursos originales:

```bash
git lfs install
git clone --depth 1 https://github.com/gabrielbfsk8/TOUR360.git
cd TOUR360
git lfs pull
```

El parámetro `--depth 1` descarga solo el último estado del proyecto y evita bajar el historial antiguo.

## Publicar una nueva versión descargable

El flujo **Package complete Unity source** está en la pestaña **Actions**. Para publicar una nueva versión permanente:

1. Abre **Actions → Package complete Unity source**.
2. Pulsa **Run workflow**.
3. Introduce una etiqueta nueva, por ejemplo `source-v1.1`.
4. Ejecuta el flujo. Al terminar, el ZIP aparecerá adjunto a una GitHub Release.

También se puede publicar una versión creando una etiqueta con el formato `source-vX.Y.Z`. El flujo descarga los objetos LFS, comprueba que las panorámicas son archivos reales y genera el ZIP de distribución.

## Abrir el proyecto

1. Instala Unity **6000.3.9f1** desde Unity Hub.
2. Añade la carpeta del proyecto a Unity Hub.
3. Abre la escena `Assets/Tour3602.unity`.
4. Espera a que Unity importe los recursos y resuelva los paquetes.

Si las fotografías aparecen como archivos pequeños de texto o no se muestran, comprueba que Git LFS haya descargado los objetos reales.

## Controles actuales

El script `TourManager.cs` está preparado para avanzar a la siguiente panorámica pulsando el **botón A del mando derecho** del visor XR. El cambio puede incluir una transición de fundido si se ha asignado el CanvasGroup correspondiente en el Inspector.

El orden de las ubicaciones depende del orden de las texturas asignadas al array `panoramas` en el componente `TourManager` de la escena.

## Realidad virtual

El proyecto incluye XR Management, OpenXR y XR Interaction Toolkit. La configuración y compilación final dependen del visor y de la plataforma de destino. Para compilar para Meta Quest desde Unity, instala Android Build Support, Android SDK & NDK Tools y OpenJDK desde Unity Hub, y revisa la configuración XR de Android.

## Estructura principal

```text
Assets/
  textures (panoramas)/   Fotografías 360° del instituto
  Tour3602.unity          Escena principal
  TourManager.cs          Gestión del recorrido
Packages/                 Dependencias de Unity
ProjectSettings/          Configuración del proyecto
.github/workflows/        Automatización para empaquetar y publicar
README.md                 Esta documentación
```

## Qué no se incluye

No se versionan las carpetas de caché y temporales que Unity regenera, como `Library/`, `Temp/`, `Obj/` o `Logs/`. Tampoco se incluyen compilaciones exportadas. Esto reduce el tamaño de la descarga sin eliminar recursos fuente necesarios.

Se conserva `Assets/_Recovery` porque contiene material de recuperación de Unity y no se ha eliminado sin verificar su contenido.

## Estado de las compilaciones

Este repositorio contiene el **proyecto fuente Unity**. No se afirma que exista una APK de Meta Quest compilada y probada. Las aplicaciones instalables se publicarán como archivos separados en GitHub Releases cuando se hayan generado y comprobado en un visor.
