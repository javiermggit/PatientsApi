PATIENTS MANAGEMENT APP

Aplicación web full stack para la gestión de pacientes, desarrollada como prueba técnica.
Permite crear, consultar, editar, eliminar y visualizar el detalle de pacientes, cumpliendo
buenas prácticas de desarrollo backend y frontend.

====================================================
TECNOLOGÍAS UTILIZADAS
====================================================

BACKEND
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Arquitectura por capas
- Inyección de dependencias
- DTOs
- Pruebas unitarias

FRONTEND
- Angular 17 (Standalone Components)
- TypeScript
- HTML5 / CSS3
- HttpClient
- Template-driven forms
- Jasmine + TestBed para pruebas unitarias

====================================================
ARQUITECTURA GENERAL
====================================================

La solución está dividida en dos proyectos independientes:

/PatientsApi    -> Backend (.NET 10)
/patients-app   -> Frontend (Angular)

Ambos proyectos se comunican mediante una API REST.

====================================================
BACKEND - API REST (.NET 10)
====================================================

ESTRUCTURA PRINCIPAL

PatientsApi
|
|-- Controllers
|   |-- PatientsController.cs
|
|-- Data
|   |-- AppDbContext.cs
|
|-- Models
|   |-- Patient.cs
|
|-- DTOs
|   |-- PatientCreateDto.cs
|   |-- PatientUpdateDto.cs
|
|-- Repositories
|   |-- IPatientRepository.cs
|   |-- PatientRepository.cs
|
|-- Services
|   |-- IPatientService.cs
|   |-- PatientService.cs
|
|-- Program.cs
|-- appsettings.json

----------------------------------------------------
ENDPOINTS DISPONIBLES
----------------------------------------------------

GET     /api/patients            -> Listar pacientes
GET     /api/patients/{id}       -> Obtener paciente por ID
POST    /api/patients            -> Crear paciente
PUT     /api/patients/{id}       -> Actualizar paciente
DELETE  /api/patients/{id}       -> Eliminar paciente

----------------------------------------------------
BASE DE DATOS
----------------------------------------------------

- SQL Server
- Mapeo mediante Entity Framework Core
- Creación automática de tablas

Ejemplo de cadena de conexión:

"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=PatientsDB;Trusted_Connection=True;TrustServerCertificate=True"
}

----------------------------------------------------
EJECUCIÓN DEL BACKEND
----------------------------------------------------

dotnet restore
dotnet run

La API queda disponible en:
http://localhost:5280

----------------------------------------------------
PRUEBAS UNITARIAS BACKEND
----------------------------------------------------

dotnet test

====================================================
FRONTEND - ANGULAR
====================================================

ESTRUCTURA PRINCIPAL

src/app
|
|-- modules
|   |-- patients
|       |-- pages
|       |   |-- patient-list
|       |       |-- patient-list.component.ts
|       |       |-- patient-list.component.html
|       |       |-- patient-list.component.css
|       |       |-- patient-list.component.spec.ts
|       |
|       |-- services
|       |   |-- patient.service.ts
|       |
|       |-- models
|           |-- patient.model.ts
|
|-- app.ts
|-- app.routes.ts
|-- test.ts

----------------------------------------------------
FUNCIONALIDADES IMPLEMENTADAS
----------------------------------------------------

- Listado de pacientes
- Búsqueda y filtrado
- Crear paciente
- Editar paciente
- Eliminar paciente
- Validaciones por campo en color rojo
- Vista de detalle en modo lectura (click sobre fila)
- Mensajes de confirmación
- Actualización dinámica sin recargar la página

----------------------------------------------------
VALIDACIONES
----------------------------------------------------

- Campos obligatorios
- Email con formato válido
- Fecha de nacimiento tipo date
- Documento no duplicado
- Botón Guardar deshabilitado si el formulario es inválido

----------------------------------------------------
EJECUCIÓN DEL FRONTEND
----------------------------------------------------

npm install
ng serve

Aplicación disponible en:
http://localhost:4200

----------------------------------------------------
PRUEBAS UNITARIAS FRONTEND
----------------------------------------------------

ng test

----------------------------------------------------
BUENAS PRÁCTICAS APLICADAS
----------------------------------------------------

- Separación de responsabilidades
- Arquitectura limpia
- Componentes standalone
- Manejo de errores
- Código legible y mantenible
- Experiencia de usuario clara
- Pruebas unitarias

====================================================
ESTADO DEL PROYECTO
====================================================

- Funcional
- Probado
- Escalable
- Listo para entrega como prueba técnica

====================================================
AUTOR
====================================================

Nombre: Javier Enrique Martinez Gutierrez
Rol: Desarrollador Full Stack
