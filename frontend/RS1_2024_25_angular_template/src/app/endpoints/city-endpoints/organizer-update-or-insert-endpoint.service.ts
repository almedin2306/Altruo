import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { MyConfig } from '../../my-config';
import { MyBaseEndpointAsync } from '../../helper/my-base-endpoint-async.interface';

export interface OrganizerUpdateOrInsertRequest {
  organizerId?: number; // Optional or 0 for new organizer insertion
  username: string;
  email: string;
  firstName: string;
  passwordHash: string;
  lastName: string;
  phoneNumber: string;
  organizationName: string;
  status: string;
}

export interface OrganizerUpdateOrInsertResponse {
  organizerId: number;
  username: string;
  organizationName: string;
  status: string;
}

@Injectable({
  providedIn: 'root'
})
export class OrganizerUpdateOrInsertEndpointService implements MyBaseEndpointAsync<OrganizerUpdateOrInsertRequest, OrganizerUpdateOrInsertResponse> {
  private apiUrl = `${MyConfig.api_address}/organizers`;

  constructor(private httpClient: HttpClient) {}

  handleAsync(request: OrganizerUpdateOrInsertRequest) {
    return this.httpClient.post<OrganizerUpdateOrInsertResponse>(`${this.apiUrl}`, request);
  }
}
