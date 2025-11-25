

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
import { MatSnackBar } from '@angular/material/snack-bar';
import { KanbanTaskDialogComponent } from './kanban-task-dialog.component';


import { CreateTaskDto, Task as TaskModel } from '../../../core/models/task.model';


@Component({
  selector: 'app-kanban-board',
  templateUrl: './kanban-board.component.html',
  styleUrls: ['./kanban-board.component.scss']
})
export class KanbanBoardComponent implements OnInit {
    // ...otros métodos y propiedades...

  pendingTasks: Task[] = [];
  inProgressTasks: Task[] = [];
  completedTasks: Task[] = [];
  
  loading = true;

  constructor(
    private taskService: TaskService,
    private dialog: MatDialog,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.loadTasks();
  }

  openCreateTaskDialog(): void {
    const dialogRef = this.dialog.open(KanbanTaskDialogComponent, {
      width: '400px',
      data: {}
    });
    dialogRef.afterClosed().subscribe((result: any) => {
      if (result) {
        // Construir el DTO de creación asegurando que coincida con el backend
        const createDto: CreateTaskDto = {
          title: result.title,
          description: result.description,
          priority: result.priority,
          projectId: result.projectId || 1, // Asegurar que projectId siempre esté presente
          dueDate: result.dueDate || undefined
        };
        
        // Solo incluir assignedToUserId si tiene un valor válido (no null, undefined, ni 0)
        if (result.assignedToUserId && result.assignedToUserId > 0) {
          createDto.assignedToUserId = result.assignedToUserId;
        }
        
        this.taskService.createTask(createDto).subscribe({
          next: (response) => {
            if (response && response.success) {
              this.snackBar.open('Tarea creada correctamente', 'Cerrar', { duration: 2000 });
              this.loadTasks();
            }
          },
          error: (error) => {
            console.error('Error al crear tarea', error);
            this.snackBar.open('Error al crear tarea', 'Cerrar', { duration: 3000 });
          }
        });
      }
    });
  }

  deleteTask(task: TaskModel): void {
    if (confirm('¿Seguro que deseas eliminar esta tarea?')) {
      this.taskService.deleteTask(task.id).subscribe({
        next: (response) => {
          if (response && response.success) {
            this.snackBar.open('Tarea eliminada correctamente', 'Cerrar', { duration: 2000 });
            // Eliminar de los arrays locales
            this.pendingTasks = this.pendingTasks.filter(t => t.id !== task.id);
            this.inProgressTasks = this.inProgressTasks.filter(t => t.id !== task.id);
            this.completedTasks = this.completedTasks.filter(t => t.id !== task.id);
          } else {
            this.snackBar.open('No se pudo eliminar la tarea', 'Cerrar', { duration: 3000 });
          }
        },
        error: (error) => {
          console.error('Error al eliminar tarea', error);
          this.snackBar.open('Error al eliminar tarea', 'Cerrar', { duration: 3000 });
        }
      });
    }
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

  openEditTaskDialog(task: TaskModel): void {
    const dialogRef = this.dialog.open(KanbanTaskDialogComponent, {
      width: '400px',
      data: { task }
    });
    dialogRef.afterClosed().subscribe((result: any) => {
      if (result) {
        // Construir el DTO de actualización que coincida exactamente con UpdateTaskDto del backend
        const updateDto: any = {
          id: task.id,
          title: result.title || '',
          description: result.description || '',
          priority: result.priority !== undefined ? result.priority : 0,
          dueDate: result.dueDate || undefined
        };
        
        // Solo incluir assignedToUserId si tiene un valor válido (no null, undefined, ni 0)
        if (result.assignedToUserId && result.assignedToUserId > 0) {
          updateDto.assignedToUserId = result.assignedToUserId;
        }
        
        this.taskService.updateTask(task.id, updateDto).subscribe({
          next: (response) => {
            if (response && response.success) {
              this.snackBar.open('Tarea actualizada correctamente', 'Cerrar', { duration: 2000 });
              this.loadTasks();
            } else {
              this.snackBar.open('No se pudo actualizar la tarea', 'Cerrar', { duration: 3000 });
            }
          },
          error: (error) => {
            console.error('Error al actualizar tarea', error);
            this.snackBar.open('Error al actualizar tarea', 'Cerrar', { duration: 3000 });
          }
        });
      }
    });
  }
}
