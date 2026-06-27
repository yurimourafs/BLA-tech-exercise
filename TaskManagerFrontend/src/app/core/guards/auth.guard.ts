import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { UserSessionStore } from '../stores/user-session.store';

export const authGuard: CanActivateFn = () => {
  const store = inject(UserSessionStore);
  const router = inject(Router);
  if (!store.isAuthenticated()) {
    router.navigate(['/login']);
    return false;
  }
  return true;
};