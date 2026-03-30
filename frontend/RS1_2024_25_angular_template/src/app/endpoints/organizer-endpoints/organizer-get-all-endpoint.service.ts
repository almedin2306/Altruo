import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { MyConfig } from '../../my-config';
import { MyBaseEndpointAsync } from '../../helper/my-base-endpoint-async.interface';
import { OrganizerStatusType } from '../../constants/status.constants';

export interface OrganizerGetAllResponse {
  organizerId: number;
  username: string;
  organizationName: string;
  status: OrganizerStatusType;
}

@Injectable({
  providedIn: 'root'
})
export class OrganizerGetAllEndpointService implements MyBaseEndpointAsync<void, OrganizerGetAllResponse[]> {
  private apiUrl = `${MyConfig.api_address}/organizers/all`;

  constructor(private httpClient: HttpClient) {}

  handleAsync() {
    return this.httpClient.get<OrganizerGetAllResponse[]>(`${this.apiUrl}`);
  }
}
