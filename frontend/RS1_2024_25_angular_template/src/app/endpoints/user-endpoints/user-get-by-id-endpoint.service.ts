import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { MyConfig } from '../../my-config';
import { MyBaseEndpointAsync } from '../../helper/my-base-endpoint-async.interface';

export interface UserGetByIdResponse {
  id: number;
  username: string;
  passwordHash: string;
  email: string;
  firstName: string;
  lastName: string;
  phoneNumber: string;
  role: string;
}

@Injectable({
  providedIn: 'root'
})
export class UserGetByIdEndpointService implements MyBaseEndpointAsync<number, UserGetByIdResponse> {
  private apiUrl = `${MyConfig.api_address}/users`;

  constructor(private httpClient: HttpClient) {}

  handleAsync(id: number) {
    return this.httpClient.get<UserGetByIdResponse>(`${this.apiUrl}/${id}`);
  }
}
