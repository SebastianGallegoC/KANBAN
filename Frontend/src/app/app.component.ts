/**
 * app.component.ts
 * Componente raíz de la aplicación
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

import { Component } from '@angular/core';

@Component({
  selector: 'app-root',
  template: '<router-outlet></router-outlet>',
  styles: []
})
export class AppComponent {
  title = 'Sistema Kanban';
}
