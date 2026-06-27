import { ApplicationConfig, provideZoneChangeDetection, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { providePrimeNG } from 'primeng/config';
import Material from '@primeuix/themes/material';
import { appRoutes } from './app.routes';
import { authInterceptorFn } from './core/interceptors/auth.interceptor';
import { errorInterceptorFn } from './core/interceptors/error.interceptor';
import { AppProviders } from './core/providers';

export const appConfig: ApplicationConfig = {
    providers: [
        provideZoneChangeDetection({ eventCoalescing: true }),
        provideBrowserGlobalErrorListeners(),
        provideRouter(appRoutes),
        provideHttpClient(
            withInterceptors([authInterceptorFn, errorInterceptorFn])
        ),
        providePrimeNG({
            theme: {
                preset: Material
            }
        }),
        ...AppProviders
    ]
};
