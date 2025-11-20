/**
 * task.service.ts
 * Servicio para gestión de tareas del Kanban
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Task, CreateTaskDto, UpdateTaskDto, UpdateTaskStatusDto } from '../models/task.model';
import { ApiResponse } from '../models/auth.model';

@Injectable({
  providedIn: 'root'
})
export class TaskService {
  private readonly API_URL = `${environment.apiUrl}/Tasks`;

  constructor(private http: HttpClient) {}

  /**
   * Obtiene todas las tareas
   */
  getAllTasks(): Observable<ApiResponse<Task[]>> {
    return this.http.get<ApiResponse<Task[]>>(this.API_URL);
  }

  /**
   * Obtiene una tarea por ID
   */
  getTaskById(id: number): Observable<ApiResponse<Task>> {
    return this.http.get<ApiResponse<Task>>(`${this.API_URL}/${id}`);
  }

  /**
   * Obtiene tareas por proyecto
   */
  getTasksByProject(projectId: number): Observable<ApiResponse<Task[]>> {
    return this.http.get<ApiResponse<Task[]>>(`${this.API_URL}/project/${projectId}`);
  }

  /**
   * Crea una nueva tarea
   */
  createTask(task: CreateTaskDto): Observable<ApiResponse<Task>> {
    return this.http.post<ApiResponse<Task>>(this.API_URL, task);
  }

  /**
   * Actualiza una tarea
   */
  updateTask(id: number, task: UpdateTaskDto): Observable<ApiResponse<Task>> {
    return this.http.put<ApiResponse<Task>>(`${this.API_URL}/${id}`, task);
  }

  /**
   * Elimina una tarea
   */
  deleteTask(id: number): Observable<ApiResponse<any>> {
    return this.http.delete<ApiResponse<any>>(`${this.API_URL}/${id}`);
  }

  /**
   * Actualiza el estado de una tarea (drag & drop)
   */
  updateTaskStatus(updateStatus: UpdateTaskStatusDto): Observable<ApiResponse<Task>> {
    return this.http.patch<ApiResponse<Task>>(`${this.API_URL}/update-status`, updateStatus);
  }

  /**
   * Reordena tareas
   */
  reorderTasks(tasks: { taskId: number; order: number }[]): Observable<ApiResponse<any>> {
    return this.http.patch<ApiResponse<any>>(`${this.API_URL}/reorder`, { tasks });
  }

  /**
   * Descarga reporte PDF
   */
  downloadPdfReport(projectId?: number): Observable<Blob> {
    const url = projectId 
      ? `${environment.apiUrl}/Reports/tasks/pdf?projectId=${projectId}`
      : `${environment.apiUrl}/Reports/tasks/pdf`;
    return this.http.get(url, { responseType: 'blob' });
  }

  /**
   * Descarga reporte Excel
   */
  downloadExcelReport(projectId?: number): Observable<Blob> {
    const url = projectId 
      ? `${environment.apiUrl}/Reports/tasks/excel?projectId=${projectId}`
      : `${environment.apiUrl}/Reports/tasks/excel`;
    return this.http.get(url, { responseType: 'blob' });
  }
}
