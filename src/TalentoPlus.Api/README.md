README — TalentoPlus S.A.S. (API REST)
¿Qué es este proyecto?

TalentoPlus S.A.S. es una solución para modernizar la gestión de empleados.
Antes todo se manejaba en Excel y eso generaba datos repetidos y procesos lentos.

Esta primera parte del proyecto corresponde a la API REST, creada en C# con .NET y conectada a MySQL, lista para trabajar con la misma base que usará la aplicación web.

¿Qué incluye esta API?

Esta API permite que los empleados puedan interactuar con el sistema de forma segura.

Funcionalidades implementadas

✅ Departamentos públicos

Cualquier cliente puede consultar los departamentos válidos.

✅ Autoregistro de empleado

Un empleado puede registrarse con datos básicos.

Se guarda en base de datos.

Se envía un correo real de bienvenida usando SMTP.

✅ Login y JWT

El empleado inicia sesión.

La API devuelve un token JWT.

✅ Endpoints protegidos
Con el token, el empleado puede:

Consultar su propia información sin exponer datos de otros.

Descargar su Hoja de Vida en PDF.

✅ PDF dinámico

Se genera una Hoja de Vida básica con la información real almacenada.

✅ Arquitectura por capas
Separación clara de:

API (controladores)

Aplicación (interfaces/servicios)

Dominio (entidades)

Infraestructura (base de datos, Identity, PDF, correo)

✅ Base de datos en Aiven
Se puede usar MySQL en la nube (Aiven) sin problemas.

Estructura del proyecto
src/
TalentoPlus.Api
TalentoPlus.Application
TalentoPlus.Domain
TalentoPlus.Infrastructure

Requisitos para ejecutarlo

.NET instalado

Acceso a una base de datos MySQL
(puede ser Aiven o local)

Configuración rápida (muy simple)

Este proyecto usa variables de entorno para datos sensibles.
Eso evita guardar contraseñas dentro del código.

Variables necesarias

Crea un archivo .env en la raíz del proyecto (junto a src):

MYSQL_CONNECTION="Server=TU_HOST;Port=TU_PUERTO;Database=defaultdb;User=TU_USER;Password=TU_PASSWORD;SslMode=Required;"

JWT_SECRET="TU_SECRETO_LARGO"
JWT_ISSUER="TalentoPlus.Api"
JWT_AUDIENCE="TalentoPlus.Client"

Smtp__Host="smtp.gmail.com"
Smtp__Port="587"
Smtp__User="rainbownheladeria@gmail.com"
Smtp__Password="TU_APP_PASSWORD"
Smtp__From="rainbownheladeria@gmail.com"


📌 Importante:
Si usas Gmail, la contraseña debe ser una App Password, no tu contraseña normal.

¿Cómo ejecutar la API?

En la carpeta raíz del proyecto:

dotnet run --project src/TalentoPlus.Api

¿Cómo crear la base de datos y tablas?

Si es la primera vez ejecutando:

dotnet ef database update \
-p src/TalentoPlus.Infrastructure \
-s src/TalentoPlus.Api


Esto crea automáticamente:

Empleados

Departamentos

Tablas de autenticación (Identity)

Departamentos incluidos

Según el archivo Excel de referencia, el sistema incluye:

Contabilidad

Logística

Marketing

Operaciones

Recursos Humanos

Tecnología

Ventas

Probar la API en Swagger

Cuando ejecutes el proyecto, abre en el navegador:

/swagger


Ahí podrás probar todo sin herramientas externas.

Orden recomendado de pruebas

Listar departamentos

Registrar empleado

Debe llegar correo real

Login

Copiar token

Autorizar token en Swagger

Consultar mi información

Descargar mi PDF

Notas importantes

El endpoint de perfil del empleado usa el token para identificarlo,
por eso NO se envía documento en la URL.

El PDF se genera con los datos reales del sistema.

La base de datos puede ser local o en la nube.

Estado actual del proyecto

✅ API lista y conectada a MySQL
✅ Autenticación implementada
✅ PDF funcionando
✅ Departamentos cargados
🚧 Próxima fase: Aplicación Web Administrador, Excel Import y Dashboard IA

Autor

Proyecto desarrollado como parte de la prueba técnica de TalentoPlus S.A.S.


---


README — TalentoPlus S.A.S. (REST API)
What is this project?

TalentoPlus S.A.S. is a solution created to modernize employee management.
Previously, everything was handled through Excel files, which caused duplicated data, outdated information, and slow manual processes.

This first part of the solution is the REST API, built with C# and .NET and connected to MySQL, ready to share the same database that will be used by the web application.

What does this API include?

This API allows employees to interact with the system safely and properly.

Implemented features

✅ Public departments

Any client can retrieve the official list of departments.

✅ Employee self-registration

An employee can register with basic information.

The data is stored in the database.

A real welcome email is sent using SMTP.

✅ Login and JWT

The employee can log in.

The API returns a JWT token.

✅ Protected endpoints
With a valid token, the employee can:

Access their own information without exposing other employees’ data.

Download their simplified CV in PDF format.

✅ Dynamic PDF

The CV is generated using real data stored in the system.

✅ Layered architecture
Clear separation of:

API (controllers)

Application (interfaces/services)

Domain (entities)

Infrastructure (database, Identity, PDF, email)

✅ Aiven MySQL support
The API works correctly with MySQL hosted in Aiven.

Project structure
src/
TalentoPlus.Api
TalentoPlus.Application
TalentoPlus.Domain
TalentoPlus.Infrastructure

Requirements

.NET installed

Access to a MySQL database
(Aiven or local)

Quick configuration (very simple)

This project uses environment variables for sensitive data.
This prevents storing passwords or secrets inside the code.

Required variables

Create a .env file in the root folder (next to src):

MYSQL_CONNECTION="Server=YOUR_HOST;Port=YOUR_PORT;Database=defaultdb;User=YOUR_USER;Password=YOUR_PASSWORD;SslMode=Required;"

JWT_SECRET="YOUR_LONG_SECRET"
JWT_ISSUER="TalentoPlus.Api"
JWT_AUDIENCE="TalentoPlus.Client"

Smtp__Host="smtp.gmail.com"
Smtp__Port="587"
Smtp__User="rainbownheladeria@gmail.com"
Smtp__Password="YOUR_APP_PASSWORD"
Smtp__From="rainbownheladeria@gmail.com"


📌 Important:
If you use Gmail, the password must be a Google App Password, not your normal password.

How to run the API

From the project root folder:

dotnet run --project src/TalentoPlus.Api

How to create the database tables

If this is your first run:

dotnet ef database update \
-p src/TalentoPlus.Infrastructure \
-s src/TalentoPlus.Api


This will create:

Employees

Departments

Authentication tables (Identity)

Departments included

Based on the Excel reference file, the system includes:

Contabilidad

Logística

Marketing

Operaciones

Recursos Humanos

Tecnología

Ventas

Testing the API with Swagger

When the project is running, open:

/swagger


You can test all endpoints directly there.

Recommended testing order

List departments

Register employee

A real email should arrive

Login

Copy the token

Authorize token in Swagger

Get my information

Download my PDF

Important notes

The employee profile endpoint identifies the user using the token,
so NO document is provided in the URL.

The PDF is generated with real data from the system.

The database can be local or cloud-hosted.

Current status

✅ API completed and connected to MySQL
✅ Authentication implemented
✅ PDF generation working
✅ Departments seeded
🚧 Next phase: Web Admin app, Excel import, and AI dashboard..


Author

Developed as part of the TalentoPlus S.A.S. technical assessment.