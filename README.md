PRUEBA TÉCNICA – SISTEMA DE GESTIÓN DE PACIENTES
==============================================

Este proyecto corresponde a la prueba técnica solicitada para el cargo de
Programador Backend / Frontend.

La solución está dividida en dos partes:
- Backend: API REST en .NET + SQL Server
- Frontend: Aplicación Angular

------------------------------------------------
TECNOLOGÍAS UTILIZADAS
------------------------------------------------

Backend:
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Arquitectura por capas (Controller, Service, Repository)

Frontend:
- Angular (standalone components)
- TypeScript
- HTML / CSS
- HttpClient
- Template-driven forms

------------------------------------------------
BACKEND
------------------------------------------------

Ruta del proyecto:
PatientsApi/

Configuración base de datos:
- SQL Server
- ConnectionString en appsettings.json

Ejemplo:
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=PatientsDB;Trusted_Connection=True;TrustServerCertificate=True"
}

Ejecutar backend:
1. Abrir la solución en Visual Studio
2. Restaurar paquetes
3. Ejecutar el proyecto (F5)
4. El backend quedará disponible en:
   http://localhost:5280

Endpoints principales:
- GET    /api/patients
- POST   /api/patients
- PUT    /api/patients/{id}
- DELETE /api/patients/{id}

------------------------------------------------
FRONTEND
------------------------------------------------

Ruta del proyecto:
patients-app/

Instalación:
1. npm install
2. ng serve

URL:
http://localhost:4200

Funcionalidades:
- Listado de pacientes
- Búsqueda por texto
- Crear paciente
- Editar paciente
- Eliminar paciente
- Validaciones por campo
- Mensajes visuales de error

------------------------------------------------
VALIDACIONES IMPLEMENTADAS
------------------------------------------------

- Campos obligatorios
- Email con formato válido
- Fecha de nacimiento obligatoria
- Documento no vacío
- Validación visual por campo
- Deshabilita botón Guardar si el formulario es inválido

------------------------------------------------
PRUEBAS UNITARIAS
------------------------------------------------

Se incluyen pruebas unitarias en backend y frontend,
validando los principales servicios del sistema.

------------------------------------------------
AUTOR
------------------------------------------------

Nombre: Javier Enrique Martinez Gutierrez
Fecha: 2026
