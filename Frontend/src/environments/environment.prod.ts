/**
 * environment.prod.ts
 * Configuración de entorno para producción
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

export const environment = {
  production: true,
  apiUrl: '/api', // use same-origin and nginx proxy inside Docker
  apiTimeout: 30000
};

