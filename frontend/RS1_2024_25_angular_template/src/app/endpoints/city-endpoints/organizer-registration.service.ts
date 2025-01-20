import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { MyConfig } from '../../my-config';
import { Observable } from 'rxjs';

export interface RegisterOrganizerRequest {
  email: string;
  password: string;
  phoneNumber: string;
  organizerName: string;
  address: string;
  city: string;
  country: string;
  profilePicture?: string;
}

export interface RegisterOrganizerResponse {
  email: string;
  id: number;
  token: string;
}

@Injectable({
  providedIn: 'root'
})
export class OrganizerRegistrationService {
  private apiUrl = `${MyConfig.api_address}/api/Account/register/organizer`;

  constructor(private httpClient: HttpClient) {}

  registerOrganizer(request: RegisterOrganizerRequest): Observable<RegisterOrganizerResponse> {
    return this.httpClient.post<RegisterOrganizerResponse>(this.apiUrl, request);
  }
}
