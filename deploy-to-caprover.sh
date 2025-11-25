#!/bin/bash
# Script de despliegue a CapRover
# Uso: ./deploy-to-caprover.sh [backend|frontend|all]

set -e

CAPROVER_URL="http://captain.captain.localhost"
BACKEND_APP="backend-kanban"
FRONTEND_APP="frontend-kanban"

echo "🚀 Iniciando despliegue a CapRover..."

deploy_backend() {
    echo "📦 Desplegando Backend..."
    cd Backend
    
    # Crear tarball del código
    tar -czf ../backend-deploy.tar.gz .
    
    cd ..
    
    # Desplegar a CapRover
    echo "Ejecuta en el servidor:"
    echo "curl -F 'sourceFile=@backend-deploy.tar.gz' ${CAPROVER_URL}/api/v2/user/apps/upload?appName=${BACKEND_APP}"
    
    echo "✅ Backend preparado para despliegue"
}

deploy_frontend() {
    echo "📦 Desplegando Frontend..."
    cd Frontend
    
    # Crear tarball del código
    tar -czf ../frontend-deploy.tar.gz .
    
    cd ..
    
    # Desplegar a CapRover
    echo "Ejecuta en el servidor:"
    echo "curl -F 'sourceFile=@frontend-deploy.tar.gz' ${CAPROVER_URL}/api/v2/user/apps/upload?appName=${FRONTEND_APP}"
    
    echo "✅ Frontend preparado para despliegue"
}

case "$1" in
    backend)
        deploy_backend
        ;;
    frontend)
        deploy_frontend
        ;;
    all)
        deploy_backend
        deploy_frontend
        ;;
    *)
        echo "Uso: $0 [backend|frontend|all]"
        exit 1
        ;;
esac

echo "🎉 Proceso completado!"
