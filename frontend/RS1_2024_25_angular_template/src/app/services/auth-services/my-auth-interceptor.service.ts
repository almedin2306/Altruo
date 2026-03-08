import { Injectable } from '@angular/core';
import {
  HttpHandler, HttpInterceptor, HttpRequest,
  HttpErrorResponse
} from '@angular/common/http';
import { catchError, switchMap, throwError, BehaviorSubject, filter, take } from 'rxjs';
import { MyAuthService, LoginResponse } from './my-auth.service';

@Injectable()
export class MyAuthInterceptor implements HttpInterceptor {

  // Sprječava višestruke simultane refresh pozive
  private isRefreshing  = false;
  private refreshDone$  = new BehaviorSubject<LoginResponse | null>(null);

  constructor(private authService: MyAuthService) {}

  intercept(req: HttpRequest<any>, next: HttpHandler) {
    // Ne dodaj token na sam refresh/revoke poziv
    const isAuthEndpoint = req.url.includes('/api/Account/refresh')
      || req.url.includes('/api/Account/revoke');

    const token = this.authService.getToken();
    const authReq = (!isAuthEndpoint && token)
      ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
      : req;

    return next.handle(authReq).pipe(
      catchError((error: HttpErrorResponse) => {
        // Samo 401 Unauthorized pokušavamo riješiti refreshom
        if (error.status === 401 && !isAuthEndpoint) {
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
