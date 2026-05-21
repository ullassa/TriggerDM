import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Automation, DashboardStats, DmLog } from '../models';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AutomationService {
  private apiUrl = `${environment.apiUrl}/automations`;

  constructor(private http: HttpClient) { }

  createAutomation(automation: any): Observable<any> {
    return this.http.post(`${this.apiUrl}`, automation);
  }

  getAutomations(): Observable<any> {
    return this.http.get(`${this.apiUrl}`);
  }

  getAutomationById(id: string): Observable<Automation> {
    return this.http.get<Automation>(`${this.apiUrl}/${id}`);
  }

  updateAutomation(id: string, automation: any): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, automation);
  }

  toggleAutomation(id: string): Observable<any> {
    return this.http.patch(`${this.apiUrl}/${id}/toggle`, {});
  }

  deleteAutomation(id: string): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }

  getDashboardStats(): Observable<any> {
    return this.http.get(`${environment.apiUrl}/dashboard/stats`);
  }

  getDmLogs(pageNumber: number = 1, pageSize: number = 20): Observable<any> {
    return this.http.get(`${environment.apiUrl}/dmlogs`, {
      params: { pageNumber, pageSize }
    });
  }

  getAutomationDmLogs(automationId: string, pageNumber: number = 1, pageSize: number = 20): Observable<any> {
    return this.http.get(`${environment.apiUrl}/dmlogs/automation/${automationId}`, {
      params: { pageNumber, pageSize }
    });
  }
}
