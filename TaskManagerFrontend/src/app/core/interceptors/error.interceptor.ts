import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError } from 'rxjs/operators';
import { throwError, EMPTY } from 'rxjs';
import { MessageService } from 'primeng/api';
import { UserSessionStore } from '../stores/user-session.store';
import { Router } from '@angular/router';

export const errorInterceptorFn: HttpInterceptorFn = (req, next) => {
  const message = inject(MessageService, { optional: true });
  const store = inject(UserSessionStore);
  const router = inject(Router);

  return next(req).pipe(catchError((err: unknown) => {
    if (err instanceof HttpErrorResponse) {
      if (err.status === 401) {
        // Auto logout
        store.logout();
        message?.add({ severity: 'warn', summary: 'Unauthorized', detail: 'Session expired. Please login.' });
        router.navigate(['/login']);
        return EMPTY;
      }

      if (err.status === 400 && err.error) {
        const validation = (err.error as any);
        // show top-level message or iterate errors
        const detail = validation.message || JSON.stringify(validation);
        message?.add({ severity: 'error', summary: 'Validation error', detail });
        return throwError(() => err);
      }

      const defaultMessage = err.message ?? 'Server error';
      message?.add({ severity: 'error', summary: `Error ${err.status}`, detail: defaultMessage });
    }
    return throwError(() => err);
  }));
};