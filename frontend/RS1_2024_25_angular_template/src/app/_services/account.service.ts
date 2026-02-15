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
  // RoleId je OBRISAN — server sam dodjeljuje rolu
  ProfilePicture?: string;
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

// LoginResponse je importovan iz MyAuthService


@Injectable({
  providedIn: 'root'
})
export class AccountService {
  private http = inject(HttpClient);
  private authService = inject(MyAuthService);
  baseUrl = `${MyConfig.api_address}/api/Account/`;


  /** Login — automatski sprema token u localStorage */
  login(model: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(this.baseUrl + "login", model).pipe(
      tap(response => {
        this.authService.login(response);
      })
    );
  }

  /** Registracija volontera */
  registerVolunteer(model: RegisterVolunteerRequest): Observable<RegisterResponse> {
    return this.http.post<RegisterResponse>(this.baseUrl + "register/volunteer", model);
  }

  /** Registracija organizatora */
  registerOrganizer(model: RegisterOrganizerRequest): Observable<RegisterResponse> {
    return this.http.post<RegisterResponse>(this.baseUrl + "register/organizer", model);
  }

  /** Logout */
  logout(): void {
    this.authService.logout();
  }
}
