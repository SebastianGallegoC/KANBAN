/**
 * auth.interceptor.ts
 * Interceptor para agregar el token JWT a todas las peticiones HTTP
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

import { Injectable } from '@angular/core';
import { HttpInterceptor, HttpRequest, HttpHandler, HttpEvent, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError, from } from 'rxjs';
import { catchError, switchMap } from 'rxjs/operators';
import { AuthService } from '../services/auth.service';
import { Router } from '@angular/router';

@Injectable()
export class AuthInterceptor implements HttpInterceptor {
  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    // Agregar token si existe
    const token = this.authService.getToken();
    if (token) {
      request = request.clone({
        setHeaders: {
          Authorization: `Bearer ${token}`
        }
      });
    }

    return next.handle(request).pipe(
      catchError((error: HttpErrorResponse) => {
        if (error.status === 401) {
          // Intentar refresh automático del token
          const refreshToken = localStorage.getItem('refresh_token');
          if (refreshToken) {
            return from(this.authService.refreshToken(refreshToken)).pipe(
              switchMap((refreshResponse: any) => {
                if (refreshResponse && refreshResponse.success && refreshResponse.data) {
                  this.authService.setSession(refreshResponse.data);
                  // Reintentar la petición original con el nuevo token
                  const newToken = refreshResponse.data.token;
                  const clonedRequest = request.clone({
                    setHeaders: {
                      Authorization: `Bearer ${newToken}`
                    }
                  });
                  return next.handle(clonedRequest);
                } else {
                  this.authService.logout();
                  return throwError(() => error);
                }
              })
            );
          } else {
            this.authService.logout();
            return throwError(() => error);
          }
        }
        return throwError(() => error);
      })
    );
  }
}
