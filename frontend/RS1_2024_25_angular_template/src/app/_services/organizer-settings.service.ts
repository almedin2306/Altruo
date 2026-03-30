import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { MyConfig } from '../my-config';
import { Observable } from 'rxjs';
import { OrganizerStatusType } from '../constants/status.constants';

export interface OrganizerProfile {
  id: number;
  email: string;
  phoneNumber: string;
  organizerName: string;
  address: string | null;
  city: string;
  country: string;
  profilePictureBase64: string | null;
  status: OrganizerStatusType;
  dateOfRegistration: string;
}

export interface OrganizerProfileUpdate {
  organizerName: string;
  phoneNumber: string;
  address: string | null;
  city: string;
  country: string;
  profilePicture: string | null; // raw base64, null = don't change
}

@Injectable({
  providedIn: 'root'
})
export class OrganizerSettingsService {
  private apiUrl = `${MyConfig.api_address}/api/Account/organizer`;

  constructor(private http: HttpClient) {}

  getProfile(): Observable<OrganizerProfile> {
    return this.http.get<OrganizerProfile>(`${this.apiUrl}/profile`);
  }

  updateProfile(data: OrganizerProfileUpdate): Observable<any> {
    return this.http.put(`${this.apiUrl}/profile`, data);
  }

  deleteAccount(): Observable<any> {
    return this.http.delete(`${this.apiUrl}/profile`);
  }
}
