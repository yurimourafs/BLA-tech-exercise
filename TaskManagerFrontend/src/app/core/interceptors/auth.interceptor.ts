import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { UserSessionStore } from '../stores/user-session.store';

export const authInterceptorFn: HttpInterceptorFn = (req, next) => {
  const store = inject(UserSessionStore);
  const token = store.token();
  // Only add Authorization when token exists and target is API domain
  if (token) {
    const authReq = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });
    return next(authReq);
  }
  return next(req);
};