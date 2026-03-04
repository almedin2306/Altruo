import {Injectable} from '@angular/core';
import { jwtDecode } from "jwt-decode";
import {HttpClient} from '@angular/common/http';
import {Router} from '@angular/router';

// Interfejs koji odgovara JWT claimovima
export interface DecodedToken {
  nameid: string;   // ClaimTypes.NameIdentifier = userId
  email: string;    // ClaimTypes.Email
  role: string;     // ClaimTypes.Role
  exp: number;      // Expiration timestamp
}

// Interfejs koji odgovara LoginResponseDto sa backenda
export interface LoginResponse {
  id: number;
  email: string;
  token: string;
  role: string;
}

@Injectable({ providedIn: 'root' })
export class MyAuthService {

  constructor(private router: Router) {

  }

  // ============ STORAGE ============

  /** Sprema login podatke u localStorage */
  login(data: LoginResponse): void {
    localStorage.setItem('user', JSON.stringify(data));
  }

  /** Briše login podatke */
  logout(): void {
    localStorage.removeItem('user');
    this.router.navigate(['/landingpage']);
  }

  /** Dohvata spremljene login podatke */
  getCurrentUser(): LoginResponse | null {
    const userStr = localStorage.getItem('user');
    if (!userStr) return null;
    try {
      return JSON.parse(userStr);
    } catch {
      return null;
    }
  }

  /** Dohvata JWT token string */
  getToken(): string {
    return this.getCurrentUser()?.token ?? '';
  }

  // ============ AUTH PROVJERE ============

  /** Da li je korisnik ulogovan (i token nije istekao)? */
  isLoggedIn(): boolean {
    const token = this.getToken();
    if (!token) return false;
    try {
      const decoded = jwtDecode<DecodedToken>(token);
      // exp je u sekundama, Date.now() je u milisekundama
      return decoded.exp * 1000 > Date.now();
    } catch {
      return false;
    }
  }

  /** Dohvata rolu iz JWT tokena */
  getRole(): string {
    const token = this.getToken();
    if (!token) return '';
    try {
      const decoded = jwtDecode<DecodedToken>(token);
      return decoded.role ?? '';
    } catch {
      return '';
    }
  }

  /** Dohvata user ID iz JWT tokena */
  getUserId(): number {
    const token = this.getToken();
    if (!token) return 0;
    try {
      const decoded = jwtDecode<DecodedToken>(token);
      return parseInt(decoded.nameid, 10) || 0;
    } catch {
      return 0;
    }
  }

  /** Dohvata email iz JWT tokena */
  getEmail(): string {
    const token = this.getToken();
    if (!token) return '';
    try {
      const decoded = jwtDecode<DecodedToken>(token);
      return decoded.email ?? '';
    } catch {
      return '';
    }
  }

  // ============ ROLE HELPERS ============

  hasRole(role: string): boolean {
    return this.getRole() === role;
  }

  isAdmin(): boolean {
    return this.hasRole('Admin');
  }

  isOrganizer(): boolean {
    return this.hasRole('Organizer');
  }

  isVolunteer(): boolean {
    return this.hasRole('Volunteer');
  }
}
