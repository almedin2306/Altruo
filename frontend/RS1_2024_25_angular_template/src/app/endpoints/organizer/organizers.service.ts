import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { MyConfig } from '../../my-config';
import { Observable } from 'rxjs';
import { OrganizerStatusType } from '../../constants/status.constants';

export interface OrganizerList {
  id: number;
  organizerName: string;
  city: string;
  phoneNumber: string;
  status: OrganizerStatusType;
}

// For updating
export interface OrganizerUpdate {
  organizerName: string;
  city: string;
  phoneNumber: string;
  status: OrganizerStatusType;
}

// For paginated results from backend
export interface OrganizerPagedResult {
  data: OrganizerList[];
  currentPage: number;
  pageSize: number;
  totalCount: number;
}

@Injectable({
  providedIn: 'root'
})
export class OrganizersService {
  private apiUrl = `${MyConfig.api_address}/api/Organizers`;

  constructor(private http: HttpClient) {}

  getAllOrganizers(
    page: number,
    pageSize: number,
    status?: string,
    city?: string,
    search?: string
  ): Observable<OrganizerPagedResult> {
    let params: any = { page, pageSize };

    if (status) {
      params.status = status;
    }
    if (city) {
      params.city = city;
    }
    if (search) {
      params.search = search;
    }

    return this.http.get<OrganizerPagedResult>(this.apiUrl, { params });
  }


  updateOrganizer(id: number, updateData: OrganizerUpdate): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, updateData);
  }


  deleteOrganizer(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
