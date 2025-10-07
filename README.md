# Rocks
Descripción

Rocks es una aplicación diseñada para resolver el problema de visualizar imágenes de gran tamaño directamente en el navegador.
A través de una técnica de mosaicos (tiling), similar a la utilizada por Google Maps, las imágenes se cargan de forma dinámica y progresiva:
a medida que el usuario realiza zoom o se desplaza, los detalles de mayor resolución se cargan automáticamente.

Actualmente, el sistema incluye imágenes de prueba, pero está preparado para manejar más de 10 imágenes superiores a 100 MB sin comprometer el rendimiento.

⚙️ Tecnologías utilizadas
Backend

.NET 8

NetVips → librería de procesamiento de imágenes optimizada para alto rendimiento.

Frontend

React

Snapdragon → librería utilizada para visualizar imágenes mediante mosaicos interactivos y zoom dinámico.

🚀 Objetivo

Esta prueba de concepto demuestra que es posible ofrecer una experiencia fluida con imágenes pesadas en el navegador, sin necesidad de predescargarlas completamente, optimizando ancho de banda y tiempo de carga.
