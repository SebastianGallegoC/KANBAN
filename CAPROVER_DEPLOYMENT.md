# 🚀 Guía de Despliegue en CapRover

## Prerrequisitos
- Tener CapRover instalado y configurado
- Acceso SSH al servidor
- CLI de CapRover instalado (`npm install -g caprover`)

## 📦 Paso 1: Crear las Aplicaciones en CapRover

### 1.1 Backend
```bash
# Crear app backend
caprover deploy -a kanban-backend -b Backend
```

**Configuración en CapRover Dashboard:**
- **Environment Variables:**
  ```
  ASPNETCORE_ENVIRONMENT=Production
  ASPNETCORE_URLS=http://+:80
  ConnectionStrings__DefaultConnection=Host=srv-captain--postgres-db;Port=5432;Database=KanbanSystemDB;Username=appuser;Password=MrBeast23;
  DatabaseProvider=PostgreSQL
  AllowedOrigins__0=https://kanban-frontend.yourdomain.com
  AllowedOrigins__1=http://kanban-frontend.yourdomain.com
  ```
- **Port Mapping:** 80 (interno)
- **Enable HTTPS:** ✅ Activar
- **Persistent Data:** Crear volume `/data`

### 1.2 Frontend
```bash
# Crear app frontend
caprover deploy -a kanban-frontend -b Frontend
```

**Antes de desplegar, actualizar:**
`Frontend/src/environments/environment.prod.ts`:
```typescript
export const environment = {
  production: true,
  apiUrl: 'https://kanban-backend.yourdomain.com/api',
  apiTimeout: 30000
};
```

**Configuración en CapRover Dashboard:**
- **Port Mapping:** 80 (interno)
- **Enable HTTPS:** ✅ Activar

### 1.3 Base de Datos PostgreSQL
```bash
# Crear app PostgreSQL desde One-Click Apps
```

**Configuración:**
- **App Name:** postgres-db
- **Environment Variables:**
  ```
  POSTGRES_DB=KanbanSystemDB
  POSTGRES_USER=appuser
  POSTGRES_PASSWORD=MrBeast23
  ```
- **Persistent Data:** Activar para `/var/lib/postgresql/data`

## 🔗 Paso 2: Configurar Dominios

1. **Backend:**
   - Asignar dominio: `kanban-backend.yourdomain.com`
   - Habilitar HTTPS forzado

2. **Frontend:**
   - Asignar dominio: `kanban-frontend.yourdomain.com`
   - Habilitar HTTPS forzado

## 🔄 Paso 3: Actualizar Configuraciones

### Backend - Actualizar CORS
En `appsettings.json` o variables de entorno:
```json
"AllowedOrigins": [
  "https://kanban-frontend.yourdomain.com",
  "http://localhost:4200"
]
```

### Frontend - Actualizar API URL
En `environment.prod.ts`:
```typescript
apiUrl: 'https://kanban-backend.yourdomain.com/api'
```

## 🧪 Paso 4: Verificar Conexión

### Test Backend
```bash
curl https://kanban-backend.yourdomain.com/api/health
```

### Test Frontend
Abrir en navegador: `https://kanban-frontend.yourdomain.com`

### Test CORS
```bash
curl -H "Origin: https://kanban-frontend.yourdomain.com" \
     -H "Access-Control-Request-Method: POST" \
     -H "Access-Control-Request-Headers: Content-Type" \
     -X OPTIONS \
     https://kanban-backend.yourdomain.com/api/auth/login
```

Debe retornar headers CORS:
```
Access-Control-Allow-Origin: https://kanban-frontend.yourdomain.com
Access-Control-Allow-Methods: POST, GET, PUT, DELETE
```

## 📝 Paso 5: Comandos de Despliegue Rápido

### Desplegar Backend
```bash
cd Backend
git archive --format=tar HEAD | caprover deploy -a kanban-backend -t ./
```

### Desplegar Frontend
```bash
cd Frontend
git archive --format=tar HEAD | caprover deploy -a kanban-frontend -t ./
```

## 🐛 Troubleshooting

### Error: CORS Policy
**Síntoma:** Frontend no puede llamar al backend
**Solución:**
1. Verificar `AllowedOrigins` en backend
2. Verificar que HTTPS esté habilitado en ambas apps
3. Revisar logs del backend: `caprover logs kanban-backend`

### Error: API URL incorrecta
**Síntoma:** 404 en llamadas API
**Solución:**
1. Verificar `environment.prod.ts`
2. Rebuild del frontend con la URL correcta
3. Verificar que `/api` esté en la ruta

### Error: Database Connection
**Síntoma:** Backend no conecta a PostgreSQL
**Solución:**
1. Verificar que PostgreSQL esté corriendo
2. Verificar ConnectionString en variables de entorno
3. El host debe ser `srv-captain--postgres-db`

## 📊 Monitoreo

### Ver logs
```bash
# Backend
caprover logs kanban-backend -f

# Frontend
caprover logs kanban-frontend -f

# PostgreSQL
caprover logs postgres-db -f
```

### Reiniciar servicios
```bash
caprover restart kanban-backend
caprover restart kanban-frontend
```

## 🔐 Seguridad

1. **Cambiar contraseñas de BD** en producción
2. **Actualizar JWT SecretKey** en `appsettings.json`
3. **Habilitar rate limiting** en nginx
4. **Configurar firewall** en el servidor

## 📚 Referencias

- [CapRover Documentation](https://caprover.com/docs/)
- [.NET in Docker](https://learn.microsoft.com/en-us/dotnet/core/docker/)
- [Angular Deployment](https://angular.io/guide/deployment)
