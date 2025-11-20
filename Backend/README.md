# Backend .NET 8 - Sistema Kanban

## Arquitectura

El backend sigue Clean Architecture con las siguientes capas:

### Core (Dominio)
- **Entities**: Entidades del dominio (User, Role, Task, Project, AuditLog)
- **Enums**: Enumeraciones (TaskStatus, TaskPriority)
- **Interfaces**: Contratos de repositorios y servicios

### Infrastructure (Infraestructura)
- **Data**: DbContext de Entity Framework Core
- **Repositories**: Implementación del patrón Repository
- **Configuration**: Configuraciones de base de datos

### Application (Aplicación)
- **DTOs**: Data Transfer Objects para entrada/salida
- **Services**: Lógica de negocio
- **Validators**: Validaciones con FluentValidation
- **Mappings**: Mapeo entre entidades y DTOs

### API (Presentación)
- **Controllers**: Endpoints REST
- **Middlewares**: Manejo de errores, logging
- **Auth**: Configuración de JWT

## Endpoints Principales

### Autenticación
- `POST /api/Auth/login` - Login
- `POST /api/Auth/refresh-token` - Renovar token
- `POST /api/Auth/logout/{userId}` - Cerrar sesión

### Tareas
- `GET /api/Tasks` - Obtener todas las tareas
- `GET /api/Tasks/{id}` - Obtener tarea por ID
- `GET /api/Tasks/project/{projectId}` - Tareas por proyecto
- `POST /api/Tasks` - Crear tarea
- `PUT /api/Tasks/{id}` - Actualizar tarea
- `DELETE /api/Tasks/{id}` - Eliminar tarea
- `PATCH /api/Tasks/update-status` - Cambiar estado (Kanban)
- `PATCH /api/Tasks/reorder` - Reordenar tareas

### Reportes
- `GET /api/Reports/tasks/pdf` - Exportar PDF
- `GET /api/Reports/tasks/excel` - Exportar Excel

## Ejecutar Migraciones

```bash
dotnet ef migrations add InitialCreate --project src/Infrastructure --startup-project src/API
dotnet ef database update --project src/Infrastructure --startup-project src/API
```

## Variables de Entorno

Configurar en `appsettings.json`:
- ConnectionStrings:DefaultConnection
- JwtSettings:SecretKey
- JwtSettings:Issuer
- JwtSettings:Audience
