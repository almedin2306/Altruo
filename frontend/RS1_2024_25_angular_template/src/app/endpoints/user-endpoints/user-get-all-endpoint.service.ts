import {Injectable} from '@angular/core';
import {HttpClient} from '@angular/common/http';
import {MyConfig} from '../../my-config';
import {MyBaseEndpointAsync} from '../../helper/my-base-endpoint-async.interface';

export interface UserGetAllResponse {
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
export class UserGetAllEndpointService implements MyBaseEndpointAsync<void, UserGetAllResponse[]> {
  private apiUrl = `${MyConfig.api_address}/users/all`;

  constructor(private httpClient: HttpClient) {
  }

  handleAsync() {
    return this.httpClient.get<UserGetAllResponse[]>(`${this.apiUrl}`);
  }
}
