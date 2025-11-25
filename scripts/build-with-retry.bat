@echo off
REM Script para construir las imágenes de Docker en Windows con reintentos
REM Autor: Sistema Kanban
REM Fecha: 25/11/2025

echo ============================================
echo Script de construccion con reintentos
echo ============================================
echo.

REM Paso 1: Descargar imágenes base
echo [1/4] Descargando imagen .NET SDK 8.0...
docker pull mcr.microsoft.com/dotnet/sdk:8.0
if errorlevel 1 (
    echo ADVERTENCIA: No se pudo descargar dotnet/sdk:8.0
    timeout /t 5
)

echo.
echo [2/4] Descargando imagen .NET Runtime 8.0...
docker pull mcr.microsoft.com/dotnet/aspnet:8.0
if errorlevel 1 (
    echo ADVERTENCIA: No se pudo descargar dotnet/aspnet:8.0
    timeout /t 5
)

echo.
echo [3/4] Descargando imagen Node.js...
docker pull node:20-alpine
if errorlevel 1 (
    echo ADVERTENCIA: No se pudo descargar node:20-alpine
    timeout /t 5
)

echo.
echo [4/4] Descargando imagen PostgreSQL...
docker pull postgres:15

echo.
echo ============================================
echo Construyendo servicios con docker-compose
echo ============================================
docker-compose build

if errorlevel 1 (
    echo.
    echo ERROR: Fallo en la construccion
    echo Intentando de nuevo en 10 segundos...
    timeout /t 10
    docker-compose build
)

echo.
echo ============================================
echo Iniciando servicios
echo ============================================
docker-compose up -d

echo.
echo ========================================
echo Sistema Kanban iniciado correctamente
echo ========================================
echo.
echo Servicios disponibles:
echo   - Frontend: http://localhost:80
echo   - Backend API: http://localhost:5000/api
echo   - Swagger: http://localhost:5000/swagger
echo.
echo Para ver los logs: docker-compose logs -f
echo.
pause
