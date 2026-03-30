import { Injectable } from '@angular/core';
import {
  HttpHandler, HttpInterceptor, HttpRequest,
  HttpErrorResponse
} from '@angular/common/http';
import { catchError, switchMap, throwError, BehaviorSubject, filter, take } from 'rxjs';
import { MyAuthService, LoginResponse } from './my-auth.service';
import { MyConfig } from '../../my-config';

@Injectable()
export class MyAuthInterceptor implements HttpInterceptor {

  // Sprječava višestruke simultane refresh pozive
  private isRefreshing  = false;
  private refreshDone$  = new BehaviorSubject<LoginResponse | null>(null);

  constructor(private authService: MyAuthService) {}

  intercept(req: HttpRequest<any>, next: HttpHandler) {
    // Dodaj token samo za zahtjeve prema vlastitom API-ju
    const isOwnApi = req.url.startsWith(MyConfig.api_address);
    
    const isAuthEndpoint = req.url.includes('/api/Account/refresh')
      || req.url.includes('/api/Account/revoke')
      || req.url.includes('/api/Account/login')
      || req.url.includes('/api/Account/register');

    const token = this.authService.getToken();
    const authReq = (isOwnApi && !isAuthEndpoint && token)
      ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
      : req;

    return next.handle(authReq).pipe(
      catchError((error: HttpErrorResponse) => {
        // Samo 401 prema vlastitom API-ju pokušavamo riješiti refreshom
        if (error.status === 401 && isOwnApi && !isAuthEndpoint) {
          return this.handle401(req, next);
        }
        return throwError(() => error);
      })
    );
  }

  private handle401(originalReq: HttpRequest<any>, next: HttpHandler) {
    if (this.isRefreshing) {
      // Drugi zahtjev čeka dok se prvi refresh ne završi
      return this.refreshDone$.pipe(
        filter(result => result !== null),
        take(1),
        switchMap(result => next.handle(this.addToken(originalReq, result!.token)))
      );
    }

    this.isRefreshing = true;
    this.refreshDone$.next(null);

    return this.authService.refreshToken().pipe(
      switchMap(response => {
        this.isRefreshing = false;
        this.refreshDone$.next(response);
        // Ponovi originalni zahtjev s novim access tokenom
        return next.handle(this.addToken(originalReq, response.token));
      }),
      catchError(err => {
        // Refresh je failao (token istekao/revokovan) — odjavi korisnika
        this.isRefreshing = false;
        this.authService.logout();
        return throwError(() => err);
      })
    );
  }

  private addToken(req: HttpRequest<any>, token: string): HttpRequest<any> {
    return req.clone({ setHeaders: { Authorization: `Bearer ${token}` } });
  }
}
