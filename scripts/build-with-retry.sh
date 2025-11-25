#!/bin/bash
# Script para construir las imágenes de Docker con reintentos automáticos
# Autor: Sistema Kanban
# Fecha: 25/11/2025

set -e

MAX_RETRIES=3
RETRY_DELAY=10

echo "🔧 Script de construcción con reintentos automáticos"
echo "=================================================="

# Función para descargar imágenes base con reintentos
pull_image_with_retry() {
    local image=$1
    local attempt=1
    
    echo ""
    echo "📥 Descargando imagen: $image"
    
    while [ $attempt -le $MAX_RETRIES ]; do
        echo "Intento $attempt de $MAX_RETRIES..."
        
        if docker pull $image; then
            echo "✅ Imagen descargada exitosamente: $image"
            return 0
        else
            echo "❌ Fallo al descargar. Esperando ${RETRY_DELAY}s antes del siguiente intento..."
            sleep $RETRY_DELAY
            attempt=$((attempt + 1))
        fi
    done
    
    echo "⚠️  No se pudo descargar $image después de $MAX_RETRIES intentos"
    echo "   Continuando de todas formas..."
    return 1
}

# Paso 1: Descargar imágenes base
echo ""
echo "📦 Paso 1: Descargando imágenes base de Docker"
echo "----------------------------------------------"

pull_image_with_retry "mcr.microsoft.com/dotnet/sdk:8.0"
pull_image_with_retry "mcr.microsoft.com/dotnet/aspnet:8.0"
pull_image_with_retry "node:20-alpine"
pull_image_with_retry "nginx:alpine"
pull_image_with_retry "postgres:15"

# Paso 2: Construir con docker-compose
echo ""
echo "🏗️  Paso 2: Construyendo servicios con docker-compose"
echo "------------------------------------------------------"

attempt=1
while [ $attempt -le $MAX_RETRIES ]; do
    echo "Intento de construcción $attempt de $MAX_RETRIES..."
    
    if docker-compose build --no-cache; then
        echo ""
        echo "✅ Construcción completada exitosamente"
        
        # Paso 3: Iniciar servicios
        echo ""
        echo "🚀 Paso 3: Iniciando servicios"
        echo "-------------------------------"
        docker-compose up -d
        
        echo ""
        echo "✅ ¡Sistema Kanban iniciado correctamente!"
        echo ""
        echo "Servicios disponibles:"
        echo "  - Frontend: http://localhost:80"
        echo "  - Backend API: http://localhost:5000/api"
        echo "  - Swagger: http://localhost:5000/swagger"
        echo ""
        echo "Para ver los logs: docker-compose logs -f"
        exit 0
    else
        echo "❌ Fallo en la construcción. Esperando ${RETRY_DELAY}s..."
        sleep $RETRY_DELAY
        attempt=$((attempt + 1))
    fi
done

echo ""
echo "❌ No se pudo completar la construcción después de $MAX_RETRIES intentos"
echo "   Sugerencias:"
echo "   1. Verifica tu conexión a Internet"
echo "   2. Intenta más tarde si los servidores de Microsoft están lentos"
echo "   3. Configura un proxy o mirror de Docker si estás detrás de un firewall"
exit 1
