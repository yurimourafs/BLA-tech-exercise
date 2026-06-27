import { Routes } from '@angular/router';
import { inject } from '@angular/core';

import { UnauthLayoutComponent } from './layouts/unauth-layout.component';
import { AuthLayoutComponent } from './layouts/auth-layout.component';

import { LoginComponent } from './features/auth/login.component';
import { RegisterComponent } from './features/auth/register.component';

import { HomeComponent } from './features/home/home.component';
import { UsersListComponent } from './features/users/users-list.component';
import { TasksListComponent } from './features/tasks/tasks-list.component';

import { authGuard } from './core/guards/auth.guard';

export const appRoutes: Routes = [
  {
    path: '',
    component: UnauthLayoutComponent,
    children: [
      { path: '', redirectTo: 'login', pathMatch: 'full' },
      { path: 'login', component: LoginComponent },
      { path: 'register', component: RegisterComponent }
    ]
  },
  {
    path: 'app',
    component: AuthLayoutComponent,
    canActivate: [authGuard],
    children: [
      { path: '', component: HomeComponent },
      { path: 'tasks', component: TasksListComponent },
      { path: 'users', component: UsersListComponent }
    ]
  },
  { path: '**', redirectTo: '' }
];
