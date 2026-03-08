import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { jwtDecode } from 'jwt-decode';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { MyConfig } from '../../my-config';

export interface DecodedToken {
  nameid: string;
  email:  string;
  role:   string;
  exp:    number;
}

export interface LoginResponse {
  id:                 number;
  email:              string;
  token:              string;
  role:               string;
  refreshToken:       string;
  accessTokenExpiry:  string;
}

@Injectable({ providedIn: 'root' })
export class MyAuthService {

  private readonly USER_KEY = 'user';
  private apiUrl = `${MyConfig.api_address}/api/Account`;

  constructor(private router: Router, private http: HttpClient) {}

  // ── STORAGE ──────────────────────────────────────────────────────────

  login(data: LoginResponse): void {
    localStorage.setItem(this.USER_KEY, JSON.stringify(data));
  }

  logout(): void {
    // Pokušaj revokirati refresh token na backendu (best-effort)
    const refreshToken = this.getRefreshToken();
    if (refreshToken) {
      this.http.post(`${this.apiUrl}/revoke`, { refreshToken }).subscribe({
        error: () => {} // Ignoriši grešku — token je možda već revokovan
      });
    }
    localStorage.removeItem(this.USER_KEY);
    this.router.navigate(['/landingpage/login']);
  }

  getCurrentUser(): LoginResponse | null {
    const str = localStorage.getItem(this.USER_KEY);
    if (!str) return null;
    try   { return JSON.parse(str); }
    catch { return null; }
  }

  // ── TOKEN GETTERI ─────────────────────────────────────────────────────

  getToken(): string {
    return this.getCurrentUser()?.token ?? '';
  }

  getRefreshToken(): string {
    return this.getCurrentUser()?.refreshToken ?? '';
  }

  // ── AUTH PROVJERE ─────────────────────────────────────────────────────

  isLoggedIn(): boolean {
    const token = this.getToken();
    if (!token) return false;
    try {
      const decoded = jwtDecode<DecodedToken>(token);
      return decoded.exp * 1000 > Date.now();
    } catch {
      return false;
    }
  }

  // Provjeri da li access tokenu ističe za manje od 2 minute
  isTokenExpiringSoon(): boolean {
    const token = this.getToken();
    if (!token) return true;
    try {
      const decoded = jwtDecode<DecodedToken>(token);
      const msUntilExpiry = decoded.exp * 1000 - Date.now();
      return msUntilExpiry < 2 * 60 * 1000; // manje od 2 minute
    } catch {
      return true;
    }
  }

  // ── REFRESH ───────────────────────────────────────────────────────────

  refreshToken(): Observable<LoginResponse> {
    const refreshToken = this.getRefreshToken();
    return this.http
      .post<LoginResponse>(`${this.apiUrl}/refresh`, { refreshToken })
      .pipe(
        tap(response => {
          // Sačuvaj novi access token + novi refresh token
          const current = this.getCurrentUser();
          if (current) {
            this.login({ ...current, ...response });
          }
        })
      );
  }

  // ── ROLE HELPERS ──────────────────────────────────────────────────────

  getRole(): string {
    const token = this.getToken();
    if (!token) return '';
    try   { return jwtDecode<DecodedToken>(token).role ?? ''; }
    catch { return ''; }
  }

  getUserId(): number {
    const token = this.getToken();
    if (!token) return 0;
    try   { return parseInt(jwtDecode<DecodedToken>(token).nameid, 10) || 0; }
    catch { return 0; }
  }

  getEmail(): string {
    const token = this.getToken();
    if (!token) return '';
    try   { return jwtDecode<DecodedToken>(token).email ?? ''; }
    catch { return ''; }
  }

  hasRole(role: string): boolean  { return this.getRole() === role; }
  isAdmin():     boolean          { return this.hasRole('Admin');     }
  isOrganizer(): boolean          { return this.hasRole('Organizer'); }
  isVolunteer(): boolean          { return this.hasRole('Volunteer'); }
}
