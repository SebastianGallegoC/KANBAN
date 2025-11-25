# 📋 Sistema Kanban - Proyecto Full Stack

> Sistema web profesional de gestión de tareas tipo Kanban con autenticación JWT, drag & drop, y exportación de reportes en PDF/Excel.

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Angular](https://img.shields.io/badge/Angular-17-DD0031?logo=angular)](https://angular.io/)
[![TypeScript](https://img.shields.io/badge/TypeScript-5.2-3178C6?logo=typescript)](https://www.typescriptlang.org/)
[![SQL Server](https://img.shields.io/badge/SQL_Server-2019+-CC2927?logo=microsoft-sql-server)](https://www.microsoft.com/sql-server)

---

## 📖 Descripción del Proyecto

**Wallog (Sistema Kanban)** es una aplicación web full-stack moderna que implementa un tablero Kanban interactivo para la gestión de tareas y proyectos. El sistema cuenta con autenticación robusta basada en JWT, control de acceso por roles, funcionalidad completa de drag & drop, y capacidades avanzadas de exportación de reportes.

### 🎯 Características Principales

- ✅ **Autenticación JWT Segura** - Login con hash HMACSHA512, tokens de acceso y refresh
- ✅ **Gestión de Roles** - Admin, Usuario, Profesor con permisos diferenciados
- ✅ **Tablero Kanban Interactivo** - Drag & drop entre columnas (Pendiente → En Progreso → Completado)
- ✅ **CRUD Completo** - Usuarios, Roles, Proyectos, Tareas con validaciones
- ✅ **Exportación de Reportes** - PDF (QuestPDF) y Excel (ClosedXML)
- ✅ **Auditoría Completa** - Registro de operaciones, soft delete, timestamps automáticos
- ✅ **API REST Documentada** - Swagger/OpenAPI integrado
- ✅ **Arquitectura Limpia** - Clean Architecture en backend, modular en frontend

---

## 🏗️ Arquitectura y Tecnologías

### Backend (.NET 8 Web API)

**Arquitectura:** Clean Architecture (4 capas)

```
Backend/
├── Core/              → Entidades del dominio, interfaces, enums
├── Infrastructure/    → DbContext, repositorios, EF Core, SQL Server
├── Application/       → Servicios de negocio, DTOs, validadores
└── API/              → Controllers REST, middlewares, configuración
```

**Stack Tecnológico:**

- **.NET 8** - Framework principal
- **Entity Framework Core 8.0** - ORM para acceso a datos
- **SQL Server** - Base de datos relacional
- **JWT Bearer** - Autenticación y autorización
- **AutoMapper 12.0.1** - Mapeo objeto-objeto
- **FluentValidation 11.9.0** - Validaciones de DTOs
- **QuestPDF 2024.3.0** - Generación de PDFs
- **ClosedXML 0.102.1** - Generación de Excel
- **Serilog 8.0.0** - Logging estructurado
- **Swagger/OpenAPI** - Documentación interactiva de API

**Patrones Implementados:**

- Repository Pattern
- Unit of Work
- Dependency Injection
- Middleware Pipeline
- DTO Pattern

### Frontend (Angular 17)

**Arquitectura:** Modular

```
Frontend/src/app/
├── core/              → Servicios singleton, guards, interceptors
├── shared/            → Componentes/pipes/directivas compartidos
└── modules/
    ├── auth/          → Login, registro
    └── kanban/        → Tablero Kanban, gestión de tareas
```

**Stack Tecnológico:**

- **Angular 17** - Framework SPA
- **TypeScript 5.2.2** - Tipado estático
- **Angular Material 17** - Componentes UI Material Design
- **Angular CDK** - Drag & Drop, componentes base
- **RxJS 7.8.0** - Programación reactiva
- **Reactive Forms** - Formularios con validación

**Características Frontend:**

- Lazy Loading de módulos
- HTTP Interceptors para JWT automático
- Route Guards para protección de rutas
- Manejo centralizado de errores
- Responsive design con Material

### Base de Datos (SQL Server)

**Modelo de datos:**

- **Users** - Usuarios del sistema
- **Roles** - Roles de autorización
- **Projects** - Proyectos contenedores
- **Tasks** - Tareas del Kanban
- **AuditLogs** - Registro de auditoría

**Scripts incluidos:**

- `01_CreateTables.sql` - Creación de esquema completo
- `02_SeedData.sql` - Datos iniciales (3 roles, usuario admin, proyecto demo)

---

## 🔧 Requisitos Previos para Instalación

Antes de comenzar, asegúrate de tener instalados:

### Obligatorios

| Software       | Versión Mínima             | Descarga                                                  |
| -------------- | -------------------------- | --------------------------------------------------------- |
| **Node.js**    | 18.x LTS                   | https://nodejs.org/                                       |
| **npm**        | 9.x (incluido con Node.js) | -                                                         |
| **.NET SDK**   | 8.0                        | https://dotnet.microsoft.com/download/dotnet/8.0          |
| **SQL Server** | 2019+                      | https://www.microsoft.com/sql-server/sql-server-downloads |

### Opcionales

- **Git** - Para clonar el repositorio
- **Visual Studio 2022** / **VS Code** - IDEs recomendados
- **SQL Server Management Studio (SSMS)** - Gestión de base de datos
- **Postman** - Pruebas de API (alternativa a Swagger)

### Verificar Instalaciones

Ejecuta estos comandos para verificar:

```bash
node --version    # Debe mostrar v18.x o superior
npm --version     # Debe mostrar 9.x o superior
dotnet --version  # Debe mostrar 8.0.x
```

---

## 📦 Instalación Paso a Paso

### 1️⃣ Clonar el Repositorio

```bash
git clone https://github.com/waldooCreator/Wallog.git
cd Wallog
```

### 2️⃣ Configurar Base de Datos SQL Server

#### **Opción A: Usando SQL Server Management Studio (SSMS)**

1. Abre SSMS y conéctate a tu servidor SQL Server
2. Ejecuta el siguiente comando para crear la base de datos:
   ```sql
   CREATE DATABASE KanbanDB;
   GO
   ```
3. Selecciona la base de datos `KanbanDB`
4. Ejecuta los scripts en orden:
   - `Database/01_CreateTables.sql` (crea tablas, índices, relaciones)
   - `Database/02_SeedData.sql` (inserta roles y usuario admin)

#### **Opción B: Usando sqlcmd (línea de comandos)**

```bash
# Crear base de datos
sqlcmd -S localhost -Q "CREATE DATABASE KanbanDB;"

# Ejecutar scripts
sqlcmd -S localhost -d KanbanDB -i Database/01_CreateTables.sql
sqlcmd -S localhost -d KanbanDB -i Database/02_SeedData.sql
```

### 3️⃣ Configurar Backend (.NET)

#### **3.1. Ir a la carpeta API**

```bash
cd Backend/src/API
```

#### **3.2. Configurar credenciales de base de datos**

Edita el archivo `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=KanbanDB;User Id=sa;Password=TU_PASSWORD;TrustServerCertificate=True;"
  },
  "JwtSettings": {
    "SecretKey": "CAMBIA_ESTA_CLAVE_POR_UNA_DE_AL_MENOS_32_CARACTERES_SEGURA",
    "Issuer": "KanbanSystemAPI",
    "Audience": "KanbanSystemClients",
    "ExpirationInHours": 1
  }
}
```

**⚠️ IMPORTANTE:** Reemplaza:

- `Server=localhost` con tu servidor SQL Server
- `User Id=sa` con tu usuario SQL
- `Password=TU_PASSWORD` con tu contraseña SQL
- `SecretKey` con una clave secreta única de al menos 32 caracteres

#### **3.3. Restaurar dependencias NuGet**

```bash
dotnet restore
```

#### **3.4. Compilar el proyecto**

```bash
dotnet build
```

Si todo está correcto, verás:

```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

#### **3.5. Ejecutar el backend**

```bash
dotnet run
```

El API estará disponible en:

- 🔒 HTTPS: `https://localhost:7001`
- 🌐 HTTP: `http://localhost:5000`
- 📚 Swagger: `https://localhost:7001/swagger`

### 4️⃣ Configurar Frontend (Angular)

#### **4.1. Ir a la carpeta Frontend**

```bash
cd ../../../Frontend
```

#### **4.2. Instalar dependencias npm**

```bash
npm install
```

**Si usas OneDrive o tienes antivirus que bloquea archivos:**

```bash
npm install --no-bin-links
```

**Posibles advertencias:**

- Vulnerabilidades de paquetes (normal en desarrollo, usa `npm audit` para detalles)
- Warnings de peerDependencies (se resuelven automáticamente)

#### **4.3. Configurar URL del backend (opcional)**

Si el backend NO está en `https://localhost:7001`, edita:

`src/environments/environment.ts`:

```typescript
export const environment = {
  production: false,
  apiUrl: "https://localhost:7001/api", // ← Cambia aquí si es necesario
};
```

#### **4.4. Ejecutar en modo desarrollo**

```bash
npm start
```

O explícitamente:

```bash
npx ng serve
```

El frontend estará disponible en: `http://localhost:4200`

#### **4.5. Compilar para producción (opcional)**

```bash
npm run build
```

Los archivos compilados estarán en: `dist/kanban-frontend/browser/`

---

## 🚀 Ejecutar la Aplicación Completa

### Inicio Rápido (desarrollo)

Necesitas **2 terminales**:

**Terminal 1 - Backend:**

```bash
cd Backend/src/API
dotnet run
```

Espera a ver: `Now listening on: https://localhost:7001`

**Terminal 2 - Frontend:**

```bash
cd Frontend
npm start
```

Espera a ver: `Application bundle generation complete.`

**Acceder a la aplicación:**

- Abre el navegador en: `http://localhost:4200`
- Login con credenciales de prueba (ver sección abajo)

---

## 🐳 Docker (Docker Compose)

Si prefieres ejecutar el sistema con Docker Compose (backend, frontend y una base de datos PostgreSQL incluida), sigue estos pasos desde la raíz del repositorio.

- Construir y levantar los servicios (recomendado):

```bash
docker compose up --build --remove-orphans
```

- Levantar en segundo plano (detached):

```bash
docker compose up -d --build
```

- Ver logs de todos los servicios:

```bash
docker compose logs --follow
```

- Ver logs de un servicio concreto (ej. frontend):

```bash
docker compose logs --follow frontend
```

Notas y recomendaciones:

- Eliminamos la clave `version` del `docker-compose.yml` para evitar una advertencia de formato obsoleto.
- El Dockerfile del frontend copia los artefactos compilados de Angular y además usa una configuración personalizada de nginx (`Frontend/nginx.conf`) que incluye un fallback para Single Page App (redirige rutas no encontradas a `index.html`). Esto evita la página por defecto de nginx y permite el enrutado cliente.

Si necesitas reconstruir solo la imagen del frontend (por ejemplo después de cambios en el frontend o en `nginx.conf`):

```bash
docker compose build --no-cache frontend
docker compose up -d frontend
```

Comprobaciones útiles:

- Listar ficheros servidos por nginx en el contenedor frontend:

```bash
MSYS_NO_PATHCONV=1 docker compose exec frontend ls -la /usr/share/nginx/html
```

- Mostrar la configuración de nginx en el contenedor:

```bash
MSYS_NO_PATHCONV=1 docker compose exec frontend cat /etc/nginx/conf.d/default.conf
```

---

## 👤 Credenciales de Prueba

Después de ejecutar los scripts SQL, puedes iniciar sesión con:

| Campo          | Valor         |
| -------------- | ------------- |
| **Usuario**    | `admin`       |
| **Contraseña** | `Admin123!`   |
| **Rol**        | Administrador |

**Nota:** La contraseña se almacena hasheada con HMACSHA512 + salt en la base de datos.

---

## 📚 Documentación de la API

### Swagger UI

Una vez el backend esté corriendo, accede a la documentación interactiva:

👉 **https://localhost:7001/swagger**

### Endpoints Principales

| Método   | Endpoint                  | Descripción                  | Auth |
| -------- | ------------------------- | ---------------------------- | ---- |
| `POST`   | `/api/Auth/login`         | Autenticar usuario           | ❌   |
| `POST`   | `/api/Auth/refresh-token` | Renovar token JWT            | ❌   |
| `GET`    | `/api/Tasks`              | Listar todas las tareas      | ✅   |
| `GET`    | `/api/Tasks/{id}`         | Obtener tarea por ID         | ✅   |
| `POST`   | `/api/Tasks`              | Crear nueva tarea            | ✅   |
| `PUT`    | `/api/Tasks/{id}`         | Actualizar tarea             | ✅   |
| `DELETE` | `/api/Tasks/{id}`         | Eliminar tarea (soft delete) | ✅   |
| `PATCH`  | `/api/Tasks/{id}/status`  | Cambiar estado Kanban        | ✅   |
| `GET`    | `/api/Reports/pdf`        | Exportar tareas a PDF        | ✅   |
| `GET`    | `/api/Reports/excel`      | Exportar tareas a Excel      | ✅   |

**Formato de autenticación:**

```
Authorization: Bearer {tu_token_jwt}
```

---

## 🐛 Solución de Problemas Comunes

### ❌ Error: "dotnet no se reconoce como comando"

**Causa:** .NET SDK no está instalado o no está en el PATH.

**Solución:**

1. Descarga .NET 8 SDK: https://dotnet.microsoft.com/download/dotnet/8.0
2. Ejecuta el instalador
3. **Cierra y abre una nueva terminal**
4. Verifica: `dotnet --version`

---

### ❌ Error: "Cannot connect to SQL Server"

**Causa:** SQL Server no está ejecutándose o credenciales incorrectas.

**Solución:**

1. Verifica que SQL Server esté corriendo (Services → SQL Server)
2. Revisa la cadena de conexión en `appsettings.json`
3. Prueba la conexión con SSMS usando las mismas credenciales
4. Asegúrate de que el firewall permita la conexión al puerto 1433

---

### ❌ Error: EBUSY en npm install (OneDrive/Antivirus)

**Causa:** OneDrive o antivirus bloquea operaciones de archivos.

**Solución 1 (recomendada):**

```bash
npm install --no-bin-links
```

**Solución 2:**

- Mueve el proyecto fuera de OneDrive (ej: `C:\dev\Wallog`)
- O pausa la sincronización de OneDrive temporalmente

---

### ❌ Errores de TypeScript en VS Code (Frontend)

**Causa:** Dependencias de Angular no instaladas.

**Solución:**

1. Ejecuta `npm install` en la carpeta Frontend
2. Reinicia VS Code (`Ctrl+Shift+P` → "Reload Window")
3. Los errores desaparecerán automáticamente

---

### ❌ Error: "Failed to compile" en Angular

**Causa:** Archivos faltantes o módulos no instalados.

**Solución:**

```bash
cd Frontend
rm -rf node_modules package-lock.json
npm install
npm start
```

---

### ❌ Error 401 Unauthorized en API

**Causa:** Token JWT expirado o no enviado.

**Solución:**

1. Vuelve a hacer login en el frontend
2. Verifica que el interceptor HTTP esté funcionando
3. Revisa que `JwtSettings.SecretKey` sea el mismo en backend

---

## 🔐 Consideraciones de Seguridad

### ⚠️ ANTES DE PRODUCCIÓN - CAMBIAR:

1. **JWT Secret Key** en `appsettings.json`:

   ```json
   "SecretKey": "GENERA_UNA_CLAVE_ALEATORIA_SEGURA_DE_AL_MENOS_32_CARACTERES"
   ```

2. **Contraseña del usuario admin** (ejecutar en SQL):

   ```sql
   -- Cambiar contraseña del admin después del primer login
   UPDATE Users SET PasswordHash = 'nuevo_hash', PasswordSalt = 'nuevo_salt' WHERE Username = 'admin';
   ```

3. **Cadena de conexión SQL Server** - No usar credenciales SA en producción

4. **CORS Policy** en `Program.cs` - Restringir orígenes permitidos:

   ```csharp
   policy.WithOrigins("https://tudominio.com")  // Solo dominio de producción
   ```

5. **HTTPS** - Configurar certificados SSL válidos (no confiar en auto-firmados)

6. **Rate Limiting** - Implementar límites de peticiones

7. **Environment Variables** - Mover secretos a variables de entorno

---

## 📂 Estructura Completa del Proyecto

```
Wallog/
├── Backend/
│   ├── KanbanSystem.sln                      # Solución de Visual Studio
│   ├── src/
│   │   ├── Core/                             # ⚙️ Capa de Dominio
│   │   │   ├── Entities/                     # Entidades: User, Role, Task, Project, AuditLog
│   │   │   ├── Enums/                        # TaskStatus, TaskPriority
│   │   │   ├── Interfaces/                   # IRepository, IUnitOfWork
│   │   │   └── KanbanSystem.Core.csproj
│   │   ├── Infrastructure/                   # 🗄️ Capa de Infraestructura
│   │   │   ├── Data/
│   │   │   │   └── ApplicationDbContext.cs   # DbContext de EF Core
│   │   │   ├── Repositories/
│   │   │   │   ├── Repository.cs             # Repositorio genérico
│   │   │   │   └── UnitOfWork.cs             # Unit of Work
│   │   │   └── KanbanSystem.Infrastructure.csproj
│   │   ├── Application/                      # 💼 Capa de Aplicación
│   │   │   ├── DTOs/                         # UserDto, TaskDto, LoginDto, etc.
│   │   │   ├── Interfaces/                   # IAuthService, ITaskService, IReportService
│   │   │   ├── Services/
│   │   │   │   ├── AuthService.cs            # Lógica de autenticación
│   │   │   │   ├── TaskService.cs            # Lógica de tareas Kanban
│   │   │   │   └── ReportService.cs          # Generación PDF/Excel
│   │   │   ├── Validators/                   # FluentValidation validators
│   │   │   └── KanbanSystem.Application.csproj
│   │   └── API/                              # 🌐 Capa de Presentación (Web API)
│   │       ├── Controllers/
│   │       │   ├── AuthController.cs         # Endpoints de autenticación
│   │       │   ├── TasksController.cs        # CRUD de tareas
│   │       │   └── ReportsController.cs      # Exportación de reportes
│   │       ├── Middlewares/
│   │       │   └── ErrorHandlingMiddleware.cs # Manejo global de errores
│   │       ├── Program.cs                    # Configuración de servicios y pipeline
│   │       ├── appsettings.json              # Configuración (CAMBIAR CREDENCIALES)
│   │       ├── appsettings.Development.json
│   │       └── KanbanSystem.API.csproj
│   └── README.md
├── Frontend/
│   ├── src/
│   │   ├── app/
│   │   │   ├── core/                         # 🔐 Servicios y utilidades core
│   │   │   │   ├── guards/
│   │   │   │   │   └── auth.guard.ts         # Protección de rutas
│   │   │   │   ├── interceptors/
│   │   │   │   │   └── auth.interceptor.ts   # Añade JWT a requests
│   │   │   │   ├── models/
│   │   │   │   │   ├── user.model.ts
│   │   │   │   │   ├── auth.model.ts
│   │   │   │   │   └── task.model.ts
│   │   │   │   └── services/
│   │   │   │       ├── auth.service.ts       # Servicio de autenticación
│   │   │   │       └── task.service.ts       # Servicio de tareas
│   │   │   ├── modules/                      # 📦 Módulos de funcionalidad
│   │   │   │   ├── auth/
│   │   │   │   │   └── login/
│   │   │   │   │       ├── login.component.ts
│   │   │   │   │       ├── login.component.html
│   │   │   │   │       └── login.component.scss
│   │   │   │   └── kanban/
│   │   │   │       └── kanban-board/
│   │   │   │           ├── kanban-board.component.ts  # Drag & drop
│   │   │   │           ├── kanban-board.component.html
│   │   │   │           └── kanban-board.component.scss
│   │   │   ├── app-routing.module.ts         # Configuración de rutas
│   │   │   ├── app.module.ts                 # Módulo raíz
│   │   │   └── app.component.ts
│   │   ├── environments/
│   │   │   ├── environment.ts                # Configuración desarrollo
│   │   │   └── environment.prod.ts           # Configuración producción
│   │   ├── main.ts                           # Bootstrap de Angular
│   │   ├── index.html
│   │   └── styles.scss                       # Estilos globales
│   ├── angular.json                          # Configuración de Angular CLI
│   ├── package.json                          # Dependencias npm
│   ├── tsconfig.json                         # Configuración TypeScript
│   └── README.md
├── Database/
│   ├── 01_CreateTables.sql                   # Creación de esquema
│   └── 02_SeedData.sql                       # Datos iniciales
├── .gitignore                                # Archivos ignorados por Git
├── CONFIGURACION.txt                         # Guía detallada de configuración
└── README.md                                 # 📖 Este archivo
```

---

## 📝 Scripts de Base de Datos

### 01_CreateTables.sql

Crea las siguientes tablas:

- **Users** - Usuarios del sistema (Id, Username, Email, PasswordHash, PasswordSalt, RoleId)
- **Roles** - Roles de autorización (Id, Name, Description)
- **Projects** - Proyectos contenedores (Id, Name, Description, CreatedAt)
- **Tasks** - Tareas del Kanban (Id, Title, Description, Status, Priority, ProjectId, AssignedToUserId)
- **AuditLogs** - Registro de auditoría (Id, UserId, Action, Entity, Timestamp)

Incluye:

- Claves primarias y foráneas
- Índices para optimización
- Restricciones de integridad
- Campos de auditoría (CreatedAt, UpdatedAt, IsActive)

### 02_SeedData.sql

Inserta datos iniciales:

- **3 Roles:** Admin, Usuario, Profesor
- **1 Usuario Admin:** username=`admin`, password=`Admin123!` (hasheada)
- **1 Proyecto Demo:** "Proyecto Inicial"
- **3 Tareas de Ejemplo:** 1 Pendiente, 1 En Progreso, 1 Completada

---

## 🧪 Probar la Aplicación

### 1. Verificar Backend

Accede a Swagger: https://localhost:7001/swagger

1. Expande `POST /api/Auth/login`
2. Click en "Try it out"
3. Usa el body:
   ```json
   {
     "username": "admin",
     "password": "Admin123!"
   }
   ```
4. Click "Execute"
5. Deberías recibir un `accessToken` y `refreshToken`

### 2. Verificar Frontend

1. Abre: http://localhost:4200
2. Deberías ver la pantalla de Login
3. Ingresa credenciales: `admin` / `Admin123!`
4. Deberías ser redirigido al tablero Kanban
5. Prueba arrastrar tareas entre columnas
6. Prueba exportar a PDF/Excel

---

## 📄 Licencia

Este proyecto está bajo la **Licencia MIT**.

---

## 👨‍💻 Autor y Contacto

**Wallog - Sistema Kanban Full Stack**

- 🌐 **Repositorio:** https://github.com/waldooCreator/Wallog
- 📅 **Fecha de creación:** Noviembre 2025
- 🏢 **Organización:** Grupo EPM

---

## 🙏 Agradecimientos

Este proyecto fue desarrollado utilizando las mejores prácticas de desarrollo Full Stack:

- Clean Architecture (Robert C. Martin)
- Domain-Driven Design (DDD)
- SOLID Principles
- Repository Pattern & Unit of Work
- JWT Authentication Best Practices
- Angular Style Guide (Google)

**Tecnologías utilizadas:**

- .NET Team @ Microsoft
- Angular Team @ Google
- Entity Framework Core Team
- Material Design Team

---

## 📞 Soporte

Si encuentras algún problema o tienes preguntas:

1. **Revisa la sección "Solución de Problemas"** arriba
2. **Consulta la documentación** de cada tecnología:
   - [.NET Documentation](https://learn.microsoft.com/dotnet/)
   - [Angular Documentation](https://angular.io/docs)
   - [Entity Framework Core](https://learn.microsoft.com/ef/core/)
3. **Abre un Issue** en GitHub: https://github.com/waldooCreator/Wallog/issues

---

## 🚀 Próximas Mejoras (Roadmap)

- [ ] Implementar WebSockets para actualizaciones en tiempo real
- [ ] Agregar notificaciones push
- [ ] Implementar comentarios en tareas
- [ ] Añadir adjuntos de archivos
- [ ] Crear dashboard con estadísticas
- [ ] Implementar tests unitarios e integración
- [ ] Dockerizar la aplicación (Docker Compose)
- [ ] CI/CD con GitHub Actions
- [ ] Despliegue en Azure/AWS

---

**⭐ Si te ha sido útil este proyecto, considera darle una estrella en GitHub!**
