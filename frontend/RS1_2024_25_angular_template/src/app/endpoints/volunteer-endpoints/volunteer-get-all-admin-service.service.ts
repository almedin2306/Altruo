import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { MyConfig } from '../../my-config';
import { Observable } from 'rxjs';

export interface VolunteerAdminItem {
  id: number;
  email: string;
  firstName: string;
  lastName: string;
  phoneNumber: string;
  city: string;
  country: string;
  dateOfBirth: string;
  gender: string;
  profilePicture?: string;
  dateOfRegistration: string;
  // runtime edit state — ne dolazi s backenda, dodajemo ručno
  editing?: boolean;
  saving?: boolean;
  editSnapshot?: Partial<VolunteerAdminItem>;
}

export interface AdminUpdateVolunteerDto {
  email?: string;
  firstName?: string;
  lastName?: string;
  phoneNumber?: string;
  city?: string;
  country?: string;
  gender?: string;
  dateOfBirth?: string;
}

@Injectable({
  providedIn: 'root'
})
export class VolunteerGetAllAdminService {
  private base = `${MyConfig.api_address}/api/Volunteer`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<VolunteerAdminItem[]> {
    return this.http.get<VolunteerAdminItem[]>(`${this.base}/all`);
  }

  adminUpdate(id: number, dto: AdminUpdateVolunteerDto): Observable<VolunteerAdminItem> {
    return this.http.put<VolunteerAdminItem>(`${this.base}/admin/${id}`, dto);
  }

  adminDelete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/admin/${id}`);
  }
}
