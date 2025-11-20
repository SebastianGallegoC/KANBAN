# Frontend Angular - Sistema Kanban

## Arquitectura Modular

### Core
Funcionalidades centrales del sistema:
- **Guards**: Protección de rutas (AuthGuard)
- **Interceptors**: HTTP interceptor para JWT
- **Services**: Servicios compartidos (AuthService, TaskService)
- **Models**: Interfaces TypeScript

### Shared
Componentes y utilidades reutilizables:
- Componentes UI compartidos
- Directivas
- Pipes personalizados

### Modules
Módulos funcionales:
- **Auth**: Login, registro
- **Dashboard**: Panel principal
- **Kanban**: Tablero con drag & drop
- **Users**: Gestión de usuarios
- **Projects**: Gestión de proyectos

## Componentes Principales

### LoginComponent
- Formulario reactivo con validaciones
- Integración con AuthService
- Redirección post-login

### KanbanBoardComponent
- Drag & drop con Angular CDK
- Tres columnas (Pending, In Progress, Completed)
- Exportación PDF/Excel
- Actualización optimista

## Servicios

### AuthService
- Login/Logout
- Almacenamiento de tokens
- Verificación de autenticación
- Gestión de usuario actual

### TaskService
- CRUD de tareas
- Actualización de estado
- Reordenamiento
- Exportación de reportes

## Guards

### AuthGuard
- Protege rutas privadas
- Verifica autenticación
- Valida roles

## Interceptors

### AuthInterceptor
- Agrega token JWT a peticiones
- Maneja errores 401
- Logout automático en expiración

## Instalación de Dependencias

```bash
npm install
```

## Comandos Útiles

```bash
# Desarrollo
npm start

# Build producción
npm run build

# Tests
npm test

# Linting
ng lint
```

## Estructura de Rutas

```
/ → Redirect a /login
/login → LoginComponent
/dashboard → DashboardComponent (requiere auth)
/kanban → KanbanBoardComponent (requiere auth)
/users → UsersComponent (requiere auth, rol Admin)
/projects → ProjectsComponent (requiere auth)
```

## Configuración de Entornos

### environment.ts (Desarrollo)
```typescript
export const environment = {
  production: false,
  apiUrl: 'https://localhost:7001/api'
};
```

### environment.prod.ts (Producción)
```typescript
export const environment = {
  production: true,
  apiUrl: 'https://api-production.domain.com/api'
};
```

## Material Design

El proyecto usa Angular Material. Temas disponibles en `styles.scss`:
- indigo-pink (por defecto)
- deeppurple-amber
- pink-bluegrey
- purple-green
