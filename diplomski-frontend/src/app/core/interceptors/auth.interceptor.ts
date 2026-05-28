import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';
import { ToastService } from '../services/toast.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const router = inject(Router);
  const toast = inject(ToastService);
  const token = auth.uzmiToken();

  const authReq = token
    ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
    : req;

  return next(authReq).pipe(
    catchError((err: HttpErrorResponse) => {
      if (err.status === 401 && !req.url.includes('/auth/')) {
        auth.odjavi();
        router.navigate(['/login']);
      } else if (err.status === 403) {
        toast.show('Nemate dozvolu za ovu akciju.', 'error');
      } else if (err.status >= 500) {
        toast.show('Greška na serveru. Pokušajte ponovo.', 'error');
      }
      return throwError(() => err);
    })
  );
};
