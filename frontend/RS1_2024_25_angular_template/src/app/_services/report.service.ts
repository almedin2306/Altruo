import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { OrganizerReport, AdminReport } from '../_dto/ReportModels';
import { MyConfig } from '../my-config';

@Injectable({
  providedIn: 'root'
})
export class ReportService {
  private http = inject(HttpClient);
  private baseUrl = `${MyConfig.api_address}/api/report`;

  getOrganizerReport(): Observable<OrganizerReport> {
    return this.http.get<OrganizerReport>(`${this.baseUrl}/organizer`);
  }

  getOrganizerReportById(organizerId: number): Observable<OrganizerReport> {
    return this.http.get<OrganizerReport>(`${this.baseUrl}/organizer/${organizerId}`);
  }

  getAdminReport(): Observable<AdminReport> {
    return this.http.get<AdminReport>(`${this.baseUrl}/admin`);
  }
}
