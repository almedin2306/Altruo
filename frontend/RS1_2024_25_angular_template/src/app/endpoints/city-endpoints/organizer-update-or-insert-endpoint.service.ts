import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { MyConfig } from '../../my-config';
import { MyBaseEndpointAsync } from '../../helper/my-base-endpoint-async.interface';

// Request DTO matching the organizer attributes
export interface OrganizerRegisterRequest {
  email: string;
  password: string;
  phoneNumber: string;
  city: string;
  country: string;
  organizerName: string;
  address?: string;
  profilePicture?: string;
}

// Response DTO matching the backend's response structure
export interface OrganizerRegisterResponse {
  id: number;
  email: string;
  token: string;
}

@Injectable({
  providedIn: 'root'
})
export class OrganizerRegisterEndpointService {
  private apiUrl = `${MyConfig.api_address}/account/register/organizer`;

  constructor(private httpClient: HttpClient) {}

  /**
   * Sends a request to register a new organizer.
   * @param request - The registration request payload
   * @returns An Observable of the registration response
   */
  registerAsync(request: OrganizerRegisterRequest) {
    return this.httpClient.post<OrganizerRegisterResponse>(this.apiUrl, request);
  }
}

