\# Manufacturing Technical Practice — WIP \& Raw Material Control



Aplicación Full-Stack para la gestión de catálogos de Customers, Raw Materials y el seguimiento de Work in Process (WIP) en piso de producción.



\## Tecnologías Utilizadas

* Base de Datos: SQL Server
* Backend: .NET 9 Web API + Entity Framework Core 9 + Scalar (OpenAPI)
* Frontend: Angular (Standalone Components)



Tabla adicional agregada: WipRawMaterial

El diagrama de Manufacturing establece una relación de muchos a muchos entre WIP y RawMaterial. Para representar esta relación se requiere una tabla intermedia (WipRawMaterial) para relacionar ambas llaves foráneas (WipId, RawMaterialId), almacenar el atributo de la relación (QuantityUsed) y conservar los campos Enabled, Updated y UpdatedBy





\## Instrucciones de Ejecución



* Base de Datos (SQL Server)

  1. Abrir SQL Server Management Studio (SSMS)
  2. Abrir y ejecutar el archivo Database/schema.sql para crear la base de datos ManufacturingDB, se crearán las 4 tablas e insertará datos iniciales de prueba



* Backend (.NET 9 Web API)

  1. Abrir la solución ManufacturingApi/ManufacturingApi.sln en Visual Studio 2022
  2. En ManufacturingApi/appsettings.json, actualizar la cadena DefaultConnection con el nombre de tu instancia local de SQL Server:

     * "Server=TU\_INSTANCIA\_SQL;Database=ManufacturingDB;Trusted\_Connection=True;TrustServerCertificate=True;"
  3. Ejecutar el proyecto en Visual Studio
  4. La API iniciará y abrirá la interfaz de documentación Scalar en /scalar/v1 (https://localhost:7210/scalar/v1).



* Frontend (Angular)

  1. Abrir una terminal en Client/manufacturing-client.
  2. Verificar que la propiedad baseUrl en src/app/services/manufacturing.service.ts coincida con el puerto HTTPS/HTTP en el que levantó tu API (https://localhost:7210/api).
  3. Instalar dependencias y ejecutar la aplicación:

&#x09;npm install

&#x09;ng serve -o

&#x20;  4. Abrir el navegador en http://localhost:4200



