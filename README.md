# TOUR360

Proyecto de visita virtual 360° del instituto, desarrollado con Unity y configurado para experiencias de realidad virtual.

## Requisitos

- **Unity 6000.3.9f1** (versión indicada por el proyecto en `ProjectSettings/ProjectVersion.txt`).
- Git.
- Git LFS, necesario para descargar los recursos gráficos y otros archivos grandes almacenados mediante LFS.

## Descargar el proyecto

Clona el repositorio con historial superficial y descarga los objetos LFS:

```bash
git lfs install
git clone --depth 1 https://github.com/gabrielbfsk8/TOUR360.git
cd TOUR360
git lfs pull
```

> Es importante usar Git LFS. Descargar el repositorio como ZIP desde GitHub puede dejar archivos LFS como pequeños archivos de texto de referencia, en lugar de descargar los recursos reales.

## Abrir en Unity

1. Abre Unity Hub.
2. Selecciona **Add** y elige la carpeta clonada.
3. Abre el proyecto con **Unity 6000.3.9f1**.
4. Abre la escena `Assets/Tour3602.unity`.

La primera apertura puede tardar mientras Unity importa los recursos y reconstruye los archivos generados.

## Realidad virtual

El proyecto incluye configuración de XR Management, OpenXR y XR Interaction Toolkit. Para probarlo en un visor:

1. Conecta y configura el visor según las instrucciones de su fabricante.
2. Comprueba que el runtime OpenXR correspondiente esté activo.
3. En Unity, revisa **Project Settings → XR Plug-in Management** y la configuración de OpenXR para la plataforma de destino.
4. Selecciona la plataforma adecuada en **Build Settings**.

Para compilar para Android, instala también **Android Build Support**, junto con SDK, NDK y OpenJDK desde Unity Hub.

## Estructura principal

- `Assets/`: escenas, scripts y recursos del proyecto.
- `Packages/`: dependencias de Unity.
- `ProjectSettings/`: configuración del proyecto.
- `Assets/TourManager.cs`: lógica de gestión de las panorámicas.

## Notas

- No borres `Assets/_Recovery` sin comprobar antes su contenido: puede contener material de recuperación útil.
- Las carpetas de caché, compilación y copias de seguridad generadas por Unity no son necesarias para abrir el proyecto y no deberían versionarse.
- Si Unity muestra errores de paquetes, abre **Window → Package Manager** y espera a que termine de resolver las dependencias.
