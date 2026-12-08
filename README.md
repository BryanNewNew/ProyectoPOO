# API de Reportes Ciudadanos

## Descripción del proyecto

Reportes Ciudadanos es una API REST desarrollada en C# con ASP.NET Core, cuyo propósito es facilitar el registro, consulta, actualización y seguimiento de problemas comunitarios, como calles dañadas, acumulación de basura, fallas de alumbrado público y otros problemas que afectan a la ciudadanía.

El sistema permite administrar ciudadanos, categorías y reportes, manteniendo la integridad de la información mediante una base de datos relacional.

## Integrantes

- Bryan Hernández
- Jan Osejo
- Edwin Ezequiel

## Tecnologías utilizadas

- C#
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- .NET 10
- Scalar
- Bruno
- DBeaver
- Visual Studio Code
- Git y GitHub

## Funcionamiento de la API

La API está compuesta por tres módulos principales:

### Categoria

Permite registrar y administrar las categorías utilizadas para clasificar los problemas comunitarios.

### Ciudadano

Permite registrar, consultar, actualizar y eliminar la información de los ciudadanos que realizan reportes.

### Reporte

Permite registrar problemas comunitarios, relacionarlos con una categoría y un ciudadano, modificar su información y actualizar su estado.

Los reportes pueden tener los siguientes estados:

- Pendiente
- EnProceso
- Resuelto

Cada módulo cuenta con operaciones CRUD, búsqueda de registros, paginación y validaciones de datos.

## Arquitectura del proyecto

El proyecto utiliza una arquitectura organizada en capas para separar las responsabilidades y facilitar el mantenimiento del código.

| Carpeta | Responsabilidad |
|---|---|
| Entities | Representación de las entidades de la base de datos. |
| Database | Configuración del contexto de Entity Framework Core. |
| Dtos | Transferencia y validación de datos. |
| Mappers | Conversión entre entidades y DTOs. |
| Services | Interfaces y lógica de negocio. |
| Controllers | Administración de los endpoints HTTP. |
| Constants | Códigos HTTP y mensajes de respuesta. |
| Exceptions | Excepciones personalizadas. |
| Enums | Estados de los reportes. |
| Middleware | Manejo global de excepciones. |
| Migrations | Administración de la estructura de la base de datos. |

## Endpoints disponibles

### Categoria

| Método | Endpoint | Función |
|---|---|---|
| GET | /api/categorias | Listar categorías. |
| GET | /api/categorias/{id} | Consultar categoría. |
| POST | /api/categorias | Crear categoría. |
| PUT | /api/categorias/{id} | Actualizar categoría. |
| DELETE | /api/categorias/{id} | Eliminar categoría. |

### Ciudadano

| Método | Endpoint | Función |
|---|---|---|
| GET | /api/ciudadanos | Listar ciudadanos. |
| GET | /api/ciudadanos/{id} | Consultar ciudadano. |
| POST | /api/ciudadanos | Crear ciudadano. |
| PUT | /api/ciudadanos/{id} | Actualizar ciudadano. |
| DELETE | /api/ciudadanos/{id} | Eliminar ciudadano. |

### Reporte

| Método | Endpoint | Función |
|---|---|---|
| GET | /api/reportes | Listar reportes. |
| GET | /api/reportes/{id} | Consultar reporte. |
| POST | /api/reportes | Crear reporte. |
| PUT | /api/reportes/{id} | Actualizar reporte y estado. |
| DELETE | /api/reportes/{id} | Eliminar reporte. |

## Fases del desarrollo

### Fase 1 - Configuración inicial y base de datos

Se creó la estructura inicial del proyecto, se configuró Entity Framework Core con SQLite y se desarrollaron las entidades Categoria, Ciudadano y Reporte, incluyendo sus relaciones y migraciones.

**Estado: Completada.**

### Fase 2 - Implementación del módulo Categoria

Se desarrollaron los DTOs, mapper, interfaz, servicio y controlador del módulo Categoria. Se configuraron las operaciones CRUD, búsqueda, paginación y las primeras pruebas mediante Bruno.

**Estado: Completada.**

### Fase 3 - Implementación de los módulos Ciudadano y Reporte

Se desarrollaron los módulos restantes, incorporando las operaciones CRUD, las relaciones entre entidades, el manejo de los estados de los reportes y la integración de los servicios en Program.cs. Se realizaron pruebas de los endpoints mediante Bruno.

**Estado: Completada.**

### Fase 4 - Middleware global y configuración definitiva

Se implementó el middleware global de excepciones, se personalizaron las respuestas de validación de los DTOs y se completó la configuración de Program.cs. También se realizaron las pruebas de manejo de errores del módulo Categoria.

**Estado: Completada.**

## Manejo de respuestas HTTP

| Código | Descripción |
|---|---|
| 200 | Operación realizada correctamente. |
| 201 | Registro creado correctamente. |
| 400 | Solicitud o datos inválidos. |
| 404 | Registro no encontrado. |
| 409 | Conflicto de integridad de datos. |
| 500 | Error interno del servidor. |

## Ejecución del proyecto

1. Clonar el repositorio.
2. Abrir el proyecto en Visual Studio Code.
3. Ingresar a la carpeta ReportesCiudadanos.API.
4. Ejecutar los siguientes comandos:

```bash
dotnet restore
dotnet ef database update
dotnet run
```

### Dirección de la API

http://localhost:5257/api

### Documentación en Scalar

http://localhost:5257/scalar/

### Pruebas en Bruno

Abrir la colección ProyectoPOO-Docs y seleccionar el ambiente DEVELOPER, configurando la variable PATH_URL con la dirección de la API.

## Organización de las ramas

| Rama | Propósito |
|---|---|
| main | Versiones integradas del proyecto. |
| Developper | Integración y pruebas de desarrollo. |
| Bryan-Hernandez | Desarrollo individual de Bryan. |
| Jan-Osejo | Desarrollo individual de Jan. |
| Edwin-Ezequiel | Desarrollo individual de Edwin. |

Los cambios se desarrollan en las ramas individuales y se integran mediante Pull Requests hacia developero. Posteriormente, se integran en main.

## Estado actual del proyecto

Actualmente se han completado las primeras cuatro fases del desarrollo. La API cuenta con tres módulos funcionales, 15 endpoints, persistencia de datos en SQLite y manejo global de excepciones.

La etapa de programación se encuentra finalizada. Quedan pendientes las pruebas de validación de Ciudadano y Reporte, las verificaciones finales en DBeaver y la documentación correspondiente a la fase 5.

---

Proyecto académico desarrollado para la asignatura de Programación Orientada a Objetos, III PAC 2026.
