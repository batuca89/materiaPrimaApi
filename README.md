🚀 Sistema de Control de Materia Prima
Este proyecto utiliza Clean Architecture con .NET 8, Entity Framework Core y SQL Server corriendo en Docker.

🛠 Requisitos Previos
Docker Desktop instalado y corriendo.

.NET 8 SDK.

SQL Server Management Studio (SSMS) o Azure Data Studio.

🐳 Gestión de Docker
1. Levantar la infraestructura (Primera vez)
Este comando descarga la imagen de SQL Server y levanta la base de datos en segundo plano.

Bash

docker-compose up -d
2. Detener los contenedores
Bash

docker-compose stop
3. Eliminar todo (Limpieza total)
Cuidado: Esto borra los datos de la base de datos si no usas volúmenes.

Bash

docker-compose down
💾 Gestión de Base de Datos (Entity Framework)
Para ejecutar estos comandos, abre la terminal en la carpeta raíz de la solución.

1. Crear una nueva migración
Cuando modifiques una Entidad en el proyecto Domain o una Configuración en Infrastructure, ejecuta:

PowerShell

dotnet ef migrations add NombreDeLaMigracion --project Infrastructure --startup-project Materia_prima
2. Actualizar la base de datos en Docker
Para impactar los cambios de las migraciones en el contenedor de SQL Server:

PowerShell

dotnet ef database update --project Infrastructure --startup-project Materia_prima
3. Revertir última migración (Solo local)
Si te equivocaste y quieres borrar la migración antes de subir el código:

PowerShell

dotnet ef migrations remove --project Infrastructure --startup-project Materia_prima
🔄 Flujo de Desarrollo cuando hay cambios
Si un compañero subió cambios al código o tú modificaste el Dockerfile, sigue estos pasos para actualizar tu entorno:

Bajar cambios de Git: git pull

Reconstruir contenedores:

Bash

docker-compose up -d --build
Aplicar migraciones nuevas:

Bash

dotnet ef database update --project Infrastructure --startup-project Materia_prima
🏗 Estructura del Proyecto
Domain: Entidades, Interfaces de Repositorios y Excepciones de negocio. (No depende de nadie).

Application: Servicios, DTOs y Mapeos (Mapster).

Infrastructure: DbContext, Migraciones e Implementación de Repositorios.

Materia_prima (API): Controladores y Middlewares.

📝 Notas Adicionales
Swagger: Una vez corriendo, accede a https://localhost:7001/swagger (o el puerto configurado) para probar los endpoints.

Mapster: Los mapeos se encuentran en Application/Mappings/MapsterConfig.cs. Si agregas campos nuevos a las entidades y DTOs, verifica si necesitas reglas especiales allí.

Logs: Puedes ver los logs del contenedor de base de datos con:

Bash

docker logs -f sqlserver_db