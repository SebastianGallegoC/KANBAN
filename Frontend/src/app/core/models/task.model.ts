/**
 * task.model.ts
 * Modelo de datos para Tareas del Kanban
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

export enum TaskStatus {
  Pending = 0,
  InProgress = 1,
  Completed = 2
}

export enum TaskPriority {
  Low = 0,
  Medium = 1,
  High = 2
}

export interface Task {
  id: number;
  title: string;
  description: string;
  status: TaskStatus;
  priority: TaskPriority;
  order: number;
  dueDate?: Date;
  projectId: number;
  projectName: string;
  assignedToUserId?: number;
  assignedToUserName?: string;
  createdAt: Date;
}

export interface CreateTaskDto {
  title: string;
  description: string;
  priority: TaskPriority;
  dueDate?: Date;
  projectId: number;
  assignedToUserId?: number;
}

export interface UpdateTaskDto {
  id: number;
  title: string;
  description: string;
  priority: TaskPriority;
  dueDate?: Date;
  assignedToUserId?: number;
}

export interface UpdateTaskStatusDto {
  taskId: number;
  newStatus: TaskStatus;
  newOrder: number;
}
