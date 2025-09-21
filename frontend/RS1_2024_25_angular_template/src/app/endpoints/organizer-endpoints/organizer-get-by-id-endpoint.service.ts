import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { MyConfig } from '../../my-config';
import { MyBaseEndpointAsync } from '../../helper/my-base-endpoint-async.interface';

export interface OrganizerGetByIdResponse {
  organizerId: number;
  username: string;
  firstName: string;
  passwordHash: string;
  lastName: string;
  email: string;
  phoneNumber: string;
  organizationName: string;
  status: string;
}

@Injectable({
  providedIn: 'root'
})
export class OrganizerGetByIdEndpointService implements MyBaseEndpointAsync<number, OrganizerGetByIdResponse> {
  private apiUrl = `${MyConfig.api_address}/organizers`;

  constructor(private httpClient: HttpClient) {}

  handleAsync(id: number) {
    return this.httpClient.get<OrganizerGetByIdResponse>(`${this.apiUrl}/${id}`);
  }
}
