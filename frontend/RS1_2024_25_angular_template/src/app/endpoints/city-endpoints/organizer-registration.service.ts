import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { MyConfig } from '../../my-config';
import { Observable } from 'rxjs';

export interface OrganizerRegistrationRequest {
  username: string;
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  phoneNumber: string;
  organizationName: string;
}

export interface OrganizerRegistrationResponse {
  organizerId: number;
  username: string;
  organizationName: string;
  status: string;
}

@Injectable({
  providedIn: 'root'
})
export class OrganizerRegistrationService {
  private apiUrl = `${MyConfig.api_address}/api/organizers/register`;

  constructor(private httpClient: HttpClient) {}

  registerOrganizer(request: OrganizerRegistrationRequest): Observable<OrganizerRegistrationResponse> {
    return this.httpClient.post<OrganizerRegistrationResponse>(this.apiUrl, request);
  }
}
