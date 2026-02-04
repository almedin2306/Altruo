import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ActiveOrganizer, ChartData, DashboardCounts } from '../_dto/DashboardModels';
import { MyConfig } from '../my-config';

@Injectable({
  providedIn: 'root'
})
export class DashboardService {
  private http = inject(HttpClient);
  private baseUrl = `${MyConfig.api_address}/api/dashboard`;

  getDashboardCounts(): Observable<DashboardCounts> {
    return this.http.get<DashboardCounts>(`${this.baseUrl}/counts`);
  }

  getChartData(type: 'organizations' | 'volunteers' | 'events'): Observable<ChartData> {
    return this.http.get<ChartData>(`${this.baseUrl}/chart/${type}`);
  }

  getActiveOrganizations(): Observable<ActiveOrganizer[]> {
    return this.http.get<ActiveOrganizer[]>(`${this.baseUrl}/active-organizations`);
  }
}
