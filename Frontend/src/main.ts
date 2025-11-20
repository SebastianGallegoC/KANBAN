/**
 * main.ts
 * Punto de entrada de la aplicación Angular
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

import { platformBrowserDynamic } from '@angular/platform-browser-dynamic';
import { AppModule } from './app/app.module';

platformBrowserDynamic().bootstrapModule(AppModule)
  .catch(err => console.error(err));
