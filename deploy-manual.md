# 🚀 Despliegue Manual en CapRover

## Estado Actual
- **Backend CapRover App**: `backend-kanban` (placeholder activo)
- **Frontend**: Corriendo fuera de CapRover en puerto 4201
- **Dominio Backend**: `kanban-backend.captain.localhost`

## 📝 Pasos de Despliegue

### **Método 1: Via Dashboard de CapRover (Más Fácil)**

#### 1. Detener contenedores actuales en el servidor:
```bash
docker stop kanban-backend kanban-frontend
docker rm kanban-backend kanban-frontend
```

#### 2. Crear apps en CapRover Dashboard (http://185.202.223.66:3000)

**Backend (backend-kanban):**
1. Ir a Apps → backend-kanban
2. Tab "Deployment" → "Method 3: Deploy via ImageName"
3. Usar: `kanban-backend:latest`
4. O mejor: Tab "Method 2: Tarball" → Subir `Backend/` como .tar

**Configurar Variables de Entorno:**
```
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=http://+:80
ConnectionStrings__DefaultConnection=Host=srv-captain--postgres-db;Port=5432;Database=KanbanSystemDB;Username=appuser;Password=MrBeast23;
DatabaseProvider=PostgreSQL
AllowedOrigins__0=http://kanban-frontend.captain.localhost
AllowedOrigins__1=https://kanban-frontend.captain.localhost
```

**Frontend (crear nueva app):**
1. Apps → Create New App → Nombre: `frontend-kanban`
2. Has Persistent Data: NO
3. Deploy via Tarball → Subir `Frontend/` como .tar
4. Port: 80 (default)

### **Método 2: Via Git desde el servidor**

#### En el servidor (SSH):

```bash
# 1. Clonar el repo
cd ~
git clone https://github.com/SebastianGallegoC/KANBAN.git
cd KANBAN

# 2. Detener contenedores actuales
docker stop kanban-backend kanban-frontend || true
docker rm kanban-backend kanban-frontend || true

# 3. Build y deploy Backend
cd Backend
docker build -t backend-kanban:latest -f Dockerfile ..
docker tag backend-kanban:latest captain-backend-kanban:latest

# 4. Actualizar app en CapRover
# Ir al Dashboard → backend-kanban → Deployment → Method 3
# Usar imagen: captain-backend-kanban:latest

# 5. Build y deploy Frontend
cd ../Frontend
docker build -t frontend-kanban:latest -f Dockerfile ..

# 6. Crear service de frontend en CapRover
# Dashboard → Create App → frontend-kanban
# Method 3 → frontend-kanban:latest
```

### **Método 3: Desde tu máquina local**

#### Prerequisitos:
```bash
npm install -g caprover
```

#### Conectar a CapRover:
```bash
caprover login
# URL: http://185.202.223.66:3000
# Password: [tu password]
# Name: kanban-server
```

#### Desplegar Backend:
```bash
cd Backend
caprover deploy -a backend-kanban
```

#### Desplegar Frontend:
```bash
cd Frontend
caprover deploy -a frontend-kanban
```

## 🔍 Verificación

### 1. Backend funcionando:
```bash
curl http://kanban-backend.captain.localhost/api
# o desde el servidor:
curl http://srv-captain--backend-kanban/api
```

### 2. Frontend funcionando:
```bash
curl http://kanban-frontend.captain.localhost
```

### 3. Verificar CORS:
```bash
curl -H "Origin: http://kanban-frontend.captain.localhost" \
     -H "Access-Control-Request-Method: POST" \
     -X OPTIONS \
     http://kanban-backend.captain.localhost/api/auth/login
```

## 🐛 Troubleshooting

### Backend muestra placeholder:
- Ve a Dashboard → backend-kanban → Deployment
- Asegúrate de hacer un nuevo deployment con el código correcto
- Verifica logs: Dashboard → backend-kanban → App Logs

### CORS errors:
- Verifica variables de entorno en Dashboard
- Asegúrate que `AllowedOrigins__0` esté configurado
- Restart la app después de cambiar variables

### Base de datos no conecta:
- Host debe ser: `srv-captain--postgres-db` (no localhost)
- Verifica que PostgreSQL esté corriendo: `docker ps | grep postgres`

## 📊 URLs Finales

- **Backend API**: http://kanban-backend.captain.localhost/api
- **Frontend**: http://kanban-frontend.captain.localhost
- **CapRover Dashboard**: http://185.202.223.66:3000
- **PostgreSQL (interno)**: srv-captain--postgres-db:5432
