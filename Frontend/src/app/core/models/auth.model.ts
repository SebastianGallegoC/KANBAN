/**
 * auth.model.ts
 * Modelos de datos para autenticación
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  refreshToken: string;
  tokenExpiration: Date;
  user: UserInfo;
}

export interface UserInfo {
  id: number;
  fullName: string;
  email: string;
  username: string;
  role: string;
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data?: T;
  errors?: string[];
  statusCode: number;
}
