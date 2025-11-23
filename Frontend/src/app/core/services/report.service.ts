import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ReportService {
  private readonly API_URL = `${environment.apiUrl}/Reports/tasks`;

  constructor(private http: HttpClient) {}

  /**
   * Descarga reporte PDF
   */
  downloadPdfReport(projectId?: number): Observable<Blob> {
    const url = projectId
      ? `${this.API_URL}/pdf?projectId=${projectId}`
      : `${this.API_URL}/pdf`;
    return this.http.get(url, { responseType: 'blob' });
  }

  /**
   * Descarga reporte Excel
   */
  downloadExcelReport(projectId?: number): Observable<Blob> {
    const url = projectId
      ? `${this.API_URL}/excel?projectId=${projectId}`
      : `${this.API_URL}/excel`;
    return this.http.get(url, { responseType: 'blob' });
  }
}
