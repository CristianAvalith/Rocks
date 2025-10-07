# ROCKSAI

## Dependencias:

NodeJS v22.14.0 o superior

## Notas:

- Trabajo en proceso

## Instalacion:

- Descargar este repositorio en tu computadora.

- Abrir repositorio en Visual Studio Code o tu IDE preferido.

- En la raiz del proyecto, crear un archivo .env cuyo contenido debe ser entregado por los desarrolladores. No se incluye en este repositorio por razones de seguridad.

- En la terminal, descargar las dependencias de NodeJs con el comando npm i

- Ejecutar la aplicacion usando el comando npm run dev

## Versiones:

- v0.1.0 | Primer commit. Se incorporo enrutado, darkmode, pantalla de carga, tostadas y pagina not found.

- v0.2.0 | Se creo un componente separado para la carga de imagenes con zoom. Se creo la lógica de visualizacion de multiples imagenes junto con su paginación. Se cambiaron los colores usando un archivo de colores constantes.

- v0.3.0 | Se agrego todo el funcionamiento de seleccion de pozos (conjuntos de imagenes).

- v0.4.0 | Se reemplazo la paginacion por un sistema de carrousel de imagenes.

- v0.5.0 | Se corrigio un bug con WebGL que no permitia multiples imagenes con zoom. Se corrigieron los botones de control de imagenes. Se adaptaron los estilos para poder mostrar 13 imagenes a la vez, ademas de cambiar los botones del carrusel.

- v0.6.0 | Se agrego la creacion de marcadores haciendo doble click en cualquier imagen. Se almacenan en backend los marcadores y se cargan junto con las imagenes.

- v0.7.0 | Se corrigio un bug en ImageWithZoom que no permitia dockerizar.

- v0.8.0 | Se agregó Tailwind. Se pasaron algunos estilos de Css a Tailwind. Se agregó un Header y cambiaron algunos componentes de posición. Se agregó Logo Y-TEC. Se agregó descripción de profundidad en cada imagen.

- v0.9.0 | Se modificó el Header. Se cambiaron estilos. Se eliminaron archivos 'colors.ts' 'page.module.css'. Se cambiaron colores personalizados. En el page se modificó espacios entre cajas. Se agregó imagen de fondo en modo oscuro y claro con una opacidad distinta en cada caso. Se modificó el estilo en el 'WellSelector.tsx' y en 'ImageWithZoom.tsx'

- v0.10.0 | Se creo un desplegable que muestra detalles de una marca. Se incorporo la logica necesaria para mostrar el desplegable de forma dinamica en diferentes situaciones. Se agrego la logica necesaria para que la marca seleccionada cambie de color y el resto no. Se creo la ecuacion necesaria para calcular la profundidad de una marca y se almaceno en su title. Se implemento el uso de el desplegable cuando se ve una imagen en pantalla completa.

- v0.10.1 | Se hizo un merge con correccion de conflictos.

- v0.11.0 | Se hizo un cambio de estilo en markDetailsStyle.

- v0.12.0 | Se agrego la opcion de borrar una marca.

- v0.12.1 | Se agrego la opcion de agregar una nota en una marca. Se creo el formulario con validaciones para crear notas con texto e imagenes. Se agrego el desplegable hacia abajo que muestra una nota.

- v0.13.0 | Se agrego la edicion y borrado de notas. Se agrego la posibilidad de mostrar imagenes en el desplegable de una nota.

- v0.14.0 | Se agrego una regla a la izquierda. Se cambiaron los estilos de los botones del panel derecho. Se sacó la imagen de fondo y se agregó un opcional. Se centro el label del select. Se cabiaron los nombres de las rocas por su respectivo cajón. El color de fondo oscuro se cambió por un tono de gris.

- v0.14.1 | Se hizo un merge con correccion de conflictos.

- v0.15.0 | Se agrego la logica necesaria para editar y borrar notas.

- v0.16.0 | Se cambio el estilo de los botones en el panel derecho. Se agregó margen en las imagenes cargadas.

- v1.0.0 | Se corrigio el readme con el titulo correcto. Se completo el primer MVP.

- v1.1.0 | Se corrigio un bug en las notas. Se corrigieron algunos hover de botones.
