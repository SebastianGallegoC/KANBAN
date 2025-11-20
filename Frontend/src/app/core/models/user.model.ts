/**
 * user.model.ts
 * Modelo de datos para Usuario
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

export interface User {
  id: number;
  fullName: string;
  email: string;
  username: string;
  roleId: number;
  roleName: string;
  isActive: boolean;
  createdAt: Date;
}

export interface CreateUserDto {
  fullName: string;
  email: string;
  username: string;
  password: string;
  roleId: number;
}

export interface UpdateUserDto {
  id: number;
  fullName: string;
  email: string;
  roleId: number;
}
