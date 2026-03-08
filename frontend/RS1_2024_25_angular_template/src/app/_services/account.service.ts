import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { MyConfig } from '../my-config';
import { Observable, tap } from 'rxjs';
import { MyAuthService, LoginResponse } from '../services/auth-services/my-auth.service';


// ============ REQUEST DTOs ============

export interface RegisterVolunteerRequest {
  Email: string;
  Password: string;
  PhoneNumber: string;
  ProfilePicture?: string;  // čisti base64 string, bez "data:image/...;base64," prefiksa
  FirstName: string;
  LastName: string;
  City: string;
  Country: string;
  DateOfBirth: string;
  Gender: string;
}

export interface RegisterOrganizerRequest {
  Email: string;
  Password: string;
  PhoneNumber: string;
  ProfilePicture?: string;
  OrganizerName: string;
  Address?: string;
  City: string;
  Country: string;
}

export interface LoginRequest {
  Email: string;
  Password: string;
}

// ============ RESPONSE DTOs ============

export interface RegisterResponse {
  id: number;
  email: string;
  token: string;
}

export interface UserMeResponse {
  id: number;
  email: string;
  role: string;
  profilePicture?: string; // čisti base64, frontend dodaje "data:image/jpeg;base64," prefiks
}


@Injectable({
  providedIn: 'root'
})
export class AccountService {
  private http = inject(HttpClient);
  private authService = inject(MyAuthService);
  baseUrl = `${MyConfig.api_address}/api/Account/`;


  /** Login — automatski sprema token u localStorage */
  login(model: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(this.baseUrl + 'login', model).pipe(
      tap(response => {
        this.authService.login(response);
      })
    );
  }

  registerVolunteer(model: RegisterVolunteerRequest): Observable<RegisterResponse> {
    return this.http.post<RegisterResponse>(this.baseUrl + 'register/volunteer', model);
  }

  registerOrganizer(model: RegisterOrganizerRequest): Observable<RegisterResponse> {
    return this.http.post<RegisterResponse>(this.baseUrl + 'register/organizer', model);
  }

  getMe(): Observable<UserMeResponse> {
    return this.http.get<UserMeResponse>(this.baseUrl + 'me');
  }

  /** Logout */
  logout(): void {
    this.authService.logout();
  }
}
