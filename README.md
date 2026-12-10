# TOUR360 — Visita virtual del instituto

Proyecto Unity de un recorrido virtual por las instalaciones del instituto mediante fotografías panorámicas de 360°. La escena permite cambiar de ubicación y explorar distintos espacios del centro, como pasillos, escaleras, patios y plantas del edificio.

## Qué contiene

- **Panorámicas 360°** en `Assets/textures (panoramas)/`, con nombres que identifican zonas y recorridos del edificio.
- **Escena principal**: `Assets/Tour3602.unity`.
- **Gestor del recorrido**: `Assets/TourManager.cs`, que aplica las panorámicas a la esfera de visualización y permite avanzar entre ellas.
- **Configuración XR** basada en XR Management, OpenXR y XR Interaction Toolkit.
- **Materiales, ajustes y dependencias** necesarios para abrir el proyecto en Unity.

## Requisitos

- Unity **6000.3.9f1**.
- Git.
- Git LFS: las fotografías panorámicas están almacenadas con Git LFS y deben descargarse para que el recorrido se vea correctamente.

## Descargar el proyecto completo

No basta con descargar el ZIP normal de GitHub: los archivos gestionados por Git LFS pueden aparecer como pequeños archivos de referencia en vez de como imágenes reales.

La forma recomendada es clonar el repositorio y descargar los objetos LFS:

```bash
git lfs install
git clone --depth 1 https://github.com/gabrielbfsk8/TOUR360.git
cd TOUR360
git lfs pull
```

El uso de `--depth 1` evita descargar el historial antiguo, que contiene archivos generados de compilaciones anteriores.

## Abrir el recorrido en Unity

1. Abre Unity Hub.
2. Añade la carpeta `TOUR360` clonada.
3. Ábrela con Unity **6000.3.9f1**.
4. En la ventana Project, abre `Assets/Tour3602.unity`.
5. Espera a que Unity importe los recursos y resuelva los paquetes.

Si las panorámicas no aparecen, comprueba que Git LFS esté instalado y ejecuta `git lfs pull` desde la carpeta del proyecto.

## Controles del recorrido

El script `TourManager.cs` está preparado para avanzar a la siguiente panorámica pulsando el **botón A del mando derecho** del visor XR. El cambio puede incluir una transición de fundido si se ha asignado el CanvasGroup correspondiente en el Inspector.

El orden de las ubicaciones depende del orden de las texturas asignadas al array `panoramas` en el componente `TourManager` de la escena.

## Realidad virtual y compilación

El proyecto incluye OpenXR y XR Interaction Toolkit. La configuración final depende del visor y de la plataforma de destino:

- Revisa `Project Settings → XR Plug-in Management`.
- Comprueba que OpenXR esté habilitado para la plataforma que vayas a utilizar.
- Para Android, instala desde Unity Hub Android Build Support, Android SDK & NDK Tools y OpenJDK.

## Estructura del repositorio

```text
Assets/
  textures (panoramas)/   Fotografías 360° del instituto
  Tour3602.unity          Escena principal del recorrido
  TourManager.cs          Cambio de panorámicas y control XR
Packages/                 Dependencias de Unity
ProjectSettings/          Configuración del proyecto
```

## Mantenimiento

Las carpetas de caché, temporales, soluciones de IDE, información de depuración y copias de seguridad de compilaciones no forman parte del recorrido y se excluyen del repositorio mediante `.gitignore`.

Se conserva `Assets/_Recovery` porque contiene escenas de recuperación de Unity; no se elimina como si fuera una caché sin verificar antes que el proyecto no las necesite.
