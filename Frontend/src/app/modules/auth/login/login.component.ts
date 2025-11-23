/**
 * login.component.ts
 * Componente para la pantalla de login
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { FeedbackService } from '../../../core/services/feedback.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent implements OnInit {
  loginForm!: FormGroup;
  loading = false;
  errorMessage = '';

  constructor(
    private formBuilder: FormBuilder,
    private authService: AuthService,
    private feedbackService: FeedbackService,
    private router: Router
  ) {}

  ngOnInit(): void {
    // Redirigir si ya está autenticado
      if (this.authService.isAuthenticated()) {
        this.router.navigate(['/kanban']);
      }

    this.loginForm = this.formBuilder.group({
      username: ['', [Validators.required, Validators.minLength(3)]],
      password: ['', [Validators.required, Validators.minLength(6)]]
    });
  }

  /**
   * Maneja el envío del formulario de login
   */
  onSubmit(): void {
    if (this.loginForm.invalid) {
      return;
    }

    this.loading = true;
    this.errorMessage = '';

    this.authService.login(this.loginForm.value).subscribe({
      next: (response) => {
        if (response.success) {
            this.feedbackService.showMessage('¡Bienvenido!');
            this.router.navigate(['/kanban']);
        } else {
          this.feedbackService.showMessage(response.message || 'Error al iniciar sesión');
          this.errorMessage = response.message;
        }
        this.loading = false;
      },
      error: (error) => {
        const msg = error.error?.message || 'Error al iniciar sesión';
        this.feedbackService.showMessage(msg);
        this.errorMessage = msg;
        this.loading = false;
      }
    });
  }

  /**
   * Obtiene el mensaje de error de un campo
   */
  getErrorMessage(field: string): string {
    const control = this.loginForm.get(field);
    if (control?.hasError('required')) {
      return 'Este campo es requerido';
    }
    if (control?.hasError('minlength')) {
      return `Mínimo ${control.errors?.['minlength'].requiredLength} caracteres`;
    }
    return '';
  }
}
