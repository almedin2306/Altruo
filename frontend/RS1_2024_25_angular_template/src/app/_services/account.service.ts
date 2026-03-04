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

/**
 * Odgovor /api/Account/me endpointa.
 *
 * ─── Zašto base64 za profilnu sliku? ───────────────────────────────────────
 * Backend čuva sliku u bazi kao byte[] (niz bajtova — sirovi binarni podaci).
 * JSON format koji koristimo za komunikaciju može prenijeti samo tekst, ne
 * binarne podatke direktno. Base64 je standardni način da se binarne podatke
 * pretvori u tekst: uzme se svaka 3 bajta i kodiraju se kao 4 ASCII znaka.
 * Rezultat je ~33% veći od originala, ali se može bezbjedno prenijeti u JSON.
 *
 * Tok:
 *   [Frontend upload]  File → FileReader → base64 string → strip prefix → šalje se na backend
 *   [Backend prima]    base64 string → Convert.FromBase64String() → byte[] → sprema u bazu
 *   [Backend vraća]    byte[] iz baze → Convert.ToBase64String() → base64 string → u JSON
 *   [Frontend prikazuje] base64 string → "data:image/jpeg;base64," + base64 → <img src>
 * ────────────────────────────────────────────────────────────────────────────
 */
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

  /** Registracija volontera */
  registerVolunteer(model: RegisterVolunteerRequest): Observable<RegisterResponse> {
    return this.http.post<RegisterResponse>(this.baseUrl + 'register/volunteer', model);
  }

  /** Registracija organizatora */
  registerOrganizer(model: RegisterOrganizerRequest): Observable<RegisterResponse> {
    return this.http.post<RegisterResponse>(this.baseUrl + 'register/organizer', model);
  }

  /**
   * Dohvata profil trenutno ulogovanog korisnika.
   * Interceptor automatski dodaje Bearer token u header — nema potrebe za ručnim slanjem.
   * Koristi se u navbar-u da prikaže stvarnu profilnu sliku.
   */
  getMe(): Observable<UserMeResponse> {
    return this.http.get<UserMeResponse>(this.baseUrl + 'me');
  }

  /** Logout */
  logout(): void {
    this.authService.logout();
  }
}
