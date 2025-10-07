# POV - Aplicación de Imágenes
Requisitos previos

Tener instalado .NET SDK 8.0

Tener instalado y configurado SQL Server

⚙️ Configuración inicial

Configurar la cadena de conexión
En el archivo appsettings.Development.json, actualiza la cadena de conexión para apuntar a tu instancia local de SQL Server.
Ejemplo:

"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=POV;Trusted_Connection=True;TrustServerCertificate=True;"
}


Preparar las imágenes
Asegúrate de tener la carpeta Well (pozos) en la raíz del proyecto, con una carpeta por pozo, y dentro de cada una las imágenes correspondientes.
Ejemplo de estructura:

Well/
├── PozoA/
│   ├── img1.jpg
│   ├── img2.jpg
├── PozoB/
    ├── img1.jpg
    ├── img2.jpg


Ejecutar la aplicación
Desde la carpeta del proyecto API, corre el siguiente comando en la terminal:

dotnet run

📘 Documentación Swagger

Una vez levantado el proyecto, podés acceder a la documentación interactiva en:
👉 http://localhost:5411/swagger/index.html

🧠 Nota

Para generar los tiles (mosaicos) se debe ejecutar el primer metodo del swagger. El cual toma los archivos de wells y crea las rocas en la base y la carpeta tiles. 
