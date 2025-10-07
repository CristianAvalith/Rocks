POV - Aplicación de Rocas 10/4/25
1. Agregar el network
docker network create zoom-rock

2. Crear el contendedor para la base de datos.
* docker-compose up --build

3. Teniendo la carpeta Well (pozos) con una carpeta por pozo y dentro las imagenes crear la base de datos, abriendo el CMD desde ZoomRock.Api
* dotnet ef database update  --project ../ZoomRock.Persistance/ZoomRock.Persistance.csproj --startup-project ZoomRock.Api.csproj

-- Nota: 
Si el comando no funciona, verificar la conexión a la base de datos, puerto 5410.
Si el comando no funciona, asegurarse tener instalada la herramienta: dotnet tool install --global dotnet-ef

4. Generar los tiles ejecutando el metodo de geneción de tiles. 
