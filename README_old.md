# Sistema Kanban - Proyecto Completo

Sistema web completo de gestión de tareas tipo Kanban con autenticación JWT, CRUD completo, tablero drag & drop y exportación de reportes.

## 📋 Descripción

Sistema profesional desarrollado con:
- **Frontend**: Angular 17 con Material Design
- **Backend**: .NET 8 Web API con C#
- **Base de Datos**: SQL Server
- **Autenticación**: JWT con refresh tokens
- **Arquitectura**: Clean Architecture (Backend) y Modular (Frontend)

## ✨ Funcionalidades

### Autenticación y Seguridad
- ✅ Login con JWT
- ✅ Refresh tokens
- ✅ Autorización por roles (Admin, User, Teacher)
- ✅ Guards y interceptors en Angular
- ✅ Middleware de autenticación en .NET

### CRUD Completo
- ✅ Gestión de Usuarios
- ✅ Gestión de Roles
- ✅ Gestión de Proyectos
- ✅ Gestión de Tareas

### Tablero Kanban
- ✅ Drag & drop entre columnas (Pending, In Progress, Completed)
- ✅ Reordenamiento de tareas
- ✅ Actualización en tiempo real
- ✅ Prioridades visuales

### Exportación de Reportes
- ✅ Exportación a PDF (QuestPDF)
- ✅ Exportación a Excel (ClosedXML)
- ✅ Descarga desde UI

## 🏗️ Estructura del Proyecto

```
wall/
├── Backend/
│   ├── src/
│   │   ├── Core/              # Entidades, Enums, Interfaces
│   │   ├── Infrastructure/    # DbContext, Repositorios
│   │   ├── Application/       # DTOs, Servicios, Validadores
│   │   └── API/              # Controllers, Middlewares
│   └── KanbanSystem.sln
│
├── Frontend/
│   └── src/
│       └── app/
│           ├── core/          # Guards, Interceptors, Services, Models
│           ├── shared/        # Componentes compartidos
│           └── modules/       # Auth, Dashboard, Kanban, Users, Projects
│
└── Database/
    ├── 01_CreateTables.sql
    └── 02_SeedData.sql
```

## 🚀 Instalación y Configuración

### Prerrequisitos
- .NET 8 SDK
- Node.js 18+ y npm
- SQL Server 2019+
- Visual Studio Code o Visual Studio 2022

### 1. Configurar Base de Datos

```bash
# Ejecutar scripts SQL en orden
# 1. Abrir SQL Server Management Studio
# 2. Conectarse a tu servidor
# 3. Ejecutar Database/01_CreateTables.sql
# 4. Ejecutar Database/02_SeedData.sql
```

**IMPORTANTE**: Actualizar credenciales de conexión en `Backend/src/API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=TU_SERVIDOR;Database=KanbanSystemDB;User Id=TU_USUARIO;Password=TU_PASSWORD;TrustServerCertificate=True;"
  }
}
```

### 2. Configurar Backend

```bash
cd Backend

# Restaurar paquetes NuGet
dotnet restore

# Ejecutar migraciones (opcional si ya ejecutaste los scripts SQL)
# dotnet ef database update --project src/Infrastructure --startup-project src/API

# Ejecutar aplicación
cd src/API
dotnet run

# El backend estará disponible en: https://localhost:7001
```

**NOTA**: El usuario administrador por defecto es:
- **Username**: admin
- **Password**: Admin123! (DEBE SER CAMBIADO en producción)
- El hash de contraseña debe ser generado por la aplicación al hacer el primer login

### 3. Configurar Frontend

```bash
cd Frontend

# Instalar dependencias
npm install

# Actualizar URL del API en src/environments/environment.ts
# apiUrl: 'https://localhost:7001/api'

# Ejecutar aplicación
npm start

# El frontend estará disponible en: http://localhost:4200
```

## 📝 Uso del Sistema

### Login
1. Acceder a `http://localhost:4200`
2. Ingresar credenciales:
   - Usuario: `admin`
   - Contraseña: `Admin123!`

### Tablero Kanban
1. Navegar al tablero Kanban
2. Arrastrar tareas entre columnas (Pending → In Progress → Completed)
3. Usar botones de exportación para PDF o Excel

### Gestión de Tareas
- Crear: Click en botón "Nueva Tarea"
- Editar: Click en la tarea
- Eliminar: Botón de eliminar (solo Admin/Teacher)
- Cambiar estado: Drag & drop en el tablero

## 🔧 Configuración Adicional

### Cambiar Secret Key de JWT
En `Backend/src/API/appsettings.json`:
```json
{
  "JwtSettings": {
    "SecretKey": "TU_SECRET_KEY_DE_AL_MENOS_32_CARACTERES",
    "Issuer": "KanbanSystemAPI",
    "Audience": "KanbanSystemClients"
  }
}
```

### Configurar CORS
Por defecto permite `http://localhost:4200`. Para cambiar:
`Backend/src/API/Program.cs` línea 42

## 🧪 Testing

### Backend
```bash
cd Backend
dotnet test
```

### Frontend
```bash
cd Frontend
npm test
```

## 📦 Build para Producción

### Backend
```bash
cd Backend/src/API
dotnet publish -c Release -o ./publish
```

### Frontend
```bash
cd Frontend
npm run build
# Los archivos estarán en dist/kanban-frontend
```

## 🐳 Docker (Próximos Pasos)

El proyecto está estructurado para ser dockerizado. Para crear imágenes Docker:

1. Crear `Dockerfile` en Backend
2. Crear `Dockerfile` en Frontend
3. Crear `docker-compose.yml` en la raíz

## 🔐 Seguridad

- **NUNCA** usar las credenciales por defecto en producción
- Cambiar el `SecretKey` de JWT
- Actualizar contraseñas de base de datos
- Implementar HTTPS en producción
- Configurar CORS adecuadamente

## 📚 Documentación API

Una vez ejecutado el backend, acceder a:
- **Swagger UI**: `https://localhost:7001/swagger`

## 🤝 Roles y Permisos

| Rol     | Permisos                                          |
|---------|---------------------------------------------------|
| Admin   | Acceso completo a todas las funcionalidades       |
| Teacher | Gestionar proyectos y tareas, eliminar tareas     |
| User    | Ver y editar tareas asignadas                     |

## 📄 Licencia

Este proyecto es de uso educativo/interno.

## ✍️ Autor

Sistema Kanban - Generado el 19/11/2025

---

**NOTA IMPORTANTE**: Este proyecto contiene credenciales y configuraciones de ejemplo que DEBEN ser reemplazadas antes de usar en producción.
