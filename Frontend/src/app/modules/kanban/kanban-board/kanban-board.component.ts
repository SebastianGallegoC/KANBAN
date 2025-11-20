/**
 * kanban-board.component.ts
 * Componente del tablero Kanban con drag & drop
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

import { Component, OnInit } from '@angular/core';
import { CdkDragDrop, moveItemInArray, transferArrayItem } from '@angular/cdk/drag-drop';
import { TaskService } from '../../../core/services/task.service';
import { Task, TaskStatus } from '../../../core/models/task.model';
import { MatDialog } from '@angular/material/dialog';

@Component({
  selector: 'app-kanban-board',
  templateUrl: './kanban-board.component.html',
  styleUrls: ['./kanban-board.component.scss']
})
export class KanbanBoardComponent implements OnInit {
  pendingTasks: Task[] = [];
  inProgressTasks: Task[] = [];
  completedTasks: Task[] = [];
  
  loading = true;

  constructor(
    private taskService: TaskService,
    private dialog: MatDialog
  ) {}

  ngOnInit(): void {
    this.loadTasks();
  }

  /**
   * Carga todas las tareas y las organiza por estado
   */
  loadTasks(): void {
    this.loading = true;
    this.taskService.getAllTasks().subscribe({
      next: (response) => {
        if (response.success && response.data) {
          this.organizeTasks(response.data);
        }
        this.loading = false;
      },
      error: (error) => {
        console.error('Error al cargar tareas', error);
        this.loading = false;
      }
    });
  }

  /**
   * Organiza las tareas en sus respectivas columnas
   */
  organizeTasks(tasks: Task[]): void {
    this.pendingTasks = tasks.filter(t => t.status === TaskStatus.Pending).sort((a, b) => a.order - b.order);
    this.inProgressTasks = tasks.filter(t => t.status === TaskStatus.InProgress).sort((a, b) => a.order - b.order);
    this.completedTasks = tasks.filter(t => t.status === TaskStatus.Completed).sort((a, b) => a.order - b.order);
  }

  /**
   * Maneja el evento de drag & drop
   */
  drop(event: CdkDragDrop<Task[]>, newStatus: TaskStatus): void {
    if (event.previousContainer === event.container) {
      // Reordenar dentro de la misma columna
      moveItemInArray(event.container.data, event.previousIndex, event.currentIndex);
      this.updateTasksOrder(event.container.data);
    } else {
      // Mover entre columnas
      const task = event.previousContainer.data[event.previousIndex];
      transferArrayItem(
        event.previousContainer.data,
        event.container.data,
        event.previousIndex,
        event.currentIndex
      );
      
      // Actualizar estado en el backend
      this.taskService.updateTaskStatus({
        taskId: task.id,
        newStatus: newStatus,
        newOrder: event.currentIndex
      }).subscribe({
        next: () => {
          this.updateTasksOrder(event.container.data);
        },
        error: (error) => {
          console.error('Error al actualizar estado de tarea', error);
          // Revertir cambio en caso de error
          this.loadTasks();
        }
      });
    }
  }

  /**
   * Actualiza el orden de las tareas en el backend
   */
  updateTasksOrder(tasks: Task[]): void {
    const reorderData = tasks.map((task, index) => ({
      taskId: task.id,
      order: index
    }));

    this.taskService.reorderTasks(reorderData).subscribe({
      error: (error) => console.error('Error al reordenar tareas', error)
    });
  }

  /**
   * Descarga reporte en PDF
   */
  downloadPdf(): void {
    this.taskService.downloadPdfReport().subscribe({
      next: (blob) => {
        const url = window.URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = `ReporteTareas_${new Date().getTime()}.pdf`;
        link.click();
        window.URL.revokeObjectURL(url);
      },
      error: (error) => console.error('Error al descargar PDF', error)
    });
  }

  /**
   * Descarga reporte en Excel
   */
  downloadExcel(): void {
    this.taskService.downloadExcelReport().subscribe({
      next: (blob) => {
        const url = window.URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = `ReporteTareas_${new Date().getTime()}.xlsx`;
        link.click();
        window.URL.revokeObjectURL(url);
      },
      error: (error) => console.error('Error al descargar Excel', error)
    });
  }

  /**
   * Obtiene el nombre de la clase CSS para la prioridad
   */
  getPriorityClass(priority: number): string {
    switch(priority) {
      case 2: return 'priority-high';
      case 1: return 'priority-medium';
      case 0: return 'priority-low';
      default: return '';
    }
  }
}
