import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

// Imports Standalone do PrimeNG v21+
import { Card } from 'primeng/card';
import { Button } from 'primeng/button';
import { InputText } from 'primeng/inputtext';
import { MessageService } from 'primeng/api';

import { AuthService } from '../../core/services/auth.service';
import { UserSessionStore } from '../../core/stores/user-session.store';
import type { LoginUserDto } from '../../shared/models/auth.models';

@Component({
  selector: 'login-page',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    RouterLink,
    Card,
    Button,
    InputText
  ],
  template: `
    <div class="login-wrapper">
      <p-card class="login-card">
        
        <!-- Cabeçalho com Ícone de Tarefa e Nome do Sistema -->
        <div class="login-header">
          <div class="icon-box">
            <i class="pi pi-check-square task-icon"></i>
          </div>
          <h1>Task Manager</h1>
          <p class="subtitle">Access your account to manage your tasks</p>
        </div>

        <!-- Formulário -->
        <form [formGroup]="form" (ngSubmit)="submit()" class="login-form">
          
          <div class="form-field">
            <label for="email">E-mail</label>
            <input 
              id="email" 
              pInputText 
              formControlName="email" 
              placeholder="Put your email here"
              autocomplete="email" 
            />
          </div>

          <div class="form-field">
            <label for="password">Senha</label>
            <input 
              id="password" 
              type="password" 
              pInputText 
              formControlName="password" 
              placeholder="Put your password here"
              autocomplete="current-password" 
            />
          </div>

          <div class="form-actions">
            <p-button 
              type="submit" 
              label="Login" 
              icon="pi pi-sign-in"
              [disabled]="form.invalid || isLoading()" 
              [loading]="isLoading()"
              styleClass="w-full"
            ></p-button>
            
            <a routerLink="/register" class="register-link">
              Register
            </a>
          </div>

        </form>

      </p-card>
    </div>
  `,
  styles: [`
    .login-wrapper {
      display: flex;
      justify-content: center;
      align-items: center;
      min-height: 80vh;
      padding: 20px;
    }

    :host ::ng-deep .login-card .p-card {
      width: 100%;
      max-width: 440px;
      box-shadow: 0 8px 24px rgba(0, 0, 0, 0.08);
      border-radius: 12px;
      border: 1px solid var(--surface-border);
    }

    .login-header {
      text-align: center;
      margin-bottom: 32px;
    }

    .icon-box {
      display: inline-flex;
      background-color: var(--primary-color-light, rgba(0, 123, 255, 0.1));
      color: var(--primary-color);
      padding: 16px;
      border-radius: 50%;
      margin-bottom: 16px;
    }

    .task-icon {
      font-size: 2.5rem;
    }

    .login-header h1 {
      margin: 0;
      font-size: 1.8rem;
      font-weight: 700;
      color: var(--text-color);
    }

    .subtitle {
      color: var(--text-color-secondary);
      margin: 8px 0 0 0;
      font-size: 0.95rem;
    }

    .login-form {
      display: flex;
      flex-direction: column;
      gap: 20px;
    }

    .form-field {
      display: flex;
      flex-direction: column;
      gap: 8px;
    }

    .form-field label {
      font-weight: 600;
      font-size: 0.9rem;
      color: var(--text-color);
    }

    .form-field input {
      width: 100%;
      padding: 10px 12px;
    }

    .form-actions {
      display: flex;
      flex-direction: column;
      gap: 16px;
      margin-top: 12px;
    }

    /* Força o botão a ocupar 100% da largura do card */
    ::ng-deep .w-full, ::ng-deep .w-full .p-button {
      width: 100% !important;
    }

    .register-link {
      text-align: center;
      color: var(--primary-color);
      text-decoration: none;
      font-size: 0.9rem;
      font-weight: 500;
      transition: opacity 0.2s;
    }

    .register-link:hover {
      opacity: 0.8;
      text-decoration: underline;
    }
  `]
})
export class LoginComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly store = inject(UserSessionStore);
  private readonly router = inject(Router);
  private readonly message = inject(MessageService);

  public readonly isLoading = signal<boolean>(false);

  public readonly form = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]]
  });

  submit() {
    if (this.form.invalid || this.isLoading()) return;

    const dto = this.form.value as LoginUserDto;

    this.isLoading.set(true);

    this.auth.login(dto).subscribe({
      next: (res) => {
        if (res.token) {
          this.store.loginSuccess(res.token, res.user);
          this.router.navigate(['/app']);
        } else {
          this.message.add({ severity: 'error', summary: 'Falha no login', detail: res.message });
        }
      },
      error: () => {
        this.isLoading.set(false);
      },
      complete: () => {
        this.isLoading.set(false);
      }
    });
  }
}
