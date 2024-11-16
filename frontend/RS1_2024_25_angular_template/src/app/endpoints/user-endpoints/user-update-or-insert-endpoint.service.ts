import {Injectable} from '@angular/core';
import {HttpClient} from '@angular/common/http';
import {MyConfig} from '../../my-config';
import {MyBaseEndpointAsync} from '../../helper/my-base-endpoint-async.interface';

export interface UserUpdateOrInsertRequest {
  id: number;
  username: string;
  passwordHash: string;
  email: string;
  firstName: string;
  lastName: string;
  phoneNumber: string;
  role: string;
}

export interface UserUpdateOrInsertResponse {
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
export class UserUpdateOrInsertEndpointService implements MyBaseEndpointAsync<UserUpdateOrInsertRequest, UserUpdateOrInsertResponse> {
  private apiUrl = `${MyConfig.api_address}/users`;

  constructor(private httpClient: HttpClient) {
  }

  handleAsync(request: UserUpdateOrInsertRequest) {
    return this.httpClient.post<UserUpdateOrInsertResponse>(`${this.apiUrl}`, request);
  }
}
