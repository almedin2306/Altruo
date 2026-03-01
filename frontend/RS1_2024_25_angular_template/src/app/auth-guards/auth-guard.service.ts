import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivate, Router } from '@angular/router';
import { MyAuthService } from '../services/auth-services/my-auth.service';

@Injectable({
  providedIn: 'root'
})
export class AuthGuard implements CanActivate {

  constructor(private authService: MyAuthService, private router: Router) {
  }

  canActivate(route: ActivatedRouteSnapshot): boolean {

    // 1. Provjeri da li je korisnik ulogovan
    if (!this.authService.isLoggedIn()) {
      this.router.navigate(['/landingpage/login']);
      return false;
    }

    // 2. Provjeri da li korisnik ima potrebnu rolu
    const requiredRoles = route.data['roles'] as string[] | undefined;

    if (requiredRoles && requiredRoles.length > 0) {
      const userRole = this.authService.getRole();

      if (!requiredRoles.includes(userRole)) {
        // Korisnik je ulogovan ali nema pravu rolu
        this.router.navigate(['/shared/unauthorized']);
        return false;
      }
    }

    // 3. Sve OK — pusti korisnika
    return true;
  }
}
