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
}

@Injectable({
  providedIn: 'root'
})
export class VolunteerGetAllAdminService {
  private apiUrl = `${MyConfig.api_address}/api/Volunteer/all`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<VolunteerAdminItem[]> {
    return this.http.get<VolunteerAdminItem[]>(this.apiUrl);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${MyConfig.api_address}/api/Volunteer/${id}`);
  }
}
