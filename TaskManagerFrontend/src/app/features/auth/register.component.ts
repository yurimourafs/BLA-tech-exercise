import { Component, inject, signal } from '@angular/core';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

// Standalone PrimeNG v21+ component imports
import { Card } from 'primeng/card';
import { Button } from 'primeng/button';
import { InputText } from 'primeng/inputtext';
import { MessageService } from 'primeng/api';

import { AuthService } from '../../core/services/auth.service';
import type { RegisterUserDto } from '../../shared/models/auth.models';

// Custom validator function to ensure passwords match exactly
export const passwordMatchValidator: ValidatorFn = (control: AbstractControl): ValidationErrors | null => {
  const password = control.get('password');
  const confirmPassword = control.get('confirmPassword');

  if (!password || !confirmPassword) return null;

  return password.value === confirmPassword.value ? null : { passwordMismatch: true };
};

@Component({
  selector: 'register-page',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    RouterLink,
    Card,
    Button,
    InputText
  ],
  template: `
    <div class="register-wrapper">
      <p-card class="register-card">
        
        <!-- Header with User Creation Icon and System Title -->
        <div class="register-header">
          <div class="icon-box">
            <i class="pi pi-user-plus register-icon"></i>
          </div>
          <h1>Create account</h1>
          <p class="subtitle">Join Task Manager to start organizing your workflow</p>
        </div>

        <!-- Form Implementation -->
        <form [formGroup]="form" (ngSubmit)="submit()" class="register-form">
          
          <!-- Full Name Field -->
          <div class="form-field">
            <label for="name">Full Name</label>
            <input 
              id="name" 
              pInputText 
              formControlName="name" 
              placeholder="Enter your full name"
              autocomplete="name" 
            />
          </div>

          <!-- Email Address Field -->
          <div class="form-field">
            <label for="email">E-mail Address</label>
            <input 
              id="email" 
              pInputText 
              formControlName="email" 
              placeholder="Enter your email address"
              autocomplete="email" 
            />
          </div>

          <!-- Password Field -->
          <div class="form-field">
            <label for="password">Password</label>
            <input 
              id="password" 
              type="password" 
              pInputText 
              formControlName="password" 
              placeholder="Create a strong password"
              autocomplete="new-password" 
            />
          </div>

          <!-- Confirm Password Field -->
          <div class="form-field">
            <label for="confirmPassword">Confirm Password</label>
            <input 
              id="confirmPassword" 
              type="password" 
              pInputText 
              formControlName="confirmPassword" 
              placeholder="Repeat your password"
              autocomplete="new-password" 
            />
            <!-- Visual feedback for password mismatch validation -->
            @if (form.errors?.['passwordMismatch'] && form.get('confirmPassword')?.touched) {
              <small class="error-text">Passwords do not match.</small>
            }
          </div>

          <!-- Form Action Buttons -->
          <div class="form-actions">
            <!-- Loading signal triggers automated spinner and button lock -->
            <p-button 
              type="submit" 
              label="Register Account" 
              icon="pi pi-user-plus"
              [disabled]="form.invalid || isLoading()" 
              [loading]="isLoading()"
              styleClass="w-full"
            ></p-button>
            
            <a routerLink="/login" class="login-link">
              Already have an account? Sign in
            </a>
          </div>

        </form>

      </p-card>
    </div>
  `,
  styles: [`
    /* Vertical and horizontal viewport alignment grid */
    .register-wrapper {
      display: flex;
      justify-content: center;
      align-items: center;
      min-height: 90vh;
      padding: 20px;
    }

    /* Structured modern surface encapsulation override */
    :host ::ng-deep .register-card .p-card {
      width: 100%;
      max-width: 460px;
      box-shadow: 0 8px 24px rgba(0, 0, 0, 0.08);
      border-radius: 12px;
      border: 1px solid var(--surface-border);
    }

    /* Visual Typography Header Definitions */
    .register-header {
      text-align: center;
      margin-bottom: 28px;
    }

    .icon-box {
      display: inline-flex;
      background-color: var(--primary-color-light, rgba(0, 123, 255, 0.1));
      color: var(--primary-color);
      padding: 16px;
      border-radius: 50%;
      margin-bottom: 16px;
    }

    .register-icon {
      font-size: 2.3rem;
    }

    .register-header h1 {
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

    /* Input Field Container Flow Layouts */
    .register-form {
      display: flex;
      flex-direction: column;
      gap: 18px;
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

    .error-text {
      color: var(--red-500, #ef4444);
      font-size: 0.8rem;
      font-weight: 500;
      margin-top: 2px;
    }

    .form-actions {
      display: flex;
      flex-direction: column;
      gap: 16px;
      margin-top: 12px;
    }

    /* Full-width button extension styling */
    ::ng-deep .w-full, ::ng-deep .w-full .p-button {
      width: 100% !important;
    }

    .login-link {
      text-align: center;
      color: var(--primary-color);
      text-decoration: none;
      font-size: 0.9rem;
      font-weight: 500;
      transition: opacity 0.2s;
    }

    .login-link:hover {
      opacity: 0.8;
      text-decoration: underline;
    }
  `]
})
export class RegisterComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly message = inject(MessageService);

  // 🚀 Reactive Signal state tracker for automated PrimeNG button loaders
  public readonly isLoading = signal<boolean>(false);

  // Form initialization using standard validators and custom cross-field matching
  public readonly form = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(3)]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]],
    confirmPassword: ['', [Validators.required]]
  }, {
    validators: [passwordMatchValidator] // Attaches custom password matching logic to the form group
  });

  submit() {
    if (this.form.invalid || this.isLoading()) return;

    const dto = this.form.value as RegisterUserDto;

    // Toggles async state indicator to true to render the spinner element
    this.isLoading.set(true);

    this.auth.register(dto).subscribe({
      next: (res) => {
        if (res.success) {
          this.message.add({ severity: 'success', summary: 'Success', detail: 'Account created successfully!' });
          this.router.navigate(['/login']);
        } else {
          this.message.add({ severity: 'error', summary: 'Registration Failed', detail: res.message });
        }
      },
      error: () => {
        this.isLoading.set(false);
      },
      complete: () => {
        // Safe lifecycle callback closure to reset state indicators
        this.isLoading.set(false);
      }
    });
  }
}
