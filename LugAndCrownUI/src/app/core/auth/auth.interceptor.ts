import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, switchMap, throwError } from 'rxjs';
import { AuthService } from './auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const token = auth.accessToken();

  const authReq = token
    ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
    : req;

  return next(authReq).pipe(
    catchError((error: HttpErrorResponse) => {
      const isAuthRoute = req.url.includes('/api/auth/google') || req.url.includes('/api/auth/refresh');
      if (error.status !== 401 || isAuthRoute) {
        return throwError(() => error);
      }

      return auth.refreshSession().pipe(
        switchMap((refreshed) =>
          next(req.clone({ setHeaders: { Authorization: `Bearer ${refreshed.accessToken}` } }))
        ),
        catchError((refreshErr) => {
          auth.logout();
          return throwError(() => refreshErr);
        })
      );
    })
  );
};