import { Provider } from '@angular/core';
import { UserSessionStore } from './stores/user-session.store';
import { ConfirmationService, MessageService } from 'primeng/api';

export const AppProviders: Provider[] = [
  UserSessionStore,
  MessageService,
  ConfirmationService
];