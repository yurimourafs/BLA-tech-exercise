import { computed } from '@angular/core';
import { signalStore, withState, withComputed, withMethods, patchState } from '@ngrx/signals';
import type { UserDto } from '../../shared/models/user.models';

export interface UserSessionState {
  token: string | null;
  user: UserDto | null;
}

const LOCAL_TOKEN_KEY = 'tm_token';
const LOCAL_USER_KEY = 'tm_user';

const initialToken = localStorage.getItem(LOCAL_TOKEN_KEY);
const userRaw = localStorage.getItem(LOCAL_USER_KEY);
const initialUser = userRaw ? (JSON.parse(userRaw) as UserDto) : null;

export const UserSessionStore = signalStore(
  { providedIn: 'root' },

  withState<UserSessionState>({
    token: initialToken,
    user: initialUser
  }),

  withComputed((store) => ({
    isAuthenticated: computed(() => !!store.token())
  })),

  withMethods((store) => ({
    setSession(token: string, user: UserDto | null): void {
      patchState(store, { token, user });
      
      localStorage.setItem(LOCAL_TOKEN_KEY, token);
      if (user) {
        localStorage.setItem(LOCAL_USER_KEY, JSON.stringify(user));
      } else {
        localStorage.removeItem(LOCAL_USER_KEY);
      }
    },

    clearSession(): void {
      patchState(store, { token: null, user: null });
      localStorage.removeItem(LOCAL_TOKEN_KEY);
      localStorage.removeItem(LOCAL_USER_KEY);
    },

    loginSuccess(token: string, user: UserDto | null): void {
      patchState(store, { token, user });
      localStorage.setItem(LOCAL_TOKEN_KEY, token);
      if (user) {
        localStorage.setItem(LOCAL_USER_KEY, JSON.stringify(user));
      } else {
        localStorage.removeItem(LOCAL_USER_KEY);
      }
    },

    logout(): void {
      patchState(store, { token: null, user: null });
      localStorage.removeItem(LOCAL_TOKEN_KEY);
      localStorage.removeItem(LOCAL_USER_KEY);
    }
  }))
);
