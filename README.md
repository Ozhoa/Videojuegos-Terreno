# Videojuegos-Terreno
Prueba de creacion de terreno en este caso montañas en un clima frio 

Ejecución y navegación de la escena
Requisitos previos
Tener instalado Unity (versión recomendada: la misma usada en el proyecto).
Contar con el proyecto correctamente clonado o descargado desde el repositorio.
Cómo ejecutar la escena
Abrir Unity Hub.
Seleccionar "Open Project" y cargar la carpeta raíz del proyecto.

Una vez cargado el entorno, ubicar la escena principal en:

Assets/Scenes/

(o la carpeta correspondiente donde se encuentre la escena).

Hacer doble clic sobre la escena para abrirla.
Presionar el botón Play (▶) en la parte superior del editor para iniciar la simulación.
Navegación dentro de la escena

El usuario puede interactuar con el objeto principal (cubo) mediante el teclado:

W / Flecha ↑ → Movimiento hacia adelante
S / Flecha ↓ → Movimiento hacia atrás
A / Flecha ← → Movimiento hacia la izquierda
D / Flecha → → Movimiento hacia la derecha

El movimiento está implementado utilizando el sistema de físicas mediante un componente Rigidbody, lo que permite una interacción más realista con el entorno.

Controles adicionales en el editor

Durante la ejecución en el editor de Unity:

Mouse + clic derecho → Rotar la vista de la cámara
Scroll del mouse → Zoom
W, E, R → Herramientas de mover, rotar y escalar objetos (modo edición)
Consideraciones
El objeto controlable debe tener asignado el script MovimientoCubo.
El componente Rigidbody debe estar activo para que el movimiento funcione correctamente.
Se recomienda desactivar la gravedad o restringir rotaciones si se desea un control más estable.
