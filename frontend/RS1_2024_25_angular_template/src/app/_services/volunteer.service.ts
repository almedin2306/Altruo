import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { MyConfig } from '../my-config';
import { Observable } from 'rxjs';

export interface VolunteerDetailsResponse {
  id: number;
  email: string;
  firstName: string;
  lastName: string;
  phoneNumber: string;
  city: string;
  country: string;
  dateOfBirth: string;
  gender: string;
  profilePicture?: string; // čisti base64
  dateOfRegistration: string;
}

export interface UpdateVolunteerRequest {
  email?: string;
  firstName?: string;
  lastName?: string;
  phoneNumber?: string;
  city?: string;
  country?: string;
  dateOfBirth?: string; // ISO string "YYYY-MM-DD"
  gender?: string;
  profilePicture?: string; // čisti base64 bez prefiksa
}

@Injectable({ providedIn: 'root' })
export class VolunteerService {
  private http = inject(HttpClient);
  private baseUrl = `${MyConfig.api_address}/api/Volunteer/`;

  getMyProfile(): Observable<VolunteerDetailsResponse> {
    return this.http.get<VolunteerDetailsResponse>(this.baseUrl + 'me');
  }

  updateProfile(dto: UpdateVolunteerRequest): Observable<VolunteerDetailsResponse> {
    return this.http.put<VolunteerDetailsResponse>(this.baseUrl + 'update', dto);
  }

  deleteProfile(): Observable<void> {
    return this.http.delete<void>(this.baseUrl + 'delete');
  }
}
