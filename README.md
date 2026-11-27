# Práctica AR Foundation

Scripts: `./Scripts/CarBehaviour.cs`, `./Scripts/ScoreManager.cs`, `./Scripts/SpiderSpawner.cs`

![Codelab original](./GIFs/1.gif)

![Versión modificada](./GIFs/2.gif)

## Configuración

Hice lo que decía el tutorial: instalé el Unity 2020.3 LTS con la plantilla de URP, XR Plugin Management, AR Foundation y ARCore XR Plugin, además del paquete inicial del Codelab. En Android activé ARCore, quité Vulkan dejando OpenGLES3, puse el Minimum API Level en 24 y cambié a IL2CPP con ARM64. También añadí el AR Background Renderer Feature en el ForwardRenderer para que se viera la cámara.

En la escena dejé el AR Session, la Directional Light con LightEstimation y un solo AR Session Origin con la AR Camera etiquetada como MainCamera, el AR Plane Manager, el AR Raycast Manager y el DrivingSurfaceManager, porque poner un segundo AR Session Origin aparte hacía que la retícula flotara mal.

## Ejercicio

### Adapta el juego del coche del Codelab de AR Foundation: los paquetes suman 1 punto, una araña resta 1 punto y la puntuación se muestra en pantalla.

Partiendo del juego del Codelab, donde el coche sigue a la retícula sobre el plano bloqueado y recoge paquetes que van reapareciendo, añadí un sistema de puntuación en pantalla y una araña de la Asset Store.

A la araña le pasé los materiales a URP y la dejé como prefab con la misma escala que el paquete, el tag Spider y un Box Collider en modo Trigger. El SpiderSpawner hace lo mismo que el PackageSpawner: la coloca en un punto al azar del plano bloqueado y saca otra en cuanto desaparece.

En pantalla puse un Canvas con un Text que empieza en "Puntos: 0" y lo actualiza ScoreManager. En CarBehaviour modifiqué OnTriggerEnter para que al tocar un paquete sume 1 punto y lo destruya, y al tocar la araña por su tag reste 1 punto y la destruya.
# PracticaARFoundation
