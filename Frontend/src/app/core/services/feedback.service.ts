import { Injectable } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';

@Injectable({
  providedIn: 'root'
})
export class FeedbackService {
  constructor(private snackBar: MatSnackBar) {}

  showMessage(message: string, action: string = 'Cerrar', duration: number = 4000): void {
    this.snackBar.open(message, action, {
      duration,
      horizontalPosition: 'center',
      verticalPosition: 'top',
      panelClass: ['snackbar-feedback']
    });
  }
}
