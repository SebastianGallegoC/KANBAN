import { Component, Injector } from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Task } from '../../../core/models/task.model';

export interface KanbanTaskDialogData {
  task?: Task;
}

@Component({
  selector: 'app-kanban-task-dialog',
  templateUrl: './kanban-task-dialog.component.html',
  styleUrls: ['./kanban-task-dialog.component.scss']
})
export class KanbanTaskDialogComponent {
  taskForm: FormGroup;
  data: KanbanTaskDialogData;

  constructor(
    private fb: FormBuilder,
    public dialogRef: MatDialogRef<KanbanTaskDialogComponent>,
    injector: Injector
  ) {
    this.data = injector.get(MAT_DIALOG_DATA);
    this.taskForm = this.fb.group({
      title: [this.data.task?.title || '', Validators.required],
      description: [this.data.task?.description || '', Validators.required],
      priority: [this.data.task?.priority || 0, Validators.required],
      dueDate: [this.data.task?.dueDate || '', Validators.required],
      projectId: [this.data.task?.projectId || 1, Validators.required],
      assignedToUserId: [this.data.task?.assignedToUserId || 1, Validators.required]
    });
  }

  onSave(): void {
    if (this.taskForm.valid) {
      this.dialogRef.close(this.taskForm.value);
    }
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}
