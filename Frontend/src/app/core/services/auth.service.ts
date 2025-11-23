/**
 * auth.service.ts
 * Servicio para autenticación y manejo de tokens
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { Router } from '@angular/router';
import { environment } from '../../../environments/environment';
import { LoginRequest, LoginResponse, ApiResponse, UserInfo } from '../models/auth.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly API_URL = `${environment.apiUrl}/Auth`;
  private currentUserSubject = new BehaviorSubject<UserInfo | null>(this.getUserFromStorage());
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor(
    private http: HttpClient,
    private router: Router
  ) {}

  /**
   * Autentica un usuario
   */
  login(credentials: LoginRequest): Observable<ApiResponse<LoginResponse>> {
    return this.http.post<ApiResponse<LoginResponse>>(`${this.API_URL}/login`, credentials)
      .pipe(
        tap(response => {
          if (response.success && response.data) {
            this.setSession(response.data);
            this.currentUserSubject.next(response.data.user);
          }
        })
      );
  }

  /**
   * Cierra sesión del usuario
   */
  logout(): void {
    const userId = this.currentUserSubject.value?.id;
    if (userId) {
      this.http.post(`${this.API_URL}/logout/${userId}`, {}).subscribe();
    }
    
    localStorage.removeItem('access_token');
    localStorage.removeItem('refresh_token');
    localStorage.removeItem('token_expiration');
    localStorage.removeItem('current_user');
    this.currentUserSubject.next(null);
    this.router.navigate(['/login']);
  }

  /**
   * Verifica si el usuario está autenticado
   */
  isAuthenticated(): boolean {
    const token = this.getToken();
    const expiration = this.getTokenExpiration();
    
    if (!token || !expiration) {
      return false;
    }

    return new Date() < new Date(expiration);
  }

  /**
   * Obtiene el token de acceso
   */
  getToken(): string | null {
    return localStorage.getItem('access_token');
  }

  /**
   * Obtiene el usuario actual
   */
  getCurrentUser(): UserInfo | null {
    return this.currentUserSubject.value;
  }

  /**
   * Verifica si el usuario tiene un rol específico
   */
  hasRole(role: string): boolean {
    const user = this.getCurrentUser();
    return user?.role === role;
  }

  /**
   * Almacena la sesión en localStorage
   */
  public setSession(authResult: LoginResponse): void {
    localStorage.setItem('access_token', authResult.token);
    localStorage.setItem('refresh_token', authResult.refreshToken);
    localStorage.setItem('token_expiration', authResult.tokenExpiration.toString());
    localStorage.setItem('current_user', JSON.stringify(authResult.user));
  }

  /**
   * Refresca el token de acceso
   */
  refreshToken(refreshToken: string): Promise<ApiResponse<LoginResponse>> {
    return this.http.post<ApiResponse<LoginResponse>>(`${this.API_URL}/refresh-token`, { token: this.getToken(), refreshToken })
      .toPromise()
      .then(res => res as ApiResponse<LoginResponse>);
  }

  /**
   * Obtiene la expiración del token
   */
  private getTokenExpiration(): string | null {
    return localStorage.getItem('token_expiration');
  }

  /**
   * Obtiene el usuario del almacenamiento local
   */
  private getUserFromStorage(): UserInfo | null {
    const userJson = localStorage.getItem('current_user');
    return userJson ? JSON.parse(userJson) : null;
  }
}
