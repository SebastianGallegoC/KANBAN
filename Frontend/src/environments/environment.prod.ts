/**
 * environment.prod.ts
 * Configuración de entorno para producción
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

export const environment = {
  production: true,
  apiUrl: 'http://backend:5000/api', // backend en Docker Compose
  apiTimeout: 30000
};

